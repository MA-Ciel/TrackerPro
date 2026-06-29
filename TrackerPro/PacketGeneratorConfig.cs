using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

[Obsolete]
public sealed class PacketGeneratorConfig : IMessage<PacketGeneratorConfig>, IMessage, IEquatable<PacketGeneratorConfig>, IDeepCloneable<PacketGeneratorConfig>, IBufferMessage
{
	private static readonly MessageParser<PacketGeneratorConfig> _parser = new MessageParser<PacketGeneratorConfig>((Func<PacketGeneratorConfig>)(() => new PacketGeneratorConfig()));

	private UnknownFieldSet _unknownFields;

	public const int PacketGeneratorFieldNumber = 1;

	private static readonly string PacketGeneratorDefaultValue = "";

	private string packetGenerator_;

	public const int InputSidePacketFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_inputSidePacket_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> inputSidePacket_ = new RepeatedField<string>();

	public const int ExternalInputFieldNumber = 1002;

	private static readonly FieldCodec<string> _repeated_externalInput_codec = FieldCodec.ForString(8018u);

	private readonly RepeatedField<string> externalInput_ = new RepeatedField<string>();

	public const int OutputSidePacketFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_outputSidePacket_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> outputSidePacket_ = new RepeatedField<string>();

	public const int ExternalOutputFieldNumber = 1003;

	private static readonly FieldCodec<string> _repeated_externalOutput_codec = FieldCodec.ForString(8026u);

	private readonly RepeatedField<string> externalOutput_ = new RepeatedField<string>();

	public const int OptionsFieldNumber = 4;

	private PacketGeneratorOptions options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketGeneratorConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PacketGeneratorReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PacketGenerator
	{
		get
		{
			return packetGenerator_ ?? PacketGeneratorDefaultValue;
		}
		set
		{
			packetGenerator_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPacketGenerator => packetGenerator_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> InputSidePacket => inputSidePacket_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ExternalInput => externalInput_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> OutputSidePacket => outputSidePacket_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ExternalOutput => externalOutput_;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketGeneratorOptions Options
	{
		get
		{
			return options_;
		}
		set
		{
			options_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketGeneratorConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketGeneratorConfig(PacketGeneratorConfig other)
		: this()
	{
		packetGenerator_ = other.packetGenerator_;
		inputSidePacket_ = other.inputSidePacket_.Clone();
		externalInput_ = other.externalInput_.Clone();
		outputSidePacket_ = other.outputSidePacket_.Clone();
		externalOutput_ = other.externalOutput_.Clone();
		options_ = ((other.options_ != null) ? other.options_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketGeneratorConfig Clone()
	{
		return new PacketGeneratorConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacketGenerator()
	{
		packetGenerator_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketGeneratorConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketGeneratorConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PacketGenerator != other.PacketGenerator)
		{
			return false;
		}
		if (!inputSidePacket_.Equals(other.inputSidePacket_))
		{
			return false;
		}
		if (!externalInput_.Equals(other.externalInput_))
		{
			return false;
		}
		if (!outputSidePacket_.Equals(other.outputSidePacket_))
		{
			return false;
		}
		if (!externalOutput_.Equals(other.externalOutput_))
		{
			return false;
		}
		if (!object.Equals(Options, other.Options))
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
		if (HasPacketGenerator)
		{
			num ^= PacketGenerator.GetHashCode();
		}
		num ^= ((object)inputSidePacket_).GetHashCode();
		num ^= ((object)externalInput_).GetHashCode();
		num ^= ((object)outputSidePacket_).GetHashCode();
		num ^= ((object)externalOutput_).GetHashCode();
		if (options_ != null)
		{
			num ^= Options.GetHashCode();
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
		if (HasPacketGenerator)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(PacketGenerator);
		}
		inputSidePacket_.WriteTo(ref output, _repeated_inputSidePacket_codec);
		outputSidePacket_.WriteTo(ref output, _repeated_outputSidePacket_codec);
		if (options_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Options);
		}
		externalInput_.WriteTo(ref output, _repeated_externalInput_codec);
		externalOutput_.WriteTo(ref output, _repeated_externalOutput_codec);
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
		if (HasPacketGenerator)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PacketGenerator);
		}
		num += inputSidePacket_.CalculateSize(_repeated_inputSidePacket_codec);
		num += externalInput_.CalculateSize(_repeated_externalInput_codec);
		num += outputSidePacket_.CalculateSize(_repeated_outputSidePacket_codec);
		num += externalOutput_.CalculateSize(_repeated_externalOutput_codec);
		if (options_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Options);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PacketGeneratorConfig other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasPacketGenerator)
		{
			PacketGenerator = other.PacketGenerator;
		}
		inputSidePacket_.Add((IEnumerable<string>)other.inputSidePacket_);
		externalInput_.Add((IEnumerable<string>)other.externalInput_);
		outputSidePacket_.Add((IEnumerable<string>)other.outputSidePacket_);
		externalOutput_.Add((IEnumerable<string>)other.externalOutput_);
		if (other.options_ != null)
		{
			if (options_ == null)
			{
				Options = new PacketGeneratorOptions();
			}
			Options.MergeFrom(other.Options);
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
				PacketGenerator = ((ParseContext)(ref input)).ReadString();
				break;
			case 18u:
				inputSidePacket_.AddEntriesFrom(ref input, _repeated_inputSidePacket_codec);
				break;
			case 26u:
				outputSidePacket_.AddEntriesFrom(ref input, _repeated_outputSidePacket_codec);
				break;
			case 34u:
				if (options_ == null)
				{
					Options = new PacketGeneratorOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Options);
				break;
			case 8018u:
				externalInput_.AddEntriesFrom(ref input, _repeated_externalInput_codec);
				break;
			case 8026u:
				externalOutput_.AddEntriesFrom(ref input, _repeated_externalOutput_codec);
				break;
			}
		}
	}
}
