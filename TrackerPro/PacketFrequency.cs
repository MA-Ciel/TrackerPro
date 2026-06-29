using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PacketFrequency : IMessage<PacketFrequency>, IMessage, IEquatable<PacketFrequency>, IDeepCloneable<PacketFrequency>, IBufferMessage
{
	private static readonly MessageParser<PacketFrequency> _parser = new MessageParser<PacketFrequency>((Func<PacketFrequency>)(() => new PacketFrequency()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int PacketFrequencyHzFieldNumber = 1;

	private static readonly double PacketFrequencyHzDefaultValue = 0.0;

	private double packetFrequencyHz_;

	public const int LabelFieldNumber = 2;

	private static readonly string LabelDefaultValue = "";

	private string label_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketFrequency> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PacketFrequencyReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double PacketFrequencyHz
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return packetFrequencyHz_;
			}
			return PacketFrequencyHzDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			packetFrequencyHz_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPacketFrequencyHz => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Label
	{
		get
		{
			return label_ ?? LabelDefaultValue;
		}
		set
		{
			label_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLabel => label_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFrequency()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFrequency(PacketFrequency other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		packetFrequencyHz_ = other.packetFrequencyHz_;
		label_ = other.label_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFrequency Clone()
	{
		return new PacketFrequency(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacketFrequencyHz()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabel()
	{
		label_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketFrequency);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketFrequency other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(PacketFrequencyHz, other.PacketFrequencyHz))
		{
			return false;
		}
		if (Label != other.Label)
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
		if (HasPacketFrequencyHz)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(PacketFrequencyHz);
		}
		if (HasLabel)
		{
			num ^= Label.GetHashCode();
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
		if (HasPacketFrequencyHz)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)9);
			((WriteContext)(ref output)).WriteDouble(PacketFrequencyHz);
		}
		if (HasLabel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteString(Label);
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
		if (HasPacketFrequencyHz)
		{
			num += 9;
		}
		if (HasLabel)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Label);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PacketFrequency other)
	{
		if (other != null)
		{
			if (other.HasPacketFrequencyHz)
			{
				PacketFrequencyHz = other.PacketFrequencyHz;
			}
			if (other.HasLabel)
			{
				Label = other.Label;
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
			case 9u:
				PacketFrequencyHz = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 18u:
				Label = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
