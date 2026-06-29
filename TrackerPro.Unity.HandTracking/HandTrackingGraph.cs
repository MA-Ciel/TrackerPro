using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using UnityEngine;

namespace TrackerPro.Unity.HandTracking;

public class HandTrackingGraph : GraphRunner
{
	public enum ModelComplexity
	{
		Lite,
		Full
	}

	public ModelComplexity modelComplexity = ModelComplexity.Full;

	public int maxNumHands = 2;

	private float _minDetectionConfidence = 0.5f;

	private float _minTrackingConfidence = 0.5f;

	private const string _InputStreamName = "input_video";

	private const string _PalmDetectionsStreamName = "palm_detections";

	private const string _HandRectsFromPalmDetectionsStreamName = "hand_rects_from_palm_detections";

	private const string _HandLandmarksStreamName = "hand_landmarks";

	private const string _HandWorldLandmarksStreamName = "hand_world_landmarks";

	private const string _HandRectsFromLandmarksStreamName = "hand_rects_from_landmarks";

	private const string _HandednessStreamName = "handedness";

	private OutputStream<DetectionVectorPacket, List<Detection>> _palmDetectionsStream;

	private OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>> _handRectsFromPalmDetectionsStream;

	private OutputStream<NormalizedLandmarkListVectorPacket, List<NormalizedLandmarkList>> _handLandmarksStream;

	private OutputStream<LandmarkListVectorPacket, List<LandmarkList>> _handWorldLandmarksStream;

	private OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>> _handRectsFromLandmarksStream;

	private OutputStream<ClassificationListVectorPacket, List<ClassificationList>> _handednessStream;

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

