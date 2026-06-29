using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RectTransformationCalculatorOptions : IMessage<RectTransformationCalculatorOptions>, IMessage, IEquatable<RectTransformationCalculatorOptions>, IDeepCloneable<RectTransformationCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, RectTransformationCalculatorOptions> Ext = new Extension<CalculatorOptions, RectTransformationCalculatorOptions>(262226312, FieldCodec.ForMessage<RectTransformationCalculatorOptions>(2097810498u, Parser));
	}

	private static readonly MessageParser<RectTransformationCalculatorOptions> _parser = new MessageParser<RectTransformationCalculatorOptions>((Func<RectTransformationCalculatorOptions>)(() => new RectTransformationCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ScaleXFieldNumber = 1;

	private static readonly float ScaleXDefaultValue = 1f;

	private float scaleX_;

	public const int ScaleYFieldNumber = 2;

	private static readonly float ScaleYDefaultValue = 1f;

	private float scaleY_;

	public const int RotationFieldNumber = 3;

	private static readonly float RotationDefaultValue = 0f;

	private float rotation_;

	public const int RotationDegreesFieldNumber = 4;

	private static readonly int RotationDegreesDefaultValue = 0;

	private int rotationDegrees_;

	public const int ShiftXFieldNumber = 5;

	private static readonly float ShiftXDefaultValue = 0f;

	private float shiftX_;

	public const int ShiftYFieldNumber = 6;

	private static readonly float ShiftYDefaultValue = 0f;

	private float shiftY_;

	public const int SquareLongFieldNumber = 7;

	private static readonly bool SquareLongDefaultValue = false;

	private bool squareLong_;

	public const int SquareShortFieldNumber = 8;

	private static readonly bool SquareShortDefaultValue = false;

	private bool squareShort_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RectTransformationCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RectTransformationCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScaleX
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return scaleX_;
			}
			return ScaleXDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			scaleX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScaleX => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScaleY
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return scaleY_;
			}
			return ScaleYDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			scaleY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScaleY => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Rotation
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return rotation_;
			}
			return RotationDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotation => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RotationDegrees
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return rotationDegrees_;
			}
			return RotationDegreesDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			rotationDegrees_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotationDegrees => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ShiftX
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return shiftX_;
			}
			return ShiftXDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			shiftX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasShiftX => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ShiftY
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return shiftY_;
			}
			return ShiftYDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			shiftY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasShiftY => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SquareLong
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return squareLong_;
			}
			return SquareLongDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			squareLong_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSquareLong => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SquareShort
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return squareShort_;
			}
			return SquareShortDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			squareShort_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSquareShort => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectTransformationCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectTransformationCalculatorOptions(RectTransformationCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		scaleX_ = other.scaleX_;
		scaleY_ = other.scaleY_;
		rotation_ = other.rotation_;
		rotationDegrees_ = other.rotationDegrees_;
		shiftX_ = other.shiftX_;
		shiftY_ = other.shiftY_;
		squareLong_ = other.squareLong_;
		squareShort_ = other.squareShort_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RectTransformationCalculatorOptions Clone()
	{
		return new RectTransformationCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScaleX()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScaleY()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotation()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotationDegrees()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearShiftX()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearShiftY()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSquareLong()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSquareShort()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RectTransformationCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RectTransformationCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScaleX, other.ScaleX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScaleY, other.ScaleY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (RotationDegrees != other.RotationDegrees)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ShiftX, other.ShiftX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ShiftY, other.ShiftY))
		{
			return false;
		}
		if (SquareLong != other.SquareLong)
		{
			return false;
		}
		if (SquareShort != other.SquareShort)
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
		if (HasScaleX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScaleX);
		}
		if (HasScaleY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScaleY);
		}
		if (HasRotation)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Rotation);
		}
		if (HasRotationDegrees)
		{
			num ^= RotationDegrees.GetHashCode();
		}
		if (HasShiftX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ShiftX);
		}
		if (HasShiftY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ShiftY);
		}
		if (HasSquareLong)
		{
			num ^= SquareLong.GetHashCode();
		}
		if (HasSquareShort)
		{
			num ^= SquareShort.GetHashCode();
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
		if (HasScaleX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(ScaleX);
		}
		if (HasScaleY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(ScaleY);
		}
		if (HasRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Rotation);
		}
		if (HasRotationDegrees)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(RotationDegrees);
		}
		if (HasShiftX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(ShiftX);
		}
		if (HasShiftY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(ShiftY);
		}
		if (HasSquareLong)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteBool(SquareLong);
		}
		if (HasSquareShort)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteBool(SquareShort);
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
		if (HasScaleX)
		{
			num += 5;
		}
		if (HasScaleY)
		{
			num += 5;
		}
		if (HasRotation)
		{
			num += 5;
		}
		if (HasRotationDegrees)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RotationDegrees);
		}
		if (HasShiftX)
		{
			num += 5;
		}
		if (HasShiftY)
		{
			num += 5;
		}
		if (HasSquareLong)
		{
			num += 2;
		}
		if (HasSquareShort)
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
	public void MergeFrom(RectTransformationCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasScaleX)
			{
				ScaleX = other.ScaleX;
			}
			if (other.HasScaleY)
			{
				ScaleY = other.ScaleY;
			}
			if (other.HasRotation)
			{
				Rotation = other.Rotation;
			}
			if (other.HasRotationDegrees)
			{
				RotationDegrees = other.RotationDegrees;
			}
			if (other.HasShiftX)
			{
				ShiftX = other.ShiftX;
			}
			if (other.HasShiftY)
			{
				ShiftY = other.ShiftY;
			}
			if (other.HasSquareLong)
			{
				SquareLong = other.SquareLong;
			}
			if (other.HasSquareShort)
			{
				SquareShort = other.SquareShort;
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
			case 13u:
				ScaleX = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				ScaleY = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				Rotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 32u:
				RotationDegrees = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 45u:
				ShiftX = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				ShiftY = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 56u:
				SquareLong = ((ParseContext)(ref input)).ReadBool();
				break;
			case 64u:
				SquareShort = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
