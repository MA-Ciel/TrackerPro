namespace TrackerPro;

public static class GpuBufferFormatExtension
{
	public static ImageFormat.Types.Format ImageFormatFor(this GpuBufferFormat gpuBufferFormat)
	{
		return SafeNativeMethods.mp__ImageFormatForGpuBufferFormat__ui(gpuBufferFormat);
	}

	public static GlTextureInfo GlTextureInfoFor(this GpuBufferFormat gpuBufferFormat, int plane, GlVersion glVersion = GlVersion.kGLES3)
	{
		UnsafeNativeMethods.mp__GlTextureInfoForGpuBufferFormat__ui_i_ui(gpuBufferFormat, plane, glVersion, out var glTextureInfo).Assert();
		return glTextureInfo;
	}
}
