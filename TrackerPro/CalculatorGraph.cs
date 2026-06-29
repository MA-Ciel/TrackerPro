using System;
using System.Runtime.InteropServices;
using Google.Protobuf;

namespace TrackerPro;

public class CalculatorGraph : MpResourceHandle
{
	public delegate Status.StatusArgs NativePacketCallback(IntPtr graphPtr, int streamId, IntPtr packetPtr);

	public delegate void PacketCallback<TPacket, TValue>(TPacket packet) where TPacket : Packet<TValue>;

	public CalculatorGraph()
	{
		UnsafeNativeMethods.mp_CalculatorGraph__(out var graph).Assert();
		base.ptr = graph;
	}

	private CalculatorGraph(byte[] serializedConfig)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__PKc_i(serializedConfig, serializedConfig.Length, out var graph).Assert();
		base.ptr = graph;
	}

	public CalculatorGraph(CalculatorGraphConfig config)
		: this(MessageExtensions.ToByteArray((IMessage)(object)config))
	{
	}

	public CalculatorGraph(string textFormatConfig)
		: this(CalculatorGraphConfig.Parser.ParseFromTextFormat(textFormatConfig))
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_CalculatorGraph__delete(base.ptr);
	}

	public Status Initialize(CalculatorGraphConfig config)
	{
		byte[] array = MessageExtensions.ToByteArray((IMessage)(object)config);
		UnsafeNativeMethods.mp_CalculatorGraph__Initialize__PKc_i(base.mpPtr, array, array.Length, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status Initialize(CalculatorGraphConfig config, PacketMap sidePacket)
	{
		byte[] array = MessageExtensions.ToByteArray((IMessage)(object)config);
		UnsafeNativeMethods.mp_CalculatorGraph__Initialize__PKc_i_Rsp(base.mpPtr, array, array.Length, sidePacket.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public CalculatorGraphConfig Config()
	{
		UnsafeNativeMethods.mp_CalculatorGraph__Config(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		CalculatorGraphConfig result = serializedProto.Deserialize<CalculatorGraphConfig>(CalculatorGraphConfig.Parser);
		serializedProto.Dispose();
		return result;
	}

	public Status ObserveOutputStream(string streamName, int streamId, NativePacketCallback nativePacketCallback, bool observeTimestampBounds = false)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__ObserveOutputStream__PKc_PF_b(base.mpPtr, streamName, streamId, nativePacketCallback, observeTimestampBounds, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status ObserveOutputStream<TPacket, TValue>(string streamName, PacketCallback<TPacket, TValue> packetCallback, bool observeTimestampBounds, out GCHandle callbackHandle) where TPacket : Packet<TValue>, new()
	{
		PacketCallback<TPacket, TValue> packetCallback2 = packetCallback;
		NativePacketCallback nativePacketCallback = delegate(IntPtr graphPtr, int streamId, IntPtr packetPtr)
		{
			try
			{
				TPacket packet = Packet<TValue>.Create<TPacket>(packetPtr, isOwner: false);
				packetCallback2(packet);
				return Status.StatusArgs.Ok();
			}
			catch (Exception ex)
			{
				return Status.StatusArgs.Internal(ex.ToString());
			}
		};
		callbackHandle = GCHandle.Alloc(nativePacketCallback, GCHandleType.Pinned);
		return ObserveOutputStream(streamName, 0, nativePacketCallback, observeTimestampBounds);
	}

	public Status ObserveOutputStream<TPacket, TValue>(string streamName, PacketCallback<TPacket, TValue> packetCallback, out GCHandle callbackHandle) where TPacket : Packet<TValue>, new()
	{
		return ObserveOutputStream(streamName, packetCallback, observeTimestampBounds: false, out callbackHandle);
	}

	public StatusOrPoller<T> AddOutputStreamPoller<T>(string streamName, bool observeTimestampBounds = false)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__AddOutputStreamPoller__PKc_b(base.mpPtr, streamName, observeTimestampBounds, out var statusOrPoller).Assert();
		GC.KeepAlive(this);
		return new StatusOrPoller<T>(statusOrPoller);
	}

	public Status Run()
	{
		return Run(new PacketMap());
	}

	public Status Run(PacketMap sidePacket)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__Run__Rsp(base.mpPtr, sidePacket.mpPtr, out var status).Assert();
		GC.KeepAlive(sidePacket);
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status StartRun()
	{
		return StartRun(new PacketMap());
	}

	public Status StartRun(PacketMap sidePacket)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__StartRun__Rsp(base.mpPtr, sidePacket.mpPtr, out var status).Assert();
		GC.KeepAlive(sidePacket);
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status WaitUntilIdle()
	{
		UnsafeNativeMethods.mp_CalculatorGraph__WaitUntilIdle(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status WaitUntilDone()
	{
		UnsafeNativeMethods.mp_CalculatorGraph__WaitUntilDone(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public bool HasError()
	{
		return SafeNativeMethods.mp_CalculatorGraph__HasError(base.mpPtr);
	}

	public Status AddPacketToInputStream<T>(string streamName, Packet<T> packet)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__AddPacketToInputStream__PKc_Ppacket(base.mpPtr, streamName, packet.mpPtr, out var status).Assert();
		packet.Dispose();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status SetInputStreamMaxQueueSize(string streamName, int maxQueueSize)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__SetInputStreamMaxQueueSize__PKc_i(base.mpPtr, streamName, maxQueueSize, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status CloseInputStream(string streamName)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__CloseInputStream__PKc(base.mpPtr, streamName, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status CloseAllPacketSources()
	{
		UnsafeNativeMethods.mp_CalculatorGraph__CloseAllPacketSources(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public void Cancel()
	{
		UnsafeNativeMethods.mp_CalculatorGraph__Cancel(base.mpPtr).Assert();
		GC.KeepAlive(this);
	}

	public bool GraphInputStreamsClosed()
	{
		return SafeNativeMethods.mp_CalculatorGraph__GraphInputStreamsClosed(base.mpPtr);
	}

	public bool IsNodeThrottled(int nodeId)
	{
		return SafeNativeMethods.mp_CalculatorGraph__IsNodeThrottled__i(base.mpPtr, nodeId);
	}

	public bool UnthrottleSources()
	{
		return SafeNativeMethods.mp_CalculatorGraph__UnthrottleSources(base.mpPtr);
	}

	public GpuResources GetGpuResources()
	{
		UnsafeNativeMethods.mp_CalculatorGraph__GetGpuResources(base.mpPtr, out var gpuResources).Assert();
		GC.KeepAlive(this);
		return new GpuResources(gpuResources);
	}

	public Status SetGpuResources(GpuResources gpuResources)
	{
		UnsafeNativeMethods.mp_CalculatorGraph__SetGpuResources__SPgpu(base.mpPtr, gpuResources.sharedPtr, out var status).Assert();
		GC.KeepAlive(gpuResources);
		GC.KeepAlive(this);
		return new Status(status);
	}
}
