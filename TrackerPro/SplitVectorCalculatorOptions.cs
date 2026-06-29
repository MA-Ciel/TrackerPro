using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class SplitVectorCalculatorOptions : IMessage<SplitVectorCalculatorOptions>, IMessage, IEquatable<SplitVectorCalculatorOptions>, IDeepCloneable<SplitVectorCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, SplitVectorCalculatorOptions> Ext = new Extension<CalculatorOptions, SplitVectorCalculatorOptions>(259438222, FieldCodec.ForMessage<SplitVectorCalculatorOptions>(2075505778u, Parser));
	}

	private static readonly MessageParser<SplitVectorCalculatorOptions> _parser = new MessageParser<SplitVectorCalculatorOptions>((Func<SplitVectorCalculatorOptions>)(() => new SplitVectorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int RangesFieldNumber = 1;

	private static readonly FieldCodec<Range> _repeated_ranges_codec = FieldCodec.ForMessage<Range>(10u, Range.Parser);

	private readonly RepeatedField<Range> ranges_ = new RepeatedField<Range>();

	public const int ElementOnlyFieldNumber = 2;

	private static readonly bool ElementOnlyDefaultValue = false;

	private bool elementOnly_;

	public const int CombineOutputsFieldNumber = 3;

	private static readonly bool CombineOutputsDefaultValue = false;

	private bool combineOutputs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SplitVectorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SplitVectorCalculatorReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Range> Ranges => ranges_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ElementOnly
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return elementOnly_;
			}
			return ElementOnlyDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			elementOnly_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasElementOnly => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CombineOutputs
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return combineOutputs_;
			}
			return CombineOutputsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			combineOutputs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCombineOutputs => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplitVectorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplitVectorCalculatorOptions(SplitVectorCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		ranges_ = other.ranges_.Clone();
		elementOnly_ = other.elementOnly_;
		combineOutputs_ = other.combineOutputs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SplitVectorCalculatorOptions Clone()
	{
		return new SplitVectorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearElementOnly()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCombineOutputs()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SplitVectorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SplitVectorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ranges_.Equals(other.ranges_))
		{
			return false;
		}
		if (ElementOnly != other.ElementOnly)
		{
			return false;
		}
		if (CombineOutputs != other.CombineOutputs)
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
		num ^= ((object)ranges_).GetHashCode();
		if (HasElementOnly)
		{
			num ^= ElementOnly.GetHashCode();
		}
		if (HasCombineOutputs)
		{
			num ^= CombineOutputs.GetHashCode();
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
		ranges_.WriteTo(ref output, _repeated_ranges_codec);
		if (HasElementOnly)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(ElementOnly);
		}
		if (HasCombineOutputs)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(CombineOutputs);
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
		num += ranges_.CalculateSize(_repeated_ranges_codec);
		if (HasElementOnly)
		{
			num += 2;
		}
		if (HasCombineOutputs)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SplitVectorCalculatorOptions other)
	{
		if (other != null)
		{
			ranges_.Add((IEnumerable<Range>)other.ranges_);
			if (other.HasElementOnly)
			{
				ElementOnly = other.ElementOnly;
			}
			if (other.HasCombineOutputs)
			{
				CombineOutputs = other.CombineOutputs;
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
			case 10u:
				ranges_.AddEntriesFrom(ref input, _repeated_ranges_codec);
				break;
			case 16u:
				ElementOnly = ((ParseContext)(ref input)).ReadBool();
				break;
			case 24u:
				CombineOutputs = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
