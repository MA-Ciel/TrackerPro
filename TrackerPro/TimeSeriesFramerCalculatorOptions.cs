using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TimeSeriesFramerCalculatorOptions : IMessage<TimeSeriesFramerCalculatorOptions>, IMessage, IEquatable<TimeSeriesFramerCalculatorOptions>, IDeepCloneable<TimeSeriesFramerCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum WindowFunction
		{
			[OriginalName("NONE")]
			None,
			[OriginalName("HAMMING")]
			Hamming,
			[OriginalName("HANN")]
			Hann
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TimeSeriesFramerCalculatorOptions> Ext = new Extension<CalculatorOptions, TimeSeriesFramerCalculatorOptions>(50631621, FieldCodec.ForMessage<TimeSeriesFramerCalculatorOptions>(405052970u, Parser));
	}

	private static readonly MessageParser<TimeSeriesFramerCalculatorOptions> _parser = new MessageParser<TimeSeriesFramerCalculatorOptions>((Func<TimeSeriesFramerCalculatorOptions>)(() => new TimeSeriesFramerCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FrameDurationSecondsFieldNumber = 1;

	private static readonly double FrameDurationSecondsDefaultValue = 0.0;

	private double frameDurationSeconds_;

	public const int FrameOverlapSecondsFieldNumber = 2;

	private static readonly double FrameOverlapSecondsDefaultValue = 0.0;

	private double frameOverlapSeconds_;

	public const int EmulateFractionalFrameOverlapFieldNumber = 5;

	private static readonly bool EmulateFractionalFrameOverlapDefaultValue = false;

	private bool emulateFractionalFrameOverlap_;

	public const int PadFinalPacketFieldNumber = 3;

	private static readonly bool PadFinalPacketDefaultValue = true;

	private bool padFinalPacket_;

	public const int WindowFunctionFieldNumber = 4;

	private static readonly Types.WindowFunction WindowFunctionDefaultValue = Types.WindowFunction.None;

	private Types.WindowFunction windowFunction_;

	public const int UseLocalTimestampFieldNumber = 6;

	private static readonly bool UseLocalTimestampDefaultValue = false;

	private bool useLocalTimestamp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TimeSeriesFramerCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TimeSeriesFramerCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double FrameDurationSeconds
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return frameDurationSeconds_;
			}
			return FrameDurationSecondsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			frameDurationSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameDurationSeconds => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double FrameOverlapSeconds
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return frameOverlapSeconds_;
			}
			return FrameOverlapSecondsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			frameOverlapSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameOverlapSeconds => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EmulateFractionalFrameOverlap
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return emulateFractionalFrameOverlap_;
			}
			return EmulateFractionalFrameOverlapDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			emulateFractionalFrameOverlap_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEmulateFractionalFrameOverlap => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PadFinalPacket
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return padFinalPacket_;
			}
			return PadFinalPacketDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			padFinalPacket_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPadFinalPacket => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.WindowFunction WindowFunction
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return windowFunction_;
			}
			return WindowFunctionDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			windowFunction_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWindowFunction => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseLocalTimestamp
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return useLocalTimestamp_;
			}
			return UseLocalTimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			useLocalTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseLocalTimestamp => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeSeriesFramerCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeSeriesFramerCalculatorOptions(TimeSeriesFramerCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		frameDurationSeconds_ = other.frameDurationSeconds_;
		frameOverlapSeconds_ = other.frameOverlapSeconds_;
		emulateFractionalFrameOverlap_ = other.emulateFractionalFrameOverlap_;
		padFinalPacket_ = other.padFinalPacket_;
		windowFunction_ = other.windowFunction_;
		useLocalTimestamp_ = other.useLocalTimestamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeSeriesFramerCalculatorOptions Clone()
	{
		return new TimeSeriesFramerCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameDurationSeconds()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameOverlapSeconds()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEmulateFractionalFrameOverlap()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPadFinalPacket()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWindowFunction()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseLocalTimestamp()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimeSeriesFramerCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimeSeriesFramerCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FrameDurationSeconds, other.FrameDurationSeconds))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FrameOverlapSeconds, other.FrameOverlapSeconds))
		{
			return false;
		}
		if (EmulateFractionalFrameOverlap != other.EmulateFractionalFrameOverlap)
		{
			return false;
		}
		if (PadFinalPacket != other.PadFinalPacket)
		{
			return false;
		}
		if (WindowFunction != other.WindowFunction)
		{
			return false;
		}
		if (UseLocalTimestamp != other.UseLocalTimestamp)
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
		if (HasFrameDurationSeconds)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FrameDurationSeconds);
		}
		if (HasFrameOverlapSeconds)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FrameOverlapSeconds);
		}
		if (HasEmulateFractionalFrameOverlap)
		{
			num ^= EmulateFractionalFrameOverlap.GetHashCode();
		}
		if (HasPadFinalPacket)
		{
			num ^= PadFinalPacket.GetHashCode();
		}
		if (HasWindowFunction)
		{
			num ^= WindowFunction.GetHashCode();
		}
		if (HasUseLocalTimestamp)
		{
			num ^= UseLocalTimestamp.GetHashCode();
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
		if (HasFrameDurationSeconds)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)9);
			((WriteContext)(ref output)).WriteDouble(FrameDurationSeconds);
		}
		if (HasFrameOverlapSeconds)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)17);
			((WriteContext)(ref output)).WriteDouble(FrameOverlapSeconds);
		}
		if (HasPadFinalPacket)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(PadFinalPacket);
		}
		if (HasWindowFunction)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteEnum((int)WindowFunction);
		}
		if (HasEmulateFractionalFrameOverlap)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(EmulateFractionalFrameOverlap);
		}
		if (HasUseLocalTimestamp)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(UseLocalTimestamp);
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
		if (HasFrameDurationSeconds)
		{
			num += 9;
		}
		if (HasFrameOverlapSeconds)
		{
			num += 9;
		}
		if (HasEmulateFractionalFrameOverlap)
		{
			num += 2;
		}
		if (HasPadFinalPacket)
		{
			num += 2;
		}
		if (HasWindowFunction)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)WindowFunction);
		}
		if (HasUseLocalTimestamp)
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
	public void MergeFrom(TimeSeriesFramerCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasFrameDurationSeconds)
			{
				FrameDurationSeconds = other.FrameDurationSeconds;
			}
			if (other.HasFrameOverlapSeconds)
			{
				FrameOverlapSeconds = other.FrameOverlapSeconds;
			}
			if (other.HasEmulateFractionalFrameOverlap)
			{
				EmulateFractionalFrameOverlap = other.EmulateFractionalFrameOverlap;
			}
			if (other.HasPadFinalPacket)
			{
				PadFinalPacket = other.PadFinalPacket;
			}
			if (other.HasWindowFunction)
			{
				WindowFunction = other.WindowFunction;
			}
			if (other.HasUseLocalTimestamp)
			{
				UseLocalTimestamp = other.UseLocalTimestamp;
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
				FrameDurationSeconds = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 17u:
				FrameOverlapSeconds = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 24u:
				PadFinalPacket = ((ParseContext)(ref input)).ReadBool();
				break;
			case 32u:
				WindowFunction = (Types.WindowFunction)((ParseContext)(ref input)).ReadEnum();
				break;
			case 40u:
				EmulateFractionalFrameOverlap = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				UseLocalTimestamp = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
