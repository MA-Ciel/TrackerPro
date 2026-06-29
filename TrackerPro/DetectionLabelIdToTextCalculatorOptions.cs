using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class DetectionLabelIdToTextCalculatorOptions : IMessage<DetectionLabelIdToTextCalculatorOptions>, IMessage, IEquatable<DetectionLabelIdToTextCalculatorOptions>, IDeepCloneable<DetectionLabelIdToTextCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, DetectionLabelIdToTextCalculatorOptions> Ext = new Extension<CalculatorOptions, DetectionLabelIdToTextCalculatorOptions>(251889072, FieldCodec.ForMessage<DetectionLabelIdToTextCalculatorOptions>(2015112578u, Parser));
	}

	private static readonly MessageParser<DetectionLabelIdToTextCalculatorOptions> _parser = new MessageParser<DetectionLabelIdToTextCalculatorOptions>((Func<DetectionLabelIdToTextCalculatorOptions>)(() => new DetectionLabelIdToTextCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LabelMapPathFieldNumber = 1;

	private static readonly string LabelMapPathDefaultValue = "";

	private string labelMapPath_;

	public const int LabelFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_label_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> label_ = new RepeatedField<string>();

	public const int KeepLabelIdFieldNumber = 3;

	private static readonly bool KeepLabelIdDefaultValue = false;

	private bool keepLabelId_;

	public const int LabelItemsFieldNumber = 4;

	private static readonly Codec<long, LabelMapItem> _map_labelItems_codec = new Codec<long, LabelMapItem>(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage<LabelMapItem>(18u, LabelMapItem.Parser), 34u);

	private readonly MapField<long, LabelMapItem> labelItems_ = new MapField<long, LabelMapItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DetectionLabelIdToTextCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DetectionLabelIdToTextCalculatorReflection.Descriptor.MessageTypes[0];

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
	public RepeatedField<string> Label => label_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KeepLabelId
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return keepLabelId_;
			}
			return KeepLabelIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			keepLabelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKeepLabelId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, LabelMapItem> LabelItems => labelItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionLabelIdToTextCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionLabelIdToTextCalculatorOptions(DetectionLabelIdToTextCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		labelMapPath_ = other.labelMapPath_;
		label_ = other.label_.Clone();
		keepLabelId_ = other.keepLabelId_;
		labelItems_ = other.labelItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionLabelIdToTextCalculatorOptions Clone()
	{
		return new DetectionLabelIdToTextCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabelMapPath()
	{
		labelMapPath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKeepLabelId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionLabelIdToTextCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionLabelIdToTextCalculatorOptions other)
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
		if (!label_.Equals(other.label_))
		{
			return false;
		}
		if (KeepLabelId != other.KeepLabelId)
		{
			return false;
		}
		if (!LabelItems.Equals(other.LabelItems))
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
		num ^= ((object)label_).GetHashCode();
		if (HasKeepLabelId)
		{
			num ^= KeepLabelId.GetHashCode();
		}
		num ^= ((object)LabelItems).GetHashCode();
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
		label_.WriteTo(ref output, _repeated_label_codec);
		if (HasKeepLabelId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(KeepLabelId);
		}
		labelItems_.WriteTo(ref output, _map_labelItems_codec);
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
		num += label_.CalculateSize(_repeated_label_codec);
		if (HasKeepLabelId)
		{
			num += 2;
		}
		num += labelItems_.CalculateSize(_map_labelItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DetectionLabelIdToTextCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasLabelMapPath)
			{
				LabelMapPath = other.LabelMapPath;
			}
			label_.Add((IEnumerable<string>)other.label_);
			if (other.HasKeepLabelId)
			{
				KeepLabelId = other.KeepLabelId;
			}
			labelItems_.Add((IDictionary<long, LabelMapItem>)other.labelItems_);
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
				LabelMapPath = ((ParseContext)(ref input)).ReadString();
				break;
			case 18u:
				label_.AddEntriesFrom(ref input, _repeated_label_codec);
				break;
			case 24u:
				KeepLabelId = ((ParseContext)(ref input)).ReadBool();
				break;
			case 34u:
				labelItems_.AddEntriesFrom(ref input, _map_labelItems_codec);
				break;
			}
		}
	}
}
