using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class InputCollectionSet : IMessage<InputCollectionSet>, IMessage, IEquatable<InputCollectionSet>, IDeepCloneable<InputCollectionSet>, IBufferMessage
{
	private static readonly MessageParser<InputCollectionSet> _parser = new MessageParser<InputCollectionSet>((Func<InputCollectionSet>)(() => new InputCollectionSet()));

	private UnknownFieldSet _unknownFields;

	public const int InputCollectionFieldNumber = 1;

	private static readonly FieldCodec<InputCollection> _repeated_inputCollection_codec = FieldCodec.ForMessage<InputCollection>(10u, TrackerPro.InputCollection.Parser);

	private readonly RepeatedField<InputCollection> inputCollection_ = new RepeatedField<InputCollection>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InputCollectionSet> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InputCollection> InputCollection => inputCollection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputCollectionSet()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputCollectionSet(InputCollectionSet other)
		: this()
	{
		inputCollection_ = other.inputCollection_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputCollectionSet Clone()
	{
		return new InputCollectionSet(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InputCollectionSet);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InputCollectionSet other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!inputCollection_.Equals(other.inputCollection_))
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
		num ^= ((object)inputCollection_).GetHashCode();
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
		inputCollection_.WriteTo(ref output, _repeated_inputCollection_codec);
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
		num += inputCollection_.CalculateSize(_repeated_inputCollection_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InputCollectionSet other)
	{
		if (other != null)
		{
			inputCollection_.Add((IEnumerable<InputCollection>)other.inputCollection_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				inputCollection_.AddEntriesFrom(ref input, _repeated_inputCollection_codec);
			}
		}
	}
}
