using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace TrackerPro;

public class RectVectorPacket : Packet<List<Rect>>
{
	public RectVectorPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public RectVectorPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public RectVectorPacket At(Timestamp timestamp)
	{
		return At<RectVectorPacket>(timestamp);
	}

	public override List<Rect> Get()
	{
		UnsafeNativeMethods.mp_Packet__GetRectVector(base.mpPtr, out var serializedProtoVector).Assert();
		GC.KeepAlive(this);
		List<Rect> result = serializedProtoVector.Deserialize<Rect>(Rect.Parser);
		serializedProtoVector.Dispose();
		return result;
	}

	public override StatusOr<List<Rect>> Consume()
	{
		throw new NotSupportedException();
	}
}
