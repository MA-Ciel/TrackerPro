using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class BilateralFilterCalculatorOptions : IMessage<BilateralFilterCalculatorOptions>, IMessage, IEquatable<BilateralFilterCalculatorOptions>, IDeepCloneable<BilateralFilterCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, BilateralFilterCalculatorOptions> Ext = new Extension<CalculatorOptions, BilateralFilterCalculatorOptions>(255670209, FieldCodec.ForMessage<BilateralFilterCalculatorOptions>(2045361674u, Parser));
	}

	private static readonly MessageParser<BilateralFilterCalculatorOptions> _parser = new MessageParser<BilateralFilterCalculatorOptions>((Func<BilateralFilterCalculatorOptions>)(() => new BilateralFilterCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SigmaColorFieldNumber = 1;

	private static readonly float SigmaColorDefaultValue = 0f;

	private float sigmaColor_;

	public const int SigmaSpaceFieldNumber = 2;

	private static readonly float SigmaSpaceDefaultValue = 0f;

	private float sigmaSpace_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BilateralFilterCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BilateralFilterCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SigmaColor
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return sigmaColor_;
			}
			return SigmaColorDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			sigmaColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSigmaColor => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SigmaSpace
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return sigmaSpace_;
			}
			return SigmaSpaceDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			sigmaSpace_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSigmaSpace => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BilateralFilterCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BilateralFilterCalculatorOptions(BilateralFilterCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		sigmaColor_ = other.sigmaColor_;
		sigmaSpace_ = other.sigmaSpace_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BilateralFilterCalculatorOptions Clone()
	{
		return new BilateralFilterCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSigmaColor()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSigmaSpace()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BilateralFilterCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BilateralFilterCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SigmaColor, other.SigmaColor))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SigmaSpace, other.SigmaSpace))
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
		if (HasSigmaColor)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SigmaColor);
		}
		if (HasSigmaSpace)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SigmaSpace);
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
		if (HasSigmaColor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(SigmaColor);
		}
		if (HasSigmaSpace)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(SigmaSpace);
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
		if (HasSigmaColor)
		{
			num += 5;
		}
		if (HasSigmaSpace)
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
	public void MergeFrom(BilateralFilterCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasSigmaColor)
			{
				SigmaColor = other.SigmaColor;
			}
			if (other.HasSigmaSpace)
			{
				SigmaSpace = other.SigmaSpace;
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
				SigmaColor = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				SigmaSpace = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
