using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class AffineTransformData : IMessage<AffineTransformData>, IMessage, IEquatable<AffineTransformData>, IDeepCloneable<AffineTransformData>, IBufferMessage
{
	private static readonly MessageParser<AffineTransformData> _parser = new MessageParser<AffineTransformData>((Func<AffineTransformData>)(() => new AffineTransformData()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TranslationFieldNumber = 1;

	private Vector2Data translation_;

	public const int ScaleFieldNumber = 2;

	private Vector2Data scale_;

	public const int ShearFieldNumber = 3;

	private Vector2Data shear_;

	public const int RotationFieldNumber = 4;

	private static readonly float RotationDefaultValue = 0f;

	private float rotation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AffineTransformData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AffineTransformDataReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector2Data Translation
	{
		get
		{
			return translation_;
		}
		set
		{
			translation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector2Data Scale
	{
		get
		{
			return scale_;
		}
		set
		{
			scale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector2Data Shear
	{
		get
		{
			return shear_;
		}
		set
		{
			shear_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Rotation
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return rotation_;
			}
			return RotationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotation => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineTransformData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineTransformData(AffineTransformData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		translation_ = ((other.translation_ != null) ? other.translation_.Clone() : null);
		scale_ = ((other.scale_ != null) ? other.scale_.Clone() : null);
		shear_ = ((other.shear_ != null) ? other.shear_.Clone() : null);
		rotation_ = other.rotation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineTransformData Clone()
	{
		return new AffineTransformData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotation()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AffineTransformData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AffineTransformData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Translation, other.Translation))
		{
			return false;
		}
		if (!object.Equals(Scale, other.Scale))
		{
			return false;
		}
		if (!object.Equals(Shear, other.Shear))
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
		if (translation_ != null)
		{
			num ^= Translation.GetHashCode();
		}
		if (scale_ != null)
		{
			num ^= Scale.GetHashCode();
		}
		if (shear_ != null)
		{
			num ^= Shear.GetHashCode();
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
		if (translation_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Translation);
		}
		if (scale_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Scale);
		}
		if (shear_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Shear);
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
		if (translation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Translation);
		}
		if (scale_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Scale);
		}
		if (shear_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Shear);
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
	public void MergeFrom(AffineTransformData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.translation_ != null)
		{
			if (translation_ == null)
			{
				Translation = new Vector2Data();
			}
			Translation.MergeFrom(other.Translation);
		}
		if (other.scale_ != null)
		{
			if (scale_ == null)
			{
				Scale = new Vector2Data();
			}
			Scale.MergeFrom(other.Scale);
		}
		if (other.shear_ != null)
		{
			if (shear_ == null)
			{
				Shear = new Vector2Data();
			}
			Shear.MergeFrom(other.Shear);
		}
		if (other.HasRotation)
		{
			Rotation = other.Rotation;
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
			case 10u:
				if (translation_ == null)
				{
					Translation = new Vector2Data();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Translation);
				break;
			case 18u:
				if (scale_ == null)
				{
					Scale = new Vector2Data();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Scale);
				break;
			case 26u:
				if (shear_ == null)
				{
					Shear = new Vector2Data();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Shear);
				break;
			case 37u:
				Rotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
