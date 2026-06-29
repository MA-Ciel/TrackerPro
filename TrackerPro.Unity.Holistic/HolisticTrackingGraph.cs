using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Google.Protobuf;
using TrackerPro.Unity.CoordinateSystem;
using UnityEngine;

namespace TrackerPro.Unity.Holistic;

public class HolisticTrackingGraph : GraphRunner
{
	public enum ModelComplexity
	{
		Lite,
		Full,
		Heavy
	}

	public bool refineFaceLandmarks;

	public ModelComplexity modelComplexity;

	public bool smoothLandmarks = true;

	public bool enableSegmentation = true;

	public bool smoothSegmentation = true;

	private float _minDetectionConfidence = 0.5f;

	private float _minTrackingConfidence = 0.5f;

	private const string _InputStreamName = "input_video";

	private const string _PoseDetectionStreamName = "pose_detection";

	private const string _PoseLandmarksStreamName = "pose_landmarks";

	private const string _FaceLandmarksStreamName = "face_landmarks";

	private const string _LeftHandLandmarksStreamName = "left_hand_landmarks";

	private const string _RightHandLandmarksStreamName = "right_hand_landmarks";

	private const string _PoseWorldLandmarksStreamName = "pose_world_landmarks";

	private const string _SegmentationMaskStreamName = "segmentation_mask";

	private const string _PoseRoiStreamName = "pose_roi";

	private OutputStream<DetectionPacket, Detection> _poseDetectionStream;

	private OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList> _poseLandmarksStream;

	private OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList> _faceLandmarksStream;

	private OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList> _leftHandLandmarksStream;

	private OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList> _rightHandLandmarksStream;

	private OutputStream<LandmarkListPacket, LandmarkList> _poseWorldLandmarksStream;

	private OutputStream<ImageFramePacket, ImageFrame> _segmentationMaskStream;

	private OutputStream<NormalizedRectPacket, NormalizedRect> _poseRoiStream;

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

