using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TrackerPro.Unity.CoordinateSystem;
using UnityEngine;

namespace TrackerPro.Unity;

public abstract class GraphRunner : MonoBehaviour
{
	public enum ConfigType
	{
		None,
		CPU,
		GPU,
		OpenGLES
	}

	[SerializeField]
	private TextAsset _cpuConfig;

	[SerializeField]
	private TextAsset _gpuConfig;

	[SerializeField]
	private TextAsset _openGlEsConfig;

	[SerializeField]
	private long _timeoutMicrosec;

	private static readonly GlobalInstanceTable<int, GraphRunner> _InstanceTable = new GlobalInstanceTable<int, GraphRunner>(5);

	private static readonly Dictionary<IntPtr, int> _NameTable = new Dictionary<IntPtr, int>();

	private bool _isRunning;

	private Stopwatch _stopwatch;

	protected Timestamp latestTimestamp;

	protected string TAG => ((object)this).GetType().Name;

	protected RunningMode runningMode { get; private set; }

	public InferenceMode inferenceMode
	{
		get
		{
			if (configType != ConfigType.CPU)
			{
				return InferenceMode.GPU;
			}
			return InferenceMode.CPU;
		}
	}

	public virtual ConfigType configType
	{
		get
		{
			if (GpuManager.IsInitialized && (Object)(object)_gpuConfig != (Object)null)
			{
				return ConfigType.GPU;
			}
			if (!((Object)(object)_cpuConfig != (Object)null))
			{
				return ConfigType.None;
			}
			return ConfigType.CPU;
		}
	}

	public TextAsset textConfig => (TextAsset)(configType switch
	{
		ConfigType.CPU => _cpuConfig, 
		ConfigType.GPU => _gpuConfig, 
		ConfigType.OpenGLES => _openGlEsConfig, 
		_ => null, 
	});

	public long timeoutMicrosec
	{
		get
		{
			return _timeoutMicrosec;
		}
		set
		{
			_timeoutMicrosec = (long)Mathf.Max(0f, (float)value);
		}
	}

	public long timeoutMillisec
	{
		get
		{
			return timeoutMicrosec / 1000;
		}
		set
		{
			timeoutMicrosec = value * 1000;
		}
	}

	public RotationAngle rotation { get; private set; }

	protected CalculatorGraph calculatorGraph { get; private set; }

	protected virtual void Start()
	{
		_InstanceTable.Add(((Object)this).GetInstanceID(), this);
	}

	protected virtual void OnDestroy()
	{
		Stop();
	}

	public WaitForResult WaitForInit(RunningMode runningMode)
	{
		return new WaitForResult((MonoBehaviour)(object)this, Initialize(runningMode));
	}

	public virtual IEnumerator Initialize(RunningMode runningMode)
	{
		this.runningMode = runningMode;
		InitializeCalculatorGraph().AssertOk();
		_stopwatch = new Stopwatch();
		_stopwatch.Start();
		IList<WaitForResult> assetRequests = RequestDependentAssets();
		yield return (object)new WaitWhile((Func<bool>)(() => assetRequests.Any((WaitForResult request) => ((CustomYieldInstruction)request).keepWaiting)));
		List<Exception> list = (from request in assetRequests
			where request.isError
			select request.error).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (Exception item in list)
		{
			_ = item;
		}
		throw new InternalException("Failed to prepare dependent assets");
	}

	public abstract void StartRun(ImageSource imageSource);

	protected void StartRun(PacketMap sidePacket)
	{
		calculatorGraph.StartRun(sidePacket).AssertOk();
		_isRunning = true;
	}

	public virtual void Stop()
	{
		if (calculatorGraph != null)
		{
			if (_isRunning)
			{
				using (Status status = calculatorGraph.CloseAllPacketSources())
				{
					status.Ok();
				}
				using Status status2 = calculatorGraph.WaitUntilDone();
				status2.Ok();
			}
			_isRunning = false;
			_NameTable.Remove(calculatorGraph.mpPtr);
			calculatorGraph.Dispose();
			calculatorGraph = null;
		}
		if (_stopwatch != null && _stopwatch.IsRunning)
		{
			_stopwatch.Stop();
		}
	}

	protected void AddPacketToInputStream<T>(string streamName, Packet<T> packet)
	{
		calculatorGraph.AddPacketToInputStream(streamName, packet).AssertOk();
	}

