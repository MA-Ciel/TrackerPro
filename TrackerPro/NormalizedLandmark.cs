using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class NormalizedLandmark : IMessage<NormalizedLandmark>, IMessage, IEquatable<NormalizedLandmark>, IDeepCloneable<NormalizedLandmark>, IBufferMessage
{
	private static readonly MessageParser<NormalizedLandmark> _parser = new MessageParser<NormalizedLandmark>((Func<NormalizedLandmark>)(() => new NormalizedLandmark()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int XFieldNumber = 1;

	private static readonly float XDefaultValue = 0f;

	private float x_;

	public const int YFieldNumber = 2;

	private static readonly float YDefaultValue = 0f;

	private float y_;

	public const int ZFieldNumber = 3;

	private static readonly float ZDefaultValue = 0f;

	private float z_;

	public const int VisibilityFieldNumber = 4;

	private static readonly float VisibilityDefaultValue = 0f;

	private float visibility_;

	public const int PresenceFieldNumber = 5;

	private static readonly float PresenceDefaultValue = 0f;

	private float presence_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NormalizedLandmark> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LandmarkReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float X
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return x_;
			}
			return XDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			x_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasX => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Y
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return y_;
			}
			return YDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			y_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasY => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Z
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return z_;
			}
			return ZDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			z_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasZ => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Visibility
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return visibility_;
			}
			return VisibilityDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			visibility_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisibility => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Presence
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return presence_;
			}
			return PresenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			presence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPresence => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalizedLandmark()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalizedLandmark(NormalizedLandmark other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		x_ = other.x_;
		y_ = other.y_;
		z_ = other.z_;
		visibility_ = other.visibility_;
		presence_ = other.presence_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NormalizedLandmark Clone()
	{
		return new NormalizedLandmark(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearX()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearY()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearZ()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisibility()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPresence()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NormalizedLandmark);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NormalizedLandmark other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(X, other.X))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Y, other.Y))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Z, other.Z))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Visibility, other.Visibility))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Presence, other.Presence))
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
		if (HasX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(X);
		}
		if (HasY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Y);
		}
		if (HasZ)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Z);
		}
		if (HasVisibility)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Visibility);
		}
		if (HasPresence)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Presence);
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
		if (HasX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(X);
		}
		if (HasY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Y);
		}
		if (HasZ)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Z);
		}
		if (HasVisibility)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(Visibility);
		}
		if (HasPresence)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(Presence);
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
		if (HasX)
		{
			num += 5;
		}
		if (HasY)
		{
			num += 5;
		}
		if (HasZ)
		{
			num += 5;
		}
		if (HasVisibility)
		{
			num += 5;
		}
		if (HasPresence)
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
	public void MergeFrom(NormalizedLandmark other)
	{
		if (other != null)
		{
			if (other.HasX)
			{
				X = other.X;
			}
			if (other.HasY)
			{
				Y = other.Y;
			}
			if (other.HasZ)
			{
				Z = other.Z;
			}
			if (other.HasVisibility)
			{
				Visibility = other.Visibility;
			}
			if (other.HasPresence)
			{
				Presence = other.Presence;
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
				X = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				Y = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				Z = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				Visibility = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				Presence = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
