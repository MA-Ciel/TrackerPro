using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class ClassificationListPacket : Packet<ClassificationList>
{
	public ClassificationListPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public ClassificationListPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public ClassificationListPacket At(Timestamp timestamp)
	{
		return At<ClassificationListPacket>(timestamp);
	}

	public override ClassificationList Get()
	{
		UnsafeNativeMethods.mp_Packet__GetClassificationList(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		ClassificationList result = serializedProto.Deserialize<ClassificationList>(ClassificationList.Parser);
		serializedProto.Dispose();
		return result;
	}

	public override StatusOr<ClassificationList> Consume()
	{
		throw new NotSupportedException();
	}
}
