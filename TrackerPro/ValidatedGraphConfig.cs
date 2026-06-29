using System;
using System.Collections.Generic;
using Google.Protobuf;

namespace TrackerPro;

public class ValidatedGraphConfig : MpResourceHandle
{
	public ValidatedGraphConfig()
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__(out var config).Assert();
		base.ptr = config;
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__delete(base.ptr);
	}

	public Status Initialize(CalculatorGraphConfig config)
	{
		byte[] array = MessageExtensions.ToByteArray((IMessage)(object)config);
		UnsafeNativeMethods.mp_ValidatedGraphConfig__Initialize__Rcgc(base.mpPtr, array, array.Length, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status Initialize(string graphType)
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__Initialize__PKc(base.mpPtr, graphType, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public bool Initialized()
	{
		return SafeNativeMethods.mp_ValidatedGraphConfig__Initialized(base.mpPtr);
	}

	public Status ValidateRequiredSidePackets(PacketMap sidePacket)
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__ValidateRequiredSidePackets__Rsp(base.mpPtr, sidePacket.mpPtr, out var status).Assert();
		GC.KeepAlive(sidePacket);
		GC.KeepAlive(this);
		return new Status(status);
	}

	public CalculatorGraphConfig Config(ExtensionRegistry extensionRegistry = null)
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__Config(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		MessageParser<CalculatorGraphConfig> parser = ((extensionRegistry == null) ? CalculatorGraphConfig.Parser : CalculatorGraphConfig.Parser.WithExtensionRegistry(extensionRegistry));
		CalculatorGraphConfig result = serializedProto.Deserialize<CalculatorGraphConfig>(parser);
		serializedProto.Dispose();
		return result;
	}

	public List<EdgeInfo> InputStreamInfos()
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__InputStreamInfos(base.mpPtr, out var edgeInfoVector).Assert();
		GC.KeepAlive(this);
		List<EdgeInfo> result = edgeInfoVector.Copy();
		edgeInfoVector.Dispose();
		return result;
	}

	public List<EdgeInfo> OutputStreamInfos()
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__OutputStreamInfos(base.mpPtr, out var edgeInfoVector).Assert();
		GC.KeepAlive(this);
		List<EdgeInfo> result = edgeInfoVector.Copy();
		edgeInfoVector.Dispose();
		return result;
	}

	public List<EdgeInfo> InputSidePacketInfos()
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__InputSidePacketInfos(base.mpPtr, out var edgeInfoVector).Assert();
		GC.KeepAlive(this);
		List<EdgeInfo> result = edgeInfoVector.Copy();
		edgeInfoVector.Dispose();
		return result;
	}

	public List<EdgeInfo> OutputSidePacketInfos()
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__OutputSidePacketInfos(base.mpPtr, out var edgeInfoVector).Assert();
		GC.KeepAlive(this);
		List<EdgeInfo> result = edgeInfoVector.Copy();
		edgeInfoVector.Dispose();
		return result;
	}

	public int OutputStreamIndex(string name)
	{
		return SafeNativeMethods.mp_ValidatedGraphConfig__OutputStreamIndex__PKc(base.mpPtr, name);
	}

	public int OutputSidePacketIndex(string name)
	{
		return SafeNativeMethods.mp_ValidatedGraphConfig__OutputSidePacketIndex__PKc(base.mpPtr, name);
	}

	public int OutputStreamToNode(string name)
	{
		return SafeNativeMethods.mp_ValidatedGraphConfig__OutputStreamToNode__PKc(base.mpPtr, name);
	}

	public StatusOrString RegisteredSidePacketTypeName(string name)
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__RegisteredSidePacketTypeName(base.mpPtr, name, out var statusOrString).Assert();
		GC.KeepAlive(this);
		return new StatusOrString(statusOrString);
	}

	public StatusOrString RegisteredStreamTypeName(string name)
	{
		UnsafeNativeMethods.mp_ValidatedGraphConfig__RegisteredStreamTypeName(base.mpPtr, name, out var statusOrString).Assert();
		GC.KeepAlive(this);
		return new StatusOrString(statusOrString);
	}

	public string Package()
	{
		return MarshalStringFromNative(UnsafeNativeMethods.mp_ValidatedGraphConfig__Package);
	}

	public static bool IsReservedExecutorName(string name)
	{
		return SafeNativeMethods.mp_ValidatedGraphConfig_IsReservedExecutorName(name);
	}

	public bool IsExternalSidePacket(string name)
	{
		return SafeNativeMethods.mp_ValidatedGraphConfig__IsExternalSidePacket__PKc(base.mpPtr, name);
	}
}
