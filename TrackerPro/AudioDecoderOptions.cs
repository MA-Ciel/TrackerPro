using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class AudioDecoderOptions : IMessage<AudioDecoderOptions>, IMessage, IEquatable<AudioDecoderOptions>, IDeepCloneable<AudioDecoderOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, AudioDecoderOptions> Ext = new Extension<CalculatorOptions, AudioDecoderOptions>(263370674, FieldCodec.ForMessage<AudioDecoderOptions>(2106965394u, Parser));
	}

	private static readonly MessageParser<AudioDecoderOptions> _parser = new MessageParser<AudioDecoderOptions>((Func<AudioDecoderOptions>)(() => new AudioDecoderOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AudioStreamFieldNumber = 1;

	private static readonly FieldCodec<AudioStreamOptions> _repeated_audioStream_codec = FieldCodec.ForMessage<AudioStreamOptions>(10u, AudioStreamOptions.Parser);

	private readonly RepeatedField<AudioStreamOptions> audioStream_ = new RepeatedField<AudioStreamOptions>();

	public const int StartTimeFieldNumber = 2;

	private static readonly double StartTimeDefaultValue = 0.0;

	private double startTime_;

	public const int EndTimeFieldNumber = 3;

	private static readonly double EndTimeDefaultValue = 0.0;

	private double endTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AudioDecoderOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AudioDecoderReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AudioStreamOptions> AudioStream => audioStream_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double StartTime
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return startTime_;
			}
			return StartTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStartTime => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double EndTime
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return endTime_;
			}
			return EndTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEndTime => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioDecoderOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioDecoderOptions(AudioDecoderOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		audioStream_ = other.audioStream_.Clone();
		startTime_ = other.startTime_;
		endTime_ = other.endTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioDecoderOptions Clone()
	{
		return new AudioDecoderOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStartTime()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEndTime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AudioDecoderOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AudioDecoderOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!audioStream_.Equals(other.audioStream_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(StartTime, other.StartTime))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(EndTime, other.EndTime))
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
		num ^= ((object)audioStream_).GetHashCode();
		if (HasStartTime)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(StartTime);
		}
		if (HasEndTime)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(EndTime);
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
		audioStream_.WriteTo(ref output, _repeated_audioStream_codec);
		if (HasStartTime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)17);
			((WriteContext)(ref output)).WriteDouble(StartTime);
		}
		if (HasEndTime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)25);
			((WriteContext)(ref output)).WriteDouble(EndTime);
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
		num += audioStream_.CalculateSize(_repeated_audioStream_codec);
		if (HasStartTime)
		{
			num += 9;
		}
		if (HasEndTime)
		{
			num += 9;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AudioDecoderOptions other)
	{
		if (other != null)
		{
			audioStream_.Add((IEnumerable<AudioStreamOptions>)other.audioStream_);
			if (other.HasStartTime)
			{
				StartTime = other.StartTime;
			}
			if (other.HasEndTime)
			{
				EndTime = other.EndTime;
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
			case 10u:
				audioStream_.AddEntriesFrom(ref input, _repeated_audioStream_codec);
				break;
			case 17u:
				StartTime = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 25u:
				EndTime = ((ParseContext)(ref input)).ReadDouble();
				break;
			}
		}
	}
}
