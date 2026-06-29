using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class DetectionsToRenderDataCalculatorOptions : IMessage<DetectionsToRenderDataCalculatorOptions>, IMessage, IEquatable<DetectionsToRenderDataCalculatorOptions>, IDeepCloneable<DetectionsToRenderDataCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, DetectionsToRenderDataCalculatorOptions> Ext = new Extension<CalculatorOptions, DetectionsToRenderDataCalculatorOptions>(248360806, FieldCodec.ForMessage<DetectionsToRenderDataCalculatorOptions>(1986886450u, Parser));
	}

	private static readonly MessageParser<DetectionsToRenderDataCalculatorOptions> _parser = new MessageParser<DetectionsToRenderDataCalculatorOptions>((Func<DetectionsToRenderDataCalculatorOptions>)(() => new DetectionsToRenderDataCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ProduceEmptyPacketFieldNumber = 1;

	private static readonly bool ProduceEmptyPacketDefaultValue = true;

	private bool produceEmptyPacket_;

	public const int TextDelimiterFieldNumber = 2;

	private static readonly string TextDelimiterDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("LA=="), 0, 1);

	private string textDelimiter_;

	public const int OneLabelPerLineFieldNumber = 3;

	private static readonly bool OneLabelPerLineDefaultValue = false;

	private bool oneLabelPerLine_;

	public const int TextFieldNumber = 4;

	private RenderAnnotation.Types.Text text_;

	public const int ThicknessFieldNumber = 5;

	private static readonly double ThicknessDefaultValue = 1.0;

	private double thickness_;

	public const int ColorFieldNumber = 6;

	private Color color_;

	public const int SceneClassFieldNumber = 7;

	private static readonly string SceneClassDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("REVURUNUSU9O"), 0, 9);

	private string sceneClass_;

	public const int RenderDetectionIdFieldNumber = 8;

	private static readonly bool RenderDetectionIdDefaultValue = false;

	private bool renderDetectionId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DetectionsToRenderDataCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DetectionsToRenderDataCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ProduceEmptyPacket
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return produceEmptyPacket_;
			}
			return ProduceEmptyPacketDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			produceEmptyPacket_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProduceEmptyPacket => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TextDelimiter
	{
		get
		{
			return textDelimiter_ ?? TextDelimiterDefaultValue;
		}
		set
		{
			textDelimiter_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTextDelimiter => textDelimiter_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OneLabelPerLine
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return oneLabelPerLine_;
			}
			return OneLabelPerLineDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			oneLabelPerLine_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOneLabelPerLine => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderAnnotation.Types.Text Text
	{
		get
		{
			return text_;
		}
		set
		{
			text_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double Thickness
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return thickness_;
			}
			return ThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			thickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasThickness => (_hasBits0 & 4) != 0;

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
	public string SceneClass
	{
		get
		{
			return sceneClass_ ?? SceneClassDefaultValue;
		}
		set
		{
			sceneClass_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSceneClass => sceneClass_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RenderDetectionId
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return renderDetectionId_;
			}
			return RenderDetectionIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			renderDetectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRenderDetectionId => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionsToRenderDataCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionsToRenderDataCalculatorOptions(DetectionsToRenderDataCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		produceEmptyPacket_ = other.produceEmptyPacket_;
		textDelimiter_ = other.textDelimiter_;
		oneLabelPerLine_ = other.oneLabelPerLine_;
		text_ = ((other.text_ != null) ? other.text_.Clone() : null);
		thickness_ = other.thickness_;
		color_ = ((other.color_ != null) ? other.color_.Clone() : null);
		sceneClass_ = other.sceneClass_;
		renderDetectionId_ = other.renderDetectionId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionsToRenderDataCalculatorOptions Clone()
	{
		return new DetectionsToRenderDataCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProduceEmptyPacket()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTextDelimiter()
	{
		textDelimiter_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOneLabelPerLine()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThickness()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSceneClass()
	{
		sceneClass_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRenderDetectionId()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionsToRenderDataCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionsToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ProduceEmptyPacket != other.ProduceEmptyPacket)
		{
			return false;
		}
		if (TextDelimiter != other.TextDelimiter)
		{
			return false;
		}
		if (OneLabelPerLine != other.OneLabelPerLine)
		{
			return false;
		}
		if (!object.Equals(Text, other.Text))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Thickness, other.Thickness))
		{
			return false;
		}
		if (!object.Equals(Color, other.Color))
		{
			return false;
		}
		if (SceneClass != other.SceneClass)
		{
			return false;
		}
		if (RenderDetectionId != other.RenderDetectionId)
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
		if (HasProduceEmptyPacket)
		{
			num ^= ProduceEmptyPacket.GetHashCode();
		}
		if (HasTextDelimiter)
		{
			num ^= TextDelimiter.GetHashCode();
		}
		if (HasOneLabelPerLine)
		{
			num ^= OneLabelPerLine.GetHashCode();
		}
		if (text_ != null)
		{
			num ^= Text.GetHashCode();
		}
		if (HasThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Thickness);
		}
		if (color_ != null)
		{
			num ^= Color.GetHashCode();
		}
		if (HasSceneClass)
		{
			num ^= SceneClass.GetHashCode();
		}
		if (HasRenderDetectionId)
		{
			num ^= RenderDetectionId.GetHashCode();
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
		if (HasProduceEmptyPacket)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(ProduceEmptyPacket);
		}
		if (HasTextDelimiter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteString(TextDelimiter);
		}
		if (HasOneLabelPerLine)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(OneLabelPerLine);
		}
		if (text_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Text);
		}
		if (HasThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)41);
			((WriteContext)(ref output)).WriteDouble(Thickness);
		}
		if (color_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)50);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Color);
		}
		if (HasSceneClass)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)58);
			((WriteContext)(ref output)).WriteString(SceneClass);
		}
		if (HasRenderDetectionId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteBool(RenderDetectionId);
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
		if (HasProduceEmptyPacket)
		{
			num += 2;
		}
		if (HasTextDelimiter)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TextDelimiter);
		}
		if (HasOneLabelPerLine)
		{
			num += 2;
		}
		if (text_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Text);
		}
		if (HasThickness)
		{
			num += 9;
		}
		if (color_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Color);
		}
		if (HasSceneClass)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneClass);
		}
		if (HasRenderDetectionId)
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
	public void MergeFrom(DetectionsToRenderDataCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasProduceEmptyPacket)
		{
			ProduceEmptyPacket = other.ProduceEmptyPacket;
		}
		if (other.HasTextDelimiter)
		{
			TextDelimiter = other.TextDelimiter;
		}
		if (other.HasOneLabelPerLine)
		{
			OneLabelPerLine = other.OneLabelPerLine;
		}
		if (other.text_ != null)
		{
			if (text_ == null)
			{
				Text = new RenderAnnotation.Types.Text();
			}
			Text.MergeFrom(other.Text);
		}
		if (other.HasThickness)
		{
			Thickness = other.Thickness;
		}
		if (other.color_ != null)
		{
			if (color_ == null)
			{
				Color = new Color();
			}
			Color.MergeFrom(other.Color);
		}
		if (other.HasSceneClass)
		{
			SceneClass = other.SceneClass;
		}
		if (other.HasRenderDetectionId)
		{
			RenderDetectionId = other.RenderDetectionId;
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
				ProduceEmptyPacket = ((ParseContext)(ref input)).ReadBool();
				break;
			case 18u:
				TextDelimiter = ((ParseContext)(ref input)).ReadString();
				break;
			case 24u:
				OneLabelPerLine = ((ParseContext)(ref input)).ReadBool();
				break;
			case 34u:
				if (text_ == null)
				{
					Text = new RenderAnnotation.Types.Text();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Text);
				break;
			case 41u:
				Thickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 50u:
				if (color_ == null)
				{
					Color = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Color);
				break;
			case 58u:
				SceneClass = ((ParseContext)(ref input)).ReadString();
				break;
			case 64u:
				RenderDetectionId = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
