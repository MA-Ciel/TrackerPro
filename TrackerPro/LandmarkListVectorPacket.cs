using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace TrackerPro;

public class LandmarkListVectorPacket : Packet<List<LandmarkList>>
{
	public LandmarkListVectorPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public LandmarkListVectorPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public LandmarkListVectorPacket At(Timestamp timestamp)
	{
		return At<LandmarkListVectorPacket>(timestamp);
	}

	public override List<LandmarkList> Get()
	{
		UnsafeNativeMethods.mp_Packet__GetLandmarkListVector(base.mpPtr, out var serializedProtoVector).Assert();
		GC.KeepAlive(this);
		List<LandmarkList> result = serializedProtoVector.Deserialize<LandmarkList>(LandmarkList.Parser);
		serializedProtoVector.Dispose();
		return result;
	}

	public override StatusOr<List<LandmarkList>> Consume()
	{
		throw new NotSupportedException();
	}
}
