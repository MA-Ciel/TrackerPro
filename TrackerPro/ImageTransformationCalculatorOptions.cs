using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ImageTransformationCalculatorOptions : IMessage<ImageTransformationCalculatorOptions>, IMessage, IEquatable<ImageTransformationCalculatorOptions>, IDeepCloneable<ImageTransformationCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class Color : IMessage<Color>, IMessage, IEquatable<Color>, IDeepCloneable<Color>, IBufferMessage
		{
			private static readonly MessageParser<Color> _parser = new MessageParser<Color>((Func<Color>)(() => new Color()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int RedFieldNumber = 1;

			private static readonly int RedDefaultValue = 0;

			private int red_;

			public const int GreenFieldNumber = 2;

			private static readonly int GreenDefaultValue = 0;

			private int green_;

			public const int BlueFieldNumber = 3;

			private static readonly int BlueDefaultValue = 0;

			private int blue_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Color> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ImageTransformationCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Red
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return red_;
					}
					return RedDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					red_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRed => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Green
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return green_;
					}
					return GreenDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					green_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasGreen => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Blue
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return blue_;
					}
					return BlueDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					blue_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBlue => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color(Color other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				red_ = other.red_;
				green_ = other.green_;
				blue_ = other.blue_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color Clone()
			{
				return new Color(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRed()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearGreen()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBlue()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Color);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Color other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Red != other.Red)
				{
					return false;
				}
				if (Green != other.Green)
				{
					return false;
				}
				if (Blue != other.Blue)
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
				if (HasRed)
				{
					num ^= Red.GetHashCode();
				}
				if (HasGreen)
				{
					num ^= Green.GetHashCode();
				}
				if (HasBlue)
				{
					num ^= Blue.GetHashCode();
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
				if (HasRed)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(Red);
				}
				if (HasGreen)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(Green);
				}
				if (HasBlue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(Blue);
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
				if (HasRed)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Red);
				}
				if (HasGreen)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Green);
				}
				if (HasBlue)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Blue);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Color other)
			{
				if (other != null)
				{
					if (other.HasRed)
					{
						Red = other.Red;
					}
					if (other.HasGreen)
					{
						Green = other.Green;
					}
					if (other.HasBlue)
					{
						Blue = other.Blue;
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
						Red = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						Green = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						Blue = ((ParseContext)(ref input)).ReadInt32();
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
		public static readonly Extension<CalculatorOptions, ImageTransformationCalculatorOptions> Ext = new Extension<CalculatorOptions, ImageTransformationCalculatorOptions>(251952830, FieldCodec.ForMessage<ImageTransformationCalculatorOptions>(2015622642u, Parser));
	}

	private static readonly MessageParser<ImageTransformationCalculatorOptions> _parser = new MessageParser<ImageTransformationCalculatorOptions>((Func<ImageTransformationCalculatorOptions>)(() => new ImageTransformationCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int OutputWidthFieldNumber = 1;

	private static readonly int OutputWidthDefaultValue = 0;

	private int outputWidth_;

	public const int OutputHeightFieldNumber = 2;

	private static readonly int OutputHeightDefaultValue = 0;

	private int outputHeight_;

	public const int RotationModeFieldNumber = 3;

	private static readonly RotationMode.Types.Mode RotationModeDefaultValue = TrackerPro.RotationMode.Types.Mode.Unknown;

	private RotationMode.Types.Mode rotationMode_;

	public const int FlipVerticallyFieldNumber = 4;

	private static readonly bool FlipVerticallyDefaultValue = false;

	private bool flipVertically_;

	public const int FlipHorizontallyFieldNumber = 5;

	private static readonly bool FlipHorizontallyDefaultValue = false;

	private bool flipHorizontally_;

	public const int ScaleModeFieldNumber = 6;

	private static readonly ScaleMode.Types.Mode ScaleModeDefaultValue = TrackerPro.ScaleMode.Types.Mode.Default;

	private ScaleMode.Types.Mode scaleMode_;

	public const int ConstantPaddingFieldNumber = 7;

	private static readonly bool ConstantPaddingDefaultValue = true;

	private bool constantPadding_;

	public const int PaddingColorFieldNumber = 8;

	private Types.Color paddingColor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ImageTransformationCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ImageTransformationCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutputWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return outputWidth_;
			}
			return OutputWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			outputWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutputHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return outputHeight_;
			}
			return OutputHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			outputHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RotationMode.Types.Mode RotationMode
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return rotationMode_;
			}
			return RotationModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			rotationMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotationMode => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipVertically
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return flipVertically_;
			}
			return FlipVerticallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			flipVertically_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipVertically => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipHorizontally
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return flipHorizontally_;
			}
			return FlipHorizontallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			flipHorizontally_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipHorizontally => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScaleMode.Types.Mode ScaleMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return scaleMode_;
			}
			return ScaleModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			scaleMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScaleMode => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ConstantPadding
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return constantPadding_;
			}
			return ConstantPaddingDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			constantPadding_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasConstantPadding => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Color PaddingColor
	{
		get
		{
			return paddingColor_;
		}
		set
		{
			paddingColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageTransformationCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageTransformationCalculatorOptions(ImageTransformationCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		outputWidth_ = other.outputWidth_;
		outputHeight_ = other.outputHeight_;
		rotationMode_ = other.rotationMode_;
		flipVertically_ = other.flipVertically_;
		flipHorizontally_ = other.flipHorizontally_;
		scaleMode_ = other.scaleMode_;
		constantPadding_ = other.constantPadding_;
		paddingColor_ = ((other.paddingColor_ != null) ? other.paddingColor_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageTransformationCalculatorOptions Clone()
	{
		return new ImageTransformationCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotationMode()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipVertically()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipHorizontally()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScaleMode()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearConstantPadding()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ImageTransformationCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ImageTransformationCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OutputWidth != other.OutputWidth)
		{
			return false;
		}
		if (OutputHeight != other.OutputHeight)
		{
			return false;
		}
		if (RotationMode != other.RotationMode)
		{
			return false;
		}
		if (FlipVertically != other.FlipVertically)
		{
			return false;
		}
		if (FlipHorizontally != other.FlipHorizontally)
		{
			return false;
		}
		if (ScaleMode != other.ScaleMode)
		{
			return false;
		}
		if (ConstantPadding != other.ConstantPadding)
		{
			return false;
		}
		if (!object.Equals(PaddingColor, other.PaddingColor))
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
		if (HasOutputWidth)
		{
			num ^= OutputWidth.GetHashCode();
		}
		if (HasOutputHeight)
		{
			num ^= OutputHeight.GetHashCode();
		}
		if (HasRotationMode)
		{
			num ^= RotationMode.GetHashCode();
		}
		if (HasFlipVertically)
		{
			num ^= FlipVertically.GetHashCode();
		}
		if (HasFlipHorizontally)
		{
			num ^= FlipHorizontally.GetHashCode();
		}
		if (HasScaleMode)
		{
			num ^= ScaleMode.GetHashCode();
		}
		if (HasConstantPadding)
		{
			num ^= ConstantPadding.GetHashCode();
		}
		if (paddingColor_ != null)
		{
			num ^= PaddingColor.GetHashCode();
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
		if (HasOutputWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(OutputWidth);
		}
		if (HasOutputHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(OutputHeight);
		}
		if (HasRotationMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteEnum((int)RotationMode);
		}
		if (HasFlipVertically)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(FlipVertically);
		}
		if (HasFlipHorizontally)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(FlipHorizontally);
		}
		if (HasScaleMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteEnum((int)ScaleMode);
		}
		if (HasConstantPadding)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteBool(ConstantPadding);
		}
		if (paddingColor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)66);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)PaddingColor);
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
		if (HasOutputWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutputWidth);
		}
		if (HasOutputHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutputHeight);
		}
		if (HasRotationMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RotationMode);
		}
		if (HasFlipVertically)
		{
			num += 2;
		}
		if (HasFlipHorizontally)
		{
			num += 2;
		}
		if (HasScaleMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ScaleMode);
		}
		if (HasConstantPadding)
		{
			num += 2;
		}
		if (paddingColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PaddingColor);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ImageTransformationCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasOutputWidth)
		{
			OutputWidth = other.OutputWidth;
		}
		if (other.HasOutputHeight)
		{
			OutputHeight = other.OutputHeight;
		}
		if (other.HasRotationMode)
		{
			RotationMode = other.RotationMode;
		}
		if (other.HasFlipVertically)
		{
			FlipVertically = other.FlipVertically;
		}
		if (other.HasFlipHorizontally)
		{
			FlipHorizontally = other.FlipHorizontally;
		}
		if (other.HasScaleMode)
		{
			ScaleMode = other.ScaleMode;
		}
		if (other.HasConstantPadding)
		{
			ConstantPadding = other.ConstantPadding;
		}
		if (other.paddingColor_ != null)
		{
			if (paddingColor_ == null)
			{
				PaddingColor = new Types.Color();
			}
			PaddingColor.MergeFrom(other.PaddingColor);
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
				OutputWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				OutputHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				RotationMode = (RotationMode.Types.Mode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 32u:
				FlipVertically = ((ParseContext)(ref input)).ReadBool();
				break;
			case 40u:
				FlipHorizontally = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				ScaleMode = (ScaleMode.Types.Mode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 56u:
				ConstantPadding = ((ParseContext)(ref input)).ReadBool();
				break;
			case 66u:
				if (paddingColor_ == null)
				{
					PaddingColor = new Types.Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)PaddingColor);
				break;
			}
		}
	}
}
