using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ProfilerConfig : IMessage<ProfilerConfig>, IMessage, IEquatable<ProfilerConfig>, IDeepCloneable<ProfilerConfig>, IBufferMessage
{
	private static readonly MessageParser<ProfilerConfig> _parser = new MessageParser<ProfilerConfig>((Func<ProfilerConfig>)(() => new ProfilerConfig()));

	private UnknownFieldSet _unknownFields;

	public const int HistogramIntervalSizeUsecFieldNumber = 1;

	private long histogramIntervalSizeUsec_;

	public const int NumHistogramIntervalsFieldNumber = 2;

	private long numHistogramIntervals_;

	public const int EnableInputOutputLatencyFieldNumber = 3;

	private bool enableInputOutputLatency_;

	public const int EnableProfilerFieldNumber = 4;

	private bool enableProfiler_;

	public const int EnableStreamLatencyFieldNumber = 5;

	private bool enableStreamLatency_;

	public const int UsePacketTimestampForAddedPacketFieldNumber = 6;

	private bool usePacketTimestampForAddedPacket_;

	public const int TraceLogCapacityFieldNumber = 7;

	private long traceLogCapacity_;

	public const int TraceEventTypesDisabledFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_traceEventTypesDisabled_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> traceEventTypesDisabled_ = new RepeatedField<int>();

	public const int TraceLogPathFieldNumber = 9;

	private string traceLogPath_ = "";

	public const int TraceLogCountFieldNumber = 10;

	private int traceLogCount_;

	public const int TraceLogIntervalUsecFieldNumber = 11;

	private long traceLogIntervalUsec_;

	public const int TraceLogMarginUsecFieldNumber = 12;

	private long traceLogMarginUsec_;

	public const int TraceLogDurationEventsFieldNumber = 13;

	private bool traceLogDurationEvents_;

	public const int TraceLogIntervalCountFieldNumber = 14;

	private int traceLogIntervalCount_;

	public const int TraceLogDisabledFieldNumber = 15;

	private bool traceLogDisabled_;

	public const int TraceEnabledFieldNumber = 16;

	private bool traceEnabled_;

	public const int TraceLogInstantEventsFieldNumber = 17;

	private bool traceLogInstantEvents_;

	public const int CalculatorFilterFieldNumber = 18;

	private string calculatorFilter_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ProfilerConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HistogramIntervalSizeUsec
	{
		get
		{
			return histogramIntervalSizeUsec_;
		}
		set
		{
			histogramIntervalSizeUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NumHistogramIntervals
	{
		get
		{
			return numHistogramIntervals_;
		}
		set
		{
			numHistogramIntervals_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableInputOutputLatency
	{
		get
		{
			return enableInputOutputLatency_;
		}
		set
		{
			enableInputOutputLatency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableProfiler
	{
		get
		{
			return enableProfiler_;
		}
		set
		{
			enableProfiler_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableStreamLatency
	{
		get
		{
			return enableStreamLatency_;
		}
		set
		{
			enableStreamLatency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UsePacketTimestampForAddedPacket
	{
		get
		{
			return usePacketTimestampForAddedPacket_;
		}
		set
		{
			usePacketTimestampForAddedPacket_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TraceLogCapacity
	{
		get
		{
			return traceLogCapacity_;
		}
		set
		{
			traceLogCapacity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TraceEventTypesDisabled => traceEventTypesDisabled_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TraceLogPath
	{
		get
		{
			return traceLogPath_;
		}
		set
		{
			traceLogPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TraceLogCount
	{
		get
		{
			return traceLogCount_;
		}
		set
		{
			traceLogCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TraceLogIntervalUsec
	{
		get
		{
			return traceLogIntervalUsec_;
		}
		set
		{
			traceLogIntervalUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TraceLogMarginUsec
	{
		get
		{
			return traceLogMarginUsec_;
		}
		set
		{
			traceLogMarginUsec_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TraceLogDurationEvents
	{
		get
		{
			return traceLogDurationEvents_;
		}
		set
		{
			traceLogDurationEvents_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TraceLogIntervalCount
	{
		get
		{
			return traceLogIntervalCount_;
		}
		set
		{
			traceLogIntervalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TraceLogDisabled
	{
		get
		{
			return traceLogDisabled_;
		}
		set
		{
			traceLogDisabled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TraceEnabled
	{
		get
		{
			return traceEnabled_;
		}
		set
		{
			traceEnabled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TraceLogInstantEvents
	{
		get
		{
			return traceLogInstantEvents_;
		}
		set
		{
			traceLogInstantEvents_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CalculatorFilter
	{
		get
		{
			return calculatorFilter_;
		}
		set
		{
			calculatorFilter_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProfilerConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProfilerConfig(ProfilerConfig other)
		: this()
	{
		histogramIntervalSizeUsec_ = other.histogramIntervalSizeUsec_;
		numHistogramIntervals_ = other.numHistogramIntervals_;
		enableInputOutputLatency_ = other.enableInputOutputLatency_;
		enableProfiler_ = other.enableProfiler_;
		enableStreamLatency_ = other.enableStreamLatency_;
		usePacketTimestampForAddedPacket_ = other.usePacketTimestampForAddedPacket_;
		traceLogCapacity_ = other.traceLogCapacity_;
		traceEventTypesDisabled_ = other.traceEventTypesDisabled_.Clone();
		traceLogPath_ = other.traceLogPath_;
		traceLogCount_ = other.traceLogCount_;
		traceLogIntervalUsec_ = other.traceLogIntervalUsec_;
		traceLogMarginUsec_ = other.traceLogMarginUsec_;
		traceLogDurationEvents_ = other.traceLogDurationEvents_;
		traceLogIntervalCount_ = other.traceLogIntervalCount_;
		traceLogDisabled_ = other.traceLogDisabled_;
		traceEnabled_ = other.traceEnabled_;
		traceLogInstantEvents_ = other.traceLogInstantEvents_;
		calculatorFilter_ = other.calculatorFilter_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProfilerConfig Clone()
	{
		return new ProfilerConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ProfilerConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ProfilerConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HistogramIntervalSizeUsec != other.HistogramIntervalSizeUsec)
		{
			return false;
		}
		if (NumHistogramIntervals != other.NumHistogramIntervals)
		{
			return false;
		}
		if (EnableInputOutputLatency != other.EnableInputOutputLatency)
		{
			return false;
		}
		if (EnableProfiler != other.EnableProfiler)
		{
			return false;
		}
		if (EnableStreamLatency != other.EnableStreamLatency)
		{
			return false;
		}
		if (UsePacketTimestampForAddedPacket != other.UsePacketTimestampForAddedPacket)
		{
			return false;
		}
		if (TraceLogCapacity != other.TraceLogCapacity)
		{
			return false;
		}
		if (!traceEventTypesDisabled_.Equals(other.traceEventTypesDisabled_))
		{
			return false;
		}
		if (TraceLogPath != other.TraceLogPath)
		{
			return false;
		}
		if (TraceLogCount != other.TraceLogCount)
		{
			return false;
		}
		if (TraceLogIntervalUsec != other.TraceLogIntervalUsec)
		{
			return false;
		}
		if (TraceLogMarginUsec != other.TraceLogMarginUsec)
		{
			return false;
		}
		if (TraceLogDurationEvents != other.TraceLogDurationEvents)
		{
			return false;
		}
		if (TraceLogIntervalCount != other.TraceLogIntervalCount)
		{
			return false;
		}
		if (TraceLogDisabled != other.TraceLogDisabled)
		{
			return false;
		}
		if (TraceEnabled != other.TraceEnabled)
		{
			return false;
		}
		if (TraceLogInstantEvents != other.TraceLogInstantEvents)
		{
			return false;
		}
		if (CalculatorFilter != other.CalculatorFilter)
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
		if (HistogramIntervalSizeUsec != 0L)
		{
			num ^= HistogramIntervalSizeUsec.GetHashCode();
		}
		if (NumHistogramIntervals != 0L)
		{
			num ^= NumHistogramIntervals.GetHashCode();
		}
		if (EnableInputOutputLatency)
		{
			num ^= EnableInputOutputLatency.GetHashCode();
		}
		if (EnableProfiler)
		{
			num ^= EnableProfiler.GetHashCode();
		}
		if (EnableStreamLatency)
		{
			num ^= EnableStreamLatency.GetHashCode();
		}
		if (UsePacketTimestampForAddedPacket)
		{
			num ^= UsePacketTimestampForAddedPacket.GetHashCode();
		}
		if (TraceLogCapacity != 0L)
		{
			num ^= TraceLogCapacity.GetHashCode();
		}
		num ^= ((object)traceEventTypesDisabled_).GetHashCode();
		if (TraceLogPath.Length != 0)
		{
			num ^= TraceLogPath.GetHashCode();
		}
		if (TraceLogCount != 0)
		{
			num ^= TraceLogCount.GetHashCode();
		}
		if (TraceLogIntervalUsec != 0L)
		{
			num ^= TraceLogIntervalUsec.GetHashCode();
		}
		if (TraceLogMarginUsec != 0L)
		{
			num ^= TraceLogMarginUsec.GetHashCode();
		}
		if (TraceLogDurationEvents)
		{
			num ^= TraceLogDurationEvents.GetHashCode();
		}
		if (TraceLogIntervalCount != 0)
		{
			num ^= TraceLogIntervalCount.GetHashCode();
		}
		if (TraceLogDisabled)
		{
			num ^= TraceLogDisabled.GetHashCode();
		}
		if (TraceEnabled)
		{
			num ^= TraceEnabled.GetHashCode();
		}
		if (TraceLogInstantEvents)
		{
			num ^= TraceLogInstantEvents.GetHashCode();
		}
		if (CalculatorFilter.Length != 0)
		{
			num ^= CalculatorFilter.GetHashCode();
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
		if (HistogramIntervalSizeUsec != 0L)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt64(HistogramIntervalSizeUsec);
		}
		if (NumHistogramIntervals != 0L)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt64(NumHistogramIntervals);
		}
		if (EnableInputOutputLatency)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(EnableInputOutputLatency);
		}
		if (EnableProfiler)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(EnableProfiler);
		}
		if (EnableStreamLatency)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(EnableStreamLatency);
		}
		if (UsePacketTimestampForAddedPacket)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(UsePacketTimestampForAddedPacket);
		}
		if (TraceLogCapacity != 0L)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteInt64(TraceLogCapacity);
		}
		traceEventTypesDisabled_.WriteTo(ref output, _repeated_traceEventTypesDisabled_codec);
		if (TraceLogPath.Length != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)74);
			((WriteContext)(ref output)).WriteString(TraceLogPath);
		}
		if (TraceLogCount != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteInt32(TraceLogCount);
		}
		if (TraceLogIntervalUsec != 0L)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt64(TraceLogIntervalUsec);
		}
		if (TraceLogMarginUsec != 0L)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteInt64(TraceLogMarginUsec);
		}
		if (TraceLogDurationEvents)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)104);
			((WriteContext)(ref output)).WriteBool(TraceLogDurationEvents);
		}
		if (TraceLogIntervalCount != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)112);
			((WriteContext)(ref output)).WriteInt32(TraceLogIntervalCount);
		}
		if (TraceLogDisabled)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)120);
			((WriteContext)(ref output)).WriteBool(TraceLogDisabled);
		}
		if (TraceEnabled)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)1);
			((WriteContext)(ref output)).WriteBool(TraceEnabled);
		}
		if (TraceLogInstantEvents)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)1);
			((WriteContext)(ref output)).WriteBool(TraceLogInstantEvents);
		}
		if (CalculatorFilter.Length != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)146, (byte)1);
			((WriteContext)(ref output)).WriteString(CalculatorFilter);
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
		if (HistogramIntervalSizeUsec != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HistogramIntervalSizeUsec);
		}
		if (NumHistogramIntervals != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NumHistogramIntervals);
		}
		if (EnableInputOutputLatency)
		{
			num += 2;
		}
		if (EnableProfiler)
		{
			num += 2;
		}
		if (EnableStreamLatency)
		{
			num += 2;
		}
		if (UsePacketTimestampForAddedPacket)
		{
			num += 2;
		}
		if (TraceLogCapacity != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TraceLogCapacity);
		}
		num += traceEventTypesDisabled_.CalculateSize(_repeated_traceEventTypesDisabled_codec);
		if (TraceLogPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TraceLogPath);
		}
		if (TraceLogCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TraceLogCount);
		}
		if (TraceLogIntervalUsec != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TraceLogIntervalUsec);
		}
		if (TraceLogMarginUsec != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TraceLogMarginUsec);
		}
		if (TraceLogDurationEvents)
		{
			num += 2;
		}
		if (TraceLogIntervalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TraceLogIntervalCount);
		}
		if (TraceLogDisabled)
		{
			num += 2;
		}
		if (TraceEnabled)
		{
			num += 3;
		}
		if (TraceLogInstantEvents)
		{
			num += 3;
		}
		if (CalculatorFilter.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CalculatorFilter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ProfilerConfig other)
	{
		if (other != null)
		{
			if (other.HistogramIntervalSizeUsec != 0L)
			{
				HistogramIntervalSizeUsec = other.HistogramIntervalSizeUsec;
			}
			if (other.NumHistogramIntervals != 0L)
			{
				NumHistogramIntervals = other.NumHistogramIntervals;
			}
			if (other.EnableInputOutputLatency)
			{
				EnableInputOutputLatency = other.EnableInputOutputLatency;
			}
			if (other.EnableProfiler)
			{
				EnableProfiler = other.EnableProfiler;
			}
			if (other.EnableStreamLatency)
			{
				EnableStreamLatency = other.EnableStreamLatency;
			}
			if (other.UsePacketTimestampForAddedPacket)
			{
				UsePacketTimestampForAddedPacket = other.UsePacketTimestampForAddedPacket;
			}
			if (other.TraceLogCapacity != 0L)
			{
				TraceLogCapacity = other.TraceLogCapacity;
			}
			traceEventTypesDisabled_.Add((IEnumerable<int>)other.traceEventTypesDisabled_);
			if (other.TraceLogPath.Length != 0)
			{
				TraceLogPath = other.TraceLogPath;
			}
			if (other.TraceLogCount != 0)
			{
				TraceLogCount = other.TraceLogCount;
			}
			if (other.TraceLogIntervalUsec != 0L)
			{
				TraceLogIntervalUsec = other.TraceLogIntervalUsec;
			}
			if (other.TraceLogMarginUsec != 0L)
			{
				TraceLogMarginUsec = other.TraceLogMarginUsec;
			}
			if (other.TraceLogDurationEvents)
			{
				TraceLogDurationEvents = other.TraceLogDurationEvents;
			}
			if (other.TraceLogIntervalCount != 0)
			{
				TraceLogIntervalCount = other.TraceLogIntervalCount;
			}
			if (other.TraceLogDisabled)
			{
				TraceLogDisabled = other.TraceLogDisabled;
			}
			if (other.TraceEnabled)
			{
				TraceEnabled = other.TraceEnabled;
			}
			if (other.TraceLogInstantEvents)
			{
				TraceLogInstantEvents = other.TraceLogInstantEvents;
			}
			if (other.CalculatorFilter.Length != 0)
			{
				CalculatorFilter = other.CalculatorFilter;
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
			case 8u:
				HistogramIntervalSizeUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 16u:
				NumHistogramIntervals = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 24u:
				EnableInputOutputLatency = ((ParseContext)(ref input)).ReadBool();
				break;
			case 32u:
				EnableProfiler = ((ParseContext)(ref input)).ReadBool();
				break;
			case 40u:
				EnableStreamLatency = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				UsePacketTimestampForAddedPacket = ((ParseContext)(ref input)).ReadBool();
				break;
			case 56u:
				TraceLogCapacity = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 64u:
			case 66u:
				traceEventTypesDisabled_.AddEntriesFrom(ref input, _repeated_traceEventTypesDisabled_codec);
				break;
			case 74u:
				TraceLogPath = ((ParseContext)(ref input)).ReadString();
				break;
			case 80u:
				TraceLogCount = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 88u:
				TraceLogIntervalUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 96u:
				TraceLogMarginUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 104u:
				TraceLogDurationEvents = ((ParseContext)(ref input)).ReadBool();
				break;
			case 112u:
				TraceLogIntervalCount = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 120u:
				TraceLogDisabled = ((ParseContext)(ref input)).ReadBool();
				break;
			case 128u:
				TraceEnabled = ((ParseContext)(ref input)).ReadBool();
				break;
			case 136u:
				TraceLogInstantEvents = ((ParseContext)(ref input)).ReadBool();
				break;
			case 146u:
				CalculatorFilter = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
