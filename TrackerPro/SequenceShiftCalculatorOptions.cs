using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class SequenceShiftCalculatorOptions : IMessage<SequenceShiftCalculatorOptions>, IMessage, IEquatable<SequenceShiftCalculatorOptions>, IDeepCloneable<SequenceShiftCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, SequenceShiftCalculatorOptions> Ext = new Extension<CalculatorOptions, SequenceShiftCalculatorOptions>(107633927, FieldCodec.ForMessage<SequenceShiftCalculatorOptions>(861071418u, Parser));
	}

	private static readonly MessageParser<SequenceShiftCalculatorOptions> _parser = new MessageParser<SequenceShiftCalculatorOptions>((Func<SequenceShiftCalculatorOptions>)(() => new SequenceShiftCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int PacketOffsetFieldNumber = 1;

	private static readonly int PacketOffsetDefaultValue = -1;

	private int packetOffset_;

	public const int EmitEmptyPacketsBeforeFirstPacketFieldNumber = 2;

	private static readonly bool EmitEmptyPacketsBeforeFirstPacketDefaultValue = false;

	private bool emitEmptyPacketsBeforeFirstPacket_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SequenceShiftCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SequenceShiftCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PacketOffset
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return packetOffset_;
			}
			return PacketOffsetDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			packetOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPacketOffset => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EmitEmptyPacketsBeforeFirstPacket
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return emitEmptyPacketsBeforeFirstPacket_;
			}
			return EmitEmptyPacketsBeforeFirstPacketDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			emitEmptyPacketsBeforeFirstPacket_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEmitEmptyPacketsBeforeFirstPacket => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SequenceShiftCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SequenceShiftCalculatorOptions(SequenceShiftCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		packetOffset_ = other.packetOffset_;
		emitEmptyPacketsBeforeFirstPacket_ = other.emitEmptyPacketsBeforeFirstPacket_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SequenceShiftCalculatorOptions Clone()
	{
		return new SequenceShiftCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacketOffset()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEmitEmptyPacketsBeforeFirstPacket()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SequenceShiftCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SequenceShiftCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PacketOffset != other.PacketOffset)
		{
			return false;
		}
		if (EmitEmptyPacketsBeforeFirstPacket != other.EmitEmptyPacketsBeforeFirstPacket)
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
		if (HasPacketOffset)
		{
			num ^= PacketOffset.GetHashCode();
		}
		if (HasEmitEmptyPacketsBeforeFirstPacket)
		{
			num ^= EmitEmptyPacketsBeforeFirstPacket.GetHashCode();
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
		if (HasPacketOffset)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(PacketOffset);
		}
		if (HasEmitEmptyPacketsBeforeFirstPacket)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(EmitEmptyPacketsBeforeFirstPacket);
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
		if (HasPacketOffset)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PacketOffset);
		}
		if (HasEmitEmptyPacketsBeforeFirstPacket)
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
	public void MergeFrom(SequenceShiftCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasPacketOffset)
			{
				PacketOffset = other.PacketOffset;
			}
			if (other.HasEmitEmptyPacketsBeforeFirstPacket)
			{
				EmitEmptyPacketsBeforeFirstPacket = other.EmitEmptyPacketsBeforeFirstPacket;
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
			case 8u:
				PacketOffset = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				EmitEmptyPacketsBeforeFirstPacket = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
