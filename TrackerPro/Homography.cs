using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class Homography : IMessage<Homography>, IMessage, IEquatable<Homography>, IDeepCloneable<Homography>, IBufferMessage
{
	private static readonly MessageParser<Homography> _parser = new MessageParser<Homography>((Func<Homography>)(() => new Homography()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int H00FieldNumber = 1;

	private static readonly float H00DefaultValue = 1f;

	private float h00_;

	public const int H01FieldNumber = 2;

	private static readonly float H01DefaultValue = 0f;

	private float h01_;

	public const int H02FieldNumber = 3;

	private static readonly float H02DefaultValue = 0f;

	private float h02_;

	public const int H10FieldNumber = 4;

	private static readonly float H10DefaultValue = 0f;

	private float h10_;

	public const int H11FieldNumber = 5;

	private static readonly float H11DefaultValue = 1f;

	private float h11_;

	public const int H12FieldNumber = 6;

	private static readonly float H12DefaultValue = 0f;

	private float h12_;

	public const int H20FieldNumber = 7;

	private static readonly float H20DefaultValue = 0f;

	private float h20_;

	public const int H21FieldNumber = 8;

	private static readonly float H21DefaultValue = 0f;

	private float h21_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Homography> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionModelsReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float H00
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return h00_;
			}
			return H00DefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			h00_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH00 => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float H01
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return h01_;
			}
			return H01DefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			h01_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH01 => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float H02
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return h02_;
			}
			return H02DefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			h02_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH02 => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float H10
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return h10_;
			}
			return H10DefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			h10_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH10 => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float H11
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return h11_;
			}
			return H11DefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			h11_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH11 => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float H12
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return h12_;
			}
			return H12DefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			h12_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH12 => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float H20
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return h20_;
			}
			return H20DefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			h20_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH20 => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float H21
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return h21_;
			}
			return H21DefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			h21_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH21 => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Homography()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Homography(Homography other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		h00_ = other.h00_;
		h01_ = other.h01_;
		h02_ = other.h02_;
		h10_ = other.h10_;
		h11_ = other.h11_;
		h12_ = other.h12_;
		h20_ = other.h20_;
		h21_ = other.h21_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Homography Clone()
	{
		return new Homography(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearH00()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearH01()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearH02()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearH10()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearH11()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearH12()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearH20()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearH21()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Homography);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Homography other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H00, other.H00))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H01, other.H01))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H02, other.H02))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H10, other.H10))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H11, other.H11))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H12, other.H12))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H20, other.H20))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H21, other.H21))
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
		if (HasH00)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H00);
		}
		if (HasH01)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H01);
		}
		if (HasH02)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H02);
		}
		if (HasH10)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H10);
		}
		if (HasH11)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H11);
		}
		if (HasH12)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H12);
		}
		if (HasH20)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H20);
		}
		if (HasH21)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H21);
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
		if (HasH00)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(H00);
		}
		if (HasH01)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(H01);
		}
		if (HasH02)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(H02);
		}
		if (HasH10)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(H10);
		}
		if (HasH11)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(H11);
		}
		if (HasH12)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(H12);
		}
		if (HasH20)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(H20);
		}
		if (HasH21)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(H21);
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
		if (HasH00)
		{
			num += 5;
		}
		if (HasH01)
		{
			num += 5;
		}
		if (HasH02)
		{
			num += 5;
		}
		if (HasH10)
		{
			num += 5;
		}
		if (HasH11)
		{
			num += 5;
		}
		if (HasH12)
		{
			num += 5;
		}
		if (HasH20)
		{
			num += 5;
		}
		if (HasH21)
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
	public void MergeFrom(Homography other)
	{
		if (other != null)
		{
			if (other.HasH00)
			{
				H00 = other.H00;
			}
			if (other.HasH01)
			{
				H01 = other.H01;
			}
			if (other.HasH02)
			{
				H02 = other.H02;
			}
			if (other.HasH10)
			{
				H10 = other.H10;
			}
			if (other.HasH11)
			{
				H11 = other.H11;
			}
			if (other.HasH12)
			{
				H12 = other.H12;
			}
			if (other.HasH20)
			{
				H20 = other.H20;
			}
			if (other.HasH21)
			{
				H21 = other.H21;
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
				H00 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				H01 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				H02 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				H10 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				H11 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				H12 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				H20 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 69u:
				H21 = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
