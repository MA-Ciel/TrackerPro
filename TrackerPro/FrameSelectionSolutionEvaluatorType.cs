using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FrameSelectionSolutionEvaluatorType : IMessage<FrameSelectionSolutionEvaluatorType>, IMessage, IEquatable<FrameSelectionSolutionEvaluatorType>, IDeepCloneable<FrameSelectionSolutionEvaluatorType>, IBufferMessage
{
	private static readonly MessageParser<FrameSelectionSolutionEvaluatorType> _parser = new MessageParser<FrameSelectionSolutionEvaluatorType>((Func<FrameSelectionSolutionEvaluatorType>)(() => new FrameSelectionSolutionEvaluatorType()));

	private UnknownFieldSet _unknownFields;

	public const int ClassNameFieldNumber = 1;

	private static readonly string ClassNameDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("RnJhbWVTZWxlY3Rpb25Tb2x1dGlvbkV2YWx1YXRvcg=="), 0, 31);

	private string className_;

	public const int OptionsFieldNumber = 2;

	private FrameSelectionSolutionEvaluatorOptions options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FrameSelectionSolutionEvaluatorType> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FrameSelectionSolutionEvaluatorReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ClassName
	{
		get
		{
			return className_ ?? ClassNameDefaultValue;
		}
		set
		{
			className_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasClassName => className_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionSolutionEvaluatorOptions Options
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
	public FrameSelectionSolutionEvaluatorType()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionSolutionEvaluatorType(FrameSelectionSolutionEvaluatorType other)
		: this()
	{
		className_ = other.className_;
		options_ = ((other.options_ != null) ? other.options_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionSolutionEvaluatorType Clone()
	{
		return new FrameSelectionSolutionEvaluatorType(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearClassName()
	{
		className_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FrameSelectionSolutionEvaluatorType);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FrameSelectionSolutionEvaluatorType other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ClassName != other.ClassName)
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
		if (HasClassName)
		{
			num ^= ClassName.GetHashCode();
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
		if (HasClassName)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(ClassName);
		}
		if (options_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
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
		if (HasClassName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClassName);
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
	public void MergeFrom(FrameSelectionSolutionEvaluatorType other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasClassName)
		{
			ClassName = other.ClassName;
		}
		if (other.options_ != null)
		{
			if (options_ == null)
			{
				Options = new FrameSelectionSolutionEvaluatorOptions();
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
				ClassName = ((ParseContext)(ref input)).ReadString();
				break;
			case 18u:
				if (options_ == null)
				{
					Options = new FrameSelectionSolutionEvaluatorOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Options);
				break;
			}
		}
	}
}
