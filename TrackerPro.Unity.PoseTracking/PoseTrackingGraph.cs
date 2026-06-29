using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Google.Protobuf;
using TrackerPro.Unity.CoordinateSystem;
using UnityEngine;

namespace TrackerPro.Unity.PoseTracking;

public class PoseTrackingGraph : GraphRunner
{
	public enum ModelComplexity
	{
		Lite,
		Full,
		Heavy
	}

	public ModelComplexity modelComplexity = ModelComplexity.Full;

	public bool smoothLandmarks = true;

	public bool enableSegmentation;

	public bool smoothSegmentation = true;

	public int maxNumHands = 2;

	public float _minDetectionConfidence = 0.5f;

	public float _minTrackingConfidence = 0.5f;

	private const string _InputStreamName = "input_video";

	private const string _PoseDetectionStreamName = "pose_detection";

	private const string _PoseLandmarksStreamName = "pose_landmarks";

	private const string _PoseWorldLandmarksStreamName = "pose_world_landmarks";

	private const string _SegmentationMaskStreamName = "segmentation_mask";

	private const string _RoiFromLandmarksStreamName = "roi_from_landmarks";

	private OutputStream<DetectionPacket, Detection> _poseDetectionStream;

	private OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList> _poseLandmarksStream;

	private OutputStream<LandmarkListPacket, LandmarkList> _poseWorldLandmarksStream;

	private OutputStream<ImageFramePacket, ImageFrame> _segmentationMaskStream;

	private OutputStream<NormalizedRectPacket, NormalizedRect> _roiFromLandmarksStream;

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

