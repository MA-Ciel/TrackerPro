using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using UnityEngine;

namespace TrackerPro.Unity.FaceMesh;

public class FaceMeshGraph : GraphRunner
{
	public int maxNumFaces = 1;

	public bool refineLandmarks = true;

	private float _minDetectionConfidence = 0.5f;

	private float _minTrackingConfidence = 0.5f;

	private const string _InputStreamName = "input_video";

	private const string _FaceDetectionsStreamName = "face_detections";

	private const string _MultiFaceLandmarksStreamName = "multi_face_landmarks";

	private const string _FaceRectsFromLandmarksStreamName = "face_rects_from_landmarks";

	private const string _FaceRectsFromDetectionsStreamName = "face_rects_from_detections";

	private OutputStream<DetectionVectorPacket, List<Detection>> _faceDetectionsStream;

	private OutputStream<NormalizedLandmarkListVectorPacket, List<NormalizedLandmarkList>> _multiFaceLandmarksStream;

	private OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>> _faceRectsFromLandmarksStream;

	private OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>> _faceRectsFromDetectionsStream;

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

	public event EventHandler<OutputEventArgs<List<NormalizedLandmarkList>>> OnMultiFaceLandmarksOutput
	{
		add
		{
			_multiFaceLandmarksStream.AddListener(value);
		}
		remove
		{
			_multiFaceLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<NormalizedRect>>> OnFaceRectsFromLandmarksOutput
	{
		add
		{
			_faceRectsFromLandmarksStream.AddListener(value);
		}
		remove
		{
			_faceRectsFromLandmarksStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<List<NormalizedRect>>> OnFaceRectsFromDetectionsOutput
	{
		add
		{
			_faceRectsFromDetectionsStream.AddListener(value);
		}
		remove
		{
			_faceRectsFromDetectionsStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_faceDetectionsStream.StartPolling().AssertOk();
			_multiFaceLandmarksStream.StartPolling().AssertOk();
			_faceRectsFromLandmarksStream.StartPolling().AssertOk();
			_faceRectsFromDetectionsStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_faceDetectionsStream?.Close();
		_faceDetectionsStream = null;
		_multiFaceLandmarksStream?.Close();
		_multiFaceLandmarksStream = null;
		_faceRectsFromLandmarksStream?.Close();
		_faceRectsFromLandmarksStream = null;
		_faceRectsFromDetectionsStream?.Close();
		_faceRectsFromDetectionsStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out List<Detection> faceDetections, out List<NormalizedLandmarkList> multiFaceLandmarks, out List<NormalizedRect> faceRectsFromLandmarks, out List<NormalizedRect> faceRectsFromDetections, bool allowBlock = true)
	{
		long currentTimestampMicrosec = GetCurrentTimestampMicrosec();
		bool num = TryGetNext(_faceDetectionsStream, out faceDetections, allowBlock, currentTimestampMicrosec);
		bool flag = TryGetNext(_multiFaceLandmarksStream, out multiFaceLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag2 = TryGetNext(_faceRectsFromLandmarksStream, out faceRectsFromLandmarks, allowBlock, currentTimestampMicrosec);
		bool flag3 = TryGetNext(_faceRectsFromDetectionsStream, out faceRectsFromDetections, allowBlock, currentTimestampMicrosec);
		return num || flag || flag2 || flag3;
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_faceDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "face_detections", config.AddPacketPresenceCalculator("face_detections"), base.timeoutMicrosec);
			_multiFaceLandmarksStream = new OutputStream<NormalizedLandmarkListVectorPacket, List<NormalizedLandmarkList>>(base.calculatorGraph, "multi_face_landmarks", config.AddPacketPresenceCalculator("multi_face_landmarks"), base.timeoutMicrosec);
			_faceRectsFromLandmarksStream = new OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>>(base.calculatorGraph, "face_rects_from_landmarks", config.AddPacketPresenceCalculator("face_rects_from_landmarks"), base.timeoutMicrosec);
			_faceRectsFromDetectionsStream = new OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>>(base.calculatorGraph, "face_rects_from_detections", config.AddPacketPresenceCalculator("face_detections"), base.timeoutMicrosec);
		}
		else
		{
			_faceDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "face_detections", observeTimestampBounds: true, base.timeoutMicrosec);
			_multiFaceLandmarksStream = new OutputStream<NormalizedLandmarkListVectorPacket, List<NormalizedLandmarkList>>(base.calculatorGraph, "multi_face_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_faceRectsFromLandmarksStream = new OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>>(base.calculatorGraph, "face_rects_from_landmarks", observeTimestampBounds: true, base.timeoutMicrosec);
			_faceRectsFromDetectionsStream = new OutputStream<NormalizedRectVectorPacket, List<NormalizedRect>>(base.calculatorGraph, "face_rects_from_detections", observeTimestampBounds: true, base.timeoutMicrosec);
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
		TensorsToDetectionsCalculatorOptions tensorsToDetectionsCalculatorOptions = default(TensorsToDetectionsCalculatorOptions);
		foreach (CalculatorGraphConfig.Types.Node item in list)
		{
			foreach (Any nodeOption in item.NodeOptions)
			{
				if (nodeOption.TryUnpack<TensorsToDetectionsCalculatorOptions>(ref tensorsToDetectionsCalculatorOptions))
				{
					tensorsToDetectionsCalculatorOptions.MinScoreThresh = minDetectionConfidence;
					CalculatorOptions calculatorOptions = new CalculatorOptions();
					calculatorOptions.SetExtension(TensorsToDetectionsCalculatorOptions.Extensions.Ext, tensorsToDetectionsCalculatorOptions);
					item.Options = calculatorOptions;
					break;
				}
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
			WaitForAsset("face_detection_short_range.bytes"),
			WaitForAsset(refineLandmarks ? "face_landmark_with_attention.bytes" : "face_landmark.bytes")
		};
	}

	private PacketMap BuildSidePacket(ImageSource imageSource)
	{
		PacketMap packetMap = new PacketMap();
		SetImageTransformationOptions(packetMap, imageSource);
		packetMap.Emplace("num_faces", new IntPacket(maxNumFaces));
		packetMap.Emplace("with_attention", new BoolPacket(refineLandmarks));
		return packetMap;
	}
}