	protected void AddTextureFrameToInputStream(string streamName, TextureFrame textureFrame)
	{
		latestTimestamp = GetCurrentTimestamp();
		if (configType == ConfigType.OpenGLES)
		{
			GpuBuffer gpuBuffer = textureFrame.BuildGpuBuffer(GpuManager.GlCalculatorHelper.GetGlContext());
			AddPacketToInputStream(streamName, new GpuBufferPacket(gpuBuffer, latestTimestamp));
		}
		else
		{
			ImageFrame imageFrame = textureFrame.BuildImageFrame();
			textureFrame.Release();
			AddPacketToInputStream(streamName, new ImageFramePacket(imageFrame, latestTimestamp));
		}
	}

	protected bool TryGetNext<TPacket, TValue>(OutputStream<TPacket, TValue> stream, out TValue value, bool allowBlock, long currentTimestampMicrosec) where TPacket : Packet<TValue>, new()
	{
		if (!(stream.TryGetNext(out value, allowBlock) || allowBlock))
		{
			return stream.ResetTimestampIfTimedOut(currentTimestampMicrosec, timeoutMicrosec);
		}
		return true;
	}

	protected long GetCurrentTimestampMicrosec()
	{
		if (_stopwatch != null && _stopwatch.IsRunning)
		{
			return _stopwatch.ElapsedTicks / 10;
		}
		return -1L;
	}

	protected Timestamp GetCurrentTimestamp()
	{
		long currentTimestampMicrosec = GetCurrentTimestampMicrosec();
		if (currentTimestampMicrosec >= 0)
		{
			return new Timestamp(currentTimestampMicrosec);
		}
		return Timestamp.Unset();
	}

	protected Status InitializeCalculatorGraph()
	{
		calculatorGraph = new CalculatorGraph();
		_NameTable.Add(calculatorGraph.mpPtr, ((Object)this).GetInstanceID());
		try
		{
			CalculatorGraphConfig calculatorGraphConfig = (((Object)(object)textConfig == (Object)null) ? null : CalculatorGraphConfig.Parser.ParseFromTextFormat(textConfig.text));
			if (calculatorGraphConfig == null)
			{
				throw new InvalidOperationException("Failed to get the text config. Check if the config is set to GraphRunner");
			}
			Status status = ConfigureCalculatorGraph(calculatorGraphConfig);
			return (!status.Ok() || inferenceMode == InferenceMode.CPU) ? status : calculatorGraph.SetGpuResources(GpuManager.GpuResources);
		}
		catch (Exception ex)
		{
			return Status.FailedPrecondition(ex.ToString());
		}
	}

	protected virtual Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		return calculatorGraph.Initialize(config);
	}

	protected void SetImageTransformationOptions(PacketMap sidePacket, ImageSource imageSource, bool expectedToBeMirrored = false)
	{
		rotation = imageSource.rotation.Reverse();
		RotationAngle rotationAngle = rotation;
		bool num = ImageCoordinate.IsInverted(rotation);
		bool flag = imageSource.isHorizontallyFlipped ^ expectedToBeMirrored;
		bool flag2 = num ^ flag;
		bool flag3 = !num;
		if ((flag2 && flag3) || rotation == RotationAngle.Rotation180)
		{
			rotationAngle = rotationAngle.Add(RotationAngle.Rotation180);
			flag2 = !flag2;
			flag3 = !flag3;
		}
		sidePacket.Emplace("input_rotation", new IntPacket((int)rotationAngle));
		sidePacket.Emplace("input_horizontally_flipped", new BoolPacket(flag2));
		sidePacket.Emplace("input_vertically_flipped", new BoolPacket(flag3));
	}

	protected WaitForResult WaitForAsset(string assetName, string uniqueKey, long timeoutMillisec, bool overwrite = false)
	{
		return new WaitForResult((MonoBehaviour)(object)this, AssetLoader.PrepareAssetAsync(assetName, uniqueKey, overwrite), timeoutMillisec);
	}

	protected WaitForResult WaitForAsset(string assetName, long timeoutMillisec, bool overwrite = false)
	{
		return WaitForAsset(assetName, assetName, timeoutMillisec, overwrite);
	}

	protected WaitForResult WaitForAsset(string assetName, string uniqueKey, bool overwrite = false)
	{
		return new WaitForResult((MonoBehaviour)(object)this, AssetLoader.PrepareAssetAsync(assetName, uniqueKey, overwrite));
	}

	protected WaitForResult WaitForAsset(string assetName, bool overwrite = false)
	{
		return WaitForAsset(assetName, assetName, overwrite);
	}

	protected abstract IList<WaitForResult> RequestDependentAssets();
}
