using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class AffineModel : IMessage<AffineModel>, IMessage, IEquatable<AffineModel>, IDeepCloneable<AffineModel>, IBufferMessage
{
	private static readonly MessageParser<AffineModel> _parser = new MessageParser<AffineModel>((Func<AffineModel>)(() => new AffineModel()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int DxFieldNumber = 1;

	private static readonly float DxDefaultValue = 0f;

	private float dx_;

	public const int DyFieldNumber = 2;

	private static readonly float DyDefaultValue = 0f;

	private float dy_;

	public const int AFieldNumber = 3;

	private static readonly float ADefaultValue = 1f;

	private float a_;

	public const int BFieldNumber = 4;

	private static readonly float BDefaultValue = 0f;

	private float b_;

	public const int CFieldNumber = 5;

	private static readonly float CDefaultValue = 0f;

	private float c_;

	public const int DFieldNumber = 6;

	private static readonly float DDefaultValue = 1f;

	private float d_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AffineModel> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionModelsReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dx
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return dx_;
			}
			return DxDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			dx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDx => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dy
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return dy_;
			}
			return DyDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			dy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDy => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float A
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return a_;
			}
			return ADefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			a_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasA => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float B
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return b_;
			}
			return BDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			b_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasB => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float C
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return c_;
			}
			return CDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			c_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasC => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float D
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return d_;
			}
			return DDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			d_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasD => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineModel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineModel(AffineModel other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		dx_ = other.dx_;
		dy_ = other.dy_;
		a_ = other.a_;
		b_ = other.b_;
		c_ = other.c_;
		d_ = other.d_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineModel Clone()
	{
		return new AffineModel(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDx()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDy()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearA()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearB()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearC()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearD()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AffineModel);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AffineModel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dx, other.Dx))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dy, other.Dy))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(A, other.A))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(B, other.B))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(C, other.C))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(D, other.D))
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
		if (HasDx)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dx);
		}
		if (HasDy)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dy);
		}
		if (HasA)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(A);
		}
		if (HasB)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(B);
		}
		if (HasC)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(C);
		}
		if (HasD)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(D);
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
		if (HasDx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(Dx);
		}
		if (HasDy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Dy);
		}
		if (HasA)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(A);
		}
		if (HasB)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(B);
		}
		if (HasC)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(C);
		}
		if (HasD)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(D);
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
		if (HasDx)
		{
			num += 5;
		}
		if (HasDy)
		{
			num += 5;
		}
		if (HasA)
		{
			num += 5;
		}
		if (HasB)
		{
			num += 5;
		}
		if (HasC)
		{
			num += 5;
		}
		if (HasD)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AffineModel other)
	{
		if (other != null)
		{
			if (other.HasDx)
			{
				Dx = other.Dx;
			}
			if (other.HasDy)
			{
				Dy = other.Dy;
			}
			if (other.HasA)
			{
				A = other.A;
			}
			if (other.HasB)
			{
				B = other.B;
			}
			if (other.HasC)
			{
				C = other.C;
			}
			if (other.HasD)
			{
				D = other.D;
			}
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
			case 13u:
				Dx = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				Dy = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				A = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				B = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				C = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				D = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
