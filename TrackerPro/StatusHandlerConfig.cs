using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class StatusHandlerConfig : IMessage<StatusHandlerConfig>, IMessage, IEquatable<StatusHandlerConfig>, IDeepCloneable<StatusHandlerConfig>, IBufferMessage
{
	private static readonly MessageParser<StatusHandlerConfig> _parser = new MessageParser<StatusHandlerConfig>((Func<StatusHandlerConfig>)(() => new StatusHandlerConfig()));

	private UnknownFieldSet _unknownFields;

	public const int StatusHandlerFieldNumber = 1;

	private static readonly string StatusHandlerDefaultValue = "";

	private string statusHandler_;

	public const int InputSidePacketFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_inputSidePacket_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> inputSidePacket_ = new RepeatedField<string>();

	public const int ExternalInputFieldNumber = 1002;

	private static readonly FieldCodec<string> _repeated_externalInput_codec = FieldCodec.ForString(8018u);

	private readonly RepeatedField<string> externalInput_ = new RepeatedField<string>();

	public const int OptionsFieldNumber = 3;

	private MediaPipeOptions options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<StatusHandlerConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => StatusHandlerReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string StatusHandler
	{
		get
		{
			return statusHandler_ ?? StatusHandlerDefaultValue;
		}
		set
		{
			statusHandler_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStatusHandler => statusHandler_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> InputSidePacket => inputSidePacket_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ExternalInput => externalInput_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MediaPipeOptions Options
	{
		get
		{
			return options_;
		}
		set
		{
			options_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StatusHandlerConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StatusHandlerConfig(StatusHandlerConfig other)
		: this()
	{
		statusHandler_ = other.statusHandler_;
		inputSidePacket_ = other.inputSidePacket_.Clone();
		externalInput_ = other.externalInput_.Clone();
		options_ = ((other.options_ != null) ? other.options_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StatusHandlerConfig Clone()
	{
		return new StatusHandlerConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStatusHandler()
	{
		statusHandler_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as StatusHandlerConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(StatusHandlerConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StatusHandler != other.StatusHandler)
		{
			return false;
		}
		if (!inputSidePacket_.Equals(other.inputSidePacket_))
		{
			return false;
		}
		if (!externalInput_.Equals(other.externalInput_))
		{
			return false;
		}
		if (!object.Equals(Options, other.Options))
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
		if (HasStatusHandler)
		{
			num ^= StatusHandler.GetHashCode();
		}
		num ^= ((object)inputSidePacket_).GetHashCode();
		num ^= ((object)externalInput_).GetHashCode();
		if (options_ != null)
		{
			num ^= Options.GetHashCode();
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
		if (HasStatusHandler)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(StatusHandler);
		}
		inputSidePacket_.WriteTo(ref output, _repeated_inputSidePacket_codec);
		if (options_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Options);
		}
		externalInput_.WriteTo(ref output, _repeated_externalInput_codec);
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
		if (HasStatusHandler)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StatusHandler);
		}
		num += inputSidePacket_.CalculateSize(_repeated_inputSidePacket_codec);
		num += externalInput_.CalculateSize(_repeated_externalInput_codec);
		if (options_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Options);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(StatusHandlerConfig other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasStatusHandler)
		{
			StatusHandler = other.StatusHandler;
		}
		inputSidePacket_.Add((IEnumerable<string>)other.inputSidePacket_);
		externalInput_.Add((IEnumerable<string>)other.externalInput_);
		if (other.options_ != null)
		{
			if (options_ == null)
			{
				Options = new MediaPipeOptions();
			}
			Options.MergeFrom(other.Options);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				StatusHandler = ((ParseContext)(ref input)).ReadString();
				break;
			case 18u:
				inputSidePacket_.AddEntriesFrom(ref input, _repeated_inputSidePacket_codec);
				break;
			case 26u:
				if (options_ == null)
				{
					Options = new MediaPipeOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Options);
				break;
			case 8018u:
				externalInput_.AddEntriesFrom(ref input, _repeated_externalInput_codec);
				break;
			}
		}
	}
}
