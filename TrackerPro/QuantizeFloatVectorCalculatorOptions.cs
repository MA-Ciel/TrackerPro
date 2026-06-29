using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class QuantizeFloatVectorCalculatorOptions : IMessage<QuantizeFloatVectorCalculatorOptions>, IMessage, IEquatable<QuantizeFloatVectorCalculatorOptions>, IDeepCloneable<QuantizeFloatVectorCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, QuantizeFloatVectorCalculatorOptions> Ext = new Extension<CalculatorOptions, QuantizeFloatVectorCalculatorOptions>(259848061, FieldCodec.ForMessage<QuantizeFloatVectorCalculatorOptions>(2078784490u, Parser));
	}

	private static readonly MessageParser<QuantizeFloatVectorCalculatorOptions> _parser = new MessageParser<QuantizeFloatVectorCalculatorOptions>((Func<QuantizeFloatVectorCalculatorOptions>)(() => new QuantizeFloatVectorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MaxQuantizedValueFieldNumber = 1;

	private static readonly float MaxQuantizedValueDefaultValue = 0f;

	private float maxQuantizedValue_;

	public const int MinQuantizedValueFieldNumber = 2;

	private static readonly float MinQuantizedValueDefaultValue = 0f;

	private float minQuantizedValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<QuantizeFloatVectorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => QuantizeFloatVectorCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxQuantizedValue
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return maxQuantizedValue_;
			}
			return MaxQuantizedValueDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			maxQuantizedValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxQuantizedValue => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinQuantizedValue
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return minQuantizedValue_;
			}
			return MinQuantizedValueDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			minQuantizedValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinQuantizedValue => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuantizeFloatVectorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuantizeFloatVectorCalculatorOptions(QuantizeFloatVectorCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		maxQuantizedValue_ = other.maxQuantizedValue_;
		minQuantizedValue_ = other.minQuantizedValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuantizeFloatVectorCalculatorOptions Clone()
	{
		return new QuantizeFloatVectorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxQuantizedValue()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinQuantizedValue()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuantizeFloatVectorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuantizeFloatVectorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxQuantizedValue, other.MaxQuantizedValue))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinQuantizedValue, other.MinQuantizedValue))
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
		if (HasMaxQuantizedValue)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxQuantizedValue);
		}
		if (HasMinQuantizedValue)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinQuantizedValue);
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
		if (HasMaxQuantizedValue)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(MaxQuantizedValue);
		}
		if (HasMinQuantizedValue)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(MinQuantizedValue);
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
		if (HasMaxQuantizedValue)
		{
			num += 5;
		}
		if (HasMinQuantizedValue)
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
	public void MergeFrom(QuantizeFloatVectorCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasMaxQuantizedValue)
			{
				MaxQuantizedValue = other.MaxQuantizedValue;
			}
			if (other.HasMinQuantizedValue)
			{
				MinQuantizedValue = other.MinQuantizedValue;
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
				MaxQuantizedValue = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				MinQuantizedValue = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
