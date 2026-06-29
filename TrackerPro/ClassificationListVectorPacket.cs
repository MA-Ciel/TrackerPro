using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace TrackerPro;

public class ClassificationListVectorPacket : Packet<List<ClassificationList>>
{
	public ClassificationListVectorPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public ClassificationListVectorPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public ClassificationListVectorPacket At(Timestamp timestamp)
	{
		return At<ClassificationListVectorPacket>(timestamp);
	}

	public override List<ClassificationList> Get()
	{
		UnsafeNativeMethods.mp_Packet__GetClassificationListVector(base.mpPtr, out var serializedProtoVector).Assert();
		GC.KeepAlive(this);
		List<ClassificationList> result = serializedProtoVector.Deserialize<ClassificationList>(ClassificationList.Parser);
		serializedProtoVector.Dispose();
		return result;
	}

	public override StatusOr<List<ClassificationList>> Consume()
	{
		throw new NotSupportedException();
	}
}
