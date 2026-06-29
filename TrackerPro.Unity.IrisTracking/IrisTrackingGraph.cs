using System;
using System.Collections.Generic;

namespace TrackerPro.Unity.IrisTracking;

public class IrisTrackingGraph : GraphRunner
{
	private const string _InputStreamName = "input_video";

	private const string _FaceDetectionsStreamName = "face_detections";

	private const string _FaceRectStreamName = "face_rect";

	private const string _FaceLandmarksWithIrisStreamName = "face_landmarks_with_iris";

	private OutputStream<DetectionVectorPacket, List<Detection>> _faceDetectionsStream;

	private OutputStream<NormalizedRectPacket, NormalizedRect> _faceRectStream;

	private OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList> _faceLandmarksWithIrisStream;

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

	public event EventHandler<OutputEventArgs<NormalizedRect>> OnFaceRectOutput
	{
		add
		{
			_faceRectStream.AddListener(value);
		}
		remove
		{
			_faceRectStream.RemoveListener(value);
		}
	}

	public event EventHandler<OutputEventArgs<NormalizedLandmarkList>> OnFaceLandmarksWithIrisOutput
	{
		add
		{
			_faceLandmarksWithIrisStream.AddListener(value);
		}
		remove
		{
			_faceLandmarksWithIrisStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_faceDetectionsStream.StartPolling().AssertOk();
			_faceRectStream.StartPolling().AssertOk();
			_faceLandmarksWithIrisStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_faceDetectionsStream?.Close();
		_faceDetectionsStream = null;
		_faceRectStream?.Close();
		_faceRectStream = null;
		_faceLandmarksWithIrisStream?.Close();
		_faceLandmarksWithIrisStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out List<Detection> faceDetections, out NormalizedRect faceRect, out NormalizedLandmarkList faceLandmarksWithIris, bool allowBlock = true)
	{
		long currentTimestampMicrosec = GetCurrentTimestampMicrosec();
		bool num = TryGetNext(_faceDetectionsStream, out faceDetections, allowBlock, currentTimestampMicrosec);
		bool flag = TryGetNext(_faceRectStream, out faceRect, allowBlock, currentTimestampMicrosec);
		bool flag2 = TryGetNext(_faceLandmarksWithIrisStream, out faceLandmarksWithIris, allowBlock, currentTimestampMicrosec);
		return num || flag || flag2;
	}

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult>
		{
			WaitForAsset("face_detection_short_range.bytes"),
			WaitForAsset("face_landmark.bytes"),
			WaitForAsset("iris_landmark.bytes")
		};
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_faceDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "face_detections", config.AddPacketPresenceCalculator("face_detections"), base.timeoutMicrosec);
			_faceRectStream = new OutputStream<NormalizedRectPacket, NormalizedRect>(base.calculatorGraph, "face_rect", config.AddPacketPresenceCalculator("face_rect"), base.timeoutMicrosec);
			_faceLandmarksWithIrisStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "face_landmarks_with_iris", config.AddPacketPresenceCalculator("face_landmarks_with_iris"), base.timeoutMicrosec);
		}
		else
		{
			_faceDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "face_detections", observeTimestampBounds: true, base.timeoutMicrosec);
			_faceRectStream = new OutputStream<NormalizedRectPacket, NormalizedRect>(base.calculatorGraph, "face_rect", observeTimestampBounds: true, base.timeoutMicrosec);
			_faceLandmarksWithIrisStream = new OutputStream<NormalizedLandmarkListPacket, NormalizedLandmarkList>(base.calculatorGraph, "face_landmarks_with_iris", observeTimestampBounds: true, base.timeoutMicrosec);
		}
		return base.calculatorGraph.Initialize(config);
	}

	private PacketMap BuildSidePacket(ImageSource imageSource)
	{
		PacketMap packetMap = new PacketMap();
		SetImageTransformationOptions(packetMap, imageSource);
		return packetMap;
	}
}
