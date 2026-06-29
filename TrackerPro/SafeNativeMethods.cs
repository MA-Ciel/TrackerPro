using System;
using System.Runtime.InteropServices;
using System.Security;

namespace TrackerPro;

[SuppressUnmanagedCodeSecurity]
internal static class SafeNativeMethods
{
	internal const string MediaPipeLibrary = "trackerpro_c";

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool absl_Status__ok(IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int absl_Status__raw_code(IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_StatusOrString__ok(IntPtr statusOrString);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_CalculatorGraph__HasError(IntPtr graph);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_CalculatorGraph__HasInputStream__PKc(IntPtr graph, string name);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_CalculatorGraph__GraphInputStreamsClosed(IntPtr graph);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_CalculatorGraph__IsNodeThrottled__i(IntPtr graph, int nodeId);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_CalculatorGraph__UnthrottleSources(IntPtr graph);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_ImageFrame__IsEmpty(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_ImageFrame__IsContiguous(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__IsAligned__ui(IntPtr imageFrame, uint alignmentBoundary, [MarshalAs(UnmanagedType.I1)] out bool value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern ImageFormat.Types.Format mp_ImageFrame__Format(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_ImageFrame__Width(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_ImageFrame__Height(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_ImageFrame__WidthStep(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern IntPtr mp_ImageFrame__MutablePixelData(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_StatusOrImageFrame__ok(IntPtr statusOrImageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_StatusOrPoller__ok(IntPtr statusOrPoller);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_Packet__IsEmpty(IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_PacketMap__clear(IntPtr packetMap);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_PacketMap__size(IntPtr packetMap);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_SidePacket__clear(IntPtr sidePacket);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_SidePacket__size(IntPtr sidePacket);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern long mp_Timestamp__Value(IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern double mp_Timestamp__Seconds(IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern long mp_Timestamp__Microseconds(IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_Timestamp__IsSpecialValue(IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_Timestamp__IsRangeValue(IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_Timestamp__IsAllowedInStream(IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_ValidatedGraphConfig__Initialized(IntPtr config);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_ValidatedGraphConfig__OutputStreamIndex__PKc(IntPtr config, string name);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_ValidatedGraphConfig__OutputSidePacketIndex__PKc(IntPtr config, string name);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_ValidatedGraphConfig__OutputStreamToNode__PKc(IntPtr config, string name);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_ValidatedGraphConfig_IsReservedExecutorName(string name);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_ValidatedGraphConfig__IsExternalSidePacket__PKc(IntPtr config, string name);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern uint mp_GlCalculatorHelper__framebuffer(IntPtr glCalculatorHelper);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern IntPtr mp_GlCalculatorHelper__GetGlContext(IntPtr glCalculatorHelper);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_GlCalculatorHelper__Initialized(IntPtr glCalculatorHelper);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern IntPtr mp_SharedGlContext__get(IntPtr sharedGlContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_GlContext__IsCurrent(IntPtr glContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_GlContext__gl_major_version(IntPtr glContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_GlContext__gl_minor_version(IntPtr glContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern long mp_GlContext__gl_finish_count(IntPtr glContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern IntPtr mp_GlSyncToken__get(IntPtr glSyncToken);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern uint mp_GlTextureBuffer__name(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern uint mp_GlTextureBuffer__target(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_GlTextureBuffer__width(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_GlTextureBuffer__height(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern GpuBufferFormat mp_GlTextureBuffer__format(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern IntPtr mp_GlTextureBuffer__GetProducerContext(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern IntPtr mp_SharedGlTextureBuffer__get(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_GlTexture__width(IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_GlTexture__height(IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern uint mp_GlTexture__target(IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern uint mp_GlTexture__name(IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern ImageFormat.Types.Format mp__ImageFormatForGpuBufferFormat__ui(GpuBufferFormat format);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern ImageFormat.Types.Format mp__GpuBufferFormatForImageFormat__ui(ImageFormat.Types.Format format);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_GpuBuffer__width(IntPtr gpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern int mp_GpuBuffer__height(IntPtr gpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern GpuBufferFormat mp_GpuBuffer__format(IntPtr gpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_StatusOrGpuBuffer__ok(IntPtr statusOrGpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern IntPtr mp_SharedGpuResources__get(IntPtr gpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_StatusOrGpuResources__ok(IntPtr statusOrGpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp__SetCustomGlobalResourceProvider__P([MarshalAs(UnmanagedType.FunctionPtr)] ResourceManager.NativeResourceProvider provider);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp__SetCustomGlobalPathResolver__P([MarshalAs(UnmanagedType.FunctionPtr)] ResourceManager.PathResolver resolver);
}
