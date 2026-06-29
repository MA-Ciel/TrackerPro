using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TopKScoresCalculatorOptions : IMessage<TopKScoresCalculatorOptions>, IMessage, IEquatable<TopKScoresCalculatorOptions>, IDeepCloneable<TopKScoresCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TopKScoresCalculatorOptions> Ext = new Extension<CalculatorOptions, TopKScoresCalculatorOptions>(271211788, FieldCodec.ForMessage<TopKScoresCalculatorOptions>(2169694306u, Parser));
	}

	private static readonly MessageParser<TopKScoresCalculatorOptions> _parser = new MessageParser<TopKScoresCalculatorOptions>((Func<TopKScoresCalculatorOptions>)(() => new TopKScoresCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TopKFieldNumber = 1;

	private static readonly int TopKDefaultValue = 0;

	private int topK_;

	public const int ThresholdFieldNumber = 2;

	private static readonly float ThresholdDefaultValue = 0f;

	private float threshold_;

	public const int LabelMapPathFieldNumber = 3;

	private static readonly string LabelMapPathDefaultValue = "";

	private string labelMapPath_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TopKScoresCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TopKScoresCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TopK
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return topK_;
			}
			return TopKDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			topK_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTopK => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Threshold
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return threshold_;
			}
			return ThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			threshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasThreshold => (_hasBits0 & 2) != 0;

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
	public TopKScoresCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TopKScoresCalculatorOptions(TopKScoresCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		topK_ = other.topK_;
		threshold_ = other.threshold_;
		labelMapPath_ = other.labelMapPath_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TopKScoresCalculatorOptions Clone()
	{
		return new TopKScoresCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTopK()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThreshold()
	{
		_hasBits0 &= -3;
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
		return Equals(other as TopKScoresCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TopKScoresCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TopK != other.TopK)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Threshold, other.Threshold))
		{
			return false;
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
		if (HasTopK)
		{
			num ^= TopK.GetHashCode();
		}
		if (HasThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Threshold);
		}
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
		if (HasTopK)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(TopK);
		}
		if (HasThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Threshold);
		}
		if (HasLabelMapPath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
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
		if (HasTopK)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopK);
		}
		if (HasThreshold)
		{
			num += 5;
		}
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
	public void MergeFrom(TopKScoresCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasTopK)
			{
				TopK = other.TopK;
			}
			if (other.HasThreshold)
			{
				Threshold = other.Threshold;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				TopK = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 21u:
				Threshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 26u:
				LabelMapPath = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
