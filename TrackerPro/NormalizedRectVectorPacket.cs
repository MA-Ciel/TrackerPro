using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace TrackerPro;

public class NormalizedRectVectorPacket : Packet<List<NormalizedRect>>
{
	public NormalizedRectVectorPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public NormalizedRectVectorPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public NormalizedRectVectorPacket At(Timestamp timestamp)
	{
		return At<NormalizedRectVectorPacket>(timestamp);
	}

	public override List<NormalizedRect> Get()
	{
		UnsafeNativeMethods.mp_Packet__GetNormalizedRectVector(base.mpPtr, out var serializedProtoVector).Assert();
		GC.KeepAlive(this);
		List<NormalizedRect> result = serializedProtoVector.Deserialize<NormalizedRect>(NormalizedRect.Parser);
		serializedProtoVector.Dispose();
		return result;
	}

	public override StatusOr<List<NormalizedRect>> Consume()
	{
		throw new NotSupportedException();
	}
}
