using Google.Protobuf.Reflection;

namespace TrackerPro.FaceGeometry;

public enum OriginPointLocation
{
	[OriginalName("BOTTOM_LEFT_CORNER")]
	BottomLeftCorner = 1,
	[OriginalName("TOP_LEFT_CORNER")]
	TopLeftCorner
}
