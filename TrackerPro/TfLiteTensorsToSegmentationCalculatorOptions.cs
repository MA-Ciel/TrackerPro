using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TfLiteTensorsToSegmentationCalculatorOptions : IMessage<TfLiteTensorsToSegmentationCalculatorOptions>, IMessage, IEquatable<TfLiteTensorsToSegmentationCalculatorOptions>, IDeepCloneable<TfLiteTensorsToSegmentationCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TfLiteTensorsToSegmentationCalculatorOptions> Ext = new Extension<CalculatorOptions, TfLiteTensorsToSegmentationCalculatorOptions>(252526026, FieldCodec.ForMessage<TfLiteTensorsToSegmentationCalculatorOptions>(2020208210u, Parser));
	}

	private static readonly MessageParser<TfLiteTensorsToSegmentationCalculatorOptions> _parser = new MessageParser<TfLiteTensorsToSegmentationCalculatorOptions>((Func<TfLiteTensorsToSegmentationCalculatorOptions>)(() => new TfLiteTensorsToSegmentationCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TensorWidthFieldNumber = 1;

	private static readonly int TensorWidthDefaultValue = 0;

	private int tensorWidth_;

	public const int TensorHeightFieldNumber = 2;

	private static readonly int TensorHeightDefaultValue = 0;

	private int tensorHeight_;

	public const int TensorChannelsFieldNumber = 3;

	private static readonly int TensorChannelsDefaultValue = 0;

	private int tensorChannels_;

	public const int CombineWithPreviousRatioFieldNumber = 4;

	private static readonly float CombineWithPreviousRatioDefaultValue = 1f;

	private float combineWithPreviousRatio_;

	public const int OutputLayerIndexFieldNumber = 5;

	private static readonly int OutputLayerIndexDefaultValue = 1;

	private int outputLayerIndex_;

	public const int FlipVerticallyFieldNumber = 6;

	private static readonly bool FlipVerticallyDefaultValue = false;

	private bool flipVertically_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TfLiteTensorsToSegmentationCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TfliteTensorsToSegmentationCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TensorWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return tensorWidth_;
			}
			return TensorWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			tensorWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTensorWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TensorHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return tensorHeight_;
			}
			return TensorHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			tensorHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTensorHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TensorChannels
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return tensorChannels_;
			}
			return TensorChannelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			tensorChannels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTensorChannels => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float CombineWithPreviousRatio
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return combineWithPreviousRatio_;
			}
			return CombineWithPreviousRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			combineWithPreviousRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCombineWithPreviousRatio => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutputLayerIndex
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return outputLayerIndex_;
			}
			return OutputLayerIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			outputLayerIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputLayerIndex => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipVertically
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return flipVertically_;
			}
			return FlipVerticallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			flipVertically_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipVertically => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToSegmentationCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToSegmentationCalculatorOptions(TfLiteTensorsToSegmentationCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		tensorWidth_ = other.tensorWidth_;
		tensorHeight_ = other.tensorHeight_;
		tensorChannels_ = other.tensorChannels_;
		combineWithPreviousRatio_ = other.combineWithPreviousRatio_;
		outputLayerIndex_ = other.outputLayerIndex_;
		flipVertically_ = other.flipVertically_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToSegmentationCalculatorOptions Clone()
	{
		return new TfLiteTensorsToSegmentationCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTensorWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTensorHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTensorChannels()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCombineWithPreviousRatio()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputLayerIndex()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipVertically()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TfLiteTensorsToSegmentationCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TfLiteTensorsToSegmentationCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TensorWidth != other.TensorWidth)
		{
			return false;
		}
		if (TensorHeight != other.TensorHeight)
		{
			return false;
		}
		if (TensorChannels != other.TensorChannels)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CombineWithPreviousRatio, other.CombineWithPreviousRatio))
		{
			return false;
		}
		if (OutputLayerIndex != other.OutputLayerIndex)
		{
			return false;
		}
		if (FlipVertically != other.FlipVertically)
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
		if (HasTensorWidth)
		{
			num ^= TensorWidth.GetHashCode();
		}
		if (HasTensorHeight)
		{
			num ^= TensorHeight.GetHashCode();
		}
		if (HasTensorChannels)
		{
			num ^= TensorChannels.GetHashCode();
		}
		if (HasCombineWithPreviousRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CombineWithPreviousRatio);
		}
		if (HasOutputLayerIndex)
		{
			num ^= OutputLayerIndex.GetHashCode();
		}
		if (HasFlipVertically)
		{
			num ^= FlipVertically.GetHashCode();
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
		if (HasTensorWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(TensorWidth);
		}
		if (HasTensorHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(TensorHeight);
		}
		if (HasTensorChannels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(TensorChannels);
		}
		if (HasCombineWithPreviousRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(CombineWithPreviousRatio);
		}
		if (HasOutputLayerIndex)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(OutputLayerIndex);
		}
		if (HasFlipVertically)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(FlipVertically);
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
		if (HasTensorWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TensorWidth);
		}
		if (HasTensorHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TensorHeight);
		}
		if (HasTensorChannels)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TensorChannels);
		}
		if (HasCombineWithPreviousRatio)
		{
			num += 5;
		}
		if (HasOutputLayerIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutputLayerIndex);
		}
		if (HasFlipVertically)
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
	public void MergeFrom(TfLiteTensorsToSegmentationCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasTensorWidth)
			{
				TensorWidth = other.TensorWidth;
			}
			if (other.HasTensorHeight)
			{
				TensorHeight = other.TensorHeight;
			}
			if (other.HasTensorChannels)
			{
				TensorChannels = other.TensorChannels;
			}
			if (other.HasCombineWithPreviousRatio)
			{
				CombineWithPreviousRatio = other.CombineWithPreviousRatio;
			}
			if (other.HasOutputLayerIndex)
			{
				OutputLayerIndex = other.OutputLayerIndex;
			}
			if (other.HasFlipVertically)
			{
				FlipVertically = other.FlipVertically;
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
				TensorWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				TensorHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				TensorChannels = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 37u:
				CombineWithPreviousRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 40u:
				OutputLayerIndex = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 48u:
				FlipVertically = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
