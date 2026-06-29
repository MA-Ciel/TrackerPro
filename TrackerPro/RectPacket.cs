using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class RectPacket : Packet<Rect>
{
	public RectPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public RectPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public RectPacket At(Timestamp timestamp)
	{
		return At<RectPacket>(timestamp);
	}

	public override Rect Get()
	{
		UnsafeNativeMethods.mp_Packet__GetRect(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		Rect result = serializedProto.Deserialize<Rect>(Rect.Parser);
		serializedProto.Dispose();
		return result;
	}

	public override StatusOr<Rect> Consume()
	{
		throw new NotSupportedException();
	}
}
