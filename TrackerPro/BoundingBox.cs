using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class BoundingBox : IMessage<BoundingBox>, IMessage, IEquatable<BoundingBox>, IDeepCloneable<BoundingBox>, IBufferMessage
{
	private static readonly MessageParser<BoundingBox> _parser = new MessageParser<BoundingBox>((Func<BoundingBox>)(() => new BoundingBox()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LeftXFieldNumber = 1;

	private static readonly int LeftXDefaultValue = 0;

	private int leftX_;

	public const int UpperYFieldNumber = 2;

	private static readonly int UpperYDefaultValue = 0;

	private int upperY_;

	public const int RightXFieldNumber = 3;

	private static readonly int RightXDefaultValue = 0;

	private int rightX_;

	public const int LowerYFieldNumber = 4;

	private static readonly int LowerYDefaultValue = 0;

	private int lowerY_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BoundingBox> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LocusReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LeftX
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return leftX_;
			}
			return LeftXDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			leftX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLeftX => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UpperY
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return upperY_;
			}
			return UpperYDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			upperY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUpperY => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RightX
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return rightX_;
			}
			return RightXDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			rightX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRightX => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LowerY
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return lowerY_;
			}
			return LowerYDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			lowerY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLowerY => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoundingBox()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoundingBox(BoundingBox other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		leftX_ = other.leftX_;
		upperY_ = other.upperY_;
		rightX_ = other.rightX_;
		lowerY_ = other.lowerY_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoundingBox Clone()
	{
		return new BoundingBox(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLeftX()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUpperY()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRightX()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLowerY()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoundingBox);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoundingBox other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LeftX != other.LeftX)
		{
			return false;
		}
		if (UpperY != other.UpperY)
		{
			return false;
		}
		if (RightX != other.RightX)
		{
			return false;
		}
		if (LowerY != other.LowerY)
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
		if (HasLeftX)
		{
			num ^= LeftX.GetHashCode();
		}
		if (HasUpperY)
		{
			num ^= UpperY.GetHashCode();
		}
		if (HasRightX)
		{
			num ^= RightX.GetHashCode();
		}
		if (HasLowerY)
		{
			num ^= LowerY.GetHashCode();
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
		if (HasLeftX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(LeftX);
		}
		if (HasUpperY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(UpperY);
		}
		if (HasRightX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(RightX);
		}
		if (HasLowerY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(LowerY);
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
		if (HasLeftX)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftX);
		}
		if (HasUpperY)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UpperY);
		}
		if (HasRightX)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RightX);
		}
		if (HasLowerY)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LowerY);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoundingBox other)
	{
		if (other != null)
		{
			if (other.HasLeftX)
			{
				LeftX = other.LeftX;
			}
			if (other.HasUpperY)
			{
				UpperY = other.UpperY;
			}
			if (other.HasRightX)
			{
				RightX = other.RightX;
			}
			if (other.HasLowerY)
			{
				LowerY = other.LowerY;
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
				LeftX = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				UpperY = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				RightX = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				LowerY = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
