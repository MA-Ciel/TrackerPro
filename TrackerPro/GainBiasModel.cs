using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class GainBiasModel : IMessage<GainBiasModel>, IMessage, IEquatable<GainBiasModel>, IDeepCloneable<GainBiasModel>, IBufferMessage
{
	private static readonly MessageParser<GainBiasModel> _parser = new MessageParser<GainBiasModel>((Func<GainBiasModel>)(() => new GainBiasModel()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GainC1FieldNumber = 1;

	private static readonly float GainC1DefaultValue = 1f;

	private float gainC1_;

	public const int BiasC1FieldNumber = 2;

	private static readonly float BiasC1DefaultValue = 0f;

	private float biasC1_;

	public const int GainC2FieldNumber = 3;

	private static readonly float GainC2DefaultValue = 1f;

	private float gainC2_;

	public const int BiasC2FieldNumber = 4;

	private static readonly float BiasC2DefaultValue = 0f;

	private float biasC2_;

	public const int GainC3FieldNumber = 5;

	private static readonly float GainC3DefaultValue = 1f;

	private float gainC3_;

	public const int BiasC3FieldNumber = 6;

	private static readonly float BiasC3DefaultValue = 0f;

	private float biasC3_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GainBiasModel> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ToneModelsReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float GainC1
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return gainC1_;
			}
			return GainC1DefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gainC1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainC1 => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BiasC1
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return biasC1_;
			}
			return BiasC1DefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			biasC1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBiasC1 => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float GainC2
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return gainC2_;
			}
			return GainC2DefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			gainC2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainC2 => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BiasC2
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return biasC2_;
			}
			return BiasC2DefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			biasC2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBiasC2 => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float GainC3
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return gainC3_;
			}
			return GainC3DefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			gainC3_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainC3 => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BiasC3
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return biasC3_;
			}
			return BiasC3DefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			biasC3_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBiasC3 => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GainBiasModel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GainBiasModel(GainBiasModel other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gainC1_ = other.gainC1_;
		biasC1_ = other.biasC1_;
		gainC2_ = other.gainC2_;
		biasC2_ = other.biasC2_;
		gainC3_ = other.gainC3_;
		biasC3_ = other.biasC3_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GainBiasModel Clone()
	{
		return new GainBiasModel(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainC1()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBiasC1()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainC2()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBiasC2()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainC3()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBiasC3()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GainBiasModel);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GainBiasModel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(GainC1, other.GainC1))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BiasC1, other.BiasC1))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(GainC2, other.GainC2))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BiasC2, other.BiasC2))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(GainC3, other.GainC3))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BiasC3, other.BiasC3))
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
		if (HasGainC1)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(GainC1);
		}
		if (HasBiasC1)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BiasC1);
		}
		if (HasGainC2)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(GainC2);
		}
		if (HasBiasC2)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BiasC2);
		}
		if (HasGainC3)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(GainC3);
		}
		if (HasBiasC3)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BiasC3);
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
		if (HasGainC1)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(GainC1);
		}
		if (HasBiasC1)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(BiasC1);
		}
		if (HasGainC2)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(GainC2);
		}
		if (HasBiasC2)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(BiasC2);
		}
		if (HasGainC3)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(GainC3);
		}
		if (HasBiasC3)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(BiasC3);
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
		if (HasGainC1)
		{
			num += 5;
		}
		if (HasBiasC1)
		{
			num += 5;
		}
		if (HasGainC2)
		{
			num += 5;
		}
		if (HasBiasC2)
		{
			num += 5;
		}
		if (HasGainC3)
		{
			num += 5;
		}
		if (HasBiasC3)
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
	public void MergeFrom(GainBiasModel other)
	{
		if (other != null)
		{
			if (other.HasGainC1)
			{
				GainC1 = other.GainC1;
			}
			if (other.HasBiasC1)
			{
				BiasC1 = other.BiasC1;
			}
			if (other.HasGainC2)
			{
				GainC2 = other.GainC2;
			}
			if (other.HasBiasC2)
			{
				BiasC2 = other.BiasC2;
			}
			if (other.HasGainC3)
			{
				GainC3 = other.GainC3;
			}
			if (other.HasBiasC3)
			{
				BiasC3 = other.BiasC3;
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
				GainC1 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				BiasC1 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				GainC2 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				BiasC2 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				GainC3 = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				BiasC3 = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
