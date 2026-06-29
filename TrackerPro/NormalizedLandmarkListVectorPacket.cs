using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace TrackerPro;

public class NormalizedLandmarkListVectorPacket : Packet<List<NormalizedLandmarkList>>
{
	public NormalizedLandmarkListVectorPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public NormalizedLandmarkListVectorPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public NormalizedLandmarkListVectorPacket At(Timestamp timestamp)
	{
		return At<NormalizedLandmarkListVectorPacket>(timestamp);
	}

	public override List<NormalizedLandmarkList> Get()
	{
		UnsafeNativeMethods.mp_Packet__GetNormalizedLandmarkListVector(base.mpPtr, out var serializedProtoVector).Assert();
		GC.KeepAlive(this);
		List<NormalizedLandmarkList> result = serializedProtoVector.Deserialize<NormalizedLandmarkList>(NormalizedLandmarkList.Parser);
		serializedProtoVector.Dispose();
		return result;
	}

	public override StatusOr<List<NormalizedLandmarkList>> Consume()
	{
		throw new NotSupportedException();
	}
}
