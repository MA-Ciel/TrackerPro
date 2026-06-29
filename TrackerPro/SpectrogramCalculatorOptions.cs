using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class SpectrogramCalculatorOptions : IMessage<SpectrogramCalculatorOptions>, IMessage, IEquatable<SpectrogramCalculatorOptions>, IDeepCloneable<SpectrogramCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum OutputType
		{
			[OriginalName("SQUARED_MAGNITUDE")]
			SquaredMagnitude,
			[OriginalName("LINEAR_MAGNITUDE")]
			LinearMagnitude,
			[OriginalName("DECIBELS")]
			Decibels,
			[OriginalName("COMPLEX")]
			Complex
		}

		public enum WindowType
		{
			[OriginalName("HANN")]
			Hann = 0,
			[OriginalName("HAMMING")]
			Hamming = 1,
			[OriginalName("COSINE")]
			Cosine = 2,
			[OriginalName("SQRT_HANN")]
			SqrtHann = 4
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, SpectrogramCalculatorOptions> Ext = new Extension<CalculatorOptions, SpectrogramCalculatorOptions>(76186688, FieldCodec.ForMessage<SpectrogramCalculatorOptions>(609493506u, Parser));
	}

	private static readonly MessageParser<SpectrogramCalculatorOptions> _parser = new MessageParser<SpectrogramCalculatorOptions>((Func<SpectrogramCalculatorOptions>)(() => new SpectrogramCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FrameDurationSecondsFieldNumber = 1;

	private static readonly double FrameDurationSecondsDefaultValue = 0.0;

	private double frameDurationSeconds_;

	public const int FrameOverlapSecondsFieldNumber = 2;

	private static readonly double FrameOverlapSecondsDefaultValue = 0.0;

	private double frameOverlapSeconds_;

	public const int PadFinalPacketFieldNumber = 3;

	private static readonly bool PadFinalPacketDefaultValue = true;

	private bool padFinalPacket_;

	public const int OutputTypeFieldNumber = 4;

	private static readonly Types.OutputType OutputTypeDefaultValue = Types.OutputType.SquaredMagnitude;

	private Types.OutputType outputType_;

	public const int AllowMultichannelInputFieldNumber = 5;

	private static readonly bool AllowMultichannelInputDefaultValue = false;

	private bool allowMultichannelInput_;

	public const int WindowTypeFieldNumber = 6;

	private static readonly Types.WindowType WindowTypeDefaultValue = Types.WindowType.Hann;

	private Types.WindowType windowType_;

	public const int OutputScaleFieldNumber = 7;

	private static readonly double OutputScaleDefaultValue = 1.0;

	private double outputScale_;

	public const int UseLocalTimestampFieldNumber = 8;

	private static readonly bool UseLocalTimestampDefaultValue = false;

	private bool useLocalTimestamp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SpectrogramCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SpectrogramCalculatorReflection.Descriptor.MessageTypes[0];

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
	public Types.OutputType OutputType
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return outputType_;
			}
			return OutputTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			outputType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputType => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllowMultichannelInput
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return allowMultichannelInput_;
			}
			return AllowMultichannelInputDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			allowMultichannelInput_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAllowMultichannelInput => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.WindowType WindowType
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return windowType_;
			}
			return WindowTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			windowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWindowType => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double OutputScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return outputScale_;
			}
			return OutputScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			outputScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputScale => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseLocalTimestamp
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return useLocalTimestamp_;
			}
			return UseLocalTimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			useLocalTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseLocalTimestamp => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpectrogramCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpectrogramCalculatorOptions(SpectrogramCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		frameDurationSeconds_ = other.frameDurationSeconds_;
		frameOverlapSeconds_ = other.frameOverlapSeconds_;
		padFinalPacket_ = other.padFinalPacket_;
		outputType_ = other.outputType_;
		allowMultichannelInput_ = other.allowMultichannelInput_;
		windowType_ = other.windowType_;
		outputScale_ = other.outputScale_;
		useLocalTimestamp_ = other.useLocalTimestamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SpectrogramCalculatorOptions Clone()
	{
		return new SpectrogramCalculatorOptions(this);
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
	public void ClearPadFinalPacket()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputType()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAllowMultichannelInput()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWindowType()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputScale()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseLocalTimestamp()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SpectrogramCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SpectrogramCalculatorOptions other)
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
		if (PadFinalPacket != other.PadFinalPacket)
		{
			return false;
		}
		if (OutputType != other.OutputType)
		{
			return false;
		}
		if (AllowMultichannelInput != other.AllowMultichannelInput)
		{
			return false;
		}
		if (WindowType != other.WindowType)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(OutputScale, other.OutputScale))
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
		if (HasPadFinalPacket)
		{
			num ^= PadFinalPacket.GetHashCode();
		}
		if (HasOutputType)
		{
			num ^= OutputType.GetHashCode();
		}
		if (HasAllowMultichannelInput)
		{
			num ^= AllowMultichannelInput.GetHashCode();
		}
		if (HasWindowType)
		{
			num ^= WindowType.GetHashCode();
		}
		if (HasOutputScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(OutputScale);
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
		if (HasOutputType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteEnum((int)OutputType);
		}
		if (HasAllowMultichannelInput)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(AllowMultichannelInput);
		}
		if (HasWindowType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteEnum((int)WindowType);
		}
		if (HasOutputScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)57);
			((WriteContext)(ref output)).WriteDouble(OutputScale);
		}
		if (HasUseLocalTimestamp)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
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
		if (HasPadFinalPacket)
		{
			num += 2;
		}
		if (HasOutputType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OutputType);
		}
		if (HasAllowMultichannelInput)
		{
			num += 2;
		}
		if (HasWindowType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)WindowType);
		}
		if (HasOutputScale)
		{
			num += 9;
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
	public void MergeFrom(SpectrogramCalculatorOptions other)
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
			if (other.HasPadFinalPacket)
			{
				PadFinalPacket = other.PadFinalPacket;
			}
			if (other.HasOutputType)
			{
				OutputType = other.OutputType;
			}
			if (other.HasAllowMultichannelInput)
			{
				AllowMultichannelInput = other.AllowMultichannelInput;
			}
			if (other.HasWindowType)
			{
				WindowType = other.WindowType;
			}
			if (other.HasOutputScale)
			{
				OutputScale = other.OutputScale;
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
				OutputType = (Types.OutputType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 40u:
				AllowMultichannelInput = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				WindowType = (Types.WindowType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 57u:
				OutputScale = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 64u:
				UseLocalTimestamp = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
