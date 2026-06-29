using System;
using TrackerPro.FaceGeometry;
using UnityEngine.Scripting;

namespace TrackerPro;

public class FaceGeometryPacket : Packet<TrackerPro.FaceGeometry.FaceGeometry>
{
	public FaceGeometryPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public FaceGeometryPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public FaceGeometryPacket At(Timestamp timestamp)
	{
		return At<FaceGeometryPacket>(timestamp);
	}

	public override TrackerPro.FaceGeometry.FaceGeometry Get()
	{
		UnsafeNativeMethods.mp_Packet__GetFaceGeometry(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		TrackerPro.FaceGeometry.FaceGeometry result = serializedProto.Deserialize<TrackerPro.FaceGeometry.FaceGeometry>(TrackerPro.FaceGeometry.FaceGeometry.Parser);
		serializedProto.Dispose();
		return result;
	}

	public override StatusOr<TrackerPro.FaceGeometry.FaceGeometry> Consume()
	{
		throw new NotSupportedException();
	}
}
