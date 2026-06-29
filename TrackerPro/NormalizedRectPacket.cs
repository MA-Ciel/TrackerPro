using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class NormalizedRectPacket : Packet<NormalizedRect>
{
	public NormalizedRectPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public NormalizedRectPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public NormalizedRectPacket At(Timestamp timestamp)
	{
		return At<NormalizedRectPacket>(timestamp);
	}

	public override NormalizedRect Get()
	{
		UnsafeNativeMethods.mp_Packet__GetNormalizedRect(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		NormalizedRect result = serializedProto.Deserialize<NormalizedRect>(NormalizedRect.Parser);
		serializedProto.Dispose();
		return result;
	}

	public override StatusOr<NormalizedRect> Consume()
	{
		throw new NotSupportedException();
	}
}
