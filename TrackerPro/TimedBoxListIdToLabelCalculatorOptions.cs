using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TimedBoxListIdToLabelCalculatorOptions : IMessage<TimedBoxListIdToLabelCalculatorOptions>, IMessage, IEquatable<TimedBoxListIdToLabelCalculatorOptions>, IDeepCloneable<TimedBoxListIdToLabelCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TimedBoxListIdToLabelCalculatorOptions> Ext = new Extension<CalculatorOptions, TimedBoxListIdToLabelCalculatorOptions>(297701606, FieldCodec.ForMessage<TimedBoxListIdToLabelCalculatorOptions>(2381612850u, Parser));
	}

	private static readonly MessageParser<TimedBoxListIdToLabelCalculatorOptions> _parser = new MessageParser<TimedBoxListIdToLabelCalculatorOptions>((Func<TimedBoxListIdToLabelCalculatorOptions>)(() => new TimedBoxListIdToLabelCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int LabelMapPathFieldNumber = 1;

	private static readonly string LabelMapPathDefaultValue = "";

	private string labelMapPath_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TimedBoxListIdToLabelCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TimedBoxListIdToLabelCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LabelMapPath
	{
		get
		{
			return labelMapPath_ ?? LabelMapPathDefaultValue;
		}
		set
		{
			labelMapPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLabelMapPath => labelMapPath_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxListIdToLabelCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxListIdToLabelCalculatorOptions(TimedBoxListIdToLabelCalculatorOptions other)
		: this()
	{
		labelMapPath_ = other.labelMapPath_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxListIdToLabelCalculatorOptions Clone()
	{
		return new TimedBoxListIdToLabelCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabelMapPath()
	{
		labelMapPath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimedBoxListIdToLabelCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimedBoxListIdToLabelCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LabelMapPath != other.LabelMapPath)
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
		if (HasLabelMapPath)
		{
			num ^= LabelMapPath.GetHashCode();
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
		if (HasLabelMapPath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(LabelMapPath);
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
		if (HasLabelMapPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LabelMapPath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimedBoxListIdToLabelCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasLabelMapPath)
			{
				LabelMapPath = other.LabelMapPath;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				LabelMapPath = ((ParseContext)(ref input)).ReadString();
			}
		}
	}
}
