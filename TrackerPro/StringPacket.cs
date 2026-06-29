using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace TrackerPro;

public class StringPacket : Packet<string>
{
	public StringPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public StringPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public StringPacket(string value)
	{
		UnsafeNativeMethods.mp__MakeStringPacket__PKc(value, out var packet).Assert();
		base.ptr = packet;
	}

	public StringPacket(byte[] bytes)
	{
		UnsafeNativeMethods.mp__MakeStringPacket__PKc_i(bytes, bytes.Length, out var packet).Assert();
		base.ptr = packet;
	}

	public StringPacket(string value, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeStringPacket_At__PKc_Rt(value, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet;
	}

	public StringPacket(byte[] bytes, Timestamp timestamp)
	{
		UnsafeNativeMethods.mp__MakeStringPacket_At__PKc_i_Rt(bytes, bytes.Length, timestamp.mpPtr, out var packet).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet;
	}

	public StringPacket At(Timestamp timestamp)
	{
		return At<StringPacket>(timestamp);
	}

	public override string Get()
	{
		return MarshalStringFromNative(UnsafeNativeMethods.mp_Packet__GetString);
	}

	public byte[] GetByteArray()
	{
		UnsafeNativeMethods.mp_Packet__GetByteString(base.mpPtr, out var value, out var size).Assert();
		GC.KeepAlive(this);
		byte[] array = new byte[size];
		Marshal.Copy(value, array, 0, size);
		UnsafeNativeMethods.delete_array__PKc(value);
		return array;
	}

	public override StatusOr<string> Consume()
	{
		UnsafeNativeMethods.mp_Packet__ConsumeString(base.mpPtr, out var statusOrValue).Assert();
		GC.KeepAlive(this);
		return new StatusOrString(statusOrValue);
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsString(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
