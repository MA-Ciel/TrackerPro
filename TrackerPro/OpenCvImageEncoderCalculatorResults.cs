using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class OpenCvImageEncoderCalculatorResults : IMessage<OpenCvImageEncoderCalculatorResults>, IMessage, IEquatable<OpenCvImageEncoderCalculatorResults>, IDeepCloneable<OpenCvImageEncoderCalculatorResults>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum ColorSpace
		{
			[OriginalName("UNKNOWN")]
			Unknown,
			[OriginalName("GRAYSCALE")]
			Grayscale,
			[OriginalName("RGB")]
			Rgb
		}
	}

	private static readonly MessageParser<OpenCvImageEncoderCalculatorResults> _parser = new MessageParser<OpenCvImageEncoderCalculatorResults>((Func<OpenCvImageEncoderCalculatorResults>)(() => new OpenCvImageEncoderCalculatorResults()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int EncodedImageFieldNumber = 1;

	private static readonly ByteString EncodedImageDefaultValue = ByteString.Empty;

	private ByteString encodedImage_;

	public const int HeightFieldNumber = 2;

	private static readonly int HeightDefaultValue = 0;

	private int height_;

	public const int WidthFieldNumber = 3;

	private static readonly int WidthDefaultValue = 0;

	private int width_;

	public const int ColorspaceFieldNumber = 4;

	private static readonly Types.ColorSpace ColorspaceDefaultValue = Types.ColorSpace.Unknown;

	private Types.ColorSpace colorspace_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OpenCvImageEncoderCalculatorResults> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => OpencvImageEncoderCalculatorReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString EncodedImage
	{
		get
		{
			return encodedImage_ ?? EncodedImageDefaultValue;
		}
		set
		{
			encodedImage_ = ProtoPreconditions.CheckNotNull<ByteString>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEncodedImage => encodedImage_ != (ByteString)null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Height
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return height_;
			}
			return HeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			height_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeight => (_hasBits0 & 1) != 0;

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
	public Types.ColorSpace Colorspace
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return colorspace_;
			}
			return ColorspaceDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			colorspace_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasColorspace => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvImageEncoderCalculatorResults()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvImageEncoderCalculatorResults(OpenCvImageEncoderCalculatorResults other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		encodedImage_ = other.encodedImage_;
		height_ = other.height_;
		width_ = other.width_;
		colorspace_ = other.colorspace_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OpenCvImageEncoderCalculatorResults Clone()
	{
		return new OpenCvImageEncoderCalculatorResults(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEncodedImage()
	{
		encodedImage_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeight()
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
	public void ClearColorspace()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OpenCvImageEncoderCalculatorResults);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OpenCvImageEncoderCalculatorResults other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EncodedImage != other.EncodedImage)
		{
			return false;
		}
		if (Height != other.Height)
		{
			return false;
		}
		if (Width != other.Width)
		{
			return false;
		}
		if (Colorspace != other.Colorspace)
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
		if (HasEncodedImage)
		{
			num ^= ((object)EncodedImage).GetHashCode();
		}
		if (HasHeight)
		{
			num ^= Height.GetHashCode();
		}
		if (HasWidth)
		{
			num ^= Width.GetHashCode();
		}
		if (HasColorspace)
		{
			num ^= Colorspace.GetHashCode();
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
		if (HasEncodedImage)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteBytes(EncodedImage);
		}
		if (HasHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(Height);
		}
		if (HasWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(Width);
		}
		if (HasColorspace)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteEnum((int)Colorspace);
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
		if (HasEncodedImage)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(EncodedImage);
		}
		if (HasHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Height);
		}
		if (HasWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Width);
		}
		if (HasColorspace)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Colorspace);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OpenCvImageEncoderCalculatorResults other)
	{
		if (other != null)
		{
			if (other.HasEncodedImage)
			{
				EncodedImage = other.EncodedImage;
			}
			if (other.HasHeight)
			{
				Height = other.Height;
			}
			if (other.HasWidth)
			{
				Width = other.Width;
			}
			if (other.HasColorspace)
			{
				Colorspace = other.Colorspace;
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
				EncodedImage = ((ParseContext)(ref input)).ReadBytes();
				break;
			case 16u:
				Height = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				Width = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				Colorspace = (Types.ColorSpace)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
