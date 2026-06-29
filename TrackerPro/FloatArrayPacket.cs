using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class FloatArrayPacket : Packet<float[]>
{
	private int _length = -1;

	public int length
	{
		get
		{
			return _length;
		}
		set
		{
			if (_length >= 0)
			{
				throw new InvalidOperationException("Length is already set and cannot be changed");
			}
			_length = value;
		}
	}

	public FloatArrayPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public FloatArrayPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public FloatArrayPacket(float[] value)
	{
		UnsafeNativeMethods.mp__MakeFloatArrayPacket__Pf_i(value, value.Length, out var packet).Assert();
		base.ptr = packet;
		length = value.Length;
	}

	public FloatArrayPacket(float[] value, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeFloatArrayPacket_At__Pf_i_Rt(value, value.Length, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet;
		length = value.Length;
	}

	public FloatArrayPacket At(Timestamp timestamp)
	{
		FloatArrayPacket floatArrayPacket = At<FloatArrayPacket>(timestamp);
		floatArrayPacket.length = length;
		return floatArrayPacket;
	}

	public unsafe override float[] Get()
	{
		if (length < 0)
		{
			throw new InvalidOperationException("The array's length is unknown, set Length first");
		}
		float[] array = new float[length];
		UnsafeNativeMethods.mp_Packet__GetFloatArray_i(base.mpPtr, length, out var value).Assert();
		GC.KeepAlive(this);
		float* ptr = (float*)(void*)value;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = *(ptr++);
		}
		UnsafeNativeMethods.delete_array__Pf(value);
		return array;
	}

	public override StatusOr<float[]> Consume()
	{
		throw new NotSupportedException();
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsFloatArray(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
