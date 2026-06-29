namespace TrackerPro;

public enum GpuBufferFormat : uint
{
	kUnknown = 0u,
	kBGRA32 = 1111970369u,
	kGrayFloat32 = 1278226534u,
	kGrayHalf16 = 1278226536u,
	kOneComponent8 = 1278226488u,
	kTwoComponentHalf16 = 843264104u,
	kTwoComponentFloat32 = 843264102u,
	kBiPlanar420YpCbCr8VideoRange = 875704438u,
	kBiPlanar420YpCbCr8FullRange = 875704422u,
	kRGB24 = 24u,
	kRGBAHalf64 = 1380411457u,
	kRGBAFloat128 = 1380410945u
}
