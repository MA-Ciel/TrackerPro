using System;
using UnityEngine.Scripting;

namespace TrackerPro;

public class DetectionPacket : Packet<Detection>
{
	public DetectionPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public DetectionPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public DetectionPacket At(Timestamp timestamp)
	{
		return At<DetectionPacket>(timestamp);
	}

	public override Detection Get()
	{
		UnsafeNativeMethods.mp_Packet__GetDetection(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		Detection result = serializedProto.Deserialize<Detection>(Detection.Parser);
		serializedProto.Dispose();
		return result;
	}

	public override StatusOr<Detection> Consume()
	{
		throw new NotSupportedException();
	}
}
