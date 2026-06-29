using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TrackerPro.Unity;

public class TrackerProVideoGraph : GraphRunner
{
	public int maxNumHands = 2;

	private const string _InputStreamName = "input_video";

	private GpuBufferPacket _outputGpuBufferPacket;

	private string _destinationBufferName;

	private TextureFrame _destinationTexture;

	private const string _OutputVideoStreamName = "output_video";

	private OutputStream<ImageFramePacket, ImageFrame> _outputVideoStream;

	public event EventHandler<OutputEventArgs<ImageFrame>> OnOutput
	{
		add
		{
			_outputVideoStream.AddListener(value);
		}
		remove
		{
			_outputVideoStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (configType != ConfigType.OpenGLES)
		{
			_outputVideoStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_outputVideoStream?.Close();
		_outputVideoStream = null;
		base.Stop();
	}

	public override IEnumerator Initialize(RunningMode runningMode)
	{
		if (runningMode == RunningMode.Async)
		{
			throw new ArgumentException("Asynchronous mode is not supported");
		}
		return base.Initialize(runningMode);
	}

	public void SetupOutputPacket(TextureFrame textureFrame)
	{
		if (configType != ConfigType.OpenGLES)
		{
			throw new InvalidOperationException("This method is only supported for OpenGL ES");
		}
		_destinationTexture = textureFrame;
		_outputGpuBufferPacket = new GpuBufferPacket(_destinationTexture.BuildGpuBuffer(GpuManager.GlCalculatorHelper.GetGlContext()));
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out ImageFrame outputVideo, bool allowBlock = true)
	{
		return TryGetNext(_outputVideoStream, out outputVideo, allowBlock, GetCurrentTimestampMicrosec());
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		if (configType == ConfigType.OpenGLES)
		{
			CalculatorGraphConfig.Types.Node node2 = ((IEnumerable<CalculatorGraphConfig.Types.Node>)config.Node).Last((CalculatorGraphConfig.Types.Node node) => node.Calculator == "GlScalerCalculator");
			_destinationBufferName = Tool.GetUnusedSidePacketName(config, "destination_buffer");
			node2.InputSidePacket.Add("DESTINATION:" + _destinationBufferName);
		}
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_outputVideoStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "output_video", config.AddPacketPresenceCalculator("output_video"), base.timeoutMicrosec);
		}
		else
		{
			_outputVideoStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "output_video", observeTimestampBounds: true, base.timeoutMicrosec);
		}
		return base.calculatorGraph.Initialize(config);
	}

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult>
		{
			WaitForAsset("hand_landmark_full.bytes"),
			WaitForAsset("hand_recrop.bytes"),
			WaitForAsset("handedness.txt"),
			WaitForAsset("palm_detection_full.bytes")
		};
	}

	private PacketMap BuildSidePacket(ImageSource imageSource)
	{
		PacketMap packetMap = new PacketMap();
		SetImageTransformationOptions(packetMap, imageSource, expectedToBeMirrored: true);
		packetMap.Emplace("output_rotation", new IntPacket((int)imageSource.rotation));
		packetMap.Emplace("num_hands", new IntPacket(maxNumHands));
		if (configType == ConfigType.OpenGLES)
		{
			packetMap.Emplace(_destinationBufferName, _outputGpuBufferPacket);
		}
		return packetMap;
	}
}
