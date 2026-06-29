using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro.FaceGeometry;

public sealed class Environment : IMessage<Environment>, IMessage, IEquatable<Environment>, IDeepCloneable<Environment>, IBufferMessage
{
	private static readonly MessageParser<Environment> _parser = new MessageParser<Environment>((Func<Environment>)(() => new Environment()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int OriginPointLocationFieldNumber = 1;

	private static readonly OriginPointLocation OriginPointLocationDefaultValue = OriginPointLocation.BottomLeftCorner;

	private OriginPointLocation originPointLocation_;

	public const int PerspectiveCameraFieldNumber = 2;

	private PerspectiveCamera perspectiveCamera_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Environment> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => EnvironmentReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OriginPointLocation OriginPointLocation
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return originPointLocation_;
			}
			return OriginPointLocationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			originPointLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOriginPointLocation => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PerspectiveCamera PerspectiveCamera
	{
		get
		{
			return perspectiveCamera_;
		}
		set
		{
			perspectiveCamera_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Environment()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Environment(Environment other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		originPointLocation_ = other.originPointLocation_;
		perspectiveCamera_ = ((other.perspectiveCamera_ != null) ? other.perspectiveCamera_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Environment Clone()
	{
		return new Environment(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOriginPointLocation()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Environment);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Environment other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OriginPointLocation != other.OriginPointLocation)
		{
			return false;
		}
		if (!object.Equals(PerspectiveCamera, other.PerspectiveCamera))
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
		if (HasOriginPointLocation)
		{
			num ^= OriginPointLocation.GetHashCode();
		}
		if (perspectiveCamera_ != null)
		{
			num ^= PerspectiveCamera.GetHashCode();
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
		if (HasOriginPointLocation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)OriginPointLocation);
		}
		if (perspectiveCamera_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)PerspectiveCamera);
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
		if (HasOriginPointLocation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OriginPointLocation);
		}
		if (perspectiveCamera_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PerspectiveCamera);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Environment other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasOriginPointLocation)
		{
			OriginPointLocation = other.OriginPointLocation;
		}
		if (other.perspectiveCamera_ != null)
		{
			if (perspectiveCamera_ == null)
			{
				PerspectiveCamera = new PerspectiveCamera();
			}
			PerspectiveCamera.MergeFrom(other.PerspectiveCamera);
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
			case 8u:
				OriginPointLocation = (OriginPointLocation)((ParseContext)(ref input)).ReadEnum();
				break;
			case 18u:
				if (perspectiveCamera_ == null)
				{
					PerspectiveCamera = new PerspectiveCamera();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)PerspectiveCamera);
				break;
			}
		}
	}
}
