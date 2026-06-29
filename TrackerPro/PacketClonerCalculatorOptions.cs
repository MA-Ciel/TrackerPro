using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PacketClonerCalculatorOptions : IMessage<PacketClonerCalculatorOptions>, IMessage, IEquatable<PacketClonerCalculatorOptions>, IDeepCloneable<PacketClonerCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, PacketClonerCalculatorOptions> Ext = new Extension<CalculatorOptions, PacketClonerCalculatorOptions>(258872085, FieldCodec.ForMessage<PacketClonerCalculatorOptions>(2070976682u, Parser));
	}

	private static readonly MessageParser<PacketClonerCalculatorOptions> _parser = new MessageParser<PacketClonerCalculatorOptions>((Func<PacketClonerCalculatorOptions>)(() => new PacketClonerCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int OutputOnlyWhenAllInputsReceivedFieldNumber = 1;

	private static readonly bool OutputOnlyWhenAllInputsReceivedDefaultValue = false;

	private bool outputOnlyWhenAllInputsReceived_;

	public const int OutputPacketsOnlyWhenAllInputsReceivedFieldNumber = 2;

	private static readonly bool OutputPacketsOnlyWhenAllInputsReceivedDefaultValue = false;

	private bool outputPacketsOnlyWhenAllInputsReceived_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketClonerCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PacketClonerCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OutputOnlyWhenAllInputsReceived
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return outputOnlyWhenAllInputsReceived_;
			}
			return OutputOnlyWhenAllInputsReceivedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			outputOnlyWhenAllInputsReceived_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputOnlyWhenAllInputsReceived => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OutputPacketsOnlyWhenAllInputsReceived
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return outputPacketsOnlyWhenAllInputsReceived_;
			}
			return OutputPacketsOnlyWhenAllInputsReceivedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			outputPacketsOnlyWhenAllInputsReceived_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputPacketsOnlyWhenAllInputsReceived => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketClonerCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketClonerCalculatorOptions(PacketClonerCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		outputOnlyWhenAllInputsReceived_ = other.outputOnlyWhenAllInputsReceived_;
		outputPacketsOnlyWhenAllInputsReceived_ = other.outputPacketsOnlyWhenAllInputsReceived_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketClonerCalculatorOptions Clone()
	{
		return new PacketClonerCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputOnlyWhenAllInputsReceived()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputPacketsOnlyWhenAllInputsReceived()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketClonerCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketClonerCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OutputOnlyWhenAllInputsReceived != other.OutputOnlyWhenAllInputsReceived)
		{
			return false;
		}
		if (OutputPacketsOnlyWhenAllInputsReceived != other.OutputPacketsOnlyWhenAllInputsReceived)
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
		if (HasOutputOnlyWhenAllInputsReceived)
		{
			num ^= OutputOnlyWhenAllInputsReceived.GetHashCode();
		}
		if (HasOutputPacketsOnlyWhenAllInputsReceived)
		{
			num ^= OutputPacketsOnlyWhenAllInputsReceived.GetHashCode();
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
		if (HasOutputOnlyWhenAllInputsReceived)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(OutputOnlyWhenAllInputsReceived);
		}
		if (HasOutputPacketsOnlyWhenAllInputsReceived)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(OutputPacketsOnlyWhenAllInputsReceived);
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
		if (HasOutputOnlyWhenAllInputsReceived)
		{
			num += 2;
		}
		if (HasOutputPacketsOnlyWhenAllInputsReceived)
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
	public void MergeFrom(PacketClonerCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasOutputOnlyWhenAllInputsReceived)
			{
				OutputOnlyWhenAllInputsReceived = other.OutputOnlyWhenAllInputsReceived;
			}
			if (other.HasOutputPacketsOnlyWhenAllInputsReceived)
			{
				OutputPacketsOnlyWhenAllInputsReceived = other.OutputPacketsOnlyWhenAllInputsReceived;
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
				OutputOnlyWhenAllInputsReceived = ((ParseContext)(ref input)).ReadBool();
				break;
			case 16u:
				OutputPacketsOnlyWhenAllInputsReceived = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
