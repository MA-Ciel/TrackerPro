using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ImageToTensorCalculatorOptions : IMessage<ImageToTensorCalculatorOptions>, IMessage, IEquatable<ImageToTensorCalculatorOptions>, IDeepCloneable<ImageToTensorCalculatorOptions>, IBufferMessage
{
	public enum RangeOneofCase
	{
		None = 0,
		OutputTensorFloatRange = 4,
		OutputTensorIntRange = 7,
		OutputTensorUintRange = 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum BorderMode
		{
			[OriginalName("BORDER_UNSPECIFIED")]
			BorderUnspecified,
			[OriginalName("BORDER_ZERO")]
			BorderZero,
			[OriginalName("BORDER_REPLICATE")]
			BorderReplicate
		}

		public sealed class FloatRange : IMessage<FloatRange>, IMessage, IEquatable<FloatRange>, IDeepCloneable<FloatRange>, IBufferMessage
		{
			private static readonly MessageParser<FloatRange> _parser = new MessageParser<FloatRange>((Func<FloatRange>)(() => new FloatRange()));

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
			public static MessageParser<FloatRange> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ImageToTensorCalculatorOptions.Descriptor.NestedTypes[0];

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
			public FloatRange()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FloatRange(FloatRange other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				min_ = other.min_;
				max_ = other.max_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FloatRange Clone()
			{
				return new FloatRange(this);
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
				return Equals(other as FloatRange);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FloatRange other)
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
			public void MergeFrom(FloatRange other)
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

		public sealed class IntRange : IMessage<IntRange>, IMessage, IEquatable<IntRange>, IDeepCloneable<IntRange>, IBufferMessage
		{
			private static readonly MessageParser<IntRange> _parser = new MessageParser<IntRange>((Func<IntRange>)(() => new IntRange()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MinFieldNumber = 1;

			private static readonly long MinDefaultValue = 0L;

			private long min_;

			public const int MaxFieldNumber = 2;

			private static readonly long MaxDefaultValue = 0L;

			private long max_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IntRange> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ImageToTensorCalculatorOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long Min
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
			public long Max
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
			public IntRange()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IntRange(IntRange other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				min_ = other.min_;
				max_ = other.max_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IntRange Clone()
			{
				return new IntRange(this);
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
				return Equals(other as IntRange);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IntRange other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Min != other.Min)
				{
					return false;
				}
				if (Max != other.Max)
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
					num ^= Min.GetHashCode();
				}
				if (HasMax)
				{
					num ^= Max.GetHashCode();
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
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt64(Min);
				}
				if (HasMax)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt64(Max);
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
					num += 1 + CodedOutputStream.ComputeInt64Size(Min);
				}
				if (HasMax)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(Max);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IntRange other)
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
					case 8u:
						Min = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 16u:
						Max = ((ParseContext)(ref input)).ReadInt64();
						break;
					}
				}
			}
		}

		public sealed class UIntRange : IMessage<UIntRange>, IMessage, IEquatable<UIntRange>, IDeepCloneable<UIntRange>, IBufferMessage
		{
			private static readonly MessageParser<UIntRange> _parser = new MessageParser<UIntRange>((Func<UIntRange>)(() => new UIntRange()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MinFieldNumber = 1;

			private static readonly ulong MinDefaultValue = 0uL;

			private ulong min_;

			public const int MaxFieldNumber = 2;

			private static readonly ulong MaxDefaultValue = 0uL;

			private ulong max_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<UIntRange> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ImageToTensorCalculatorOptions.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ulong Min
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
			public ulong Max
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
			public UIntRange()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public UIntRange(UIntRange other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				min_ = other.min_;
				max_ = other.max_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public UIntRange Clone()
			{
				return new UIntRange(this);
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
				return Equals(other as UIntRange);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(UIntRange other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Min != other.Min)
				{
					return false;
				}
				if (Max != other.Max)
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
					num ^= Min.GetHashCode();
				}
				if (HasMax)
				{
					num ^= Max.GetHashCode();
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
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteUInt64(Min);
				}
				if (HasMax)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteUInt64(Max);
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
					num += 1 + CodedOutputStream.ComputeUInt64Size(Min);
				}
				if (HasMax)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(Max);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(UIntRange other)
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
					case 8u:
						Min = ((ParseContext)(ref input)).ReadUInt64();
						break;
					case 16u:
						Max = ((ParseContext)(ref input)).ReadUInt64();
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
		public static readonly Extension<CalculatorOptions, ImageToTensorCalculatorOptions> Ext = new Extension<CalculatorOptions, ImageToTensorCalculatorOptions>(334361939, FieldCodec.ForMessage<ImageToTensorCalculatorOptions>(2674895514u, Parser));
	}

	private static readonly MessageParser<ImageToTensorCalculatorOptions> _parser = new MessageParser<ImageToTensorCalculatorOptions>((Func<ImageToTensorCalculatorOptions>)(() => new ImageToTensorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int OutputTensorWidthFieldNumber = 1;

	private static readonly int OutputTensorWidthDefaultValue = 0;

	private int outputTensorWidth_;

	public const int OutputTensorHeightFieldNumber = 2;

	private static readonly int OutputTensorHeightDefaultValue = 0;

	private int outputTensorHeight_;

	public const int KeepAspectRatioFieldNumber = 3;

	private static readonly bool KeepAspectRatioDefaultValue = false;

	private bool keepAspectRatio_;

	public const int OutputTensorFloatRangeFieldNumber = 4;

	public const int OutputTensorIntRangeFieldNumber = 7;

	public const int OutputTensorUintRangeFieldNumber = 8;

	public const int GpuOriginFieldNumber = 5;

	private static readonly GpuOrigin.Types.Mode GpuOriginDefaultValue = TrackerPro.GpuOrigin.Types.Mode.Default;

	private GpuOrigin.Types.Mode gpuOrigin_;

	public const int BorderModeFieldNumber = 6;

	private static readonly Types.BorderMode BorderModeDefaultValue = Types.BorderMode.BorderUnspecified;

	private Types.BorderMode borderMode_;

	private object range_;

	private RangeOneofCase rangeCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ImageToTensorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ImageToTensorCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutputTensorWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return outputTensorWidth_;
			}
			return OutputTensorWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			outputTensorWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputTensorWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutputTensorHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return outputTensorHeight_;
			}
			return OutputTensorHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			outputTensorHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputTensorHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KeepAspectRatio
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return keepAspectRatio_;
			}
			return KeepAspectRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			keepAspectRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKeepAspectRatio => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FloatRange OutputTensorFloatRange
	{
		get
		{
			if (rangeCase_ != RangeOneofCase.OutputTensorFloatRange)
			{
				return null;
			}
			return (Types.FloatRange)range_;
		}
		set
		{
			range_ = value;
			rangeCase_ = ((value != null) ? RangeOneofCase.OutputTensorFloatRange : RangeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.IntRange OutputTensorIntRange
	{
		get
		{
			if (rangeCase_ != RangeOneofCase.OutputTensorIntRange)
			{
				return null;
			}
			return (Types.IntRange)range_;
		}
		set
		{
			range_ = value;
			rangeCase_ = ((value != null) ? RangeOneofCase.OutputTensorIntRange : RangeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.UIntRange OutputTensorUintRange
	{
		get
		{
			if (rangeCase_ != RangeOneofCase.OutputTensorUintRange)
			{
				return null;
			}
			return (Types.UIntRange)range_;
		}
		set
		{
			range_ = value;
			rangeCase_ = ((value != null) ? RangeOneofCase.OutputTensorUintRange : RangeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuOrigin.Types.Mode GpuOrigin
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return gpuOrigin_;
			}
			return GpuOriginDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			gpuOrigin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGpuOrigin => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BorderMode BorderMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return borderMode_;
			}
			return BorderModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			borderMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBorderMode => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RangeOneofCase RangeCase => rangeCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageToTensorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageToTensorCalculatorOptions(ImageToTensorCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		outputTensorWidth_ = other.outputTensorWidth_;
		outputTensorHeight_ = other.outputTensorHeight_;
		keepAspectRatio_ = other.keepAspectRatio_;
		gpuOrigin_ = other.gpuOrigin_;
		borderMode_ = other.borderMode_;
		switch (other.RangeCase)
		{
		case RangeOneofCase.OutputTensorFloatRange:
			OutputTensorFloatRange = other.OutputTensorFloatRange.Clone();
			break;
		case RangeOneofCase.OutputTensorIntRange:
			OutputTensorIntRange = other.OutputTensorIntRange.Clone();
			break;
		case RangeOneofCase.OutputTensorUintRange:
			OutputTensorUintRange = other.OutputTensorUintRange.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageToTensorCalculatorOptions Clone()
	{
		return new ImageToTensorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputTensorWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputTensorHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKeepAspectRatio()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGpuOrigin()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBorderMode()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRange()
	{
		rangeCase_ = RangeOneofCase.None;
		range_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ImageToTensorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ImageToTensorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OutputTensorWidth != other.OutputTensorWidth)
		{
			return false;
		}
		if (OutputTensorHeight != other.OutputTensorHeight)
		{
			return false;
		}
		if (KeepAspectRatio != other.KeepAspectRatio)
		{
			return false;
		}
		if (!object.Equals(OutputTensorFloatRange, other.OutputTensorFloatRange))
		{
			return false;
		}
		if (!object.Equals(OutputTensorIntRange, other.OutputTensorIntRange))
		{
			return false;
		}
		if (!object.Equals(OutputTensorUintRange, other.OutputTensorUintRange))
		{
			return false;
		}
		if (GpuOrigin != other.GpuOrigin)
		{
			return false;
		}
		if (BorderMode != other.BorderMode)
		{
			return false;
		}
		if (RangeCase != other.RangeCase)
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
		if (HasOutputTensorWidth)
		{
			num ^= OutputTensorWidth.GetHashCode();
		}
		if (HasOutputTensorHeight)
		{
			num ^= OutputTensorHeight.GetHashCode();
		}
		if (HasKeepAspectRatio)
		{
			num ^= KeepAspectRatio.GetHashCode();
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorFloatRange)
		{
			num ^= OutputTensorFloatRange.GetHashCode();
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorIntRange)
		{
			num ^= OutputTensorIntRange.GetHashCode();
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorUintRange)
		{
			num ^= OutputTensorUintRange.GetHashCode();
		}
		if (HasGpuOrigin)
		{
			num ^= GpuOrigin.GetHashCode();
		}
		if (HasBorderMode)
		{
			num ^= BorderMode.GetHashCode();
		}
		num ^= (int)rangeCase_;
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
		if (HasOutputTensorWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(OutputTensorWidth);
		}
		if (HasOutputTensorHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(OutputTensorHeight);
		}
		if (HasKeepAspectRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(KeepAspectRatio);
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorFloatRange)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)OutputTensorFloatRange);
		}
		if (HasGpuOrigin)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteEnum((int)GpuOrigin);
		}
		if (HasBorderMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteEnum((int)BorderMode);
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorIntRange)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)58);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)OutputTensorIntRange);
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorUintRange)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)66);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)OutputTensorUintRange);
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
		if (HasOutputTensorWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutputTensorWidth);
		}
		if (HasOutputTensorHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutputTensorHeight);
		}
		if (HasKeepAspectRatio)
		{
			num += 2;
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorFloatRange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OutputTensorFloatRange);
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorIntRange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OutputTensorIntRange);
		}
		if (rangeCase_ == RangeOneofCase.OutputTensorUintRange)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OutputTensorUintRange);
		}
		if (HasGpuOrigin)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GpuOrigin);
		}
		if (HasBorderMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BorderMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ImageToTensorCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasOutputTensorWidth)
		{
			OutputTensorWidth = other.OutputTensorWidth;
		}
		if (other.HasOutputTensorHeight)
		{
			OutputTensorHeight = other.OutputTensorHeight;
		}
		if (other.HasKeepAspectRatio)
		{
			KeepAspectRatio = other.KeepAspectRatio;
		}
		if (other.HasGpuOrigin)
		{
			GpuOrigin = other.GpuOrigin;
		}
		if (other.HasBorderMode)
		{
			BorderMode = other.BorderMode;
		}
		switch (other.RangeCase)
		{
		case RangeOneofCase.OutputTensorFloatRange:
			if (OutputTensorFloatRange == null)
			{
				OutputTensorFloatRange = new Types.FloatRange();
			}
			OutputTensorFloatRange.MergeFrom(other.OutputTensorFloatRange);
			break;
		case RangeOneofCase.OutputTensorIntRange:
			if (OutputTensorIntRange == null)
			{
				OutputTensorIntRange = new Types.IntRange();
			}
			OutputTensorIntRange.MergeFrom(other.OutputTensorIntRange);
			break;
		case RangeOneofCase.OutputTensorUintRange:
			if (OutputTensorUintRange == null)
			{
				OutputTensorUintRange = new Types.UIntRange();
			}
			OutputTensorUintRange.MergeFrom(other.OutputTensorUintRange);
			break;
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
				OutputTensorWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				OutputTensorHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				KeepAspectRatio = ((ParseContext)(ref input)).ReadBool();
				break;
			case 34u:
			{
				Types.FloatRange floatRange = new Types.FloatRange();
				if (rangeCase_ == RangeOneofCase.OutputTensorFloatRange)
				{
					floatRange.MergeFrom(OutputTensorFloatRange);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)floatRange);
				OutputTensorFloatRange = floatRange;
				break;
			}
			case 40u:
				GpuOrigin = (GpuOrigin.Types.Mode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 48u:
				BorderMode = (Types.BorderMode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 58u:
			{
				Types.IntRange intRange = new Types.IntRange();
				if (rangeCase_ == RangeOneofCase.OutputTensorIntRange)
				{
					intRange.MergeFrom(OutputTensorIntRange);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)intRange);
				OutputTensorIntRange = intRange;
				break;
			}
			case 66u:
			{
				Types.UIntRange uIntRange = new Types.UIntRange();
				if (rangeCase_ == RangeOneofCase.OutputTensorUintRange)
				{
					uIntRange.MergeFrom(OutputTensorUintRange);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)uIntRange);
				OutputTensorUintRange = uIntRange;
				break;
			}
			}
		}
	}
}
