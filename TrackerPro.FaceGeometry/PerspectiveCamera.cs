using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro.FaceGeometry;

public sealed class PerspectiveCamera : IMessage<PerspectiveCamera>, IMessage, IEquatable<PerspectiveCamera>, IDeepCloneable<PerspectiveCamera>, IBufferMessage
{
	private static readonly MessageParser<PerspectiveCamera> _parser = new MessageParser<PerspectiveCamera>((Func<PerspectiveCamera>)(() => new PerspectiveCamera()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int VerticalFovDegreesFieldNumber = 1;

	private static readonly float VerticalFovDegreesDefaultValue = 0f;

	private float verticalFovDegrees_;

	public const int NearFieldNumber = 2;

	private static readonly float NearDefaultValue = 0f;

	private float near_;

	public const int FarFieldNumber = 3;

	private static readonly float FarDefaultValue = 0f;

	private float far_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PerspectiveCamera> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => EnvironmentReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VerticalFovDegrees
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return verticalFovDegrees_;
			}
			return VerticalFovDegreesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			verticalFovDegrees_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerticalFovDegrees => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Near
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return near_;
			}
			return NearDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			near_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNear => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Far
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return far_;
			}
			return FarDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			far_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFar => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PerspectiveCamera()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PerspectiveCamera(PerspectiveCamera other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		verticalFovDegrees_ = other.verticalFovDegrees_;
		near_ = other.near_;
		far_ = other.far_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PerspectiveCamera Clone()
	{
		return new PerspectiveCamera(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerticalFovDegrees()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNear()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFar()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PerspectiveCamera);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PerspectiveCamera other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VerticalFovDegrees, other.VerticalFovDegrees))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Near, other.Near))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Far, other.Far))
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
		if (HasVerticalFovDegrees)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VerticalFovDegrees);
		}
		if (HasNear)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Near);
		}
		if (HasFar)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Far);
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
		if (HasVerticalFovDegrees)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(VerticalFovDegrees);
		}
		if (HasNear)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Near);
		}
		if (HasFar)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Far);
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
		if (HasVerticalFovDegrees)
		{
			num += 5;
		}
		if (HasNear)
		{
			num += 5;
		}
		if (HasFar)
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
	public void MergeFrom(PerspectiveCamera other)
	{
		if (other != null)
		{
			if (other.HasVerticalFovDegrees)
			{
				VerticalFovDegrees = other.VerticalFovDegrees;
			}
			if (other.HasNear)
			{
				Near = other.Near;
			}
			if (other.HasFar)
			{
				Far = other.Far;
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
				VerticalFovDegrees = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				Near = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				Far = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
