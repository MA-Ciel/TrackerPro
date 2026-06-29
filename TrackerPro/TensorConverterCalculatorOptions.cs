using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TensorConverterCalculatorOptions : IMessage<TensorConverterCalculatorOptions>, IMessage, IEquatable<TensorConverterCalculatorOptions>, IDeepCloneable<TensorConverterCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class TensorFloatRange : IMessage<TensorFloatRange>, IMessage, IEquatable<TensorFloatRange>, IDeepCloneable<TensorFloatRange>, IBufferMessage
		{
			private static readonly MessageParser<TensorFloatRange> _parser = new MessageParser<TensorFloatRange>((Func<TensorFloatRange>)(() => new TensorFloatRange()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MinFieldNumber = 1;

			private static readonly float MinDefaultValue = 0f;

			private float min_;

			public const int MaxFieldNumber = 2;

			private static readonly float MaxDefaultValue = 0f;

			private float max_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<TensorFloatRange> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TensorConverterCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Min
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return min_;
					}
					return MinDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					min_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMin => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Max
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return max_;
					}
					return MaxDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					max_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMax => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TensorFloatRange()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TensorFloatRange(TensorFloatRange other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				min_ = other.min_;
				max_ = other.max_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TensorFloatRange Clone()
			{
				return new TensorFloatRange(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMin()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMax()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as TensorFloatRange);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(TensorFloatRange other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Min, other.Min))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Max, other.Max))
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
				if (HasMin)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Min);
				}
				if (HasMax)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Max);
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
				if (HasMin)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(Min);
				}
				if (HasMax)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(Max);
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
				if (HasMin)
				{
					num += 5;
				}
				if (HasMax)
				{
					num += 5;
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(TensorFloatRange other)
			{
				if (other != null)
				{
					if (other.HasMin)
					{
						Min = other.Min;
					}
					if (other.HasMax)
					{
						Max = other.Max;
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
						Min = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						Max = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TensorConverterCalculatorOptions> Ext = new Extension<CalculatorOptions, TensorConverterCalculatorOptions>(335742637, FieldCodec.ForMessage<TensorConverterCalculatorOptions>(2685941098u, Parser));
	}

	private static readonly MessageParser<TensorConverterCalculatorOptions> _parser = new MessageParser<TensorConverterCalculatorOptions>((Func<TensorConverterCalculatorOptions>)(() => new TensorConverterCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ZeroCenterFieldNumber = 1;

	private static readonly bool ZeroCenterDefaultValue = true;

	private bool zeroCenter_;

	public const int UseCustomNormalizationFieldNumber = 6;

	private static readonly bool UseCustomNormalizationDefaultValue = false;

	private bool useCustomNormalization_;

	public const int CustomDivFieldNumber = 7;

	private static readonly float CustomDivDefaultValue = -1f;

	private float customDiv_;

	public const int CustomSubFieldNumber = 8;

	private static readonly float CustomSubDefaultValue = -1f;

	private float customSub_;

	public const int FlipVerticallyFieldNumber = 2;

	private static readonly bool FlipVerticallyDefaultValue = false;

	private bool flipVertically_;

	public const int MaxNumChannelsFieldNumber = 3;

	private static readonly int MaxNumChannelsDefaultValue = 3;

	private int maxNumChannels_;

	public const int RowMajorMatrixFieldNumber = 4;

	private static readonly bool RowMajorMatrixDefaultValue = false;

	private bool rowMajorMatrix_;

	public const int UseQuantizedTensorsFieldNumber = 5;

	private static readonly bool UseQuantizedTensorsDefaultValue = false;

	private bool useQuantizedTensors_;

	public const int OutputTensorFloatRangeFieldNumber = 9;

	private Types.TensorFloatRange outputTensorFloatRange_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TensorConverterCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TensorConverterCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ZeroCenter
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return zeroCenter_;
			}
			return ZeroCenterDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			zeroCenter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasZeroCenter => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseCustomNormalization
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return useCustomNormalization_;
			}
			return UseCustomNormalizationDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			useCustomNormalization_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseCustomNormalization => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float CustomDiv
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return customDiv_;
			}
			return CustomDivDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			customDiv_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCustomDiv => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float CustomSub
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return customSub_;
			}
			return CustomSubDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			customSub_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCustomSub => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipVertically
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return flipVertically_;
			}
			return FlipVerticallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			flipVertically_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipVertically => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxNumChannels
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return maxNumChannels_;
			}
			return MaxNumChannelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			maxNumChannels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxNumChannels => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RowMajorMatrix
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return rowMajorMatrix_;
			}
			return RowMajorMatrixDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			rowMajorMatrix_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRowMajorMatrix => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseQuantizedTensors
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return useQuantizedTensors_;
			}
			return UseQuantizedTensorsDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			useQuantizedTensors_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseQuantizedTensors => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.TensorFloatRange OutputTensorFloatRange
	{
		get
		{
			return outputTensorFloatRange_;
		}
		set
		{
			outputTensorFloatRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorConverterCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorConverterCalculatorOptions(TensorConverterCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		zeroCenter_ = other.zeroCenter_;
		useCustomNormalization_ = other.useCustomNormalization_;
		customDiv_ = other.customDiv_;
		customSub_ = other.customSub_;
		flipVertically_ = other.flipVertically_;
		maxNumChannels_ = other.maxNumChannels_;
		rowMajorMatrix_ = other.rowMajorMatrix_;
		useQuantizedTensors_ = other.useQuantizedTensors_;
		outputTensorFloatRange_ = ((other.outputTensorFloatRange_ != null) ? other.outputTensorFloatRange_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorConverterCalculatorOptions Clone()
	{
		return new TensorConverterCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearZeroCenter()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseCustomNormalization()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCustomDiv()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCustomSub()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipVertically()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxNumChannels()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRowMajorMatrix()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseQuantizedTensors()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TensorConverterCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TensorConverterCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ZeroCenter != other.ZeroCenter)
		{
			return false;
		}
		if (UseCustomNormalization != other.UseCustomNormalization)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CustomDiv, other.CustomDiv))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CustomSub, other.CustomSub))
		{
			return false;
		}
		if (FlipVertically != other.FlipVertically)
		{
			return false;
		}
		if (MaxNumChannels != other.MaxNumChannels)
		{
			return false;
		}
		if (RowMajorMatrix != other.RowMajorMatrix)
		{
			return false;
		}
		if (UseQuantizedTensors != other.UseQuantizedTensors)
		{
			return false;
		}
		if (!object.Equals(OutputTensorFloatRange, other.OutputTensorFloatRange))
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
		if (HasZeroCenter)
		{
			num ^= ZeroCenter.GetHashCode();
		}
		if (HasUseCustomNormalization)
		{
			num ^= UseCustomNormalization.GetHashCode();
		}
		if (HasCustomDiv)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CustomDiv);
		}
		if (HasCustomSub)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CustomSub);
		}
		if (HasFlipVertically)
		{
			num ^= FlipVertically.GetHashCode();
		}
		if (HasMaxNumChannels)
		{
			num ^= MaxNumChannels.GetHashCode();
		}
		if (HasRowMajorMatrix)
		{
			num ^= RowMajorMatrix.GetHashCode();
		}
		if (HasUseQuantizedTensors)
		{
			num ^= UseQuantizedTensors.GetHashCode();
		}
		if (outputTensorFloatRange_ != null)
		{
			num ^= OutputTensorFloatRange.GetHashCode();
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
		if (HasZeroCenter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(ZeroCenter);
		}
		if (HasFlipVertically)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(FlipVertically);
		}
		if (HasMaxNumChannels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(MaxNumChannels);
		}
		if (HasRowMajorMatrix)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(RowMajorMatrix);
		}
		if (HasUseQuantizedTensors)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(UseQuantizedTensors);
		}
		if (HasUseCustomNormalization)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(UseCustomNormalization);
		}
		if (HasCustomDiv)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(CustomDiv);
		}
		if (HasCustomSub)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(CustomSub);
		}
		if (outputTensorFloatRange_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)74);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)OutputTensorFloatRange);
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
		if (HasZeroCenter)
		{
			num += 2;
		}
		if (HasUseCustomNormalization)
		{
			num += 2;
		}
		if (HasCustomDiv)
		{
			num += 5;
		}
		if (HasCustomSub)
		{
			num += 5;
		}
		if (HasFlipVertically)
		{
			num += 2;
		}
		if (HasMaxNumChannels)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxNumChannels);
		}
		if (HasRowMajorMatrix)
		{
			num += 2;
		}
		if (HasUseQuantizedTensors)
		{
			num += 2;
		}
		if (outputTensorFloatRange_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OutputTensorFloatRange);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TensorConverterCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasZeroCenter)
		{
			ZeroCenter = other.ZeroCenter;
		}
		if (other.HasUseCustomNormalization)
		{
			UseCustomNormalization = other.UseCustomNormalization;
		}
		if (other.HasCustomDiv)
		{
			CustomDiv = other.CustomDiv;
		}
		if (other.HasCustomSub)
		{
			CustomSub = other.CustomSub;
		}
		if (other.HasFlipVertically)
		{
			FlipVertically = other.FlipVertically;
		}
		if (other.HasMaxNumChannels)
		{
			MaxNumChannels = other.MaxNumChannels;
		}
		if (other.HasRowMajorMatrix)
		{
			RowMajorMatrix = other.RowMajorMatrix;
		}
		if (other.HasUseQuantizedTensors)
		{
			UseQuantizedTensors = other.UseQuantizedTensors;
		}
		if (other.outputTensorFloatRange_ != null)
		{
			if (outputTensorFloatRange_ == null)
			{
				OutputTensorFloatRange = new Types.TensorFloatRange();
			}
			OutputTensorFloatRange.MergeFrom(other.OutputTensorFloatRange);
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
			case 8u:
				ZeroCenter = ((ParseContext)(ref input)).ReadBool();
				break;
			case 16u:
				FlipVertically = ((ParseContext)(ref input)).ReadBool();
				break;
			case 24u:
				MaxNumChannels = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				RowMajorMatrix = ((ParseContext)(ref input)).ReadBool();
				break;
			case 40u:
				UseQuantizedTensors = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				UseCustomNormalization = ((ParseContext)(ref input)).ReadBool();
				break;
			case 61u:
				CustomDiv = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 69u:
				CustomSub = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 74u:
				if (outputTensorFloatRange_ == null)
				{
					OutputTensorFloatRange = new Types.TensorFloatRange();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)OutputTensorFloatRange);
				break;
			}
		}
	}
}
