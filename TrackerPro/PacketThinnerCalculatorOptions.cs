using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PacketThinnerCalculatorOptions : IMessage<PacketThinnerCalculatorOptions>, IMessage, IEquatable<PacketThinnerCalculatorOptions>, IDeepCloneable<PacketThinnerCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum ThinnerType
		{
			[OriginalName("ASYNC")]
			Async = 1,
			[OriginalName("SYNC")]
			Sync
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, PacketThinnerCalculatorOptions> Ext = new Extension<CalculatorOptions, PacketThinnerCalculatorOptions>(288533508, FieldCodec.ForMessage<PacketThinnerCalculatorOptions>(2308268066u, Parser));
	}

	private static readonly MessageParser<PacketThinnerCalculatorOptions> _parser = new MessageParser<PacketThinnerCalculatorOptions>((Func<PacketThinnerCalculatorOptions>)(() => new PacketThinnerCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ThinnerTypeFieldNumber = 1;

	private static readonly Types.ThinnerType ThinnerTypeDefaultValue = Types.ThinnerType.Async;

	private Types.ThinnerType thinnerType_;

	public const int PeriodFieldNumber = 2;

	private static readonly long PeriodDefaultValue = 1L;

	private long period_;

	public const int StartTimeFieldNumber = 3;

	private static readonly long StartTimeDefaultValue = 0L;

	private long startTime_;

	public const int EndTimeFieldNumber = 4;

	private static readonly long EndTimeDefaultValue = 0L;

	private long endTime_;

	public const int SyncOutputTimestampsFieldNumber = 5;

	private static readonly bool SyncOutputTimestampsDefaultValue = true;

	private bool syncOutputTimestamps_;

	public const int UpdateFrameRateFieldNumber = 6;

	private static readonly bool UpdateFrameRateDefaultValue = false;

	private bool updateFrameRate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketThinnerCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PacketThinnerCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ThinnerType ThinnerType
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return thinnerType_;
			}
			return ThinnerTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			thinnerType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasThinnerType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Period
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return period_;
			}
			return PeriodDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			period_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPeriod => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long StartTime
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return startTime_;
			}
			return StartTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStartTime => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return endTime_;
			}
			return EndTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEndTime => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SyncOutputTimestamps
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return syncOutputTimestamps_;
			}
			return SyncOutputTimestampsDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			syncOutputTimestamps_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSyncOutputTimestamps => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UpdateFrameRate
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return updateFrameRate_;
			}
			return UpdateFrameRateDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			updateFrameRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUpdateFrameRate => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketThinnerCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketThinnerCalculatorOptions(PacketThinnerCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		thinnerType_ = other.thinnerType_;
		period_ = other.period_;
		startTime_ = other.startTime_;
		endTime_ = other.endTime_;
		syncOutputTimestamps_ = other.syncOutputTimestamps_;
		updateFrameRate_ = other.updateFrameRate_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketThinnerCalculatorOptions Clone()
	{
		return new PacketThinnerCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThinnerType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPeriod()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStartTime()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEndTime()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSyncOutputTimestamps()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUpdateFrameRate()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketThinnerCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketThinnerCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ThinnerType != other.ThinnerType)
		{
			return false;
		}
		if (Period != other.Period)
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (SyncOutputTimestamps != other.SyncOutputTimestamps)
		{
			return false;
		}
		if (UpdateFrameRate != other.UpdateFrameRate)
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
		if (HasThinnerType)
		{
			num ^= ThinnerType.GetHashCode();
		}
		if (HasPeriod)
		{
			num ^= Period.GetHashCode();
		}
		if (HasStartTime)
		{
			num ^= StartTime.GetHashCode();
		}
		if (HasEndTime)
		{
			num ^= EndTime.GetHashCode();
		}
		if (HasSyncOutputTimestamps)
		{
			num ^= SyncOutputTimestamps.GetHashCode();
		}
		if (HasUpdateFrameRate)
		{
			num ^= UpdateFrameRate.GetHashCode();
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
		if (HasThinnerType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)ThinnerType);
		}
		if (HasPeriod)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt64(Period);
		}
		if (HasStartTime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt64(StartTime);
		}
		if (HasEndTime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt64(EndTime);
		}
		if (HasSyncOutputTimestamps)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(SyncOutputTimestamps);
		}
		if (HasUpdateFrameRate)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(UpdateFrameRate);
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
		if (HasThinnerType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ThinnerType);
		}
		if (HasPeriod)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Period);
		}
		if (HasStartTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (HasEndTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (HasSyncOutputTimestamps)
		{
			num += 2;
		}
		if (HasUpdateFrameRate)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PacketThinnerCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasThinnerType)
			{
				ThinnerType = other.ThinnerType;
			}
			if (other.HasPeriod)
			{
				Period = other.Period;
			}
			if (other.HasStartTime)
			{
				StartTime = other.StartTime;
			}
			if (other.HasEndTime)
			{
				EndTime = other.EndTime;
			}
			if (other.HasSyncOutputTimestamps)
			{
				SyncOutputTimestamps = other.SyncOutputTimestamps;
			}
			if (other.HasUpdateFrameRate)
			{
				UpdateFrameRate = other.UpdateFrameRate;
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
				ThinnerType = (Types.ThinnerType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 16u:
				Period = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 24u:
				StartTime = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 32u:
				EndTime = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 40u:
				SyncOutputTimestamps = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				UpdateFrameRate = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
