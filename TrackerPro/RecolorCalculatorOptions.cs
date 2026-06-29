using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RecolorCalculatorOptions : IMessage<RecolorCalculatorOptions>, IMessage, IEquatable<RecolorCalculatorOptions>, IDeepCloneable<RecolorCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum MaskChannel
		{
			[OriginalName("UNKNOWN")]
			Unknown,
			[OriginalName("RED")]
			Red,
			[OriginalName("ALPHA")]
			Alpha
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, RecolorCalculatorOptions> Ext = new Extension<CalculatorOptions, RecolorCalculatorOptions>(252527117, FieldCodec.ForMessage<RecolorCalculatorOptions>(2020216938u, Parser));
	}

	private static readonly MessageParser<RecolorCalculatorOptions> _parser = new MessageParser<RecolorCalculatorOptions>((Func<RecolorCalculatorOptions>)(() => new RecolorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MaskChannelFieldNumber = 1;

	private static readonly Types.MaskChannel MaskChannelDefaultValue = Types.MaskChannel.Red;

	private Types.MaskChannel maskChannel_;

	public const int ColorFieldNumber = 2;

	private Color color_;

	public const int InvertMaskFieldNumber = 3;

	private static readonly bool InvertMaskDefaultValue = false;

	private bool invertMask_;

	public const int AdjustWithLuminanceFieldNumber = 4;

	private static readonly bool AdjustWithLuminanceDefaultValue = true;

	private bool adjustWithLuminance_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RecolorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RecolorCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MaskChannel MaskChannel
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return maskChannel_;
			}
			return MaskChannelDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			maskChannel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaskChannel => (_hasBits0 & 1) != 0;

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
	public bool InvertMask
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return invertMask_;
			}
			return InvertMaskDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			invertMask_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInvertMask => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AdjustWithLuminance
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return adjustWithLuminance_;
			}
			return AdjustWithLuminanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			adjustWithLuminance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAdjustWithLuminance => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecolorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecolorCalculatorOptions(RecolorCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		maskChannel_ = other.maskChannel_;
		color_ = ((other.color_ != null) ? other.color_.Clone() : null);
		invertMask_ = other.invertMask_;
		adjustWithLuminance_ = other.adjustWithLuminance_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecolorCalculatorOptions Clone()
	{
		return new RecolorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaskChannel()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInvertMask()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAdjustWithLuminance()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecolorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecolorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MaskChannel != other.MaskChannel)
		{
			return false;
		}
		if (!object.Equals(Color, other.Color))
		{
			return false;
		}
		if (InvertMask != other.InvertMask)
		{
			return false;
		}
		if (AdjustWithLuminance != other.AdjustWithLuminance)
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
		if (HasMaskChannel)
		{
			num ^= MaskChannel.GetHashCode();
		}
		if (color_ != null)
		{
			num ^= Color.GetHashCode();
		}
		if (HasInvertMask)
		{
			num ^= InvertMask.GetHashCode();
		}
		if (HasAdjustWithLuminance)
		{
			num ^= AdjustWithLuminance.GetHashCode();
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
		if (HasMaskChannel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)MaskChannel);
		}
		if (color_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Color);
		}
		if (HasInvertMask)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(InvertMask);
		}
		if (HasAdjustWithLuminance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(AdjustWithLuminance);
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
		if (HasMaskChannel)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MaskChannel);
		}
		if (color_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Color);
		}
		if (HasInvertMask)
		{
			num += 2;
		}
		if (HasAdjustWithLuminance)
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
	public void MergeFrom(RecolorCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasMaskChannel)
		{
			MaskChannel = other.MaskChannel;
		}
		if (other.color_ != null)
		{
			if (color_ == null)
			{
				Color = new Color();
			}
			Color.MergeFrom(other.Color);
		}
		if (other.HasInvertMask)
		{
			InvertMask = other.InvertMask;
		}
		if (other.HasAdjustWithLuminance)
		{
			AdjustWithLuminance = other.AdjustWithLuminance;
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
				MaskChannel = (Types.MaskChannel)((ParseContext)(ref input)).ReadEnum();
				break;
			case 18u:
				if (color_ == null)
				{
					Color = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Color);
				break;
			case 24u:
				InvertMask = ((ParseContext)(ref input)).ReadBool();
				break;
			case 32u:
				AdjustWithLuminance = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
