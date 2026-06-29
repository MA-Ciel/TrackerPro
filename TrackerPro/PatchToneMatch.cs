using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PatchToneMatch : IMessage<PatchToneMatch>, IMessage, IEquatable<PatchToneMatch>, IDeepCloneable<PatchToneMatch>, IBufferMessage
{
	private static readonly MessageParser<PatchToneMatch> _parser = new MessageParser<PatchToneMatch>((Func<PatchToneMatch>)(() => new PatchToneMatch()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ToneMatchFieldNumber = 1;

	private static readonly FieldCodec<ToneMatch> _repeated_toneMatch_codec = FieldCodec.ForMessage<ToneMatch>(10u, TrackerPro.ToneMatch.Parser);

	private readonly RepeatedField<ToneMatch> toneMatch_ = new RepeatedField<ToneMatch>();

	public const int IrlsWeightFieldNumber = 2;

	private static readonly float IrlsWeightDefaultValue = 1f;

	private float irlsWeight_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PatchToneMatch> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ToneEstimationReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ToneMatch> ToneMatch => toneMatch_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float IrlsWeight
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return irlsWeight_;
			}
			return IrlsWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			irlsWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsWeight => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PatchToneMatch()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PatchToneMatch(PatchToneMatch other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		toneMatch_ = other.toneMatch_.Clone();
		irlsWeight_ = other.irlsWeight_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PatchToneMatch Clone()
	{
		return new PatchToneMatch(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsWeight()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PatchToneMatch);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PatchToneMatch other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!toneMatch_.Equals(other.toneMatch_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(IrlsWeight, other.IrlsWeight))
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
		num ^= ((object)toneMatch_).GetHashCode();
		if (HasIrlsWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(IrlsWeight);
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
		toneMatch_.WriteTo(ref output, _repeated_toneMatch_codec);
		if (HasIrlsWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(IrlsWeight);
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
		num += toneMatch_.CalculateSize(_repeated_toneMatch_codec);
		if (HasIrlsWeight)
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
	public void MergeFrom(PatchToneMatch other)
	{
		if (other != null)
		{
			toneMatch_.Add((IEnumerable<ToneMatch>)other.toneMatch_);
			if (other.HasIrlsWeight)
			{
				IrlsWeight = other.IrlsWeight;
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
				toneMatch_.AddEntriesFrom(ref input, _repeated_toneMatch_codec);
				break;
			case 21u:
				IrlsWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
