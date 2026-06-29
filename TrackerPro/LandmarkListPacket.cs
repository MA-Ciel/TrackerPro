using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class LandmarkListPacket : Packet<LandmarkList>
{
	public LandmarkListPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public LandmarkListPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public LandmarkListPacket At(Timestamp timestamp)
	{
		return At<LandmarkListPacket>(timestamp);
	}

	public override LandmarkList Get()
	{
		UnsafeNativeMethods.mp_Packet__GetLandmarkList(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		LandmarkList result = serializedProto.Deserialize<LandmarkList>(LandmarkList.Parser);
		serializedProto.Dispose();
		return result;
	}

	public override StatusOr<LandmarkList> Consume()
	{
		throw new NotSupportedException();
	}
}
