using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro.FaceGeometry;

public sealed class Mesh3d : IMessage<Mesh3d>, IMessage, IEquatable<Mesh3d>, IDeepCloneable<Mesh3d>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum VertexType
		{
			[OriginalName("VERTEX_PT")]
			VertexPt
		}

		public enum PrimitiveType
		{
			[OriginalName("TRIANGLE")]
			Triangle
		}
	}

	private static readonly MessageParser<Mesh3d> _parser = new MessageParser<Mesh3d>((Func<Mesh3d>)(() => new Mesh3d()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int VertexTypeFieldNumber = 1;

	private static readonly Types.VertexType VertexTypeDefaultValue = Types.VertexType.VertexPt;

	private Types.VertexType vertexType_;

	public const int PrimitiveTypeFieldNumber = 2;

	private static readonly Types.PrimitiveType PrimitiveTypeDefaultValue = Types.PrimitiveType.Triangle;

	private Types.PrimitiveType primitiveType_;

	public const int VertexBufferFieldNumber = 3;

	private static readonly FieldCodec<float> _repeated_vertexBuffer_codec = FieldCodec.ForFloat(29u);

	private readonly RepeatedField<float> vertexBuffer_ = new RepeatedField<float>();

	public const int IndexBufferFieldNumber = 4;

	private static readonly FieldCodec<uint> _repeated_indexBuffer_codec = FieldCodec.ForUInt32(32u);

	private readonly RepeatedField<uint> indexBuffer_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Mesh3d> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => Mesh3DReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.VertexType VertexType
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return vertexType_;
			}
			return VertexTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			vertexType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVertexType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.PrimitiveType PrimitiveType
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return primitiveType_;
			}
			return PrimitiveTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			primitiveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPrimitiveType => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> VertexBuffer => vertexBuffer_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IndexBuffer => indexBuffer_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mesh3d()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mesh3d(Mesh3d other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		vertexType_ = other.vertexType_;
		primitiveType_ = other.primitiveType_;
		vertexBuffer_ = other.vertexBuffer_.Clone();
		indexBuffer_ = other.indexBuffer_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mesh3d Clone()
	{
		return new Mesh3d(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVertexType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPrimitiveType()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Mesh3d);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Mesh3d other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (VertexType != other.VertexType)
		{
			return false;
		}
		if (PrimitiveType != other.PrimitiveType)
		{
			return false;
		}
		if (!vertexBuffer_.Equals(other.vertexBuffer_))
		{
			return false;
		}
		if (!indexBuffer_.Equals(other.indexBuffer_))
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
		if (HasVertexType)
		{
			num ^= VertexType.GetHashCode();
		}
		if (HasPrimitiveType)
		{
			num ^= PrimitiveType.GetHashCode();
		}
		num ^= ((object)vertexBuffer_).GetHashCode();
		num ^= ((object)indexBuffer_).GetHashCode();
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
		if (HasVertexType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)VertexType);
		}
		if (HasPrimitiveType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteEnum((int)PrimitiveType);
		}
		vertexBuffer_.WriteTo(ref output, _repeated_vertexBuffer_codec);
		indexBuffer_.WriteTo(ref output, _repeated_indexBuffer_codec);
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
		if (HasVertexType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)VertexType);
		}
		if (HasPrimitiveType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PrimitiveType);
		}
		num += vertexBuffer_.CalculateSize(_repeated_vertexBuffer_codec);
		num += indexBuffer_.CalculateSize(_repeated_indexBuffer_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Mesh3d other)
	{
		if (other != null)
		{
			if (other.HasVertexType)
			{
				VertexType = other.VertexType;
			}
			if (other.HasPrimitiveType)
			{
				PrimitiveType = other.PrimitiveType;
			}
			vertexBuffer_.Add((IEnumerable<float>)other.vertexBuffer_);
			indexBuffer_.Add((IEnumerable<uint>)other.indexBuffer_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 8u:
				VertexType = (Types.VertexType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 16u:
				PrimitiveType = (Types.PrimitiveType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 26u:
			case 29u:
				vertexBuffer_.AddEntriesFrom(ref input, _repeated_vertexBuffer_codec);
				break;
			case 32u:
			case 34u:
				indexBuffer_.AddEntriesFrom(ref input, _repeated_indexBuffer_codec);
				break;
			}
		}
	}
}
