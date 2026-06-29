using System;
using System.Runtime.InteropServices;
using System.Security;
using AOT;
using TrackerPro.Tasks.Core;

namespace TrackerPro;

[SuppressUnmanagedCodeSecurity]
internal static class UnsafeNativeMethods
{
	private delegate void FreeHGlobalDelegate(IntPtr hglobal);

	internal const string MediaPipeLibrary = "trackerpro_c";

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode absl_Status__i_PKc(int code, string message, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void absl_Status__delete(IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode absl_Status__ToString(IntPtr status, out IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode google_InitGoogleLogging__PKc(string name);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode google_ShutdownGoogleLogging();

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_FLAGS_logtostderr([MarshalAs(UnmanagedType.I1)] bool value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_FLAGS_stderrthreshold(int threshold);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_FLAGS_minloglevel(int level);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_FLAGS_log_dir(string dir);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_FLAGS_v(int v);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_LOG_INFO__PKc(string str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_LOG_WARNING__PKc(string str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_LOG_ERROR__PKc(string str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void glog_LOG_FATAL__PKc(string str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void google_FlushLogFiles(Glog.Severity severity);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode google_protobuf__SetLogHandler__PF([MarshalAs(UnmanagedType.FunctionPtr)] Protobuf.LogHandler logHandler);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode google_protobuf__ResetLogHandler();

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_api_SerializedProtoArray__delete(IntPtr serializedProtoVectorData, int size);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetClassificationList(IntPtr packet, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetClassificationListVector(IntPtr packet, out SerializedProtoVector serializedProtoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetDetection(IntPtr packet, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetDetectionVector(IntPtr packet, out SerializedProtoVector serializedProtoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetFaceGeometry(IntPtr packet, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetFaceGeometryVector(IntPtr packet, out SerializedProtoVector serializedProtoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetLandmarkList(IntPtr packet, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetLandmarkListVector(IntPtr packet, out SerializedProtoVector serializedProtoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetNormalizedLandmarkList(IntPtr packet, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetNormalizedLandmarkListVector(IntPtr packet, out SerializedProtoVector serializedProtoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetNormalizedRect(IntPtr packet, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetNormalizedRectVector(IntPtr packet, out SerializedProtoVector serializedProtoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetRect(IntPtr packet, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetRectVector(IntPtr packet, out SerializedProtoVector serializedProtoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void delete_array__PKc(IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void delete_array__Pf(IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void std_string__delete(IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode std_string__PKc_i(byte[] bytes, int size, out IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void std_string__swap__Rstr(IntPtr src, IntPtr dst);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_StatusOrString__delete(IntPtr statusOrString);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrString__status(IntPtr statusOrString, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrString__value(IntPtr statusOrString, out IntPtr value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrString__bytearray(IntPtr statusOrString, out IntPtr value, out int size);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__(out IntPtr graph);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__PKc_i(byte[] serializedConfig, int size, out IntPtr graph);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_CalculatorGraph__delete(IntPtr graph);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__Initialize__PKc_i(IntPtr graph, byte[] serializedConfig, int size, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__Initialize__PKc_i_Rsp(IntPtr graph, byte[] serializedConfig, int size, IntPtr sidePackets, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__Config(IntPtr graph, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__ObserveOutputStream__PKc_PF_b(IntPtr graph, string streamName, int streamId, [MarshalAs(UnmanagedType.FunctionPtr)] CalculatorGraph.NativePacketCallback packetCallback, [MarshalAs(UnmanagedType.I1)] bool observeTimestampBounds, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__AddOutputStreamPoller__PKc_b(IntPtr graph, string streamName, [MarshalAs(UnmanagedType.I1)] bool observeTimestampBounds, out IntPtr statusOrPoller);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__Run__Rsp(IntPtr graph, IntPtr sidePackets, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__StartRun__Rsp(IntPtr graph, IntPtr sidePackets, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__WaitUntilIdle(IntPtr graph, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__WaitUntilDone(IntPtr graph, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__AddPacketToInputStream__PKc_Ppacket(IntPtr graph, string streamName, IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__SetInputStreamMaxQueueSize__PKc_i(IntPtr graph, string streamName, int maxQueueSize, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__CloseInputStream__PKc(IntPtr graph, string streamName, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__CloseAllPacketSources(IntPtr graph, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__Cancel(IntPtr graph);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__GetGpuResources(IntPtr graph, out IntPtr gpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_CalculatorGraph__SetGpuResources__SPgpu(IntPtr graph, IntPtr gpuResources, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.I1)]
	public static extern bool mp_api__ConvertFromCalculatorGraphConfigTextFormat(string configText, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__(out IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__ui_i_i_ui(ImageFormat.Types.Format format, int width, int height, uint alignmentBoundary, out IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__ui_i_i_i_Pui8_PF(ImageFormat.Types.Format format, int width, int height, int widthStep, IntPtr pixelData, [MarshalAs(UnmanagedType.FunctionPtr)] ImageFrame.Deleter deleter, out IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_ImageFrame__delete(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__SetToZero(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__SetAlignmentPaddingAreas(IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__CopyToBuffer__Pui8_i(IntPtr imageFrame, IntPtr buffer, int bufferSize);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__CopyToBuffer__Pui16_i(IntPtr imageFrame, IntPtr buffer, int bufferSize);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ImageFrame__CopyToBuffer__Pf_i(IntPtr imageFrame, IntPtr buffer, int bufferSize);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_StatusOrImageFrame__delete(IntPtr statusOrImageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrImageFrame__status(IntPtr statusOrImageFrame, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrImageFrame__value(IntPtr statusOrImageFrame, out IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeImageFramePacket__Pif(IntPtr imageFrame, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeImageFramePacket_At__Pif_Rt(IntPtr imageFrame, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ConsumeImageFrame(IntPtr packet, out IntPtr statusOrImageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetImageFrame(IntPtr packet, out IntPtr imageFrame);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsImageFrame(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeMatrixPacket__PKc_i(byte[] serializedMatrixData, int size, out IntPtr packet_out);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeMatrixPacket_At__PKc_i_Rt(byte[] serializedMatrixData, int size, IntPtr timestamp, out IntPtr packet_out);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsMatrix(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetMatrix(IntPtr packet, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_OutputStreamPoller__delete(IntPtr poller);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_OutputStreamPoller__Reset(IntPtr poller);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_OutputStreamPoller__Next_Ppacket(IntPtr poller, IntPtr packet, out bool result);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_OutputStreamPoller__SetMaxQueueSize(IntPtr poller, int queueSize);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_OutputStreamPoller__QueueSize(IntPtr poller, out int queueSize);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_StatusOrPoller__delete(IntPtr statusOrPoller);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrPoller__status(IntPtr statusOrPoller, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrPoller__value(IntPtr statusOrPoller, out IntPtr poller);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__(out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_Packet__delete(IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__At__Rt(IntPtr packet, IntPtr timestamp, out IntPtr newPacket);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsProtoMessageLite(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__Timestamp(IntPtr packet, out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__DebugString(IntPtr packet, out IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__RegisteredTypeName(IntPtr packet, out IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__DebugTypeName(IntPtr packet, out IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeBoolPacket__b([MarshalAs(UnmanagedType.I1)] bool value, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeBoolPacket_At__b_Rt([MarshalAs(UnmanagedType.I1)] bool value, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetBool(IntPtr packet, [MarshalAs(UnmanagedType.I1)] out bool value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsBool(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeFloatPacket__f(float value, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeFloatPacket_At__f_Rt(float value, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetFloat(IntPtr packet, out float value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsFloat(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeIntPacket__i(int value, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeIntPacket_At__i_Rt(int value, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetInt(IntPtr packet, out int value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsInt(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeFloatArrayPacket__Pf_i(float[] value, int size, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeFloatArrayPacket_At__Pf_i_Rt(float[] value, int size, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetFloatArray_i(IntPtr packet, int size, out IntPtr value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsFloatArray(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeFloatVectorPacket__Pf_i(float[] value, int size, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeFloatVectorPacket_At__Pf_i_Rt(float[] value, int size, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetFloatVector(IntPtr packet, out FloatVector value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsFloatVector(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeStringPacket__PKc(string value, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeStringPacket_At__PKc_Rt(string value, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeStringPacket__PKc_i(byte[] bytes, int size, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeStringPacket_At__PKc_i_Rt(byte[] bytes, int size, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetString(IntPtr packet, out IntPtr value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetByteString(IntPtr packet, out IntPtr value, out int size);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ConsumeString(IntPtr packet, out IntPtr statusOrValue);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsString(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_PacketMap__(out IntPtr packetMap);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_PacketMap__delete(IntPtr packetMap);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_PacketMap__emplace__PKc_Rp(IntPtr packetMap, string key, IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_PacketMap__at__PKc(IntPtr packetMap, string key, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_PacketMap__erase__PKc(IntPtr packetMap, string key, out int count);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_SidePacket__(out IntPtr sidePacket);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_SidePacket__delete(IntPtr sidePacket);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_SidePacket__emplace__PKc_Rp(IntPtr sidePacket, string key, IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_SidePacket__at__PKc(IntPtr sidePacket, string key, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_SidePacket__erase__PKc(IntPtr sidePacket, string key, out int count);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp__l(long value, out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_Timestamp__delete(IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp__DebugString(IntPtr timestamp, out IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp__NextAllowedInStream(IntPtr timestamp, out IntPtr nextTimestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp__PreviousAllowedInStream(IntPtr timestamp, out IntPtr prevTimestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_FromSeconds__d(double seconds, out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_Unset(out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_Unstarted(out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_PreStream(out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_Min(out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_Max(out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_PostStream(out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_OneOverPostStream(out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Timestamp_Done(out IntPtr timestamp);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__(out IntPtr config);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_ValidatedGraphConfig__delete(IntPtr config);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__Initialize__Rcgc(IntPtr config, byte[] serializedConfig, int size, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__Initialize__PKc(IntPtr config, string graphType, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__ValidateRequiredSidePackets__Rsp(IntPtr config, IntPtr sidePackets, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__Config(IntPtr config, out SerializedProto serializedProto);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__InputStreamInfos(IntPtr config, out EdgeInfoVector edgeInfoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__OutputStreamInfos(IntPtr config, out EdgeInfoVector edgeInfoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__InputSidePacketInfos(IntPtr config, out EdgeInfoVector edgeInfoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__OutputSidePacketInfos(IntPtr config, out EdgeInfoVector edgeInfoVector);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__RegisteredSidePacketTypeName(IntPtr config, string name, out IntPtr statusOrString);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__RegisteredStreamTypeName(IntPtr config, string name, out IntPtr statusOrString);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_ValidatedGraphConfig__Package(IntPtr config, out IntPtr str);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_api_EdgeInfoArray__delete(IntPtr data, int size);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlCalculatorHelper__(out IntPtr glCalculatorHelper);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_GlCalculatorHelper__delete(IntPtr glCalculatorHelper);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlCalculatorHelper__InitializeForTest__Pgr(IntPtr glCalculatorHelper, IntPtr gpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlCalculatorHelper__RunInGlContext__PF(IntPtr glCalculatorHelper, [MarshalAs(UnmanagedType.FunctionPtr)] GlCalculatorHelper.NativeGlStatusFunction glFunc, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlCalculatorHelper__CreateSourceTexture__Rif(IntPtr glCalculatorHelper, IntPtr imageFrame, out IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlCalculatorHelper__CreateSourceTexture__Rgb(IntPtr glCalculatorHelper, IntPtr gpuBuffer, out IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlCalculatorHelper__CreateDestinationTexture__i_i_ui(IntPtr glCalculatorHelper, int outputWidth, int outputHeight, GpuBufferFormat formatCode, out IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlCalculatorHelper__CreateDestinationTexture__Rgb(IntPtr glCalculatorHelper, IntPtr gpuBuffer, out IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlCalculatorHelper__BindFrameBuffer__Rtexture(IntPtr glCalculatorHelper, IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_SharedGlContext__delete(IntPtr sharedGlContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_SharedGlContext__reset(IntPtr sharedGlContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlContext_GetCurrent(out IntPtr sharedGlContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlContext_Create__P_b([MarshalAs(UnmanagedType.I1)] bool createThread, out IntPtr statusOrSharedGlContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlContext_Create__Rgc_b(IntPtr shareContext, [MarshalAs(UnmanagedType.I1)] bool createThread, out IntPtr statusOrSharedGlContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlContext_Create__ui_b(uint shareContext, [MarshalAs(UnmanagedType.I1)] bool createThread, out IntPtr statusOrSharedGlContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_GlSyncToken__delete(IntPtr glSyncToken);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_GlSyncToken__reset(IntPtr glSyncToken);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlSyncPoint__Wait(IntPtr glSyncPoint);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlSyncPoint__WaitOnGpu(IntPtr glSyncPoint);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlSyncPoint__IsReady(IntPtr glSyncPoint, out bool value);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlSyncPoint__GetContext(IntPtr glSyncPoint, out IntPtr sharedGlContext);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTextureBuffer__WaitUntilComplete(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTextureBuffer__WaitOnGpu(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTextureBuffer__Reuse(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTextureBuffer__Updated__Pgst(IntPtr glTextureBuffer, IntPtr prodToken);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTextureBuffer__DidRead__Pgst(IntPtr glTextureBuffer, IntPtr consToken);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTextureBuffer__WaitForConsumers(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTextureBuffer__WaitForConsumersOnGpu(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_SharedGlTextureBuffer__delete(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_SharedGlTextureBuffer__reset(IntPtr glTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_SharedGlTextureBuffer__ui_ui_i_i_ui_PF_PSgc(uint target, uint name, int width, int height, GpuBufferFormat format, [MarshalAs(UnmanagedType.FunctionPtr)] GlTextureBuffer.DeletionCallback deletionCallback, IntPtr producerContext, out IntPtr sharedGlTextureBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTexture__(out IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_GlTexture__delete(IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTexture__Release(IntPtr glTexture);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GlTexture__GetGpuBufferFrame(IntPtr glTexture, out IntPtr gpuBuffer);

	[DllImport("trackerpro_c")]
	public static extern void glFlush();

	[DllImport("trackerpro_c")]
	public static extern void glReadPixels(int x, int y, int width, int height, uint glFormat, uint glType, IntPtr pixels);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__GlTextureInfoForGpuBufferFormat__ui_i_ui(GpuBufferFormat format, int plane, GlVersion glVersion, out GlTextureInfo glTextureInfo);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_GpuBuffer__delete(IntPtr gpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_StatusOrGpuBuffer__delete(IntPtr statusOrGpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrGpuBuffer__status(IntPtr statusOrGpuBuffer, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrGpuBuffer__value(IntPtr statusOrGpuBuffer, out IntPtr gpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeGpuBufferPacket__Rgb(IntPtr gpuBuffer, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp__MakeGpuBufferPacket_At__Rgb_Rts(IntPtr gpuBuffer, IntPtr timestamp, out IntPtr packet);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ConsumeGpuBuffer(IntPtr packet, out IntPtr statusOrGpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__GetGpuBuffer(IntPtr packet, out IntPtr gpuBuffer);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_Packet__ValidateAsGpuBuffer(IntPtr packet, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_SharedGpuResources__delete(IntPtr gpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_SharedGpuResources__reset(IntPtr gpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GpuResources_Create(out IntPtr statusOrGpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_GpuResources_Create__Pv(IntPtr externalContext, out IntPtr statusOrGpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_StatusOrGpuResources__delete(IntPtr statusOrGpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrGpuResources__status(IntPtr statusOrGpuResources, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_StatusOrGpuResources__value(IntPtr statusOrGpuResources, out IntPtr gpuResources);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_tasks_core_TaskRunner_Create__PKc_i_PF(byte[] serializedConfig, int size, [MarshalAs(UnmanagedType.FunctionPtr)] TaskRunner.NativePacketsCallback packetsCallback, out IntPtr status, out IntPtr taskRunner);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern void mp_tasks_core_TaskRunner__delete(IntPtr taskRunner);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_tasks_core_TaskRunner__Process__Ppm(IntPtr taskRunner, IntPtr inputs, out IntPtr status, out IntPtr packetMap);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_tasks_core_TaskRunner__Send__Ppm(IntPtr taskRunner, IntPtr inputs, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_tasks_core_TaskRunner__Close(IntPtr taskRunner, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_tasks_core_TaskRunner__Restart(IntPtr taskRunner, out IntPtr status);

	[DllImport("trackerpro_c", ExactSpelling = true)]
	public static extern MpReturnCode mp_tasks_core_TaskRunner__GetGraphConfig(IntPtr taskRunner, out SerializedProto serializedProto);

	static UnsafeNativeMethods()
	{
		mp_api__SetFreeHGlobal(FreeHGlobal);
	}

	[MonoPInvokeCallback(typeof(FreeHGlobalDelegate))]
	private static void FreeHGlobal(IntPtr hglobal)
	{
		Marshal.FreeHGlobal(hglobal);
	}

	[DllImport("trackerpro_c", ExactSpelling = true)]
	private static extern void mp_api__SetFreeHGlobal([MarshalAs(UnmanagedType.FunctionPtr)] FreeHGlobalDelegate freeHGlobal);
}
