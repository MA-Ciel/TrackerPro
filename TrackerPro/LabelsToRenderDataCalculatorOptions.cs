using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LabelsToRenderDataCalculatorOptions : IMessage<LabelsToRenderDataCalculatorOptions>, IMessage, IEquatable<LabelsToRenderDataCalculatorOptions>, IDeepCloneable<LabelsToRenderDataCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Location
		{
			[OriginalName("TOP_LEFT")]
			TopLeft,
			[OriginalName("BOTTOM_LEFT")]
			BottomLeft
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, LabelsToRenderDataCalculatorOptions> Ext = new Extension<CalculatorOptions, LabelsToRenderDataCalculatorOptions>(271660364, FieldCodec.ForMessage<LabelsToRenderDataCalculatorOptions>(2173282914u, Parser));
	}

	private static readonly MessageParser<LabelsToRenderDataCalculatorOptions> _parser = new MessageParser<LabelsToRenderDataCalculatorOptions>((Func<LabelsToRenderDataCalculatorOptions>)(() => new LabelsToRenderDataCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ColorFieldNumber = 1;

	private static readonly FieldCodec<Color> _repeated_color_codec = FieldCodec.ForMessage<Color>(10u, TrackerPro.Color.Parser);

	private readonly RepeatedField<Color> color_ = new RepeatedField<Color>();

	public const int ThicknessFieldNumber = 2;

	private static readonly double ThicknessDefaultValue = 2.0;

	private double thickness_;

	public const int OutlineColorFieldNumber = 12;

	private static readonly FieldCodec<Color> _repeated_outlineColor_codec = FieldCodec.ForMessage<Color>(98u, TrackerPro.Color.Parser);

	private readonly RepeatedField<Color> outlineColor_ = new RepeatedField<Color>();

	public const int OutlineThicknessFieldNumber = 11;

	private static readonly double OutlineThicknessDefaultValue = 0.0;

	private double outlineThickness_;

	public const int FontHeightPxFieldNumber = 3;

	private static readonly int FontHeightPxDefaultValue = 50;

	private int fontHeightPx_;

	public const int HorizontalOffsetPxFieldNumber = 7;

	private static readonly int HorizontalOffsetPxDefaultValue = 0;

	private int horizontalOffsetPx_;

	public const int VerticalOffsetPxFieldNumber = 8;

	private static readonly int VerticalOffsetPxDefaultValue = 0;

	private int verticalOffsetPx_;

	public const int MaxNumLabelsFieldNumber = 4;

	private static readonly int MaxNumLabelsDefaultValue = 1;

	private int maxNumLabels_;

	public const int FontFaceFieldNumber = 5;

	private static readonly int FontFaceDefaultValue = 0;

	private int fontFace_;

	public const int LocationFieldNumber = 6;

	private static readonly Types.Location LocationDefaultValue = Types.Location.TopLeft;

	private Types.Location location_;

	public const int UseDisplayNameFieldNumber = 9;

	private static readonly bool UseDisplayNameDefaultValue = false;

	private bool useDisplayName_;

	public const int DisplayClassificationScoreFieldNumber = 10;

	private static readonly bool DisplayClassificationScoreDefaultValue = false;

	private bool displayClassificationScore_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LabelsToRenderDataCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LabelsToRenderDataCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Color> Color => color_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double Thickness
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return thickness_;
			}
			return ThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			thickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasThickness => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Color> OutlineColor => outlineColor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double OutlineThickness
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return outlineThickness_;
			}
			return OutlineThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			outlineThickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutlineThickness => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FontHeightPx
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return fontHeightPx_;
			}
			return FontHeightPxDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			fontHeightPx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFontHeightPx => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HorizontalOffsetPx
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return horizontalOffsetPx_;
			}
			return HorizontalOffsetPxDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			horizontalOffsetPx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHorizontalOffsetPx => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int VerticalOffsetPx
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return verticalOffsetPx_;
			}
			return VerticalOffsetPxDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			verticalOffsetPx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerticalOffsetPx => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxNumLabels
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return maxNumLabels_;
			}
			return MaxNumLabelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			maxNumLabels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxNumLabels => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FontFace
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return fontFace_;
			}
			return FontFaceDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			fontFace_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFontFace => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Location Location
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return location_;
			}
			return LocationDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			location_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLocation => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseDisplayName
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return useDisplayName_;
			}
			return UseDisplayNameDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			useDisplayName_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseDisplayName => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DisplayClassificationScore
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return displayClassificationScore_;
			}
			return DisplayClassificationScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			displayClassificationScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDisplayClassificationScore => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LabelsToRenderDataCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LabelsToRenderDataCalculatorOptions(LabelsToRenderDataCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		color_ = other.color_.Clone();
		thickness_ = other.thickness_;
		outlineColor_ = other.outlineColor_.Clone();
		outlineThickness_ = other.outlineThickness_;
		fontHeightPx_ = other.fontHeightPx_;
		horizontalOffsetPx_ = other.horizontalOffsetPx_;
		verticalOffsetPx_ = other.verticalOffsetPx_;
		maxNumLabels_ = other.maxNumLabels_;
		fontFace_ = other.fontFace_;
		location_ = other.location_;
		useDisplayName_ = other.useDisplayName_;
		displayClassificationScore_ = other.displayClassificationScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LabelsToRenderDataCalculatorOptions Clone()
	{
		return new LabelsToRenderDataCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThickness()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutlineThickness()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFontHeightPx()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHorizontalOffsetPx()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerticalOffsetPx()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxNumLabels()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFontFace()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLocation()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseDisplayName()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDisplayClassificationScore()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LabelsToRenderDataCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LabelsToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!color_.Equals(other.color_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Thickness, other.Thickness))
		{
			return false;
		}
		if (!outlineColor_.Equals(other.outlineColor_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(OutlineThickness, other.OutlineThickness))
		{
			return false;
		}
		if (FontHeightPx != other.FontHeightPx)
		{
			return false;
		}
		if (HorizontalOffsetPx != other.HorizontalOffsetPx)
		{
			return false;
		}
		if (VerticalOffsetPx != other.VerticalOffsetPx)
		{
			return false;
		}
		if (MaxNumLabels != other.MaxNumLabels)
		{
			return false;
		}
		if (FontFace != other.FontFace)
		{
			return false;
		}
		if (Location != other.Location)
		{
			return false;
		}
		if (UseDisplayName != other.UseDisplayName)
		{
			return false;
		}
		if (DisplayClassificationScore != other.DisplayClassificationScore)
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
		num ^= ((object)color_).GetHashCode();
		if (HasThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Thickness);
		}
		num ^= ((object)outlineColor_).GetHashCode();
		if (HasOutlineThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(OutlineThickness);
		}
		if (HasFontHeightPx)
		{
			num ^= FontHeightPx.GetHashCode();
		}
		if (HasHorizontalOffsetPx)
		{
			num ^= HorizontalOffsetPx.GetHashCode();
		}
		if (HasVerticalOffsetPx)
		{
			num ^= VerticalOffsetPx.GetHashCode();
		}
		if (HasMaxNumLabels)
		{
			num ^= MaxNumLabels.GetHashCode();
		}
		if (HasFontFace)
		{
			num ^= FontFace.GetHashCode();
		}
		if (HasLocation)
		{
			num ^= Location.GetHashCode();
		}
		if (HasUseDisplayName)
		{
			num ^= UseDisplayName.GetHashCode();
		}
		if (HasDisplayClassificationScore)
		{
			num ^= DisplayClassificationScore.GetHashCode();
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
		color_.WriteTo(ref output, _repeated_color_codec);
		if (HasThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)17);
			((WriteContext)(ref output)).WriteDouble(Thickness);
		}
		if (HasFontHeightPx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(FontHeightPx);
		}
		if (HasMaxNumLabels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(MaxNumLabels);
		}
		if (HasFontFace)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(FontFace);
		}
		if (HasLocation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteEnum((int)Location);
		}
		if (HasHorizontalOffsetPx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteInt32(HorizontalOffsetPx);
		}
		if (HasVerticalOffsetPx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteInt32(VerticalOffsetPx);
		}
		if (HasUseDisplayName)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteBool(UseDisplayName);
		}
		if (HasDisplayClassificationScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteBool(DisplayClassificationScore);
		}
		if (HasOutlineThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)89);
			((WriteContext)(ref output)).WriteDouble(OutlineThickness);
		}
		outlineColor_.WriteTo(ref output, _repeated_outlineColor_codec);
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
		num += color_.CalculateSize(_repeated_color_codec);
		if (HasThickness)
		{
			num += 9;
		}
		num += outlineColor_.CalculateSize(_repeated_outlineColor_codec);
		if (HasOutlineThickness)
		{
			num += 9;
		}
		if (HasFontHeightPx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FontHeightPx);
		}
		if (HasHorizontalOffsetPx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HorizontalOffsetPx);
		}
		if (HasVerticalOffsetPx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VerticalOffsetPx);
		}
		if (HasMaxNumLabels)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxNumLabels);
		}
		if (HasFontFace)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FontFace);
		}
		if (HasLocation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Location);
		}
		if (HasUseDisplayName)
		{
			num += 2;
		}
		if (HasDisplayClassificationScore)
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
	public void MergeFrom(LabelsToRenderDataCalculatorOptions other)
	{
		if (other != null)
		{
			color_.Add((IEnumerable<Color>)other.color_);
			if (other.HasThickness)
			{
				Thickness = other.Thickness;
			}
			outlineColor_.Add((IEnumerable<Color>)other.outlineColor_);
			if (other.HasOutlineThickness)
			{
				OutlineThickness = other.OutlineThickness;
			}
			if (other.HasFontHeightPx)
			{
				FontHeightPx = other.FontHeightPx;
			}
			if (other.HasHorizontalOffsetPx)
			{
				HorizontalOffsetPx = other.HorizontalOffsetPx;
			}
			if (other.HasVerticalOffsetPx)
			{
				VerticalOffsetPx = other.VerticalOffsetPx;
			}
			if (other.HasMaxNumLabels)
			{
				MaxNumLabels = other.MaxNumLabels;
			}
			if (other.HasFontFace)
			{
				FontFace = other.FontFace;
			}
			if (other.HasLocation)
			{
				Location = other.Location;
			}
			if (other.HasUseDisplayName)
			{
				UseDisplayName = other.UseDisplayName;
			}
			if (other.HasDisplayClassificationScore)
			{
				DisplayClassificationScore = other.DisplayClassificationScore;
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
			case 10u:
				color_.AddEntriesFrom(ref input, _repeated_color_codec);
				break;
			case 17u:
				Thickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 24u:
				FontHeightPx = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				MaxNumLabels = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 40u:
				FontFace = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 48u:
				Location = (Types.Location)((ParseContext)(ref input)).ReadEnum();
				break;
			case 56u:
				HorizontalOffsetPx = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 64u:
				VerticalOffsetPx = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 72u:
				UseDisplayName = ((ParseContext)(ref input)).ReadBool();
				break;
			case 80u:
				DisplayClassificationScore = ((ParseContext)(ref input)).ReadBool();
				break;
			case 89u:
				OutlineThickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 98u:
				outlineColor_.AddEntriesFrom(ref input, _repeated_outlineColor_codec);
				break;
			}
		}
	}
}
