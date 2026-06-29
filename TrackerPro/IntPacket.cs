using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class IntPacket : Packet<int>
{
	public IntPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public IntPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public IntPacket(int value)
	{
		UnsafeNativeMethods.mp__MakeIntPacket__i(value, out var packet).Assert();
		base.ptr = packet;
	}

	public IntPacket(int value, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeIntPacket_At__i_Rt(value, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet;
	}

	public IntPacket At(Timestamp timestamp)
	{
		return At<IntPacket>(timestamp);
	}

	public override int Get()
	{
		UnsafeNativeMethods.mp_Packet__GetInt(base.mpPtr, out var value).Assert();
		GC.KeepAlive(this);
		return value;
	}

	public override StatusOr<int> Consume()
	{
		throw new NotSupportedException();
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsInt(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