	public float minTrackingConfidence
	{
		get
		{
			return _minTrackingConfidence;
		}
		set
		{
			_minTrackingConfidence = Mathf.Clamp01(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<Detection>>> OnPalmDetectectionsOutput
	{
		add
		{
			_palmDetectionsStream.AddListener(value);
		}
		remove
		{
			_palmDetectionsStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<NormalizedRect>>> OnHandRectsFromPalmDetectionsOutput
	{
		add
		{
			_handRectsFromPalmDetectionsStream.AddListener(value);
		}
		remove
		{
			_handRectsFromPalmDetectionsStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<NormalizedLandmarkList>>> OnHandLandmarksOutput
	{
		add
		{
			_handLandmarksStream.AddListener(value);
		}
		remove
		{
			_handLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<LandmarkList>>> OnHandWorldLandmarksOutput
	{
		add
		{
			_handWorldLandmarksStream.AddListener(value);
		}
		remove
		{
			_handWorldLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<NormalizedRect>>> OnHandRectsFromLandmarksOutput
	{
		add
		{
			_handRectsFromLandmarksStream.AddListener(value);
		}
		remove
		{
			_handRectsFromLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<ClassificationList>>> OnHandednessOutput
	{
		add
		{
			_handednessStream.AddListener(value);
		}
		remove
		{
			_handednessStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_palmDetectionsStream.StartPolling().AssertOk();
			_handRectsFromPalmDetectionsStream.StartPolling().AssertOk();
			_handLandmarksStream.StartPolling().AssertOk();
			_handWorldLandmarksStream.StartPolling().AssertOk();
			_handRectsFromLandmarksStream.StartPolling().AssertOk();
			_handednessStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_palmDetectionsStream?.Close();
		_palmDetectionsStream = null;
		_handRectsFromPalmDetectionsStream?.Close();
		_handRectsFromPalmDetectionsStream = null;
		_handLandmarksStream?.Close();
		_handLandmarksStream = null;
		_handWorldLandmarksStream?.Close();
		_handWorldLandmarksStream = null;
		_handRectsFromLandmarksStream?.Close();
		_handRectsFromLandmarksStream = null;
		_handednessStream?.Close();
		_handednessStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out List<Detection> palmDetections, out List<NormalizedRect> handRectsFromPalmDetections, out List<NormalizedLandmarkList> handLandmarks, out List<LandmarkList> handWorldLandmarks, out List<NormalizedRect> handRectsFromLandmarks, out List<ClassificationList> handedness, bool allowBlock = true)
	{
		long currentTimestampMicrosec = GetCurrentTimestampMicrosec();
		bool num = TryGetNext(_palmDetectionsStream, out palmDetections, allowBlock, currentTimestampMicrosec);
		bool flag = TryGetNext(_handRectsFromPalmDetectionsStream, out handRectsFromPalmDetections, allowBlock, currentTimestampMicrosec);
		bool flag2 = TryGetNext(_handLandmarksStream, out handLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag3 = TryGetNext(_handWorldLandmarksStream, out handWorldLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag4 = TryGetNext(_handRectsFromLandmarksStream, out handRectsFromLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag5 = TryGetNext(_handednessStream, out handedness, allowBlock, currentTimestampMicrosec);
		return num || flag || flag2 || flag3 || flag4 || flag5;
	}

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult>
		{
			WaitForHandLandmarkModel(),
			WaitForAsset("handedness.txt"),
			WaitForPalmDetectionModel()
		};
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_palmDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "palm_detections", config.AddPacketPresenceCalculator("palm_detections"), base.timeoutMicrosec);
			_handRectsFromPalmDetectionsStream = new OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>>(base.calculatorGraph, "hand_rects_from_palm_detections", config.AddPacketPresenceCalculator("hand_rects_from_palm_detections"), base.timeoutMicrosec);
			_handLandmarksStream = new OutputStream<NormalizedLandmarkListVectorPacket, List<NormalizedLandmarkList>>(base.calculatorGraph, "hand_landmarks", config.AddPacketPresenceCalculator("hand_landmarks"), base.timeoutMicrosec);
			_handWorldLandmarksStream = new OutputStream<LandmarkListVectorPacket, List<LandmarkList>>(base.calculatorGraph, "hand_world_landmarks", config.AddPacketPresenceCalculator("hand_world_landmarks"), base.timeoutMicrosec);
			_handRectsFromLandmarksStream = new OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>>(base.calculatorGraph, "hand_rects_from_landmarks", config.AddPacketPresenceCalculator("hand_rects_from_landmarks"), base.timeoutMicrosec);
			_handednessStream = new OutputStream<ClassificationListVectorPacket, List<ClassificationList>>(base.calculatorGraph, "handedness", config.AddPacketPresenceCalculator("handedness"), base.timeoutMicrosec);
		}
		else
		{
			_palmDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "palm_detections", observeTimestampBounds: true, base.timeoutMicrosec);
			_handRectsFromPalmDetectionsStream = new OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>>(base.calculatorGraph, "hand_rects_from_palm_detections", observeTimestampBounds: true, base.timeoutMicrosec);
			_handLandmarksStream = new OutputStream<NormalizedLandmarkListVectorPacket, List<NormalizedLandmarkList>>(base.calculatorGraph, "hand_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_handWorldLandmarksStream = new OutputStream<LandmarkListVectorPacket, List<LandmarkList>>(base.calculatorGraph, "hand_world_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_handRectsFromLandmarksStream = new OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>>(base.calculatorGraph, "hand_rects_from_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_handednessStream = new OutputStream<ClassificationListVectorPacket, List<ClassificationList>>(base.calculatorGraph, "handedness", observeTimestampBounds: true, base.timeoutMicrosec);
		}
		using ValidatedGraphConfig validatedGraphConfig = new ValidatedGraphConfig();
		Status status = validatedGraphConfig.Initialize(config);
		if (!status.Ok())
		{
			return status;
		}
		ExtensionRegistry val = new ExtensionRegistry();
		val.Add((Extension)(object)TensorsToDetectionsCalculatorOptions.Extensions.Ext);
		val.Add((Extension)(object)ThresholdingCalculatorOptions.Extensions.Ext);
		ExtensionRegistry extensionRegistry = val;
		CalculatorGraphConfig calculatorGraphConfig = validatedGraphConfig.Config(extensionRegistry);
		List<CalculatorGraphConfig.Types.Node> list = ((IEnumerable<CalculatorGraphConfig.Types.Node>)calculatorGraphConfig.Node).Where((CalculatorGraphConfig.Types.Node node) => node.Calculator == "TensorsToDetectionsCalculator").ToList();
		List<CalculatorGraphConfig.Types.Node> list2 = ((IEnumerable<CalculatorGraphConfig.Types.Node>)calculatorGraphConfig.Node).Where((CalculatorGraphConfig.Types.Node node) => node.Calculator == "ThresholdingCalculator").ToList();
		foreach (CalculatorGraphConfig.Types.Node item in list)
		{
			if (item.Options.HasExtension<TensorsToDetectionsCalculatorOptions>(TensorsToDetectionsCalculatorOptions.Extensions.Ext))
			{
				item.Options.GetExtension<TensorsToDetectionsCalculatorOptions>(TensorsToDetectionsCalculatorOptions.Extensions.Ext).MinScoreThresh = minDetectionConfidence;
			}
		}
		foreach (CalculatorGraphConfig.Types.Node item2 in list2)
		{
			if (item2.Options.HasExtension<ThresholdingCalculatorOptions>(ThresholdingCalculatorOptions.Extensions.Ext))
			{
				item2.Options.GetExtension<ThresholdingCalculatorOptions>(ThresholdingCalculatorOptions.Extensions.Ext).Threshold = minTrackingConfidence;
			}
		}
		return base.calculatorGraph.Initialize(calculatorGraphConfig);
	}

	private WaitForResult WaitForHandLandmarkModel()
	{
		return modelComplexity switch
		{
			ModelComplexity.Lite => WaitForAsset("hand_landmark_lite.bytes"), 
			ModelComplexity.Full => WaitForAsset("hand_landmark_full.bytes"), 
			_ => throw new InternalException($"Invalid model complexity: {modelComplexity}"), 
		};
	}

	private WaitForResult WaitForPalmDetectionModel()
	{
		return modelComplexity switch
		{
			ModelComplexity.Lite => WaitForAsset("palm_detection_lite.bytes"), 
			ModelComplexity.Full => WaitForAsset("palm_detection_full.bytes"), 
			_ => throw new InternalException($"Invalid model complexity: {modelComplexity}"), 
		};
	}

	private PacketMap BuildSidePacket(ImageSource imageSource)
	{
		PacketMap packetMap = new PacketMap();
		SetImageTransformationOptions(packetMap, imageSource, expectedToBeMirrored: true);
		packetMap.Emplace("model_complexity", new IntPacket((int)modelComplexity));
		packetMap.Emplace("num_hands", new IntPacket(maxNumHands));
		return packetMap;
	}
}
