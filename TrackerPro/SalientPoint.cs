using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class SalientPoint : IExtendableMessage<SalientPoint>, IMessage<SalientPoint>, IMessage, IEquatable<SalientPoint>, IDeepCloneable<SalientPoint>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum SalientPointType
		{
			[OriginalName("TYPE_INCLUDE")]
			TypeInclude = 1,
			[OriginalName("TYPE_EXCLUDE_LEFT")]
			TypeExcludeLeft,
			[OriginalName("TYPE_EXCLUDE_RIGHT")]
			TypeExcludeRight
		}
	}

	private static readonly MessageParser<SalientPoint> _parser = new MessageParser<SalientPoint>((Func<SalientPoint>)(() => new SalientPoint()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<SalientPoint> _extensions;

	private int _hasBits0;

	public const int NormPointXFieldNumber = 1;

	private static readonly float NormPointXDefaultValue = 0f;

	private float normPointX_;

	public const int NormPointYFieldNumber = 2;

	private static readonly float NormPointYDefaultValue = 0f;

	private float normPointY_;

	public const int TypeFieldNumber = 11;

	private static readonly Types.SalientPointType TypeDefaultValue = Types.SalientPointType.TypeInclude;

	private Types.SalientPointType type_;

	public const int LeftFieldNumber = 3;

	private static readonly float LeftDefaultValue = 0.3f;

	private float left_;

	public const int BottomFieldNumber = 4;

	private static readonly float BottomDefaultValue = 0.3f;

	private float bottom_;

	public const int RightFieldNumber = 9;

	private static readonly float RightDefaultValue = 0.3f;

	private float right_;

	public const int TopFieldNumber = 10;

	private static readonly float TopDefaultValue = 0.3f;

	private float top_;

	public const int WeightFieldNumber = 5;

	private static readonly float WeightDefaultValue = 15f;

	private float weight_;

	public const int NormMajorFieldNumber = 6;

	private static readonly float NormMajorDefaultValue = 0f;

	private float normMajor_;

	public const int NormMinorFieldNumber = 7;

	private static readonly float NormMinorDefaultValue = 0f;

	private float normMinor_;

	public const int AngleFieldNumber = 8;

	private static readonly float AngleDefaultValue = 0f;

	private float angle_;

	private ExtensionSet<SalientPoint> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SalientPoint> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RegionFlowReflection.Descriptor.MessageTypes[6];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormPointX
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return normPointX_;
			}
			return NormPointXDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			normPointX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormPointX => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormPointY
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return normPointY_;
			}
			return NormPointYDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			normPointY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormPointY => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.SalientPointType Type
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return type_;
			}
			return TypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasType => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Left
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return left_;
			}
			return LeftDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			left_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLeft => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Bottom
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return bottom_;
			}
			return BottomDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			bottom_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBottom => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Right
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return right_;
			}
			return RightDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			right_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRight => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Top
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return top_;
			}
			return TopDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			top_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTop => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Weight
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return weight_;
			}
			return WeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWeight => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormMajor
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return normMajor_;
			}
			return NormMajorDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			normMajor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormMajor => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormMinor
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return normMinor_;
			}
			return NormMinorDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			normMinor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormMinor => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Angle
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return angle_;
			}
			return AngleDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			angle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAngle => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SalientPoint()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SalientPoint(SalientPoint other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		normPointX_ = other.normPointX_;
		normPointY_ = other.normPointY_;
		type_ = other.type_;
		left_ = other.left_;
		bottom_ = other.bottom_;
		right_ = other.right_;
		top_ = other.top_;
		weight_ = other.weight_;
		normMajor_ = other.normMajor_;
		normMinor_ = other.normMinor_;
		angle_ = other.angle_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<SalientPoint>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SalientPoint Clone()
	{
		return new SalientPoint(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormPointX()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormPointY()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLeft()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBottom()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRight()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTop()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWeight()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormMajor()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormMinor()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAngle()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SalientPoint);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SalientPoint other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormPointX, other.NormPointX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormPointY, other.NormPointY))
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Left, other.Left))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Bottom, other.Bottom))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Right, other.Right))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Top, other.Top))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Weight, other.Weight))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormMajor, other.NormMajor))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormMinor, other.NormMinor))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Angle, other.Angle))
		{
			return false;
		}
		if (!object.Equals(_extensions, other._extensions))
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
		if (HasNormPointX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormPointX);
		}
		if (HasNormPointY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormPointY);
		}
		if (HasType)
		{
			num ^= Type.GetHashCode();
		}
		if (HasLeft)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Left);
		}
		if (HasBottom)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Bottom);
		}
		if (HasRight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Right);
		}
		if (HasTop)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Top);
		}
		if (HasWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Weight);
		}
		if (HasNormMajor)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormMajor);
		}
		if (HasNormMinor)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormMinor);
		}
		if (HasAngle)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Angle);
		}
		if (_extensions != null)
		{
			num ^= ((object)_extensions).GetHashCode();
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
		if (HasNormPointX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(NormPointX);
		}
		if (HasNormPointY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(NormPointY);
		}
		if (HasLeft)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Left);
		}
		if (HasBottom)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(Bottom);
		}
		if (HasWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(Weight);
		}
		if (HasNormMajor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(NormMajor);
		}
		if (HasNormMinor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(NormMinor);
		}
		if (HasAngle)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(Angle);
		}
		if (HasRight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(Right);
		}
		if (HasTop)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)85);
			((WriteContext)(ref output)).WriteFloat(Top);
		}
		if (HasType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteEnum((int)Type);
		}
		if (_extensions != null)
		{
			_extensions.WriteTo(ref output);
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
		if (HasNormPointX)
		{
			num += 5;
		}
		if (HasNormPointY)
		{
			num += 5;
		}
		if (HasType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (HasLeft)
		{
			num += 5;
		}
		if (HasBottom)
		{
			num += 5;
		}
		if (HasRight)
		{
			num += 5;
		}
		if (HasTop)
		{
			num += 5;
		}
		if (HasWeight)
		{
			num += 5;
		}
		if (HasNormMajor)
		{
			num += 5;
		}
		if (HasNormMinor)
		{
			num += 5;
		}
		if (HasAngle)
		{
			num += 5;
		}
		if (_extensions != null)
		{
			num += _extensions.CalculateSize();
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SalientPoint other)
	{
		if (other != null)
		{
			if (other.HasNormPointX)
			{
				NormPointX = other.NormPointX;
			}
			if (other.HasNormPointY)
			{
				NormPointY = other.NormPointY;
			}
			if (other.HasType)
			{
				Type = other.Type;
			}
			if (other.HasLeft)
			{
				Left = other.Left;
			}
			if (other.HasBottom)
			{
				Bottom = other.Bottom;
			}
			if (other.HasRight)
			{
				Right = other.Right;
			}
			if (other.HasTop)
			{
				Top = other.Top;
			}
			if (other.HasWeight)
			{
				Weight = other.Weight;
			}
			if (other.HasNormMajor)
			{
				NormMajor = other.NormMajor;
			}
			if (other.HasNormMinor)
			{
				NormMinor = other.NormMinor;
			}
			if (other.HasAngle)
			{
				Angle = other.Angle;
			}
			ExtensionSet.MergeFrom<SalientPoint>(ref _extensions, other._extensions);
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
			case 13u:
				NormPointX = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 21u:
				NormPointY = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 29u:
				Left = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 37u:
				Bottom = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 45u:
				Weight = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 53u:
				NormMajor = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 61u:
				NormMinor = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 69u:
				Angle = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 77u:
				Right = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 85u:
				Top = ((ParseContext)(ref input)).ReadFloat();
				continue;
			case 88u:
				Type = (Types.SalientPointType)((ParseContext)(ref input)).ReadEnum();
				continue;
			}
			if (!ExtensionSet.TryMergeFieldFrom<SalientPoint>(ref _extensions, ref input))
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<SalientPoint, TValue> extension)
	{
		return ExtensionSet.Get<SalientPoint, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<SalientPoint, TValue> extension)
	{
		return ExtensionSet.Get<SalientPoint, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<SalientPoint, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<SalientPoint, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<SalientPoint, TValue> extension, TValue value)
	{
		ExtensionSet.Set<SalientPoint, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<SalientPoint, TValue> extension)
	{
		return ExtensionSet.Has<SalientPoint, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<SalientPoint, TValue> extension)
	{
		ExtensionSet.Clear<SalientPoint, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<SalientPoint, TValue> extension)
	{
		ExtensionSet.Clear<SalientPoint, TValue>(ref _extensions, extension);
	}
}