	public event EventHandler<OutputEventArgs<NormalizedLandmarkList>> OnFaceLandmarksOutput
	{
		add
		{
			_faceLandmarksStream.AddListener(value);
		}
		remove
		{
			_faceLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<NormalizedLandmarkList>> OnLeftHandLandmarksOutput
	{
		add
		{
			_leftHandLandmarksStream.AddListener(value);
		}
		remove
		{
			_leftHandLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<NormalizedLandmarkList>> OnRightHandLandmarksOutput
	{
		add
		{
			_rightHandLandmarksStream.AddListener(value);
		}
		remove
		{
			_rightHandLandmarksStream.RemoveListener(value);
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

	public event EventHandler<OutputEventArgs<NormalizedRect>> OnPoseRoiOutput
	{
		add
		{
			_poseRoiStream.AddListener(value);
		}
		remove
		{
			_poseRoiStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_poseDetectionStream.StartPolling().AssertOk();
			_poseLandmarksStream.StartPolling().AssertOk();
			_faceLandmarksStream.StartPolling().AssertOk();
			_leftHandLandmarksStream.StartPolling().AssertOk();
			_rightHandLandmarksStream.StartPolling().AssertOk();
			_poseWorldLandmarksStream.StartPolling().AssertOk();
			_segmentationMaskStream.StartPolling().AssertOk();
			_poseRoiStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_poseDetectionStream?.Close();
		_poseDetectionStream = null;
		_poseLandmarksStream?.Close();
		_poseLandmarksStream = null;
		_faceLandmarksStream?.Close();
		_faceLandmarksStream = null;
		_leftHandLandmarksStream?.Close();
		_leftHandLandmarksStream = null;
		_rightHandLandmarksStream?.Close();
		_rightHandLandmarksStream = null;
		_poseWorldLandmarksStream?.Close();
		_poseWorldLandmarksStream = null;
		_segmentationMaskStream?.Close();
		_segmentationMaskStream = null;
		_poseRoiStream?.Close();
		_poseRoiStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out Detection poseDetection, out NormalizedLandmarkList poseLandmarks, out NormalizedLandmarkList faceLandmarks, out NormalizedLandmarkList leftHandLandmarks, out NormalizedLandmarkList rightHandLandmarks, out LandmarkList poseWorldLandmarks, out ImageFrame segmentationMask, out NormalizedRect poseRoi, bool allowBlock = true)
	{
		long currentTimestampMicrosec = GetCurrentTimestampMicrosec();
		bool num = TryGetNext(_poseDetectionStream, out poseDetection, allowBlock, currentTimestampMicrosec);
		bool flag = TryGetNext(_poseLandmarksStream, out poseLandmarks, allowBlock, currentTimestampMicrosec);
		TryGetNext(_faceLandmarksStream, out faceLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag2 = TryGetNext(_leftHandLandmarksStream, out leftHandLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag3 = TryGetNext(_rightHandLandmarksStream, out rightHandLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag4 = TryGetNext(_poseWorldLandmarksStream, out poseWorldLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag5 = TryGetNext(_segmentationMaskStream, out segmentationMask, allowBlock, currentTimestampMicrosec);
		bool flag6 = TryGetNext(_poseRoiStream, out poseRoi, allowBlock, currentTimestampMicrosec);
		return num || flag || flag2 || flag3 || flag4 || flag5 || flag6;
	}

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult>
		{
			WaitForAsset("face_detection_short_range.bytes"),
			WaitForAsset(refineFaceLandmarks ? "face_landmark_with_attention.bytes" : "face_landmark.bytes"),
			WaitForAsset("iris_landmark.bytes"),
			WaitForAsset("hand_landmark_full.bytes"),
			WaitForAsset("hand_recrop.bytes"),
			WaitForAsset("handedness.txt"),
			WaitForAsset("palm_detection_full.bytes"),
			WaitForAsset("pose_detection.bytes"),
			WaitForPoseLandmarkModel()
		};
	}

	private WaitForResult WaitForPoseLandmarkModel()
	{
		return modelComplexity switch
		{
			ModelComplexity.Lite => WaitForAsset("pose_landmark_lite.bytes"), 
			ModelComplexity.Full => WaitForAsset("pose_landmark_full.bytes"), 
			ModelComplexity.Heavy => WaitForAsset("pose_landmark_heavy.bytes"), 
			_ => throw new InternalException($"Invalid model complexity: {modelComplexity}"), 
		};
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected O, but got Unknown
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_poseDetectionStream = new OutputStream<DetectionPacket, Detection>(base.calculatorGraph, "pose_detection", config.AddPacketPresenceCalculator("pose_detection"), base.timeoutMicrosec);
			_poseLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "pose_landmarks", config.AddPacketPresenceCalculator("pose_landmarks"), base.timeoutMicrosec);
			_faceLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "face_landmarks", config.AddPacketPresenceCalculator("face_landmarks"), base.timeoutMicrosec);
			_leftHandLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "left_hand_landmarks", config.AddPacketPresenceCalculator("left_hand_landmarks"), base.timeoutMicrosec);
			_rightHandLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "right_hand_landmarks", config.AddPacketPresenceCalculator("right_hand_landmarks"), base.timeoutMicrosec);
			_poseWorldLandmarksStream = new OutputStream<LandmarkListPacket, LandmarkList>(base.calculatorGraph, "pose_world_landmarks", config.AddPacketPresenceCalculator("pose_world_landmarks"), base.timeoutMicrosec);
			_segmentationMaskStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "segmentation_mask", config.AddPacketPresenceCalculator("segmentation_mask"), base.timeoutMicrosec);
			_poseRoiStream = new OutputStream<NormalizedRectPacket, NormalizedRect>(base.calculatorGraph, "pose_roi", config.AddPacketPresenceCalculator("pose_roi"), base.timeoutMicrosec);
		}
		else
		{
			_poseDetectionStream = new OutputStream<DetectionPacket, Detection>(base.calculatorGraph, "pose_detection", observeTimestampBounds: true, base.timeoutMicrosec);
			_poseLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "pose_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_faceLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "face_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_leftHandLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "left_hand_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_rightHandLandmarksStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "right_hand_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_poseWorldLandmarksStream = new OutputStream<LandmarkListPacket, LandmarkList>(base.calculatorGraph, "pose_world_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_segmentationMaskStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "segmentation_mask", observeTimestampBounds: true, base.timeoutMicrosec);
			_poseRoiStream = new OutputStream<NormalizedRectPacket, NormalizedRect>(base.calculatorGraph, "pose_roi", observeTimestampBounds: true, base.timeoutMicrosec);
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
		packetMap.Emplace("refine_face_landmarks", new BoolPacket(refineFaceLandmarks));
		packetMap.Emplace("model_complexity", new IntPacket((int)modelComplexity));
		packetMap.Emplace("smooth_landmarks", new BoolPacket(smoothLandmarks));
		packetMap.Emplace("enable_segmentation", new BoolPacket(enableSegmentation));
		packetMap.Emplace("smooth_segmentation", new BoolPacket(smoothSegmentation));
		return packetMap;
	}
}
