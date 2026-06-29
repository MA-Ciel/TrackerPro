using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace TrackerPro;

public class DetectionVectorPacket : Packet<List<Detection>>
{
	public DetectionVectorPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public DetectionVectorPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public DetectionVectorPacket At(Timestamp timestamp)
	{
		return At<DetectionVectorPacket>(timestamp);
	}

	public override List<Detection> Get()
	{
		UnsafeNativeMethods.mp_Packet__GetDetectionVector(base.mpPtr, out var serializedProtoVector).Assert();
		GC.KeepAlive(this);
		List<Detection> result = serializedProtoVector.Deserialize<Detection>(Detection.Parser);
		serializedProtoVector.Dispose();
		return result;
	}

	public override StatusOr<List<Detection>> Consume()
	{
		throw new NotSupportedException();
	}
}
