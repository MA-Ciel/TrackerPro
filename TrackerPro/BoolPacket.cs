using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class BoolPacket : Packet<bool>
{
	public BoolPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public BoolPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public BoolPacket(bool value)
	{
		UnsafeNativeMethods.mp__MakeBoolPacket__b(value, out var packet).Assert();
		base.ptr = packet;
	}

	public BoolPacket(bool value, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeBoolPacket_At__b_Rt(value, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet;
	}

	public BoolPacket At(Timestamp timestamp)
	{
		return At<BoolPacket>(timestamp);
	}

	public override bool Get()
	{
		UnsafeNativeMethods.mp_Packet__GetBool(base.mpPtr, out var value).Assert();
		GC.KeepAlive(this);
		return value;
	}

	public override StatusOr<bool> Consume()
	{
		throw new NotSupportedException();
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsBool(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
