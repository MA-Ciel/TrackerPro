using System;

namespace TrackerPro;

public class PacketMap : MpResourceHandle
{
	public int size => SafeNativeMethods.mp_SidePacket__size(base.mpPtr);

	public PacketMap()
	{
		UnsafeNativeMethods.mp_SidePacket__(out var sidePacket).Assert();
		base.ptr = sidePacket;
	}

	public PacketMap(IntPtr ptr, bool isOwner)
		: base(ptr, isOwner)
	{
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_SidePacket__delete(base.ptr);
	}

	public TPacket At<TPacket, TValue>(string key) where TPacket : Packet<TValue>, new()
	{
		UnsafeNativeMethods.mp_SidePacket__at__PKc(base.mpPtr, key, out var packet).Assert();
		if (packet == IntPtr.Zero)
		{
			return null;
		}
		GC.KeepAlive(this);
		return Packet<TValue>.Create<TPacket>(packet, isOwner: true);
	}

	public void Emplace<T>(string key, Packet<T> packet)
	{
		UnsafeNativeMethods.mp_SidePacket__emplace__PKc_Rp(base.mpPtr, key, packet.mpPtr).Assert();
		packet.Dispose();
		GC.KeepAlive(this);
	}

	public int Erase(string key)
	{
		UnsafeNativeMethods.mp_SidePacket__erase__PKc(base.mpPtr, key, out var count).Assert();
		GC.KeepAlive(this);
		return count;
	}

	public void Clear()
	{
		SafeNativeMethods.mp_SidePacket__clear(base.mpPtr);
	}
}
