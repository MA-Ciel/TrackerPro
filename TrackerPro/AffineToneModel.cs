using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class AffineToneModel : IMessage<AffineToneModel>, IMessage, IEquatable<AffineToneModel>, IDeepCloneable<AffineToneModel>, IBufferMessage
{
	private static readonly MessageParser<AffineToneModel> _parser = new MessageParser<AffineToneModel>((Func<AffineToneModel>)(() => new AffineToneModel()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int G00FieldNumber = 1;

	private static readonly float G00DefaultValue = 1f;

	private float g00_;

	public const int G01FieldNumber = 2;

	private static readonly float G01DefaultValue = 0f;

	private float g01_;

	public const int G02FieldNumber = 3;

	private static readonly float G02DefaultValue = 0f;

	private float g02_;

	public const int G03FieldNumber = 4;

	private static readonly float G03DefaultValue = 0f;

	private float g03_;

	public const int G10FieldNumber = 5;

	private static readonly float G10DefaultValue = 0f;

	private float g10_;

	public const int G11FieldNumber = 6;

	private static readonly float G11DefaultValue = 1f;

	private float g11_;

	public const int G12FieldNumber = 7;

	private static readonly float G12DefaultValue = 0f;

	private float g12_;

	public const int G13FieldNumber = 8;

	private static readonly float G13DefaultValue = 0f;

	private float g13_;

	public const int G20FieldNumber = 9;

	private static readonly float G20DefaultValue = 0f;

	private float g20_;

	public const int G21FieldNumber = 10;

	private static readonly float G21DefaultValue = 0f;

	private float g21_;

	public const int G22FieldNumber = 11;

	private static readonly float G22DefaultValue = 1f;

	private float g22_;

	public const int G23FieldNumber = 12;

	private static readonly float G23DefaultValue = 0f;

	private float g23_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AffineToneModel> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ToneModelsReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G00
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return g00_;
			}
			return G00DefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			g00_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG00 => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G01
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return g01_;
			}
			return G01DefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			g01_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG01 => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G02
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return g02_;
			}
			return G02DefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			g02_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG02 => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G03
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return g03_;
			}
			return G03DefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			g03_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG03 => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G10
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return g10_;
			}
			return G10DefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			g10_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG10 => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G11
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return g11_;
			}
			return G11DefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			g11_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG11 => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G12
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return g12_;
			}
			return G12DefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			g12_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG12 => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G13
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return g13_;
			}
			return G13DefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			g13_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG13 => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G20
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return g20_;
			}
			return G20DefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			g20_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG20 => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G21
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return g21_;
			}
			return G21DefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			g21_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG21 => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G22
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return g22_;
			}
			return G22DefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			g22_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG22 => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float G23
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return g23_;
			}
			return G23DefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			g23_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG23 => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineToneModel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineToneModel(AffineToneModel other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		g00_ = other.g00_;
		g01_ = other.g01_;
		g02_ = other.g02_;
		g03_ = other.g03_;
		g10_ = other.g10_;
		g11_ = other.g11_;
		g12_ = other.g12_;
		g13_ = other.g13_;
		g20_ = other.g20_;
		g21_ = other.g21_;
		g22_ = other.g22_;
		g23_ = other.g23_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineToneModel Clone()
	{
		return new AffineToneModel(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG00()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG01()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG02()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG03()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG10()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG11()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG12()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG13()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG20()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG21()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG22()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG23()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AffineToneModel);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AffineToneModel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G00, other.G00))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G01, other.G01))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G02, other.G02))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G03, other.G03))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G10, other.G10))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G11, other.G11))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G12, other.G12))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G13, other.G13))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G20, other.G20))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G21, other.G21))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G22, other.G22))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(G23, other.G23))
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
		if (HasG00)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G00);
		}
		if (HasG01)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G01);
		}
		if (HasG02)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G02);
		}
		if (HasG03)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G03);
		}
		if (HasG10)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G10);
		}
		if (HasG11)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G11);
		}
		if (HasG12)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G12);
		}
		if (HasG13)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G13);
		}
		if (HasG20)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G20);
		}
		if (HasG21)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G21);
		}
		if (HasG22)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G22);
		}
		if (HasG23)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(G23);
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
		if (HasG00)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(G00);
		}
		if (HasG01)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(G01);
		}
		if (HasG02)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(G02);
		}
		if (HasG03)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(G03);
		}
		if (HasG10)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(G10);
		}
		if (HasG11)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(G11);
		}
		if (HasG12)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(G12);
		}
		if (HasG13)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(G13);
		}
		if (HasG20)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(G20);
		}
		if (HasG21)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)85);
			((WriteContext)(ref output)).WriteFloat(G21);
		}
		if (HasG22)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)93);
			((WriteContext)(ref output)).WriteFloat(G22);
		}
		if (HasG23)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)101);
			((WriteContext)(ref output)).WriteFloat(G23);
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
		if (HasG00)
		{
			num += 5;
		}
		if (HasG01)
		{
			num += 5;
		}
		if (HasG02)
		{
			num += 5;
		}
		if (HasG03)
		{
			num += 5;
		}
		if (HasG10)
		{
			num += 5;
		}
		if (HasG11)
		{
			num += 5;
		}
		if (HasG12)
		{
			num += 5;
		}
		if (HasG13)
		{
			num += 5;
		}
		if (HasG20)
		{
			num += 5;
		}
		if (HasG21)
		{
			num += 5;
		}
		if (HasG22)
		{
			num += 5;
		}
		if (HasG23)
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
	public void MergeFrom(AffineToneModel other)
	{
		if (other != null)
		{
			if (other.HasG00)
			{
				G00 = other.G00;
			}
			if (other.HasG01)
			{
				G01 = other.G01;
			}
			if (other.HasG02)
			{
				G02 = other.G02;
			}
			if (other.HasG03)
			{
				G03 = other.G03;
			}
			if (other.HasG10)
			{
				G10 = other.G10;
			}
			if (other.HasG11)
			{
				G11 = other.G11;
			}
			if (other.HasG12)
			{
				G12 = other.G12;
			}
			if (other.HasG13)
			{
				G13 = other.G13;
			}
			if (other.HasG20)
			{
				G20 = other.G20;
			}
			if (other.HasG21)
			{
				G21 = other.G21;
			}
			if (other.HasG22)
			{
				G22 = other.G22;
			}
			if (other.HasG23)
			{
				G23 = other.G23;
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
				G00 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				G01 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				G02 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				G03 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				G10 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				G11 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				G12 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 69u:
				G13 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 77u:
				G20 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 85u:
				G21 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 93u:
				G22 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 101u:
				G23 = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
