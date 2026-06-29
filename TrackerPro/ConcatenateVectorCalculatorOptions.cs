using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ConcatenateVectorCalculatorOptions : IMessage<ConcatenateVectorCalculatorOptions>, IMessage, IEquatable<ConcatenateVectorCalculatorOptions>, IDeepCloneable<ConcatenateVectorCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, ConcatenateVectorCalculatorOptions> Ext = new Extension<CalculatorOptions, ConcatenateVectorCalculatorOptions>(259397839, FieldCodec.ForMessage<ConcatenateVectorCalculatorOptions>(2075182714u, Parser));
	}

	private static readonly MessageParser<ConcatenateVectorCalculatorOptions> _parser = new MessageParser<ConcatenateVectorCalculatorOptions>((Func<ConcatenateVectorCalculatorOptions>)(() => new ConcatenateVectorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int OnlyEmitIfAllPresentFieldNumber = 1;

	private static readonly bool OnlyEmitIfAllPresentDefaultValue = false;

	private bool onlyEmitIfAllPresent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConcatenateVectorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ConcatenateVectorCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OnlyEmitIfAllPresent
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return onlyEmitIfAllPresent_;
			}
			return OnlyEmitIfAllPresentDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			onlyEmitIfAllPresent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOnlyEmitIfAllPresent => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConcatenateVectorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConcatenateVectorCalculatorOptions(ConcatenateVectorCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		onlyEmitIfAllPresent_ = other.onlyEmitIfAllPresent_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConcatenateVectorCalculatorOptions Clone()
	{
		return new ConcatenateVectorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOnlyEmitIfAllPresent()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConcatenateVectorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConcatenateVectorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OnlyEmitIfAllPresent != other.OnlyEmitIfAllPresent)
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
		if (HasOnlyEmitIfAllPresent)
		{
			num ^= OnlyEmitIfAllPresent.GetHashCode();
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
		if (HasOnlyEmitIfAllPresent)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(OnlyEmitIfAllPresent);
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
		if (HasOnlyEmitIfAllPresent)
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
	public void MergeFrom(ConcatenateVectorCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasOnlyEmitIfAllPresent)
			{
				OnlyEmitIfAllPresent = other.OnlyEmitIfAllPresent;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				OnlyEmitIfAllPresent = ((ParseContext)(ref input)).ReadBool();
			}
		}
	}
}
