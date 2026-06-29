using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TimeHistogram : IMessage<TimeHistogram>, IMessage, IEquatable<TimeHistogram>, IDeepCloneable<TimeHistogram>, IBufferMessage
{
	private static readonly MessageParser<TimeHistogram> _parser = new MessageParser<TimeHistogram>((Func<TimeHistogram>)(() => new TimeHistogram()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TotalFieldNumber = 1;

	private static readonly long TotalDefaultValue = 0L;

	private long total_;

	public const int IntervalSizeUsecFieldNumber = 2;

	private static readonly long IntervalSizeUsecDefaultValue = 1000000L;

	private long intervalSizeUsec_;

	public const int NumIntervalsFieldNumber = 3;

	private static readonly long NumIntervalsDefaultValue = 1L;

	private long numIntervals_;

	public const int CountFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_count_codec = FieldCodec.ForInt64(32u);

	private readonly RepeatedField<long> count_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TimeHistogram> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorProfileReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Total
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return total_;
			}
			return TotalDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			total_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTotal => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IntervalSizeUsec
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return intervalSizeUsec_;
			}
			return IntervalSizeUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			intervalSizeUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIntervalSizeUsec => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NumIntervals
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return numIntervals_;
			}
			return NumIntervalsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			numIntervals_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumIntervals => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> Count => count_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeHistogram()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeHistogram(TimeHistogram other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		total_ = other.total_;
		intervalSizeUsec_ = other.intervalSizeUsec_;
		numIntervals_ = other.numIntervals_;
		count_ = other.count_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeHistogram Clone()
	{
		return new TimeHistogram(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTotal()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIntervalSizeUsec()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumIntervals()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimeHistogram);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimeHistogram other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Total != other.Total)
		{
			return false;
		}
		if (IntervalSizeUsec != other.IntervalSizeUsec)
		{
			return false;
		}
		if (NumIntervals != other.NumIntervals)
		{
			return false;
		}
		if (!count_.Equals(other.count_))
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
		if (HasTotal)
		{
			num ^= Total.GetHashCode();
		}
		if (HasIntervalSizeUsec)
		{
			num ^= IntervalSizeUsec.GetHashCode();
		}
		if (HasNumIntervals)
		{
			num ^= NumIntervals.GetHashCode();
		}
		num ^= ((object)count_).GetHashCode();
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
		if (HasTotal)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt64(Total);
		}
		if (HasIntervalSizeUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt64(IntervalSizeUsec);
		}
		if (HasNumIntervals)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt64(NumIntervals);
		}
		count_.WriteTo(ref output, _repeated_count_codec);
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
		if (HasTotal)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Total);
		}
		if (HasIntervalSizeUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IntervalSizeUsec);
		}
		if (HasNumIntervals)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NumIntervals);
		}
		num += count_.CalculateSize(_repeated_count_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimeHistogram other)
	{
		if (other != null)
		{
			if (other.HasTotal)
			{
				Total = other.Total;
			}
			if (other.HasIntervalSizeUsec)
			{
				IntervalSizeUsec = other.IntervalSizeUsec;
			}
			if (other.HasNumIntervals)
			{
				NumIntervals = other.NumIntervals;
			}
			count_.Add((IEnumerable<long>)other.count_);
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
				Total = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 16u:
				IntervalSizeUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 24u:
				NumIntervals = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 32u:
			case 34u:
				count_.AddEntriesFrom(ref input, _repeated_count_codec);
				break;
			}
		}
	}
}
