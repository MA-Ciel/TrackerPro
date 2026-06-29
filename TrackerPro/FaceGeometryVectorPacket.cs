using System;
using System.Collections.Generic;
using TrackerPro.FaceGeometry;
using UnityEngine.Scripting;

namespace TrackerPro;

public class FaceGeometryVectorPacket : Packet<List<TrackerPro.FaceGeometry.FaceGeometry>>
{
	public FaceGeometryVectorPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public FaceGeometryVectorPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public FaceGeometryVectorPacket At(Timestamp timestamp)
	{
		return At<FaceGeometryVectorPacket>(timestamp);
	}

	public override List<TrackerPro.FaceGeometry.FaceGeometry> Get()
	{
		UnsafeNativeMethods.mp_Packet__GetFaceGeometryVector(base.mpPtr, out var serializedProtoVector).Assert();
		GC.KeepAlive(this);
		List<TrackerPro.FaceGeometry.FaceGeometry> result = serializedProtoVector.Deserialize<TrackerPro.FaceGeometry.FaceGeometry>(TrackerPro.FaceGeometry.FaceGeometry.Parser);
		serializedProtoVector.Dispose();
		return result;
	}

	public override StatusOr<List<TrackerPro.FaceGeometry.FaceGeometry>> Consume()
	{
		throw new NotSupportedException();
	}
}
