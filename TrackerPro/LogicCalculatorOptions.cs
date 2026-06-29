using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LogicCalculatorOptions : IMessage<LogicCalculatorOptions>, IMessage, IEquatable<LogicCalculatorOptions>, IDeepCloneable<LogicCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Operation
		{
			[OriginalName("AND")]
			And,
			[OriginalName("OR")]
			Or,
			[OriginalName("XOR")]
			Xor
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, LogicCalculatorOptions> Ext = new Extension<CalculatorOptions, LogicCalculatorOptions>(338731246, FieldCodec.ForMessage<LogicCalculatorOptions>(2709849970u, Parser));
	}

	private static readonly MessageParser<LogicCalculatorOptions> _parser = new MessageParser<LogicCalculatorOptions>((Func<LogicCalculatorOptions>)(() => new LogicCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int OpFieldNumber = 1;

	private static readonly Types.Operation OpDefaultValue = Types.Operation.And;

	private Types.Operation op_;

	public const int NegateFieldNumber = 2;

	private static readonly bool NegateDefaultValue = false;

	private bool negate_;

	public const int InputValueFieldNumber = 3;

	private static readonly FieldCodec<bool> _repeated_inputValue_codec = FieldCodec.ForBool(24u);

	private readonly RepeatedField<bool> inputValue_ = new RepeatedField<bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LogicCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LogicCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Operation Op
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return op_;
			}
			return OpDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			op_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOp => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Negate
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return negate_;
			}
			return NegateDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			negate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNegate => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<bool> InputValue => inputValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicCalculatorOptions(LogicCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		op_ = other.op_;
		negate_ = other.negate_;
		inputValue_ = other.inputValue_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicCalculatorOptions Clone()
	{
		return new LogicCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOp()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNegate()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LogicCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LogicCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Op != other.Op)
		{
			return false;
		}
		if (Negate != other.Negate)
		{
			return false;
		}
		if (!inputValue_.Equals(other.inputValue_))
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
		if (HasOp)
		{
			num ^= Op.GetHashCode();
		}
		if (HasNegate)
		{
			num ^= Negate.GetHashCode();
		}
		num ^= ((object)inputValue_).GetHashCode();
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
		if (HasOp)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)Op);
		}
		if (HasNegate)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(Negate);
		}
		inputValue_.WriteTo(ref output, _repeated_inputValue_codec);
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
		if (HasOp)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Op);
		}
		if (HasNegate)
		{
			num += 2;
		}
		num += inputValue_.CalculateSize(_repeated_inputValue_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LogicCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasOp)
			{
				Op = other.Op;
			}
			if (other.HasNegate)
			{
				Negate = other.Negate;
			}
			inputValue_.Add((IEnumerable<bool>)other.inputValue_);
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
				Op = (Types.Operation)((ParseContext)(ref input)).ReadEnum();
				break;
			case 16u:
				Negate = ((ParseContext)(ref input)).ReadBool();
				break;
			case 24u:
			case 26u:
				inputValue_.AddEntriesFrom(ref input, _repeated_inputValue_codec);
				break;
			}
		}
	}
}
