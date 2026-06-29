using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TimedBoxListToRenderDataCalculatorOptions : IMessage<TimedBoxListToRenderDataCalculatorOptions>, IMessage, IEquatable<TimedBoxListToRenderDataCalculatorOptions>, IDeepCloneable<TimedBoxListToRenderDataCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TimedBoxListToRenderDataCalculatorOptions> Ext = new Extension<CalculatorOptions, TimedBoxListToRenderDataCalculatorOptions>(289899854, FieldCodec.ForMessage<TimedBoxListToRenderDataCalculatorOptions>(2319198834u, Parser));
	}

	private static readonly MessageParser<TimedBoxListToRenderDataCalculatorOptions> _parser = new MessageParser<TimedBoxListToRenderDataCalculatorOptions>((Func<TimedBoxListToRenderDataCalculatorOptions>)(() => new TimedBoxListToRenderDataCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int BoxColorFieldNumber = 1;

	private Color boxColor_;

	public const int ThicknessFieldNumber = 2;

	private static readonly double ThicknessDefaultValue = 1.0;

	private double thickness_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TimedBoxListToRenderDataCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TimedBoxListToRenderDataCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color BoxColor
	{
		get
		{
			return boxColor_;
		}
		set
		{
			boxColor_ = value;
		}
	}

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
	public TimedBoxListToRenderDataCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxListToRenderDataCalculatorOptions(TimedBoxListToRenderDataCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		boxColor_ = ((other.boxColor_ != null) ? other.boxColor_.Clone() : null);
		thickness_ = other.thickness_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxListToRenderDataCalculatorOptions Clone()
	{
		return new TimedBoxListToRenderDataCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThickness()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimedBoxListToRenderDataCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimedBoxListToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BoxColor, other.BoxColor))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Thickness, other.Thickness))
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
		if (boxColor_ != null)
		{
			num ^= BoxColor.GetHashCode();
		}
		if (HasThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Thickness);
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
		if (boxColor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)BoxColor);
		}
		if (HasThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)17);
			((WriteContext)(ref output)).WriteDouble(Thickness);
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
		if (boxColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoxColor);
		}
		if (HasThickness)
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
	public void MergeFrom(TimedBoxListToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.boxColor_ != null)
		{
			if (boxColor_ == null)
			{
				BoxColor = new Color();
			}
			BoxColor.MergeFrom(other.BoxColor);
		}
		if (other.HasThickness)
		{
			Thickness = other.Thickness;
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
			case 10u:
				if (boxColor_ == null)
				{
					BoxColor = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)BoxColor);
				break;
			case 17u:
				Thickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			}
		}
	}
}
