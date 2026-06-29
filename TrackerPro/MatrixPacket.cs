using System;
using Google.Protobuf;
using UnityEngine.Scripting;

namespace TrackerPro;

public class MatrixPacket : Packet<MatrixData>
{
	public MatrixPacket()
		: base(isOwner: true)
	{
	}

	[Preserve]
	public MatrixPacket(IntPtr ptr, bool isOwner = true)
		: base(ptr, isOwner)
	{
	}

	public MatrixPacket(MatrixData matrixData)
	{
		byte[] array = MessageExtensions.ToByteArray((IMessage)(object)matrixData);
		UnsafeNativeMethods.mp__MakeMatrixPacket__PKc_i(array, array.Length, out var packet_out).Assert();
		base.ptr = packet_out;
	}

	public MatrixPacket(MatrixData matrixData, Timestamp timestamp)
	{
		byte[] array = MessageExtensions.ToByteArray((IMessage)(object)matrixData);
		UnsafeNativeMethods.mp__MakeMatrixPacket_At__PKc_i_Rt(array, array.Length, timestamp.mpPtr, out var packet_out).Assert();
		GC.KeepAlive(timestamp);
		base.ptr = packet_out;
	}

	public MatrixPacket At(Timestamp timestamp)
	{
		return At<MatrixPacket>(timestamp);
	}

	public override MatrixData Get()
	{
		UnsafeNativeMethods.mp_Packet__GetMatrix(base.mpPtr, out var serializedProto).Assert();
		GC.KeepAlive(this);
		MatrixData result = serializedProto.Deserialize<MatrixData>(MatrixData.Parser);
		serializedProto.Dispose();
		return result;
	}

	public override StatusOr<MatrixData> Consume()
	{
		throw new NotSupportedException();
	}

	public override Status ValidateAsType()
	{
		UnsafeNativeMethods.mp_Packet__ValidateAsMatrix(base.mpPtr, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}
}
