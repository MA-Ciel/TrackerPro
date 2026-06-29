using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PacketLatency : IMessage<PacketLatency>, IMessage, IEquatable<PacketLatency>, IDeepCloneable<PacketLatency>, IBufferMessage
{
	private static readonly MessageParser<PacketLatency> _parser = new MessageParser<PacketLatency>((Func<PacketLatency>)(() => new PacketLatency()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CurrentLatencyUsecFieldNumber = 8;

	private static readonly long CurrentLatencyUsecDefaultValue = 0L;

	private long currentLatencyUsec_;

	public const int CountsFieldNumber = 9;

	private static readonly FieldCodec<long> _repeated_counts_codec = FieldCodec.ForInt64(72u);

	private readonly RepeatedField<long> counts_ = new RepeatedField<long>();

	public const int NumIntervalsFieldNumber = 10;

	private static readonly long NumIntervalsDefaultValue = 10L;

	private long numIntervals_;

	public const int IntervalSizeUsecFieldNumber = 11;

	private static readonly long IntervalSizeUsecDefaultValue = 10000L;

	private long intervalSizeUsec_;

	public const int AvgLatencyUsecFieldNumber = 2;

	private static readonly long AvgLatencyUsecDefaultValue = 0L;

	private long avgLatencyUsec_;

	public const int LabelFieldNumber = 7;

	private static readonly string LabelDefaultValue = "";

	private string label_;

	public const int SumLatencyUsecFieldNumber = 12;

	private static readonly long SumLatencyUsecDefaultValue = 0L;

	private long sumLatencyUsec_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketLatency> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LatencyReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurrentLatencyUsec
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return currentLatencyUsec_;
			}
			return CurrentLatencyUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			currentLatencyUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCurrentLatencyUsec => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> Counts => counts_;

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
	public long IntervalSizeUsec
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return intervalSizeUsec_;
			}
			return IntervalSizeUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			intervalSizeUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIntervalSizeUsec => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AvgLatencyUsec
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return avgLatencyUsec_;
			}
			return AvgLatencyUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			avgLatencyUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAvgLatencyUsec => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Label
	{
		get
		{
			return label_ ?? LabelDefaultValue;
		}
		set
		{
			label_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLabel => label_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SumLatencyUsec
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return sumLatencyUsec_;
			}
			return SumLatencyUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			sumLatencyUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSumLatencyUsec => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketLatency()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketLatency(PacketLatency other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		currentLatencyUsec_ = other.currentLatencyUsec_;
		counts_ = other.counts_.Clone();
		numIntervals_ = other.numIntervals_;
		intervalSizeUsec_ = other.intervalSizeUsec_;
		avgLatencyUsec_ = other.avgLatencyUsec_;
		label_ = other.label_;
		sumLatencyUsec_ = other.sumLatencyUsec_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketLatency Clone()
	{
		return new PacketLatency(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCurrentLatencyUsec()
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
	public void ClearIntervalSizeUsec()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAvgLatencyUsec()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabel()
	{
		label_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSumLatencyUsec()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketLatency);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketLatency other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurrentLatencyUsec != other.CurrentLatencyUsec)
		{
			return false;
		}
		if (!counts_.Equals(other.counts_))
		{
			return false;
		}
		if (NumIntervals != other.NumIntervals)
		{
			return false;
		}
		if (IntervalSizeUsec != other.IntervalSizeUsec)
		{
			return false;
		}
		if (AvgLatencyUsec != other.AvgLatencyUsec)
		{
			return false;
		}
		if (Label != other.Label)
		{
			return false;
		}
		if (SumLatencyUsec != other.SumLatencyUsec)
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
		if (HasCurrentLatencyUsec)
		{
			num ^= CurrentLatencyUsec.GetHashCode();
		}
		num ^= ((object)counts_).GetHashCode();
		if (HasNumIntervals)
		{
			num ^= NumIntervals.GetHashCode();
		}
		if (HasIntervalSizeUsec)
		{
			num ^= IntervalSizeUsec.GetHashCode();
		}
		if (HasAvgLatencyUsec)
		{
			num ^= AvgLatencyUsec.GetHashCode();
		}
		if (HasLabel)
		{
			num ^= Label.GetHashCode();
		}
		if (HasSumLatencyUsec)
		{
			num ^= SumLatencyUsec.GetHashCode();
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
		if (HasAvgLatencyUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt64(AvgLatencyUsec);
		}
		if (HasLabel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)58);
			((WriteContext)(ref output)).WriteString(Label);
		}
		if (HasCurrentLatencyUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteInt64(CurrentLatencyUsec);
		}
		counts_.WriteTo(ref output, _repeated_counts_codec);
		if (HasNumIntervals)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteInt64(NumIntervals);
		}
		if (HasIntervalSizeUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt64(IntervalSizeUsec);
		}
		if (HasSumLatencyUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteInt64(SumLatencyUsec);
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
		if (HasCurrentLatencyUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurrentLatencyUsec);
		}
		num += counts_.CalculateSize(_repeated_counts_codec);
		if (HasNumIntervals)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NumIntervals);
		}
		if (HasIntervalSizeUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IntervalSizeUsec);
		}
		if (HasAvgLatencyUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AvgLatencyUsec);
		}
		if (HasLabel)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Label);
		}
		if (HasSumLatencyUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SumLatencyUsec);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PacketLatency other)
	{
		if (other != null)
		{
			if (other.HasCurrentLatencyUsec)
			{
				CurrentLatencyUsec = other.CurrentLatencyUsec;
			}
			counts_.Add((IEnumerable<long>)other.counts_);
			if (other.HasNumIntervals)
			{
				NumIntervals = other.NumIntervals;
			}
			if (other.HasIntervalSizeUsec)
			{
				IntervalSizeUsec = other.IntervalSizeUsec;
			}
			if (other.HasAvgLatencyUsec)
			{
				AvgLatencyUsec = other.AvgLatencyUsec;
			}
			if (other.HasLabel)
			{
				Label = other.Label;
			}
			if (other.HasSumLatencyUsec)
			{
				SumLatencyUsec = other.SumLatencyUsec;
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
			case 16u:
				AvgLatencyUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 58u:
				Label = ((ParseContext)(ref input)).ReadString();
				break;
			case 64u:
				CurrentLatencyUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 72u:
			case 74u:
				counts_.AddEntriesFrom(ref input, _repeated_counts_codec);
				break;
			case 80u:
				NumIntervals = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 88u:
				IntervalSizeUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 96u:
				SumLatencyUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			}
		}
	}
}
