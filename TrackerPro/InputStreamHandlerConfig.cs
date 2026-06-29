using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class InputStreamHandlerConfig : IMessage<InputStreamHandlerConfig>, IMessage, IEquatable<InputStreamHandlerConfig>, IDeepCloneable<InputStreamHandlerConfig>, IBufferMessage
{
	private static readonly MessageParser<InputStreamHandlerConfig> _parser = new MessageParser<InputStreamHandlerConfig>((Func<InputStreamHandlerConfig>)(() => new InputStreamHandlerConfig()));

	private UnknownFieldSet _unknownFields;

	public const int InputStreamHandlerFieldNumber = 1;

	private static readonly string InputStreamHandlerDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("RGVmYXVsdElucHV0U3RyZWFtSGFuZGxlcg=="), 0, 25);

	private string inputStreamHandler_;

	public const int OptionsFieldNumber = 3;

	private MediaPipeOptions options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InputStreamHandlerConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => StreamHandlerReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string InputStreamHandler
	{
		get
		{
			return inputStreamHandler_ ?? InputStreamHandlerDefaultValue;
		}
		set
		{
			inputStreamHandler_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInputStreamHandler => inputStreamHandler_ != null;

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
	public InputStreamHandlerConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputStreamHandlerConfig(InputStreamHandlerConfig other)
		: this()
	{
		inputStreamHandler_ = other.inputStreamHandler_;
		options_ = ((other.options_ != null) ? other.options_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputStreamHandlerConfig Clone()
	{
		return new InputStreamHandlerConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInputStreamHandler()
	{
		inputStreamHandler_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InputStreamHandlerConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InputStreamHandlerConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InputStreamHandler != other.InputStreamHandler)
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
		if (HasInputStreamHandler)
		{
			num ^= InputStreamHandler.GetHashCode();
		}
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
		if (HasInputStreamHandler)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(InputStreamHandler);
		}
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
		if (HasInputStreamHandler)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InputStreamHandler);
		}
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
	public void MergeFrom(InputStreamHandlerConfig other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasInputStreamHandler)
		{
			InputStreamHandler = other.InputStreamHandler;
		}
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
				InputStreamHandler = ((ParseContext)(ref input)).ReadString();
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
