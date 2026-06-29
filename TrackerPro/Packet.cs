using System;

namespace TrackerPro;

public abstract class Packet<TValue> : MpResourceHandle
{
	protected Packet()
	{
	}

	protected Packet(bool isOwner)
		: base(isOwner)
	{
		if (isOwner)
		{
			UnsafeNativeMethods.mp_Packet__(out var packet).Assert();
			base.ptr = packet;
		}
	}

	protected Packet(IntPtr ptr, bool isOwner)
		: base(ptr, isOwner)
	{
	}

	public static TPacket Create<TPacket>(IntPtr packetPtr, bool isOwner) where TPacket : Packet<TValue>, new()
	{
		return (TPacket)Activator.CreateInstance(typeof(TPacket), packetPtr, isOwner);
	}

	public void SwitchNativePtr(IntPtr packetPtr)
	{
		if (base.isOwner)
		{
			throw new InvalidOperationException("This operation is permitted only when the packet instance is for reference");
		}
		base.ptr = packetPtr;
	}

	public abstract TValue Get();

	public abstract StatusOr<TValue> Consume();

	public bool IsEmpty()
	{
		return SafeNativeMethods.mp_Packet__IsEmpty(base.mpPtr);
	}

	public Status ValidateAsProtoMessageLite()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsProtoMessageLite(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public virtual Status ValidateAsType()
	{
		throw new NotImplementedException();
	}

	public Timestamp Timestamp()
	{
		UnsafeNativeMethods.mp_Packet__Timestamp(base.mpPtr, out var timestamp).Assert();
		GC.KeepAlive(this);
		return new Timestamp(timestamp);
	}

	public string DebugString()
	{
		return MarshalStringFromNative(UnsafeNativeMethods.mp_Packet__DebugString);
	}

	public string RegisteredTypeName()
	{
		return MarshalStringFromNative(UnsafeNativeMethods.mp_Packet__RegisteredTypeName) ?? "";
	}

	public string DebugTypeName()
	{
		return MarshalStringFromNative(UnsafeNativeMethods.mp_Packet__DebugTypeName);
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_Packet__delete(base.ptr);
	}

	protected TPacket At<TPacket>(Timestamp timestamp) where TPacket : Packet<TValue>, new()
	{
		UnsafeNativeMethods.mp_Packet__At__Rt(base.mpPtr, timestamp.mpPtr, out var newPacket).Assert();
		GC.KeepAlive(timestamp);
		return Create<TPacket>(newPacket, isOwner: true);
	}
}
