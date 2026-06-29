using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PacketResamplerCalculatorOptions : IMessage<PacketResamplerCalculatorOptions>, IMessage, IEquatable<PacketResamplerCalculatorOptions>, IDeepCloneable<PacketResamplerCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum OutputHeader
		{
			[OriginalName("NONE")]
			None,
			[OriginalName("PASS_HEADER")]
			PassHeader,
			[OriginalName("UPDATE_VIDEO_HEADER")]
			UpdateVideoHeader
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, PacketResamplerCalculatorOptions> Ext = new Extension<CalculatorOptions, PacketResamplerCalculatorOptions>(95743844, FieldCodec.ForMessage<PacketResamplerCalculatorOptions>(765950754u, Parser));
	}

	private static readonly MessageParser<PacketResamplerCalculatorOptions> _parser = new MessageParser<PacketResamplerCalculatorOptions>((Func<PacketResamplerCalculatorOptions>)(() => new PacketResamplerCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FrameRateFieldNumber = 1;

	private static readonly double FrameRateDefaultValue = -1.0;

	private double frameRate_;

	public const int OutputHeaderFieldNumber = 2;

	private static readonly Types.OutputHeader OutputHeaderDefaultValue = Types.OutputHeader.None;

	private Types.OutputHeader outputHeader_;

	public const int FlushLastPacketFieldNumber = 3;

	private static readonly bool FlushLastPacketDefaultValue = true;

	private bool flushLastPacket_;

	public const int JitterFieldNumber = 4;

	private static readonly double JitterDefaultValue = 0.0;

	private double jitter_;

	public const int JitterWithReflectionFieldNumber = 9;

	private static readonly bool JitterWithReflectionDefaultValue = false;

	private bool jitterWithReflection_;

	public const int ReproducibleSamplingFieldNumber = 10;

	private static readonly bool ReproducibleSamplingDefaultValue = false;

	private bool reproducibleSampling_;

	public const int BaseTimestampFieldNumber = 5;

	private static readonly long BaseTimestampDefaultValue = 0L;

	private long baseTimestamp_;

	public const int StartTimeFieldNumber = 6;

	private static readonly long StartTimeDefaultValue = 0L;

	private long startTime_;

	public const int EndTimeFieldNumber = 7;

	private static readonly long EndTimeDefaultValue = 0L;

	private long endTime_;

	public const int RoundLimitsFieldNumber = 8;

	private static readonly bool RoundLimitsDefaultValue = false;

	private bool roundLimits_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketResamplerCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PacketResamplerCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double FrameRate
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return frameRate_;
			}
			return FrameRateDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			frameRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameRate => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.OutputHeader OutputHeader
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return outputHeader_;
			}
			return OutputHeaderDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			outputHeader_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputHeader => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlushLastPacket
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return flushLastPacket_;
			}
			return FlushLastPacketDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			flushLastPacket_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlushLastPacket => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double Jitter
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return jitter_;
			}
			return JitterDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			jitter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJitter => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JitterWithReflection
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return jitterWithReflection_;
			}
			return JitterWithReflectionDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			jitterWithReflection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJitterWithReflection => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReproducibleSampling
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return reproducibleSampling_;
			}
			return ReproducibleSamplingDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			reproducibleSampling_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReproducibleSampling => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BaseTimestamp
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return baseTimestamp_;
			}
			return BaseTimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			baseTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBaseTimestamp => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long StartTime
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return startTime_;
			}
			return StartTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStartTime => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return endTime_;
			}
			return EndTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEndTime => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RoundLimits
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return roundLimits_;
			}
			return RoundLimitsDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			roundLimits_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRoundLimits => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketResamplerCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketResamplerCalculatorOptions(PacketResamplerCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		frameRate_ = other.frameRate_;
		outputHeader_ = other.outputHeader_;
		flushLastPacket_ = other.flushLastPacket_;
		jitter_ = other.jitter_;
		jitterWithReflection_ = other.jitterWithReflection_;
		reproducibleSampling_ = other.reproducibleSampling_;
		baseTimestamp_ = other.baseTimestamp_;
		startTime_ = other.startTime_;
		endTime_ = other.endTime_;
		roundLimits_ = other.roundLimits_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketResamplerCalculatorOptions Clone()
	{
		return new PacketResamplerCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameRate()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputHeader()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlushLastPacket()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJitter()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJitterWithReflection()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReproducibleSampling()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBaseTimestamp()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStartTime()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEndTime()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRoundLimits()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketResamplerCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketResamplerCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FrameRate, other.FrameRate))
		{
			return false;
		}
		if (OutputHeader != other.OutputHeader)
		{
			return false;
		}
		if (FlushLastPacket != other.FlushLastPacket)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Jitter, other.Jitter))
		{
			return false;
		}
		if (JitterWithReflection != other.JitterWithReflection)
		{
			return false;
		}
		if (ReproducibleSampling != other.ReproducibleSampling)
		{
			return false;
		}
		if (BaseTimestamp != other.BaseTimestamp)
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
		if (RoundLimits != other.RoundLimits)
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
		if (HasFrameRate)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FrameRate);
		}
		if (HasOutputHeader)
		{
			num ^= OutputHeader.GetHashCode();
		}
		if (HasFlushLastPacket)
		{
			num ^= FlushLastPacket.GetHashCode();
		}
		if (HasJitter)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Jitter);
		}
		if (HasJitterWithReflection)
		{
			num ^= JitterWithReflection.GetHashCode();
		}
		if (HasReproducibleSampling)
		{
			num ^= ReproducibleSampling.GetHashCode();
		}
		if (HasBaseTimestamp)
		{
			num ^= BaseTimestamp.GetHashCode();
		}
		if (HasStartTime)
		{
			num ^= StartTime.GetHashCode();
		}
		if (HasEndTime)
		{
			num ^= EndTime.GetHashCode();
		}
		if (HasRoundLimits)
		{
			num ^= RoundLimits.GetHashCode();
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
		if (HasFrameRate)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)9);
			((WriteContext)(ref output)).WriteDouble(FrameRate);
		}
		if (HasOutputHeader)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteEnum((int)OutputHeader);
		}
		if (HasFlushLastPacket)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(FlushLastPacket);
		}
		if (HasJitter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)33);
			((WriteContext)(ref output)).WriteDouble(Jitter);
		}
		if (HasBaseTimestamp)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt64(BaseTimestamp);
		}
		if (HasStartTime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteInt64(StartTime);
		}
		if (HasEndTime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteInt64(EndTime);
		}
		if (HasRoundLimits)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteBool(RoundLimits);
		}
		if (HasJitterWithReflection)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteBool(JitterWithReflection);
		}
		if (HasReproducibleSampling)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteBool(ReproducibleSampling);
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
		if (HasFrameRate)
		{
			num += 9;
		}
		if (HasOutputHeader)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OutputHeader);
		}
		if (HasFlushLastPacket)
		{
			num += 2;
		}
		if (HasJitter)
		{
			num += 9;
		}
		if (HasJitterWithReflection)
		{
			num += 2;
		}
		if (HasReproducibleSampling)
		{
			num += 2;
		}
		if (HasBaseTimestamp)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BaseTimestamp);
		}
		if (HasStartTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (HasEndTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (HasRoundLimits)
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
	public void MergeFrom(PacketResamplerCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasFrameRate)
			{
				FrameRate = other.FrameRate;
			}
			if (other.HasOutputHeader)
			{
				OutputHeader = other.OutputHeader;
			}
			if (other.HasFlushLastPacket)
			{
				FlushLastPacket = other.FlushLastPacket;
			}
			if (other.HasJitter)
			{
				Jitter = other.Jitter;
			}
			if (other.HasJitterWithReflection)
			{
				JitterWithReflection = other.JitterWithReflection;
			}
			if (other.HasReproducibleSampling)
			{
				ReproducibleSampling = other.ReproducibleSampling;
			}
			if (other.HasBaseTimestamp)
			{
				BaseTimestamp = other.BaseTimestamp;
			}
			if (other.HasStartTime)
			{
				StartTime = other.StartTime;
			}
			if (other.HasEndTime)
			{
				EndTime = other.EndTime;
			}
			if (other.HasRoundLimits)
			{
				RoundLimits = other.RoundLimits;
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
			case 9u:
				FrameRate = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 16u:
				OutputHeader = (Types.OutputHeader)((ParseContext)(ref input)).ReadEnum();
				break;
			case 24u:
				FlushLastPacket = ((ParseContext)(ref input)).ReadBool();
				break;
			case 33u:
				Jitter = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 40u:
				BaseTimestamp = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 48u:
				StartTime = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 56u:
				EndTime = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 64u:
				RoundLimits = ((ParseContext)(ref input)).ReadBool();
				break;
			case 72u:
				JitterWithReflection = ((ParseContext)(ref input)).ReadBool();
				break;
			case 80u:
				ReproducibleSampling = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