	public event EventHandler<OutputEventArgs<Detection>> OnPoseDetectionOutput
	{
		add
		{
			_poseDetectionStream.AddListener(value);
		}
		remove
		{
			_poseDetectionStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<NormalizedLandmarkList>> OnPoseLandmarksOutput
	{
		add
		{
			_poseLandmarksStream.AddListener(value);
		}
		remove
		{
			_poseLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<LandmarkList>> OnPoseWorldLandmarksOutput
	{
		add
		{
			_poseWorldLandmarksStream.AddListener(value);
		}
		remove
		{
			_poseWorldLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<ImageFrame>> OnSegmentationMaskOutput
	{
		add
		{
			_segmentationMaskStream.AddListener(value);
		}
		remove
		{
			_segmentationMaskStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<NormalizedRect>> OnRoiFromLandmarksOutput
	{
		add
		{
			_roiFromLandmarksStream.AddListener(value);
		}
		remove
		{
			_roiFromLandmarksStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_poseDetectionStream.StartPolling().AssertOk();
			_poseLandmarksStream.StartPolling().AssertOk();
			_poseWorldLandmarksStream.StartPolling().AssertOk();
			_segmentationMaskStream.StartPolling().AssertOk();
			_roiFromLandmarksStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_poseDetectionStream?.Close();
		_poseDetectionStream = null;
		_poseLandmarksStream?.Close();
		_poseLandmarksStream = null;
		_poseWorldLandmarksStream?.Close();
		_poseWorldLandmarksStream = null;
		_segmentationMaskStream?.Close();
		_segmentationMaskStream = null;
		_roiFromLandmarksStream?.Close();
		_roiFromLandmarksStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out Detection poseDetection, out NormalizedLandmarkList poseLandmarks, out LandmarkList poseWorldLandmarks, out ImageFrame segmentationMask, out NormalizedRect roiFromLandmarks, bool allowBlock = true)
	{
		long currentTimestampMicrosec = GetCurrentTimestampMicrosec();
		bool num = TryGetNext(_poseDetectionStream, out poseDetection, allowBlock, currentTimestampMicrosec);
		bool flag = TryGetNext(_poseLandmarksStream, out poseLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag2 = TryGetNext(_poseWorldLandmarksStream, out poseWorldLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag3 = TryGetNext(_segmentationMaskStream, out segmentationMask, allowBlock, currentTimestampMicrosec);
		bool flag4 = TryGetNext(_roiFromLandmarksStream, out roiFromLandmarks, allowBlock, currentTimestampMicrosec);
		return num || flag || flag2 || flag3 || flag4;
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_poseDetectionStream = new OutputStream<DetectionPacket, Detection>(base.calculatorGraph, "pose_detection", config.AddPacketPresenceCalculator("pose_detection"), base.timeoutMicrosec);
			_poseLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "pose_landmarks", config.AddPacketPresenceCalculator("pose_landmarks"), base.timeoutMicrosec);
			_poseWorldLandmarksStream = new OutputStream<LandmarkListPacket, LandmarkList>(base.calculatorGraph, "pose_world_landmarks", config.AddPacketPresenceCalculator("pose_world_landmarks"), base.timeoutMicrosec);
			_segmentationMaskStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "segmentation_mask", config.AddPacketPresenceCalculator("segmentation_mask"), base.timeoutMicrosec);
			_roiFromLandmarksStream = new OutputStream<NormalizedRectPacket, NormalizedRect>(base.calculatorGraph, "roi_from_landmarks", config.AddPacketPresenceCalculator("roi_from_landmarks"), base.timeoutMicrosec);
		}
		else
		{
			_poseDetectionStream = new OutputStream<DetectionPacket, Detection>(base.calculatorGraph, "pose_detection", observeTimestampBounds: true, base.timeoutMicrosec);
			_poseLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "pose_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_poseWorldLandmarksStream = new OutputStream<LandmarkListPacket, LandmarkList>(base.calculatorGraph, "pose_world_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_segmentationMaskStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "segmentation_mask", observeTimestampBounds: true, base.timeoutMicrosec);
			_roiFromLandmarksStream = new OutputStream<NormalizedRectPacket, NormalizedRect>(base.calculatorGraph, "roi_from_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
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
		Regex poseDetectionCalculatorPattern = new Regex("__posedetection[a-z]+__TensorsToDetectionsCalculator$");
		List<CalculatorGraphConfig.Types.Node> list = ((IEnumerable<CalculatorGraphConfig.Types.Node>)calculatorGraphConfig.Node).Where((CalculatorGraphConfig.Types.Node node) => poseDetectionCalculatorPattern.Match(node.Name).Success).ToList();
		Regex poseTrackingCalculatorPattern = new Regex("tensorstoposelandmarksandsegmentation__ThresholdingCalculator$");
		List<CalculatorGraphConfig.Types.Node> list2 = ((IEnumerable<CalculatorGraphConfig.Types.Node>)calculatorGraphConfig.Node).Where((CalculatorGraphConfig.Types.Node node) => poseTrackingCalculatorPattern.Match(node.Name).Success).ToList();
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

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult>
		{
			WaitForAsset("pose_detection.bytes"),
			WaitForPoseLandmarkModel(),
			WaitForHandLandmarkModel(),
			WaitForPalmDetectionModel(),
			WaitForAsset("handedness.txt")
		};
	}

	private WaitForResult WaitForPoseLandmarkModel()
	{
		return modelComplexity switch
		{
			ModelComplexity.Lite => WaitForAsset("pose_landmark_lite.bytes"), 
			ModelComplexity.Full => WaitForAsset("pose_landmark_full.bytes"), 
			ModelComplexity.Heavy => WaitForAsset("pose_landmark_heavy.bytes"), 
			_ => throw new InternalException($"Invalid model complexity1: {modelComplexity}"), 
		};
	}

	private WaitForResult WaitForHandLandmarkModel()
	{
		return modelComplexity switch
		{
			ModelComplexity.Lite => WaitForAsset("hand_landmark_lite.bytes"), 
			ModelComplexity.Full => WaitForAsset("hand_landmark_full.bytes"), 
			ModelComplexity.Heavy => WaitForAsset("hand_landmark_full.bytes"), 
			_ => throw new InternalException($"Invalid model complexity2: {modelComplexity}"), 
		};
	}

	private WaitForResult WaitForPalmDetectionModel()
	{
		return modelComplexity switch
		{
			ModelComplexity.Lite => WaitForAsset("palm_detection_lite.bytes"), 
			ModelComplexity.Full => WaitForAsset("palm_detection_full.bytes"), 
			ModelComplexity.Heavy => WaitForAsset("palm_detection_full.bytes"), 
			_ => throw new InternalException($"Invalid model complexity3: {modelComplexity}"), 
		};
	}

	private PacketMap BuildSidePacket(ImageSource imageSource)
	{
		PacketMap packetMap = new PacketMap();
		SetImageTransformationOptions(packetMap, imageSource);
		bool flag = ImageCoordinate.IsInverted(imageSource.rotation);
		RotationAngle rotationAngle = imageSource.rotation;
		bool flag2 = !flag && imageSource.isHorizontallyFlipped;
		bool flag3 = (!base.runningMode.IsSynchronous() && imageSource.isVerticallyFlipped) ^ (flag && imageSource.isHorizontallyFlipped);
		if ((flag2 && flag3) || rotationAngle == RotationAngle.Rotation180)
		{
			rotationAngle = rotationAngle.Add(RotationAngle.Rotation180);
			flag2 = !flag2;
			flag3 = !flag3;
		}
		packetMap.Emplace("output_rotation", new IntPacket((int)rotationAngle));
		packetMap.Emplace("output_horizontally_flipped", new BoolPacket(flag2));
		packetMap.Emplace("output_vertically_flipped", new BoolPacket(flag3));
		packetMap.Emplace("model_complexity", new IntPacket((int)modelComplexity));
		packetMap.Emplace("smooth_landmarks", new BoolPacket(smoothLandmarks));
		packetMap.Emplace("enable_segmentation", new BoolPacket(enableSegmentation));
		packetMap.Emplace("smooth_segmentation", new BoolPacket(smoothSegmentation));
		packetMap.Emplace("num_hands", new IntPacket(maxNumHands));
		return packetMap;
	}
}
