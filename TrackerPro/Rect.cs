using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class Rect : IMessage<Rect>, IMessage, IEquatable<Rect>, IDeepCloneable<Rect>, IBufferMessage
{
	private static readonly MessageParser<Rect> _parser = new MessageParser<Rect>((Func<Rect>)(() => new Rect()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int XCenterFieldNumber = 1;

	private static readonly int XCenterDefaultValue = 0;

	private int xCenter_;

	public const int YCenterFieldNumber = 2;

	private static readonly int YCenterDefaultValue = 0;

	private int yCenter_;

	public const int HeightFieldNumber = 3;

	private static readonly int HeightDefaultValue = 0;

	private int height_;

	public const int WidthFieldNumber = 4;

	private static readonly int WidthDefaultValue = 0;

	private int width_;

	public const int RotationFieldNumber = 5;

	private static readonly float RotationDefaultValue = 0f;

	private float rotation_;

	public const int RectIdFieldNumber = 6;

	private static readonly long RectIdDefaultValue = 0L;

	private long rectId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Rect> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RectReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int XCenter
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return xCenter_;
			}
			return XCenterDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			xCenter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasXCenter => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int YCenter
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return yCenter_;
			}
			return YCenterDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			yCenter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasYCenter => (_hasBits0 & 2) != 0;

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
	public int Width
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return width_;
			}
			return WidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			width_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWidth => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Rotation
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return rotation_;
			}
			return RotationDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotation => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RectId
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return rectId_;
			}
			return RectIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			rectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRectId => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rect()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rect(Rect other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		xCenter_ = other.xCenter_;
		yCenter_ = other.yCenter_;
		height_ = other.height_;
		width_ = other.width_;
		rotation_ = other.rotation_;
		rectId_ = other.rectId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rect Clone()
	{
		return new Rect(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearXCenter()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearYCenter()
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
	public void ClearWidth()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotation()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRectId()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Rect);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Rect other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (XCenter != other.XCenter)
		{
			return false;
		}
		if (YCenter != other.YCenter)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (RectId != other.RectId)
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
		if (HasXCenter)
		{
			num ^= XCenter.GetHashCode();
		}
		if (HasYCenter)
		{
			num ^= YCenter.GetHashCode();
		}
		if (HasHeight)
		{
			num ^= Height.GetHashCode();
		}
		if (HasWidth)
		{
			num ^= Width.GetHashCode();
		}
		if (HasRotation)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Rotation);
		}
		if (HasRectId)
		{
			num ^= RectId.GetHashCode();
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
		if (HasXCenter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(XCenter);
		}
		if (HasYCenter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(YCenter);
		}
		if (HasHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(Height);
		}
		if (HasWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(Width);
		}
		if (HasRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(Rotation);
		}
		if (HasRectId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteInt64(RectId);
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
		if (HasXCenter)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(XCenter);
		}
		if (HasYCenter)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(YCenter);
		}
		if (HasHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Height);
		}
		if (HasWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Width);
		}
		if (HasRotation)
		{
			num += 5;
		}
		if (HasRectId)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Rect other)
	{
		if (other != null)
		{
			if (other.HasXCenter)
			{
				XCenter = other.XCenter;
			}
			if (other.HasYCenter)
			{
				YCenter = other.YCenter;
			}
			if (other.HasHeight)
			{
				Height = other.Height;
			}
			if (other.HasWidth)
			{
				Width = other.Width;
			}
			if (other.HasRotation)
			{
				Rotation = other.Rotation;
			}
			if (other.HasRectId)
			{
				RectId = other.RectId;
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
				XCenter = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				YCenter = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				Height = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				Width = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 45u:
				Rotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 48u:
				RectId = ((ParseContext)(ref input)).ReadInt64();
				break;
			}
		}
	}
}
