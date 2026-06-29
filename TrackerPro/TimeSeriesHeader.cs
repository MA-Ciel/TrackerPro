using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TimeSeriesHeader : IExtendableMessage<TimeSeriesHeader>, IMessage<TimeSeriesHeader>, IMessage, IEquatable<TimeSeriesHeader>, IDeepCloneable<TimeSeriesHeader>, IBufferMessage
{
	private static readonly MessageParser<TimeSeriesHeader> _parser = new MessageParser<TimeSeriesHeader>((Func<TimeSeriesHeader>)(() => new TimeSeriesHeader()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<TimeSeriesHeader> _extensions;

	private int _hasBits0;

	public const int SampleRateFieldNumber = 1;

	private static readonly double SampleRateDefaultValue = 0.0;

	private double sampleRate_;

	public const int NumChannelsFieldNumber = 2;

	private static readonly int NumChannelsDefaultValue = 0;

	private int numChannels_;

	public const int NumSamplesFieldNumber = 3;

	private static readonly int NumSamplesDefaultValue = 0;

	private int numSamples_;

	public const int PacketRateFieldNumber = 4;

	private static readonly double PacketRateDefaultValue = 0.0;

	private double packetRate_;

	public const int AudioSampleRateFieldNumber = 5;

	private static readonly double AudioSampleRateDefaultValue = 0.0;

	private double audioSampleRate_;

	private ExtensionSet<TimeSeriesHeader> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TimeSeriesHeader> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TimeSeriesHeaderReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double SampleRate
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return sampleRate_;
			}
			return SampleRateDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			sampleRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSampleRate => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumChannels
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return numChannels_;
			}
			return NumChannelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			numChannels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumChannels => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumSamples
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return numSamples_;
			}
			return NumSamplesDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			numSamples_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumSamples => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double PacketRate
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return packetRate_;
			}
			return PacketRateDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			packetRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPacketRate => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double AudioSampleRate
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return audioSampleRate_;
			}
			return AudioSampleRateDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			audioSampleRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAudioSampleRate => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeSeriesHeader()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeSeriesHeader(TimeSeriesHeader other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		sampleRate_ = other.sampleRate_;
		numChannels_ = other.numChannels_;
		numSamples_ = other.numSamples_;
		packetRate_ = other.packetRate_;
		audioSampleRate_ = other.audioSampleRate_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<TimeSeriesHeader>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeSeriesHeader Clone()
	{
		return new TimeSeriesHeader(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSampleRate()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumChannels()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumSamples()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacketRate()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAudioSampleRate()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimeSeriesHeader);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimeSeriesHeader other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(SampleRate, other.SampleRate))
		{
			return false;
		}
		if (NumChannels != other.NumChannels)
		{
			return false;
		}
		if (NumSamples != other.NumSamples)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(PacketRate, other.PacketRate))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(AudioSampleRate, other.AudioSampleRate))
		{
			return false;
		}
		if (!object.Equals(_extensions, other._extensions))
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
		if (HasSampleRate)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(SampleRate);
		}
		if (HasNumChannels)
		{
			num ^= NumChannels.GetHashCode();
		}
		if (HasNumSamples)
		{
			num ^= NumSamples.GetHashCode();
		}
		if (HasPacketRate)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(PacketRate);
		}
		if (HasAudioSampleRate)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(AudioSampleRate);
		}
		if (_extensions != null)
		{
			num ^= ((object)_extensions).GetHashCode();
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
		if (HasSampleRate)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)9);
			((WriteContext)(ref output)).WriteDouble(SampleRate);
		}
		if (HasNumChannels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(NumChannels);
		}
		if (HasNumSamples)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(NumSamples);
		}
		if (HasPacketRate)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)33);
			((WriteContext)(ref output)).WriteDouble(PacketRate);
		}
		if (HasAudioSampleRate)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)41);
			((WriteContext)(ref output)).WriteDouble(AudioSampleRate);
		}
		if (_extensions != null)
		{
			_extensions.WriteTo(ref output);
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
		if (HasSampleRate)
		{
			num += 9;
		}
		if (HasNumChannels)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumChannels);
		}
		if (HasNumSamples)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumSamples);
		}
		if (HasPacketRate)
		{
			num += 9;
		}
		if (HasAudioSampleRate)
		{
			num += 9;
		}
		if (_extensions != null)
		{
			num += _extensions.CalculateSize();
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimeSeriesHeader other)
	{
		if (other != null)
		{
			if (other.HasSampleRate)
			{
				SampleRate = other.SampleRate;
			}
			if (other.HasNumChannels)
			{
				NumChannels = other.NumChannels;
			}
			if (other.HasNumSamples)
			{
				NumSamples = other.NumSamples;
			}
			if (other.HasPacketRate)
			{
				PacketRate = other.PacketRate;
			}
			if (other.HasAudioSampleRate)
			{
				AudioSampleRate = other.AudioSampleRate;
			}
			ExtensionSet.MergeFrom<TimeSeriesHeader>(ref _extensions, other._extensions);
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
			case 9u:
				SampleRate = ((ParseContext)(ref input)).ReadDouble();
				continue;
			case 16u:
				NumChannels = ((ParseContext)(ref input)).ReadInt32();
				continue;
			case 24u:
				NumSamples = ((ParseContext)(ref input)).ReadInt32();
				continue;
			case 33u:
				PacketRate = ((ParseContext)(ref input)).ReadDouble();
				continue;
			case 41u:
				AudioSampleRate = ((ParseContext)(ref input)).ReadDouble();
				continue;
			}
			if (!ExtensionSet.TryMergeFieldFrom<TimeSeriesHeader>(ref _extensions, ref input))
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<TimeSeriesHeader, TValue> extension)
	{
		return ExtensionSet.Get<TimeSeriesHeader, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<TimeSeriesHeader, TValue> extension)
	{
		return ExtensionSet.Get<TimeSeriesHeader, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<TimeSeriesHeader, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<TimeSeriesHeader, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<TimeSeriesHeader, TValue> extension, TValue value)
	{
		ExtensionSet.Set<TimeSeriesHeader, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<TimeSeriesHeader, TValue> extension)
	{
		return ExtensionSet.Has<TimeSeriesHeader, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<TimeSeriesHeader, TValue> extension)
	{
		ExtensionSet.Clear<TimeSeriesHeader, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<TimeSeriesHeader, TValue> extension)
	{
		ExtensionSet.Clear<TimeSeriesHeader, TValue>(ref _extensions, extension);
	}
}
