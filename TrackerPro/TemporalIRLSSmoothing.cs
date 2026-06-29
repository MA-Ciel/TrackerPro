using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TemporalIRLSSmoothing : IMessage<TemporalIRLSSmoothing>, IMessage, IEquatable<TemporalIRLSSmoothing>, IDeepCloneable<TemporalIRLSSmoothing>, IBufferMessage
{
	private static readonly MessageParser<TemporalIRLSSmoothing> _parser = new MessageParser<TemporalIRLSSmoothing>((Func<TemporalIRLSSmoothing>)(() => new TemporalIRLSSmoothing()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int WeightSumFieldNumber = 1;

	private static readonly float WeightSumDefaultValue = 0f;

	private float weightSum_;

	public const int ValueSumFieldNumber = 2;

	private static readonly float ValueSumDefaultValue = 0f;

	private float valueSum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TemporalIRLSSmoothing> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RegionFlowReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float WeightSum
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return weightSum_;
			}
			return WeightSumDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			weightSum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWeightSum => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ValueSum
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return valueSum_;
			}
			return ValueSumDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			valueSum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasValueSum => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporalIRLSSmoothing()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporalIRLSSmoothing(TemporalIRLSSmoothing other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		weightSum_ = other.weightSum_;
		valueSum_ = other.valueSum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TemporalIRLSSmoothing Clone()
	{
		return new TemporalIRLSSmoothing(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWeightSum()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValueSum()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TemporalIRLSSmoothing);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TemporalIRLSSmoothing other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(WeightSum, other.WeightSum))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ValueSum, other.ValueSum))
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
		if (HasWeightSum)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(WeightSum);
		}
		if (HasValueSum)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ValueSum);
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
		if (HasWeightSum)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(WeightSum);
		}
		if (HasValueSum)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(ValueSum);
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
		if (HasWeightSum)
		{
			num += 5;
		}
		if (HasValueSum)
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
	public void MergeFrom(TemporalIRLSSmoothing other)
	{
		if (other != null)
		{
			if (other.HasWeightSum)
			{
				WeightSum = other.WeightSum;
			}
			if (other.HasValueSum)
			{
				ValueSum = other.ValueSum;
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
				WeightSum = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				ValueSum = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
