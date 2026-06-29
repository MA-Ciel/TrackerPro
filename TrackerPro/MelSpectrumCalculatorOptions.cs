using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MelSpectrumCalculatorOptions : IMessage<MelSpectrumCalculatorOptions>, IMessage, IEquatable<MelSpectrumCalculatorOptions>, IDeepCloneable<MelSpectrumCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, MelSpectrumCalculatorOptions> Ext = new Extension<CalculatorOptions, MelSpectrumCalculatorOptions>(78581812, FieldCodec.ForMessage<MelSpectrumCalculatorOptions>(628654498u, Parser));
	}

	private static readonly MessageParser<MelSpectrumCalculatorOptions> _parser = new MessageParser<MelSpectrumCalculatorOptions>((Func<MelSpectrumCalculatorOptions>)(() => new MelSpectrumCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ChannelCountFieldNumber = 1;

	private static readonly int ChannelCountDefaultValue = 20;

	private int channelCount_;

	public const int MinFrequencyHertzFieldNumber = 2;

	private static readonly float MinFrequencyHertzDefaultValue = 125f;

	private float minFrequencyHertz_;

	public const int MaxFrequencyHertzFieldNumber = 3;

	private static readonly float MaxFrequencyHertzDefaultValue = 3800f;

	private float maxFrequencyHertz_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MelSpectrumCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MfccMelCalculatorsReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChannelCount
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return channelCount_;
			}
			return ChannelCountDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			channelCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChannelCount => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinFrequencyHertz
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return minFrequencyHertz_;
			}
			return MinFrequencyHertzDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			minFrequencyHertz_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinFrequencyHertz => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxFrequencyHertz
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return maxFrequencyHertz_;
			}
			return MaxFrequencyHertzDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			maxFrequencyHertz_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxFrequencyHertz => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MelSpectrumCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MelSpectrumCalculatorOptions(MelSpectrumCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		channelCount_ = other.channelCount_;
		minFrequencyHertz_ = other.minFrequencyHertz_;
		maxFrequencyHertz_ = other.maxFrequencyHertz_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MelSpectrumCalculatorOptions Clone()
	{
		return new MelSpectrumCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChannelCount()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinFrequencyHertz()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxFrequencyHertz()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MelSpectrumCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MelSpectrumCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChannelCount != other.ChannelCount)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinFrequencyHertz, other.MinFrequencyHertz))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxFrequencyHertz, other.MaxFrequencyHertz))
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
		if (HasChannelCount)
		{
			num ^= ChannelCount.GetHashCode();
		}
		if (HasMinFrequencyHertz)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinFrequencyHertz);
		}
		if (HasMaxFrequencyHertz)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxFrequencyHertz);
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
		if (HasChannelCount)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(ChannelCount);
		}
		if (HasMinFrequencyHertz)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(MinFrequencyHertz);
		}
		if (HasMaxFrequencyHertz)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(MaxFrequencyHertz);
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
		if (HasChannelCount)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChannelCount);
		}
		if (HasMinFrequencyHertz)
		{
			num += 5;
		}
		if (HasMaxFrequencyHertz)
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
	public void MergeFrom(MelSpectrumCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasChannelCount)
			{
				ChannelCount = other.ChannelCount;
			}
			if (other.HasMinFrequencyHertz)
			{
				MinFrequencyHertz = other.MinFrequencyHertz;
			}
			if (other.HasMaxFrequencyHertz)
			{
				MaxFrequencyHertz = other.MaxFrequencyHertz;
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
				ChannelCount = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 21u:
				MinFrequencyHertz = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				MaxFrequencyHertz = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
