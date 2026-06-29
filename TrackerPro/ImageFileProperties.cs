using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ImageFileProperties : IMessage<ImageFileProperties>, IMessage, IEquatable<ImageFileProperties>, IDeepCloneable<ImageFileProperties>, IBufferMessage
{
	private static readonly MessageParser<ImageFileProperties> _parser = new MessageParser<ImageFileProperties>((Func<ImageFileProperties>)(() => new ImageFileProperties()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ImageWidthFieldNumber = 1;

	private static readonly uint ImageWidthDefaultValue = 0u;

	private uint imageWidth_;

	public const int ImageHeightFieldNumber = 2;

	private static readonly uint ImageHeightDefaultValue = 0u;

	private uint imageHeight_;

	public const int FocalLengthMmFieldNumber = 3;

	private static readonly double FocalLengthMmDefaultValue = 0.0;

	private double focalLengthMm_;

	public const int FocalLength35MmFieldNumber = 4;

	private static readonly double FocalLength35MmDefaultValue = 0.0;

	private double focalLength35Mm_;

	public const int FocalLengthPixelsFieldNumber = 5;

	private static readonly double FocalLengthPixelsDefaultValue = 0.0;

	private double focalLengthPixels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ImageFileProperties> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ImageFilePropertiesReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ImageWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return imageWidth_;
			}
			return ImageWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			imageWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasImageWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ImageHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return imageHeight_;
			}
			return ImageHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			imageHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasImageHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double FocalLengthMm
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return focalLengthMm_;
			}
			return FocalLengthMmDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			focalLengthMm_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFocalLengthMm => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double FocalLength35Mm
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return focalLength35Mm_;
			}
			return FocalLength35MmDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			focalLength35Mm_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFocalLength35Mm => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double FocalLengthPixels
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return focalLengthPixels_;
			}
			return FocalLengthPixelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			focalLengthPixels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFocalLengthPixels => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageFileProperties()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageFileProperties(ImageFileProperties other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		imageWidth_ = other.imageWidth_;
		imageHeight_ = other.imageHeight_;
		focalLengthMm_ = other.focalLengthMm_;
		focalLength35Mm_ = other.focalLength35Mm_;
		focalLengthPixels_ = other.focalLengthPixels_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageFileProperties Clone()
	{
		return new ImageFileProperties(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearImageWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearImageHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFocalLengthMm()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFocalLength35Mm()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFocalLengthPixels()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ImageFileProperties);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ImageFileProperties other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ImageWidth != other.ImageWidth)
		{
			return false;
		}
		if (ImageHeight != other.ImageHeight)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FocalLengthMm, other.FocalLengthMm))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FocalLength35Mm, other.FocalLength35Mm))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FocalLengthPixels, other.FocalLengthPixels))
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
		if (HasImageWidth)
		{
			num ^= ImageWidth.GetHashCode();
		}
		if (HasImageHeight)
		{
			num ^= ImageHeight.GetHashCode();
		}
		if (HasFocalLengthMm)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FocalLengthMm);
		}
		if (HasFocalLength35Mm)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FocalLength35Mm);
		}
		if (HasFocalLengthPixels)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FocalLengthPixels);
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
		if (HasImageWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteUInt32(ImageWidth);
		}
		if (HasImageHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteUInt32(ImageHeight);
		}
		if (HasFocalLengthMm)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)25);
			((WriteContext)(ref output)).WriteDouble(FocalLengthMm);
		}
		if (HasFocalLength35Mm)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)33);
			((WriteContext)(ref output)).WriteDouble(FocalLength35Mm);
		}
		if (HasFocalLengthPixels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)41);
			((WriteContext)(ref output)).WriteDouble(FocalLengthPixels);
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
		if (HasImageWidth)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ImageWidth);
		}
		if (HasImageHeight)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ImageHeight);
		}
		if (HasFocalLengthMm)
		{
			num += 9;
		}
		if (HasFocalLength35Mm)
		{
			num += 9;
		}
		if (HasFocalLengthPixels)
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
	public void MergeFrom(ImageFileProperties other)
	{
		if (other != null)
		{
			if (other.HasImageWidth)
			{
				ImageWidth = other.ImageWidth;
			}
			if (other.HasImageHeight)
			{
				ImageHeight = other.ImageHeight;
			}
			if (other.HasFocalLengthMm)
			{
				FocalLengthMm = other.FocalLengthMm;
			}
			if (other.HasFocalLength35Mm)
			{
				FocalLength35Mm = other.FocalLength35Mm;
			}
			if (other.HasFocalLengthPixels)
			{
				FocalLengthPixels = other.FocalLengthPixels;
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
				ImageWidth = ((ParseContext)(ref input)).ReadUInt32();
				break;
			case 16u:
				ImageHeight = ((ParseContext)(ref input)).ReadUInt32();
				break;
			case 25u:
				FocalLengthMm = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 33u:
				FocalLength35Mm = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 41u:
				FocalLengthPixels = ((ParseContext)(ref input)).ReadDouble();
				break;
			}
		}
	}
}
