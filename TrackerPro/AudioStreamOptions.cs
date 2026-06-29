using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class AudioStreamOptions : IMessage<AudioStreamOptions>, IMessage, IEquatable<AudioStreamOptions>, IDeepCloneable<AudioStreamOptions>, IBufferMessage
{
	private static readonly MessageParser<AudioStreamOptions> _parser = new MessageParser<AudioStreamOptions>((Func<AudioStreamOptions>)(() => new AudioStreamOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int StreamIndexFieldNumber = 1;

	private static readonly long StreamIndexDefaultValue = 0L;

	private long streamIndex_;

	public const int AllowMissingFieldNumber = 2;

	private static readonly bool AllowMissingDefaultValue = false;

	private bool allowMissing_;

	public const int IgnoreDecodeFailuresFieldNumber = 3;

	private static readonly bool IgnoreDecodeFailuresDefaultValue = false;

	private bool ignoreDecodeFailures_;

	public const int OutputRegressingTimestampsFieldNumber = 4;

	private static readonly bool OutputRegressingTimestampsDefaultValue = false;

	private bool outputRegressingTimestamps_;

	public const int CorrectPtsForRolloverFieldNumber = 5;

	private static readonly bool CorrectPtsForRolloverDefaultValue = false;

	private bool correctPtsForRollover_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AudioStreamOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AudioDecoderReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long StreamIndex
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return streamIndex_;
			}
			return StreamIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			streamIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStreamIndex => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllowMissing
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return allowMissing_;
			}
			return AllowMissingDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			allowMissing_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAllowMissing => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IgnoreDecodeFailures
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return ignoreDecodeFailures_;
			}
			return IgnoreDecodeFailuresDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			ignoreDecodeFailures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIgnoreDecodeFailures => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OutputRegressingTimestamps
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return outputRegressingTimestamps_;
			}
			return OutputRegressingTimestampsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			outputRegressingTimestamps_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputRegressingTimestamps => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CorrectPtsForRollover
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return correctPtsForRollover_;
			}
			return CorrectPtsForRolloverDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			correctPtsForRollover_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCorrectPtsForRollover => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioStreamOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioStreamOptions(AudioStreamOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		streamIndex_ = other.streamIndex_;
		allowMissing_ = other.allowMissing_;
		ignoreDecodeFailures_ = other.ignoreDecodeFailures_;
		outputRegressingTimestamps_ = other.outputRegressingTimestamps_;
		correctPtsForRollover_ = other.correctPtsForRollover_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AudioStreamOptions Clone()
	{
		return new AudioStreamOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStreamIndex()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAllowMissing()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIgnoreDecodeFailures()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputRegressingTimestamps()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCorrectPtsForRollover()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AudioStreamOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AudioStreamOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StreamIndex != other.StreamIndex)
		{
			return false;
		}
		if (AllowMissing != other.AllowMissing)
		{
			return false;
		}
		if (IgnoreDecodeFailures != other.IgnoreDecodeFailures)
		{
			return false;
		}
		if (OutputRegressingTimestamps != other.OutputRegressingTimestamps)
		{
			return false;
		}
		if (CorrectPtsForRollover != other.CorrectPtsForRollover)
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
		if (HasStreamIndex)
		{
			num ^= StreamIndex.GetHashCode();
		}
		if (HasAllowMissing)
		{
			num ^= AllowMissing.GetHashCode();
		}
		if (HasIgnoreDecodeFailures)
		{
			num ^= IgnoreDecodeFailures.GetHashCode();
		}
		if (HasOutputRegressingTimestamps)
		{
			num ^= OutputRegressingTimestamps.GetHashCode();
		}
		if (HasCorrectPtsForRollover)
		{
			num ^= CorrectPtsForRollover.GetHashCode();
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
		if (HasStreamIndex)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt64(StreamIndex);
		}
		if (HasAllowMissing)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(AllowMissing);
		}
		if (HasIgnoreDecodeFailures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(IgnoreDecodeFailures);
		}
		if (HasOutputRegressingTimestamps)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(OutputRegressingTimestamps);
		}
		if (HasCorrectPtsForRollover)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(CorrectPtsForRollover);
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
		if (HasStreamIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StreamIndex);
		}
		if (HasAllowMissing)
		{
			num += 2;
		}
		if (HasIgnoreDecodeFailures)
		{
			num += 2;
		}
		if (HasOutputRegressingTimestamps)
		{
			num += 2;
		}
		if (HasCorrectPtsForRollover)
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
	public void MergeFrom(AudioStreamOptions other)
	{
		if (other != null)
		{
			if (other.HasStreamIndex)
			{
				StreamIndex = other.StreamIndex;
			}
			if (other.HasAllowMissing)
			{
				AllowMissing = other.AllowMissing;
			}
			if (other.HasIgnoreDecodeFailures)
			{
				IgnoreDecodeFailures = other.IgnoreDecodeFailures;
			}
			if (other.HasOutputRegressingTimestamps)
			{
				OutputRegressingTimestamps = other.OutputRegressingTimestamps;
			}
			if (other.HasCorrectPtsForRollover)
			{
				CorrectPtsForRollover = other.CorrectPtsForRollover;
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
				StreamIndex = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 16u:
				AllowMissing = ((ParseContext)(ref input)).ReadBool();
				break;
			case 24u:
				IgnoreDecodeFailures = ((ParseContext)(ref input)).ReadBool();
				break;
			case 32u:
				OutputRegressingTimestamps = ((ParseContext)(ref input)).ReadBool();
				break;
			case 40u:
				CorrectPtsForRollover = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
