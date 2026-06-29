using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RectToRenderDataCalculatorOptions : IMessage<RectToRenderDataCalculatorOptions>, IMessage, IEquatable<RectToRenderDataCalculatorOptions>, IDeepCloneable<RectToRenderDataCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, RectToRenderDataCalculatorOptions> Ext = new Extension<CalculatorOptions, RectToRenderDataCalculatorOptions>(262270380, FieldCodec.ForMessage<RectToRenderDataCalculatorOptions>(2098163042u, Parser));
	}

	private static readonly MessageParser<RectToRenderDataCalculatorOptions> _parser = new MessageParser<RectToRenderDataCalculatorOptions>((Func<RectToRenderDataCalculatorOptions>)(() => new RectToRenderDataCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FilledFieldNumber = 1;

	private static readonly bool FilledDefaultValue = false;

	private bool filled_;

	public const int ColorFieldNumber = 2;

	private Color color_;

	public const int ThicknessFieldNumber = 3;

	private static readonly double ThicknessDefaultValue = 1.0;

	private double thickness_;

	public const int OvalFieldNumber = 4;

	private static readonly bool OvalDefaultValue = false;

	private bool oval_;

	public const int TopLeftThicknessFieldNumber = 5;

	private static readonly double TopLeftThicknessDefaultValue = 0.0;

	private double topLeftThickness_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RectToRenderDataCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RectToRenderDataCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Filled
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return filled_;
			}
			return FilledDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			filled_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFilled => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color Color
	{
		get
		{
			return color_;
		}
		set
		{
			color_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double Thickness
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return thickness_;
			}
			return ThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			thickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasThickness => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Oval
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return oval_;
			}
			return OvalDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			oval_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOval => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double TopLeftThickness
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return topLeftThickness_;
			}
			return TopLeftThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			topLeftThickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTopLeftThickness => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectToRenderDataCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectToRenderDataCalculatorOptions(RectToRenderDataCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		filled_ = other.filled_;
		color_ = ((other.color_ != null) ? other.color_.Clone() : null);
		thickness_ = other.thickness_;
		oval_ = other.oval_;
		topLeftThickness_ = other.topLeftThickness_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectToRenderDataCalculatorOptions Clone()
	{
		return new RectToRenderDataCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFilled()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThickness()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOval()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTopLeftThickness()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RectToRenderDataCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RectToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Filled != other.Filled)
		{
			return false;
		}
		if (!object.Equals(Color, other.Color))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Thickness, other.Thickness))
		{
			return false;
		}
		if (Oval != other.Oval)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(TopLeftThickness, other.TopLeftThickness))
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
		if (HasFilled)
		{
			num ^= Filled.GetHashCode();
		}
		if (color_ != null)
		{
			num ^= Color.GetHashCode();
		}
		if (HasThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Thickness);
		}
		if (HasOval)
		{
			num ^= Oval.GetHashCode();
		}
		if (HasTopLeftThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(TopLeftThickness);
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
		if (HasFilled)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(Filled);
		}
		if (color_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Color);
		}
		if (HasThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)25);
			((WriteContext)(ref output)).WriteDouble(Thickness);
		}
		if (HasOval)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(Oval);
		}
		if (HasTopLeftThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)41);
			((WriteContext)(ref output)).WriteDouble(TopLeftThickness);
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
		if (HasFilled)
		{
			num += 2;
		}
		if (color_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Color);
		}
		if (HasThickness)
		{
			num += 9;
		}
		if (HasOval)
		{
			num += 2;
		}
		if (HasTopLeftThickness)
		{
			num += 9;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RectToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasFilled)
		{
			Filled = other.Filled;
		}
		if (other.color_ != null)
		{
			if (color_ == null)
			{
				Color = new Color();
			}
			Color.MergeFrom(other.Color);
		}
		if (other.HasThickness)
		{
			Thickness = other.Thickness;
		}
		if (other.HasOval)
		{
			Oval = other.Oval;
		}
		if (other.HasTopLeftThickness)
		{
			TopLeftThickness = other.TopLeftThickness;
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
				Filled = ((ParseContext)(ref input)).ReadBool();
				break;
			case 18u:
				if (color_ == null)
				{
					Color = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Color);
				break;
			case 25u:
				Thickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 32u:
				Oval = ((ParseContext)(ref input)).ReadBool();
				break;
			case 41u:
				TopLeftThickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			}
		}
	}
}
