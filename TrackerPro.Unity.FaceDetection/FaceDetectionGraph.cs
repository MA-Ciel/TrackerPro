using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrackerPro.Unity.FaceDetection;

public class FaceDetectionGraph : GraphRunner
{
	public enum ModelType
	{
		ShortRange,
		FullRangeSparse
	}

	public ModelType modelType;

	private float _minDetectionConfidence = 0.5f;

	private const string _InputStreamName = "input_video";

	private const string _FaceDetectionsStreamName = "face_detections";

	private OutputStream<DetectionVectorPacket, List<Detection>> _faceDetectionsStream;

	public float minDetectionConfidence
	{
		get
		{
			return _minDetectionConfidence;
		}
		set
		{
			_minDetectionConfidence = Mathf.Clamp01(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<Detection>>> OnFaceDetectionsOutput
	{
		add
		{
			_faceDetectionsStream.AddListener(value);
		}
		remove
		{
			_faceDetectionsStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_faceDetectionsStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_faceDetectionsStream?.Close();
		_faceDetectionsStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out List<Detection> faceDetections, bool allowBlock = true)
	{
		return TryGetNext(_faceDetectionsStream, out faceDetections, allowBlock, GetCurrentTimestampMicrosec());
	}

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult>
		{
			WaitForAsset("face_detection_short_range.bytes"),
			WaitForAsset("face_detection_full_range_sparse.bytes")
		};
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_faceDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "face_detections", config.AddPacketPresenceCalculator("face_detections"), base.timeoutMicrosec);
		}
		else
		{
			_faceDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "face_detections", observeTimestampBounds: true, base.timeoutMicrosec);
		}
		foreach (CalculatorGraphConfig.Types.Node item in ((IEnumerable<CalculatorGraphConfig.Types.Node>)config.Node).Where((CalculatorGraphConfig.Types.Node node) => node.Calculator.StartsWith("FaceDetection")).ToList())
		{
			CalculatorOptions calculatorOptions = new CalculatorOptions();
			calculatorOptions.SetExtension(FaceDetectionOptions.Extensions.Ext, new FaceDetectionOptions
			{
				MinScoreThresh = minDetectionConfidence
			});
			item.Options = calculatorOptions;
		}
		using ValidatedGraphConfig validatedGraphConfig = new ValidatedGraphConfig();
		Status status = validatedGraphConfig.Initialize(config);
		if (!status.Ok())
		{
			return status;
		}
		return base.calculatorGraph.Initialize(config);
	}

	private PacketMap BuildSidePacket(ImageSource imageSource)
	{
		PacketMap packetMap = new PacketMap();
		SetImageTransformationOptions(packetMap, imageSource);
		packetMap.Emplace("model_type", new IntPacket((int)modelType));
		return packetMap;
	}
}
