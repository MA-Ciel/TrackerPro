using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class NormalizedLandmarkListPacket : Packet<NormalizedLandmarkList>
{
	public NormalizedLandmarkListPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public NormalizedLandmarkListPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public NormalizedLandmarkListPacket At(Timestamp timestamp)
	{
		return At<NormalizedLandmarkListPacket>(timestamp);
	}

	public override NormalizedLandmarkList Get()
	{
		UnsafeNativeMethods.mp_Packet__GetNormalizedLandmarkList(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		NormalizedLandmarkList result = serializedProto.Deserialize<NormalizedLandmarkList>(NormalizedLandmarkList.Parser);
		serializedProto.Dispose();
		return result;
	}

	public override StatusOr<NormalizedLandmarkList> Consume()
	{
		throw new NotSupportedException();
	}
}
