using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro.FaceGeometry;

public sealed class FaceGeometry : IMessage<FaceGeometry>, IMessage, IEquatable<FaceGeometry>, IDeepCloneable<FaceGeometry>, IBufferMessage
{
	private static readonly MessageParser<FaceGeometry> _parser = new MessageParser<FaceGeometry>((Func<FaceGeometry>)(() => new FaceGeometry()));

	private UnknownFieldSet _unknownFields;

	public const int MeshFieldNumber = 1;

	private Mesh3d mesh_;

	public const int PoseTransformMatrixFieldNumber = 2;

	private MatrixData poseTransformMatrix_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FaceGeometry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FaceGeometryReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mesh3d Mesh
	{
		get
		{
			return mesh_;
		}
		set
		{
			mesh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatrixData PoseTransformMatrix
	{
		get
		{
			return poseTransformMatrix_;
		}
		set
		{
			poseTransformMatrix_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometry(FaceGeometry other)
		: this()
	{
		mesh_ = ((other.mesh_ != null) ? other.mesh_.Clone() : null);
		poseTransformMatrix_ = ((other.poseTransformMatrix_ != null) ? other.poseTransformMatrix_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceGeometry Clone()
	{
		return new FaceGeometry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FaceGeometry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FaceGeometry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Mesh, other.Mesh))
		{
			return false;
		}
		if (!object.Equals(PoseTransformMatrix, other.PoseTransformMatrix))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (mesh_ != null)
		{
			num ^= Mesh.GetHashCode();
		}
		if (poseTransformMatrix_ != null)
		{
			num ^= PoseTransformMatrix.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (mesh_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Mesh);
		}
		if (poseTransformMatrix_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)PoseTransformMatrix);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (mesh_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Mesh);
		}
		if (poseTransformMatrix_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PoseTransformMatrix);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FaceGeometry other)
	{
		if (other == null)
		{
			return;
		}
		if (other.mesh_ != null)
		{
			if (mesh_ == null)
			{
				Mesh = new Mesh3d();
			}
			Mesh.MergeFrom(other.Mesh);
		}
		if (other.poseTransformMatrix_ != null)
		{
			if (poseTransformMatrix_ == null)
			{
				PoseTransformMatrix = new MatrixData();
			}
			PoseTransformMatrix.MergeFrom(other.PoseTransformMatrix);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = ((ParseContext)(ref input)).ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				if (mesh_ == null)
				{
					Mesh = new Mesh3d();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Mesh);
				break;
			case 18u:
				if (poseTransformMatrix_ == null)
				{
					PoseTransformMatrix = new MatrixData();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)PoseTransformMatrix);
				break;
			}
		}
	}
}
