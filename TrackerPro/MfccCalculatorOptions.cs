using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MfccCalculatorOptions : IMessage<MfccCalculatorOptions>, IMessage, IEquatable<MfccCalculatorOptions>, IDeepCloneable<MfccCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, MfccCalculatorOptions> Ext = new Extension<CalculatorOptions, MfccCalculatorOptions>(78450441, FieldCodec.ForMessage<MfccCalculatorOptions>(627603530u, Parser));
	}

	private static readonly MessageParser<MfccCalculatorOptions> _parser = new MessageParser<MfccCalculatorOptions>((Func<MfccCalculatorOptions>)(() => new MfccCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MelSpectrumParamsFieldNumber = 1;

	private MelSpectrumCalculatorOptions melSpectrumParams_;

	public const int MfccCountFieldNumber = 2;

	private static readonly uint MfccCountDefaultValue = 13u;

	private uint mfccCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MfccCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MfccMelCalculatorsReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MelSpectrumCalculatorOptions MelSpectrumParams
	{
		get
		{
			return melSpectrumParams_;
		}
		set
		{
			melSpectrumParams_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MfccCount
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return mfccCount_;
			}
			return MfccCountDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			mfccCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMfccCount => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MfccCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MfccCalculatorOptions(MfccCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		melSpectrumParams_ = ((other.melSpectrumParams_ != null) ? other.melSpectrumParams_.Clone() : null);
		mfccCount_ = other.mfccCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MfccCalculatorOptions Clone()
	{
		return new MfccCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMfccCount()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MfccCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MfccCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MelSpectrumParams, other.MelSpectrumParams))
		{
			return false;
		}
		if (MfccCount != other.MfccCount)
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
		if (melSpectrumParams_ != null)
		{
			num ^= MelSpectrumParams.GetHashCode();
		}
		if (HasMfccCount)
		{
			num ^= MfccCount.GetHashCode();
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
		if (melSpectrumParams_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MelSpectrumParams);
		}
		if (HasMfccCount)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteUInt32(MfccCount);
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
		if (melSpectrumParams_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MelSpectrumParams);
		}
		if (HasMfccCount)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MfccCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MfccCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.melSpectrumParams_ != null)
		{
			if (melSpectrumParams_ == null)
			{
				MelSpectrumParams = new MelSpectrumCalculatorOptions();
			}
			MelSpectrumParams.MergeFrom(other.MelSpectrumParams);
		}
		if (other.HasMfccCount)
		{
			MfccCount = other.MfccCount;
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
			case 10u:
				if (melSpectrumParams_ == null)
				{
					MelSpectrumParams = new MelSpectrumCalculatorOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MelSpectrumParams);
				break;
			case 16u:
				MfccCount = ((ParseContext)(ref input)).ReadUInt32();
				break;
			}
		}
	}
}
