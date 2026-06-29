using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class FloatPacket : Packet<float>
{
	public FloatPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public FloatPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public FloatPacket(float value)
	{
		UnsafeNativeMethods.mp__MakeFloatPacket__f(value, out var packet).Assert();
		base.ptr = packet;
	}

	public FloatPacket(float value, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeFloatPacket_At__f_Rt(value, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet;
	}

	public FloatPacket At(Timestamp timestamp)
	{
		return At<FloatPacket>(timestamp);
	}

	public override float Get()
	{
		UnsafeNativeMethods.mp_Packet__GetFloat(base.mpPtr, out var value).Assert();
		GC.KeepAlive(this);
		return value;
	}

	public override StatusOr<float> Consume()
	{
		throw new NotSupportedException();
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsFloat(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
