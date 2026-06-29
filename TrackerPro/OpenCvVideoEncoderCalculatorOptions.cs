using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class OpenCvVideoEncoderCalculatorOptions : IMessage<OpenCvVideoEncoderCalculatorOptions>, IMessage, IEquatable<OpenCvVideoEncoderCalculatorOptions>, IDeepCloneable<OpenCvVideoEncoderCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, OpenCvVideoEncoderCalculatorOptions> Ext = new Extension<CalculatorOptions, OpenCvVideoEncoderCalculatorOptions>(207936763, FieldCodec.ForMessage<OpenCvVideoEncoderCalculatorOptions>(1663494106u, Parser));
	}

	private static readonly MessageParser<OpenCvVideoEncoderCalculatorOptions> _parser = new MessageParser<OpenCvVideoEncoderCalculatorOptions>((Func<OpenCvVideoEncoderCalculatorOptions>)(() => new OpenCvVideoEncoderCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CodecFieldNumber = 1;

	private static readonly string CodecDefaultValue = "";

	private string codec_;

	public const int VideoFormatFieldNumber = 2;

	private static readonly string VideoFormatDefaultValue = "";

	private string videoFormat_;

	public const int FpsFieldNumber = 3;

	private static readonly double FpsDefaultValue = 0.0;

	private double fps_;

	public const int WidthFieldNumber = 4;

	private static readonly int WidthDefaultValue = 0;

	private int width_;

	public const int HeightFieldNumber = 5;

	private static readonly int HeightDefaultValue = 0;

	private int height_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OpenCvVideoEncoderCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OpencvVideoEncoderCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Codec
	{
		get
		{
			return codec_ ?? CodecDefaultValue;
		}
		set
		{
			codec_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCodec => codec_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string VideoFormat
	{
		get
		{
			return videoFormat_ ?? VideoFormatDefaultValue;
		}
		set
		{
			videoFormat_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVideoFormat => videoFormat_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double Fps
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return fps_;
			}
			return FpsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			fps_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFps => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Width
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return width_;
			}
			return WidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			width_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWidth => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Height
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return height_;
			}
			return HeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			height_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeight => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvVideoEncoderCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvVideoEncoderCalculatorOptions(OpenCvVideoEncoderCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		codec_ = other.codec_;
		videoFormat_ = other.videoFormat_;
		fps_ = other.fps_;
		width_ = other.width_;
		height_ = other.height_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvVideoEncoderCalculatorOptions Clone()
	{
		return new OpenCvVideoEncoderCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCodec()
	{
		codec_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVideoFormat()
	{
		videoFormat_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFps()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWidth()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeight()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OpenCvVideoEncoderCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OpenCvVideoEncoderCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Codec != other.Codec)
		{
			return false;
		}
		if (VideoFormat != other.VideoFormat)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Fps, other.Fps))
		{
			return false;
		}
		if (Width != other.Width)
		{
			return false;
		}
		if (Height != other.Height)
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
		if (HasCodec)
		{
			num ^= Codec.GetHashCode();
		}
		if (HasVideoFormat)
		{
			num ^= VideoFormat.GetHashCode();
		}
		if (HasFps)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Fps);
		}
		if (HasWidth)
		{
			num ^= Width.GetHashCode();
		}
		if (HasHeight)
		{
			num ^= Height.GetHashCode();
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
		if (HasCodec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(Codec);
		}
		if (HasVideoFormat)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteString(VideoFormat);
		}
		if (HasFps)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)25);
			((WriteContext)(ref output)).WriteDouble(Fps);
		}
		if (HasWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(Width);
		}
		if (HasHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(Height);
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
		if (HasCodec)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Codec);
		}
		if (HasVideoFormat)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VideoFormat);
		}
		if (HasFps)
		{
			num += 9;
		}
		if (HasWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Width);
		}
		if (HasHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Height);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OpenCvVideoEncoderCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasCodec)
			{
				Codec = other.Codec;
			}
			if (other.HasVideoFormat)
			{
				VideoFormat = other.VideoFormat;
			}
			if (other.HasFps)
			{
				Fps = other.Fps;
			}
			if (other.HasWidth)
			{
				Width = other.Width;
			}
			if (other.HasHeight)
			{
				Height = other.Height;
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
				Codec = ((ParseContext)(ref input)).ReadString();
				break;
			case 18u:
				VideoFormat = ((ParseContext)(ref input)).ReadString();
				break;
			case 25u:
				Fps = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 32u:
				Width = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 40u:
				Height = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
