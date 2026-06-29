using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FrameSelectionOptions : IMessage<FrameSelectionOptions>, IMessage, IEquatable<FrameSelectionOptions>, IDeepCloneable<FrameSelectionOptions>, IBufferMessage
{
	private static readonly MessageParser<FrameSelectionOptions> _parser = new MessageParser<FrameSelectionOptions>((Func<FrameSelectionOptions>)(() => new FrameSelectionOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CriterionFieldNumber = 1;

	private static readonly FieldCodec<FrameSelectionCriterion> _repeated_criterion_codec = FieldCodec.ForMessage<FrameSelectionCriterion>(10u, FrameSelectionCriterion.Parser);

	private readonly RepeatedField<FrameSelectionCriterion> criterion_ = new RepeatedField<FrameSelectionCriterion>();

	public const int ChunkSizeFieldNumber = 2;

	private static readonly int ChunkSizeDefaultValue = 100;

	private int chunkSize_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FrameSelectionOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FrameSelectionReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FrameSelectionCriterion> Criterion => criterion_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChunkSize
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return chunkSize_;
			}
			return ChunkSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			chunkSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasChunkSize => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionOptions(FrameSelectionOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		criterion_ = other.criterion_.Clone();
		chunkSize_ = other.chunkSize_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionOptions Clone()
	{
		return new FrameSelectionOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearChunkSize()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FrameSelectionOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FrameSelectionOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!criterion_.Equals(other.criterion_))
		{
			return false;
		}
		if (ChunkSize != other.ChunkSize)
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
		num ^= ((object)criterion_).GetHashCode();
		if (HasChunkSize)
		{
			num ^= ChunkSize.GetHashCode();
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
		criterion_.WriteTo(ref output, _repeated_criterion_codec);
		if (HasChunkSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(ChunkSize);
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
		num += criterion_.CalculateSize(_repeated_criterion_codec);
		if (HasChunkSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChunkSize);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FrameSelectionOptions other)
	{
		if (other != null)
		{
			criterion_.Add((IEnumerable<FrameSelectionCriterion>)other.criterion_);
			if (other.HasChunkSize)
			{
				ChunkSize = other.ChunkSize;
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
				criterion_.AddEntriesFrom(ref input, _repeated_criterion_codec);
				break;
			case 16u:
				ChunkSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
