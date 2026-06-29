using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class OutputStreamHandlerConfig : IMessage<OutputStreamHandlerConfig>, IMessage, IEquatable<OutputStreamHandlerConfig>, IDeepCloneable<OutputStreamHandlerConfig>, IBufferMessage
{
	private static readonly MessageParser<OutputStreamHandlerConfig> _parser = new MessageParser<OutputStreamHandlerConfig>((Func<OutputStreamHandlerConfig>)(() => new OutputStreamHandlerConfig()));

	private UnknownFieldSet _unknownFields;

	public const int OutputStreamHandlerFieldNumber = 1;

	private static readonly string OutputStreamHandlerDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("SW5PcmRlck91dHB1dFN0cmVhbUhhbmRsZXI="), 0, 26);

	private string outputStreamHandler_;

	public const int InputSidePacketFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_inputSidePacket_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> inputSidePacket_ = new RepeatedField<string>();

	public const int OptionsFieldNumber = 3;

	private MediaPipeOptions options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OutputStreamHandlerConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => StreamHandlerReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OutputStreamHandler
	{
		get
		{
			return outputStreamHandler_ ?? OutputStreamHandlerDefaultValue;
		}
		set
		{
			outputStreamHandler_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputStreamHandler => outputStreamHandler_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> InputSidePacket => inputSidePacket_;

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
	public OutputStreamHandlerConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OutputStreamHandlerConfig(OutputStreamHandlerConfig other)
		: this()
	{
		outputStreamHandler_ = other.outputStreamHandler_;
		inputSidePacket_ = other.inputSidePacket_.Clone();
		options_ = ((other.options_ != null) ? other.options_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OutputStreamHandlerConfig Clone()
	{
		return new OutputStreamHandlerConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputStreamHandler()
	{
		outputStreamHandler_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OutputStreamHandlerConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OutputStreamHandlerConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OutputStreamHandler != other.OutputStreamHandler)
		{
			return false;
		}
		if (!inputSidePacket_.Equals(other.inputSidePacket_))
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
		if (HasOutputStreamHandler)
		{
			num ^= OutputStreamHandler.GetHashCode();
		}
		num ^= ((object)inputSidePacket_).GetHashCode();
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
		if (HasOutputStreamHandler)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(OutputStreamHandler);
		}
		inputSidePacket_.WriteTo(ref output, _repeated_inputSidePacket_codec);
		if (options_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Options);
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
		if (HasOutputStreamHandler)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OutputStreamHandler);
		}
		num += inputSidePacket_.CalculateSize(_repeated_inputSidePacket_codec);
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
	public void MergeFrom(OutputStreamHandlerConfig other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasOutputStreamHandler)
		{
			OutputStreamHandler = other.OutputStreamHandler;
		}
		inputSidePacket_.Add((IEnumerable<string>)other.inputSidePacket_);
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
				OutputStreamHandler = ((ParseContext)(ref input)).ReadString();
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
			}
		}
	}
}
