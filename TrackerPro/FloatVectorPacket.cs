using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace TrackerPro;

public class FloatVectorPacket : Packet<List<float>>
{
	public FloatVectorPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public FloatVectorPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public FloatVectorPacket(float[] value)
	{
		UnsafeNativeMethods.mp__MakeFloatVectorPacket__Pf_i(value, value.Length, out var packet).Assert();
		base.ptr = packet;
	}

	public FloatVectorPacket(float[] value, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeFloatVectorPacket_At__Pf_i_Rt(value, value.Length, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet;
	}

	public FloatVectorPacket(List<float> value)
	{
		UnsafeNativeMethods.mp__MakeFloatVectorPacket__Pf_i(value.ToArray(), value.Count, out var packet).Assert();
		base.ptr = packet;
	}

	public FloatVectorPacket(List<float> value, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeFloatVectorPacket_At__Pf_i_Rt(value.ToArray(), value.Count, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet;
	}

	public FloatVectorPacket At(Timestamp timestamp)
	{
		return At<FloatVectorPacket>(timestamp);
	}

	public override List<float> Get()
	{
		UnsafeNativeMethods.mp_Packet__GetFloatVector(base.mpPtr, out var value).Assert();
		GC.KeepAlive(this);
		List<float> result = value.Copy();
		value.Dispose();
		return result;
	}

	public override StatusOr<List<float>> Consume()
	{
		throw new NotSupportedException();
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsFloatVector(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
