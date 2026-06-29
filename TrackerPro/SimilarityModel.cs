using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class SimilarityModel : IMessage<SimilarityModel>, IMessage, IEquatable<SimilarityModel>, IDeepCloneable<SimilarityModel>, IBufferMessage
{
	private static readonly MessageParser<SimilarityModel> _parser = new MessageParser<SimilarityModel>((Func<SimilarityModel>)(() => new SimilarityModel()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int DxFieldNumber = 1;

	private static readonly float DxDefaultValue = 0f;

	private float dx_;

	public const int DyFieldNumber = 2;

	private static readonly float DyDefaultValue = 0f;

	private float dy_;

	public const int ScaleFieldNumber = 3;

	private static readonly float ScaleDefaultValue = 1f;

	private float scale_;

	public const int RotationFieldNumber = 4;

	private static readonly float RotationDefaultValue = 0f;

	private float rotation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SimilarityModel> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionModelsReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dx
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return dx_;
			}
			return DxDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			dx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDx => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dy
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return dy_;
			}
			return DyDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			dy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDy => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Scale
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return scale_;
			}
			return ScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			scale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScale => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Rotation
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return rotation_;
			}
			return RotationDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotation => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimilarityModel()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimilarityModel(SimilarityModel other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		dx_ = other.dx_;
		dy_ = other.dy_;
		scale_ = other.scale_;
		rotation_ = other.rotation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimilarityModel Clone()
	{
		return new SimilarityModel(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDx()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDy()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScale()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotation()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SimilarityModel);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SimilarityModel other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dx, other.Dx))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dy, other.Dy))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Scale, other.Scale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Rotation, other.Rotation))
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
		if (HasDx)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dx);
		}
		if (HasDy)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dy);
		}
		if (HasScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Scale);
		}
		if (HasRotation)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Rotation);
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
		if (HasDx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(Dx);
		}
		if (HasDy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Dy);
		}
		if (HasScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Scale);
		}
		if (HasRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(Rotation);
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
		if (HasDx)
		{
			num += 5;
		}
		if (HasDy)
		{
			num += 5;
		}
		if (HasScale)
		{
			num += 5;
		}
		if (HasRotation)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SimilarityModel other)
	{
		if (other != null)
		{
			if (other.HasDx)
			{
				Dx = other.Dx;
			}
			if (other.HasDy)
			{
				Dy = other.Dy;
			}
			if (other.HasScale)
			{
				Scale = other.Scale;
			}
			if (other.HasRotation)
			{
				Rotation = other.Rotation;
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
				Dx = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				Dy = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				Scale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				Rotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
