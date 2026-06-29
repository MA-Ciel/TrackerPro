using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TfLiteTensorsToClassificationCalculatorOptions : IMessage<TfLiteTensorsToClassificationCalculatorOptions>, IMessage, IEquatable<TfLiteTensorsToClassificationCalculatorOptions>, IDeepCloneable<TfLiteTensorsToClassificationCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TfLiteTensorsToClassificationCalculatorOptions> Ext = new Extension<CalculatorOptions, TfLiteTensorsToClassificationCalculatorOptions>(266399463, FieldCodec.ForMessage<TfLiteTensorsToClassificationCalculatorOptions>(2131195706u, Parser));
	}

	private static readonly MessageParser<TfLiteTensorsToClassificationCalculatorOptions> _parser = new MessageParser<TfLiteTensorsToClassificationCalculatorOptions>((Func<TfLiteTensorsToClassificationCalculatorOptions>)(() => new TfLiteTensorsToClassificationCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MinScoreThresholdFieldNumber = 1;

	private static readonly float MinScoreThresholdDefaultValue = 0f;

	private float minScoreThreshold_;

	public const int TopKFieldNumber = 2;

	private static readonly int TopKDefaultValue = 0;

	private int topK_;

	public const int LabelMapPathFieldNumber = 3;

	private static readonly string LabelMapPathDefaultValue = "";

	private string labelMapPath_;

	public const int BinaryClassificationFieldNumber = 4;

	private static readonly bool BinaryClassificationDefaultValue = false;

	private bool binaryClassification_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TfLiteTensorsToClassificationCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TfliteTensorsToClassificationCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinScoreThreshold
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return minScoreThreshold_;
			}
			return MinScoreThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			minScoreThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinScoreThreshold => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TopK
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return topK_;
			}
			return TopKDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			topK_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTopK => (_hasBits0 & 2) != 0;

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
	public bool BinaryClassification
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return binaryClassification_;
			}
			return BinaryClassificationDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			binaryClassification_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBinaryClassification => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToClassificationCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToClassificationCalculatorOptions(TfLiteTensorsToClassificationCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		minScoreThreshold_ = other.minScoreThreshold_;
		topK_ = other.topK_;
		labelMapPath_ = other.labelMapPath_;
		binaryClassification_ = other.binaryClassification_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToClassificationCalculatorOptions Clone()
	{
		return new TfLiteTensorsToClassificationCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinScoreThreshold()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTopK()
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
	public void ClearBinaryClassification()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TfLiteTensorsToClassificationCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TfLiteTensorsToClassificationCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinScoreThreshold, other.MinScoreThreshold))
		{
			return false;
		}
		if (TopK != other.TopK)
		{
			return false;
		}
		if (LabelMapPath != other.LabelMapPath)
		{
			return false;
		}
		if (BinaryClassification != other.BinaryClassification)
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
		if (HasMinScoreThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinScoreThreshold);
		}
		if (HasTopK)
		{
			num ^= TopK.GetHashCode();
		}
		if (HasLabelMapPath)
		{
			num ^= LabelMapPath.GetHashCode();
		}
		if (HasBinaryClassification)
		{
			num ^= BinaryClassification.GetHashCode();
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
		if (HasMinScoreThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(MinScoreThreshold);
		}
		if (HasTopK)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(TopK);
		}
		if (HasLabelMapPath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteString(LabelMapPath);
		}
		if (HasBinaryClassification)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(BinaryClassification);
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
		if (HasMinScoreThreshold)
		{
			num += 5;
		}
		if (HasTopK)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopK);
		}
		if (HasLabelMapPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LabelMapPath);
		}
		if (HasBinaryClassification)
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
	public void MergeFrom(TfLiteTensorsToClassificationCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasMinScoreThreshold)
			{
				MinScoreThreshold = other.MinScoreThreshold;
			}
			if (other.HasTopK)
			{
				TopK = other.TopK;
			}
			if (other.HasLabelMapPath)
			{
				LabelMapPath = other.LabelMapPath;
			}
			if (other.HasBinaryClassification)
			{
				BinaryClassification = other.BinaryClassification;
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
			case 13u:
				MinScoreThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 16u:
				TopK = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 26u:
				LabelMapPath = ((ParseContext)(ref input)).ReadString();
				break;
			case 32u:
				BinaryClassification = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
