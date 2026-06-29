using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PacketLatencyCalculatorOptions : IMessage<PacketLatencyCalculatorOptions>, IMessage, IEquatable<PacketLatencyCalculatorOptions>, IDeepCloneable<PacketLatencyCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, PacketLatencyCalculatorOptions> Ext = new Extension<CalculatorOptions, PacketLatencyCalculatorOptions>(172681421, FieldCodec.ForMessage<PacketLatencyCalculatorOptions>(1381451370u, Parser));
	}

	private static readonly MessageParser<PacketLatencyCalculatorOptions> _parser = new MessageParser<PacketLatencyCalculatorOptions>((Func<PacketLatencyCalculatorOptions>)(() => new PacketLatencyCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NumIntervalsFieldNumber = 1;

	private static readonly long NumIntervalsDefaultValue = 10L;

	private long numIntervals_;

	public const int IntervalSizeUsecFieldNumber = 2;

	private static readonly long IntervalSizeUsecDefaultValue = 10000L;

	private long intervalSizeUsec_;

	public const int ResetDurationUsecFieldNumber = 3;

	private static readonly long ResetDurationUsecDefaultValue = -1L;

	private long resetDurationUsec_;

	public const int PacketLabelsFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_packetLabels_codec = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> packetLabels_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketLatencyCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PacketLatencyCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NumIntervals
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numIntervals_;
			}
			return NumIntervalsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numIntervals_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumIntervals => (_hasBits0 & 1) != 0;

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
	public long ResetDurationUsec
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return resetDurationUsec_;
			}
			return ResetDurationUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			resetDurationUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasResetDurationUsec => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> PacketLabels => packetLabels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketLatencyCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketLatencyCalculatorOptions(PacketLatencyCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		numIntervals_ = other.numIntervals_;
		intervalSizeUsec_ = other.intervalSizeUsec_;
		resetDurationUsec_ = other.resetDurationUsec_;
		packetLabels_ = other.packetLabels_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketLatencyCalculatorOptions Clone()
	{
		return new PacketLatencyCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumIntervals()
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
	public void ClearResetDurationUsec()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketLatencyCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketLatencyCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NumIntervals != other.NumIntervals)
		{
			return false;
		}
		if (IntervalSizeUsec != other.IntervalSizeUsec)
		{
			return false;
		}
		if (ResetDurationUsec != other.ResetDurationUsec)
		{
			return false;
		}
		if (!packetLabels_.Equals(other.packetLabels_))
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
		if (HasNumIntervals)
		{
			num ^= NumIntervals.GetHashCode();
		}
		if (HasIntervalSizeUsec)
		{
			num ^= IntervalSizeUsec.GetHashCode();
		}
		if (HasResetDurationUsec)
		{
			num ^= ResetDurationUsec.GetHashCode();
		}
		num ^= ((object)packetLabels_).GetHashCode();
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
		if (HasNumIntervals)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt64(NumIntervals);
		}
		if (HasIntervalSizeUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt64(IntervalSizeUsec);
		}
		if (HasResetDurationUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt64(ResetDurationUsec);
		}
		packetLabels_.WriteTo(ref output, _repeated_packetLabels_codec);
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
		if (HasNumIntervals)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NumIntervals);
		}
		if (HasIntervalSizeUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IntervalSizeUsec);
		}
		if (HasResetDurationUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ResetDurationUsec);
		}
		num += packetLabels_.CalculateSize(_repeated_packetLabels_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PacketLatencyCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasNumIntervals)
			{
				NumIntervals = other.NumIntervals;
			}
			if (other.HasIntervalSizeUsec)
			{
				IntervalSizeUsec = other.IntervalSizeUsec;
			}
			if (other.HasResetDurationUsec)
			{
				ResetDurationUsec = other.ResetDurationUsec;
			}
			packetLabels_.Add((IEnumerable<string>)other.packetLabels_);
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
				NumIntervals = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 16u:
				IntervalSizeUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 24u:
				ResetDurationUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 34u:
				packetLabels_.AddEntriesFrom(ref input, _repeated_packetLabels_codec);
				break;
			}
		}
	}
}
