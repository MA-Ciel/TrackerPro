using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class Color : IMessage<Color>, IMessage, IEquatable<Color>, IDeepCloneable<Color>, IBufferMessage
{
	private static readonly MessageParser<Color> _parser = new MessageParser<Color>((Func<Color>)(() => new Color()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int RFieldNumber = 1;

	private static readonly int RDefaultValue = 0;

	private int r_;

	public const int GFieldNumber = 2;

	private static readonly int GDefaultValue = 0;

	private int g_;

	public const int BFieldNumber = 3;

	private static readonly int BDefaultValue = 0;

	private int b_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Color> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ColorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int R
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return r_;
			}
			return RDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			r_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasR => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int G
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return g_;
			}
			return GDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			g_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasG => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int B
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return b_;
			}
			return BDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			b_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasB => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color(Color other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		r_ = other.r_;
		g_ = other.g_;
		b_ = other.b_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color Clone()
	{
		return new Color(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearR()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearG()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearB()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Color);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Color other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (R != other.R)
		{
			return false;
		}
		if (G != other.G)
		{
			return false;
		}
		if (B != other.B)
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
		if (HasR)
		{
			num ^= R.GetHashCode();
		}
		if (HasG)
		{
			num ^= G.GetHashCode();
		}
		if (HasB)
		{
			num ^= B.GetHashCode();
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
		if (HasR)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(R);
		}
		if (HasG)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(G);
		}
		if (HasB)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(B);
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
		if (HasR)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(R);
		}
		if (HasG)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(G);
		}
		if (HasB)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(B);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Color other)
	{
		if (other != null)
		{
			if (other.HasR)
			{
				R = other.R;
			}
			if (other.HasG)
			{
				G = other.G;
			}
			if (other.HasB)
			{
				B = other.B;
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
				R = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				G = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				B = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
