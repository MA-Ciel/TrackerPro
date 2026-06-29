using Google.Protobuf.Reflection;

namespace TrackerPro.FaceGeometry;

public enum InputSource
{
	[OriginalName("DEFAULT")]
	Default,
	[OriginalName("FACE_LANDMARK_PIPELINE")]
	FaceLandmarkPipeline,
	[OriginalName("FACE_DETECTION_PIPELINE")]
	FaceDetectionPipeline
}
