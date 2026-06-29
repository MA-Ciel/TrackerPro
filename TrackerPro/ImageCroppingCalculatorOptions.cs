using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ImageCroppingCalculatorOptions : IMessage<ImageCroppingCalculatorOptions>, IMessage, IEquatable<ImageCroppingCalculatorOptions>, IDeepCloneable<ImageCroppingCalculatorOptions>, IBufferMessage
{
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
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, ImageCroppingCalculatorOptions> Ext = new Extension<CalculatorOptions, ImageCroppingCalculatorOptions>(262466399, FieldCodec.ForMessage<ImageCroppingCalculatorOptions>(2099731194u, Parser));
	}

	private static readonly MessageParser<ImageCroppingCalculatorOptions> _parser = new MessageParser<ImageCroppingCalculatorOptions>((Func<ImageCroppingCalculatorOptions>)(() => new ImageCroppingCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int WidthFieldNumber = 1;

	private static readonly int WidthDefaultValue = 0;

	private int width_;

	public const int HeightFieldNumber = 2;

	private static readonly int HeightDefaultValue = 0;

	private int height_;

	public const int RotationFieldNumber = 3;

	private static readonly float RotationDefaultValue = 0f;

	private float rotation_;

	public const int NormWidthFieldNumber = 4;

	private static readonly float NormWidthDefaultValue = 0f;

	private float normWidth_;

	public const int NormHeightFieldNumber = 5;

	private static readonly float NormHeightDefaultValue = 0f;

	private float normHeight_;

	public const int NormCenterXFieldNumber = 6;

	private static readonly float NormCenterXDefaultValue = 0f;

	private float normCenterX_;

	public const int NormCenterYFieldNumber = 7;

	private static readonly float NormCenterYDefaultValue = 0f;

	private float normCenterY_;

	public const int BorderModeFieldNumber = 8;

	private static readonly Types.BorderMode BorderModeDefaultValue = Types.BorderMode.BorderZero;

	private Types.BorderMode borderMode_;

	public const int OutputMaxWidthFieldNumber = 9;

	private static readonly int OutputMaxWidthDefaultValue = 0;

	private int outputMaxWidth_;

	public const int OutputMaxHeightFieldNumber = 10;

	private static readonly int OutputMaxHeightDefaultValue = 0;

	private int outputMaxHeight_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ImageCroppingCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ImageCroppingCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Width
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return width_;
			}
			return WidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			width_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Height
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return height_;
			}
			return HeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			height_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Rotation
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return rotation_;
			}
			return RotationDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotation => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormWidth
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return normWidth_;
			}
			return NormWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			normWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormWidth => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormHeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return normHeight_;
			}
			return NormHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			normHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormHeight => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormCenterX
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return normCenterX_;
			}
			return NormCenterXDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			normCenterX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormCenterX => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormCenterY
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return normCenterY_;
			}
			return NormCenterYDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			normCenterY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormCenterY => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BorderMode BorderMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return borderMode_;
			}
			return BorderModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			borderMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBorderMode => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutputMaxWidth
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return outputMaxWidth_;
			}
			return OutputMaxWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			outputMaxWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputMaxWidth => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutputMaxHeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return outputMaxHeight_;
			}
			return OutputMaxHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			outputMaxHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputMaxHeight => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageCroppingCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageCroppingCalculatorOptions(ImageCroppingCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		width_ = other.width_;
		height_ = other.height_;
		rotation_ = other.rotation_;
		normWidth_ = other.normWidth_;
		normHeight_ = other.normHeight_;
		normCenterX_ = other.normCenterX_;
		normCenterY_ = other.normCenterY_;
		borderMode_ = other.borderMode_;
		outputMaxWidth_ = other.outputMaxWidth_;
		outputMaxHeight_ = other.outputMaxHeight_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageCroppingCalculatorOptions Clone()
	{
		return new ImageCroppingCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotation()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormWidth()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormHeight()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormCenterX()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormCenterY()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBorderMode()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputMaxWidth()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputMaxHeight()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ImageCroppingCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ImageCroppingCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Width != other.Width)
		{
			return false;
		}
		if (Height != other.Height)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormWidth, other.NormWidth))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormHeight, other.NormHeight))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormCenterX, other.NormCenterX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormCenterY, other.NormCenterY))
		{
			return false;
		}
		if (BorderMode != other.BorderMode)
		{
			return false;
		}
		if (OutputMaxWidth != other.OutputMaxWidth)
		{
			return false;
		}
		if (OutputMaxHeight != other.OutputMaxHeight)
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
		if (HasWidth)
		{
			num ^= Width.GetHashCode();
		}
		if (HasHeight)
		{
			num ^= Height.GetHashCode();
		}
		if (HasRotation)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Rotation);
		}
		if (HasNormWidth)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormWidth);
		}
		if (HasNormHeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormHeight);
		}
		if (HasNormCenterX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormCenterX);
		}
		if (HasNormCenterY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormCenterY);
		}
		if (HasBorderMode)
		{
			num ^= BorderMode.GetHashCode();
		}
		if (HasOutputMaxWidth)
		{
			num ^= OutputMaxWidth.GetHashCode();
		}
		if (HasOutputMaxHeight)
		{
			num ^= OutputMaxHeight.GetHashCode();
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
		if (HasWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(Width);
		}
		if (HasHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(Height);
		}
		if (HasRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Rotation);
		}
		if (HasNormWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(NormWidth);
		}
		if (HasNormHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(NormHeight);
		}
		if (HasNormCenterX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(NormCenterX);
		}
		if (HasNormCenterY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(NormCenterY);
		}
		if (HasBorderMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteEnum((int)BorderMode);
		}
		if (HasOutputMaxWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteInt32(OutputMaxWidth);
		}
		if (HasOutputMaxHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteInt32(OutputMaxHeight);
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
		if (HasWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Width);
		}
		if (HasHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Height);
		}
		if (HasRotation)
		{
			num += 5;
		}
		if (HasNormWidth)
		{
			num += 5;
		}
		if (HasNormHeight)
		{
			num += 5;
		}
		if (HasNormCenterX)
		{
			num += 5;
		}
		if (HasNormCenterY)
		{
			num += 5;
		}
		if (HasBorderMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BorderMode);
		}
		if (HasOutputMaxWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutputMaxWidth);
		}
		if (HasOutputMaxHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutputMaxHeight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ImageCroppingCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasWidth)
			{
				Width = other.Width;
			}
			if (other.HasHeight)
			{
				Height = other.Height;
			}
			if (other.HasRotation)
			{
				Rotation = other.Rotation;
			}
			if (other.HasNormWidth)
			{
				NormWidth = other.NormWidth;
			}
			if (other.HasNormHeight)
			{
				NormHeight = other.NormHeight;
			}
			if (other.HasNormCenterX)
			{
				NormCenterX = other.NormCenterX;
			}
			if (other.HasNormCenterY)
			{
				NormCenterY = other.NormCenterY;
			}
			if (other.HasBorderMode)
			{
				BorderMode = other.BorderMode;
			}
			if (other.HasOutputMaxWidth)
			{
				OutputMaxWidth = other.OutputMaxWidth;
			}
			if (other.HasOutputMaxHeight)
			{
				OutputMaxHeight = other.OutputMaxHeight;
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
				Width = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				Height = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 29u:
				Rotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				NormWidth = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				NormHeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				NormCenterX = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				NormCenterY = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 64u:
				BorderMode = (Types.BorderMode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 72u:
				OutputMaxWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 80u:
				OutputMaxHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
