using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class Anchor : IMessage<Anchor>, IMessage, IEquatable<Anchor>, IDeepCloneable<Anchor>, IBufferMessage
{
	private static readonly MessageParser<Anchor> _parser = new MessageParser<Anchor>((Func<Anchor>)(() => new Anchor()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int XCenterFieldNumber = 1;

	private static readonly float XCenterDefaultValue = 0f;

	private float xCenter_;

	public const int YCenterFieldNumber = 2;

	private static readonly float YCenterDefaultValue = 0f;

	private float yCenter_;

	public const int HFieldNumber = 3;

	private static readonly float HDefaultValue = 0f;

	private float h_;

	public const int WFieldNumber = 4;

	private static readonly float WDefaultValue = 0f;

	private float w_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Anchor> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AnchorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float XCenter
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
	public float YCenter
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
	public float H
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return h_;
			}
			return HDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			h_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasH => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float W
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return w_;
			}
			return WDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			w_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasW => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Anchor()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Anchor(Anchor other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		xCenter_ = other.xCenter_;
		yCenter_ = other.yCenter_;
		h_ = other.h_;
		w_ = other.w_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Anchor Clone()
	{
		return new Anchor(this);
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
	public void ClearH()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearW()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Anchor);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Anchor other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(XCenter, other.XCenter))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(YCenter, other.YCenter))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(H, other.H))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(W, other.W))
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
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(XCenter);
		}
		if (HasYCenter)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(YCenter);
		}
		if (HasH)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(H);
		}
		if (HasW)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(W);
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
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(XCenter);
		}
		if (HasYCenter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(YCenter);
		}
		if (HasH)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(H);
		}
		if (HasW)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(W);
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
			num += 5;
		}
		if (HasYCenter)
		{
			num += 5;
		}
		if (HasH)
		{
			num += 5;
		}
		if (HasW)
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
	public void MergeFrom(Anchor other)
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
			if (other.HasH)
			{
				H = other.H;
			}
			if (other.HasW)
			{
				W = other.W;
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
				XCenter = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				YCenter = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				H = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				W = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
