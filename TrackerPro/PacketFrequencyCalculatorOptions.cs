using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PacketFrequencyCalculatorOptions : IMessage<PacketFrequencyCalculatorOptions>, IMessage, IEquatable<PacketFrequencyCalculatorOptions>, IDeepCloneable<PacketFrequencyCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, PacketFrequencyCalculatorOptions> Ext = new Extension<CalculatorOptions, PacketFrequencyCalculatorOptions>(168468918, FieldCodec.ForMessage<PacketFrequencyCalculatorOptions>(1347751346u, Parser));
	}

	private static readonly MessageParser<PacketFrequencyCalculatorOptions> _parser = new MessageParser<PacketFrequencyCalculatorOptions>((Func<PacketFrequencyCalculatorOptions>)(() => new PacketFrequencyCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TimeWindowSecFieldNumber = 1;

	private static readonly double TimeWindowSecDefaultValue = 3.0;

	private double timeWindowSec_;

	public const int LabelFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_label_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> label_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketFrequencyCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PacketFrequencyCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double TimeWindowSec
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return timeWindowSec_;
			}
			return TimeWindowSecDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			timeWindowSec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimeWindowSec => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> Label => label_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFrequencyCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFrequencyCalculatorOptions(PacketFrequencyCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		timeWindowSec_ = other.timeWindowSec_;
		label_ = other.label_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFrequencyCalculatorOptions Clone()
	{
		return new PacketFrequencyCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimeWindowSec()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketFrequencyCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketFrequencyCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(TimeWindowSec, other.TimeWindowSec))
		{
			return false;
		}
		if (!label_.Equals(other.label_))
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
		if (HasTimeWindowSec)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(TimeWindowSec);
		}
		num ^= ((object)label_).GetHashCode();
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
		if (HasTimeWindowSec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)9);
			((WriteContext)(ref output)).WriteDouble(TimeWindowSec);
		}
		label_.WriteTo(ref output, _repeated_label_codec);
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
		if (HasTimeWindowSec)
		{
			num += 9;
		}
		num += label_.CalculateSize(_repeated_label_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PacketFrequencyCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasTimeWindowSec)
			{
				TimeWindowSec = other.TimeWindowSec;
			}
			label_.Add((IEnumerable<string>)other.label_);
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
			case 9u:
				TimeWindowSec = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 18u:
				label_.AddEntriesFrom(ref input, _repeated_label_codec);
				break;
			}
		}
	}
}
