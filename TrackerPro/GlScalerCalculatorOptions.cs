using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class GlScalerCalculatorOptions : IMessage<GlScalerCalculatorOptions>, IMessage, IEquatable<GlScalerCalculatorOptions>, IDeepCloneable<GlScalerCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, GlScalerCalculatorOptions> Ext = new Extension<CalculatorOptions, GlScalerCalculatorOptions>(166373014, FieldCodec.ForMessage<GlScalerCalculatorOptions>(1330984114u, Parser));
	}

	private static readonly MessageParser<GlScalerCalculatorOptions> _parser = new MessageParser<GlScalerCalculatorOptions>((Func<GlScalerCalculatorOptions>)(() => new GlScalerCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int OutputWidthFieldNumber = 1;

	private static readonly int OutputWidthDefaultValue = 0;

	private int outputWidth_;

	public const int OutputHeightFieldNumber = 2;

	private static readonly int OutputHeightDefaultValue = 0;

	private int outputHeight_;

	public const int OutputScaleFieldNumber = 7;

	private static readonly float OutputScaleDefaultValue = 1f;

	private float outputScale_;

	public const int RotationFieldNumber = 3;

	private static readonly int RotationDefaultValue = 0;

	private int rotation_;

	public const int FlipVerticalFieldNumber = 4;

	private static readonly bool FlipVerticalDefaultValue = false;

	private bool flipVertical_;

	public const int FlipHorizontalFieldNumber = 5;

	private static readonly bool FlipHorizontalDefaultValue = false;

	private bool flipHorizontal_;

	public const int ScaleModeFieldNumber = 6;

	private static readonly ScaleMode.Types.Mode ScaleModeDefaultValue = TrackerPro.ScaleMode.Types.Mode.Default;

	private ScaleMode.Types.Mode scaleMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GlScalerCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GlScalerCalculatorReflection.Descriptor.MessageTypes[0];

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
	public float OutputScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return outputScale_;
			}
			return OutputScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			outputScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputScale => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Rotation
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
	public bool FlipVertical
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return flipVertical_;
			}
			return FlipVerticalDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			flipVertical_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipVertical => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipHorizontal
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return flipHorizontal_;
			}
			return FlipHorizontalDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			flipHorizontal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipHorizontal => (_hasBits0 & 0x10) != 0;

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
	public GlScalerCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GlScalerCalculatorOptions(GlScalerCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		outputWidth_ = other.outputWidth_;
		outputHeight_ = other.outputHeight_;
		outputScale_ = other.outputScale_;
		rotation_ = other.rotation_;
		flipVertical_ = other.flipVertical_;
		flipHorizontal_ = other.flipHorizontal_;
		scaleMode_ = other.scaleMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GlScalerCalculatorOptions Clone()
	{
		return new GlScalerCalculatorOptions(this);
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
	public void ClearOutputScale()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotation()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipVertical()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipHorizontal()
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
	public override bool Equals(object other)
	{
		return Equals(other as GlScalerCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GlScalerCalculatorOptions other)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(OutputScale, other.OutputScale))
		{
			return false;
		}
		if (Rotation != other.Rotation)
		{
			return false;
		}
		if (FlipVertical != other.FlipVertical)
		{
			return false;
		}
		if (FlipHorizontal != other.FlipHorizontal)
		{
			return false;
		}
		if (ScaleMode != other.ScaleMode)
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
		if (HasOutputScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(OutputScale);
		}
		if (HasRotation)
		{
			num ^= Rotation.GetHashCode();
		}
		if (HasFlipVertical)
		{
			num ^= FlipVertical.GetHashCode();
		}
		if (HasFlipHorizontal)
		{
			num ^= FlipHorizontal.GetHashCode();
		}
		if (HasScaleMode)
		{
			num ^= ScaleMode.GetHashCode();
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
		if (HasRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(Rotation);
		}
		if (HasFlipVertical)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(FlipVertical);
		}
		if (HasFlipHorizontal)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(FlipHorizontal);
		}
		if (HasScaleMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteEnum((int)ScaleMode);
		}
		if (HasOutputScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(OutputScale);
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
		if (HasOutputScale)
		{
			num += 5;
		}
		if (HasRotation)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rotation);
		}
		if (HasFlipVertical)
		{
			num += 2;
		}
		if (HasFlipHorizontal)
		{
			num += 2;
		}
		if (HasScaleMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ScaleMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GlScalerCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasOutputWidth)
			{
				OutputWidth = other.OutputWidth;
			}
			if (other.HasOutputHeight)
			{
				OutputHeight = other.OutputHeight;
			}
			if (other.HasOutputScale)
			{
				OutputScale = other.OutputScale;
			}
			if (other.HasRotation)
			{
				Rotation = other.Rotation;
			}
			if (other.HasFlipVertical)
			{
				FlipVertical = other.FlipVertical;
			}
			if (other.HasFlipHorizontal)
			{
				FlipHorizontal = other.FlipHorizontal;
			}
			if (other.HasScaleMode)
			{
				ScaleMode = other.ScaleMode;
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
				OutputWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				OutputHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				Rotation = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				FlipVertical = ((ParseContext)(ref input)).ReadBool();
				break;
			case 40u:
				FlipHorizontal = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				ScaleMode = (ScaleMode.Types.Mode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 61u:
				OutputScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
