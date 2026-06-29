using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class PacketFactoryConfig : IMessage<PacketFactoryConfig>, IMessage, IEquatable<PacketFactoryConfig>, IDeepCloneable<PacketFactoryConfig>, IBufferMessage
{
	private static readonly MessageParser<PacketFactoryConfig> _parser = new MessageParser<PacketFactoryConfig>((Func<PacketFactoryConfig>)(() => new PacketFactoryConfig()));

	private UnknownFieldSet _unknownFields;

	public const int PacketFactoryFieldNumber = 1;

	private static readonly string PacketFactoryDefaultValue = "";

	private string packetFactory_;

	public const int OutputSidePacketFieldNumber = 2;

	private static readonly string OutputSidePacketDefaultValue = "";

	private string outputSidePacket_;

	public const int ExternalOutputFieldNumber = 1002;

	private static readonly string ExternalOutputDefaultValue = "";

	private string externalOutput_;

	public const int OptionsFieldNumber = 3;

	private PacketFactoryOptions options_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PacketFactoryConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PacketFactoryReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PacketFactory
	{
		get
		{
			return packetFactory_ ?? PacketFactoryDefaultValue;
		}
		set
		{
			packetFactory_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPacketFactory => packetFactory_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OutputSidePacket
	{
		get
		{
			return outputSidePacket_ ?? OutputSidePacketDefaultValue;
		}
		set
		{
			outputSidePacket_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputSidePacket => outputSidePacket_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ExternalOutput
	{
		get
		{
			return externalOutput_ ?? ExternalOutputDefaultValue;
		}
		set
		{
			externalOutput_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExternalOutput => externalOutput_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFactoryOptions Options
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
	public PacketFactoryConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFactoryConfig(PacketFactoryConfig other)
		: this()
	{
		packetFactory_ = other.packetFactory_;
		outputSidePacket_ = other.outputSidePacket_;
		externalOutput_ = other.externalOutput_;
		options_ = ((other.options_ != null) ? other.options_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PacketFactoryConfig Clone()
	{
		return new PacketFactoryConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPacketFactory()
	{
		packetFactory_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputSidePacket()
	{
		outputSidePacket_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExternalOutput()
	{
		externalOutput_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PacketFactoryConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PacketFactoryConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PacketFactory != other.PacketFactory)
		{
			return false;
		}
		if (OutputSidePacket != other.OutputSidePacket)
		{
			return false;
		}
		if (ExternalOutput != other.ExternalOutput)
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
		if (HasPacketFactory)
		{
			num ^= PacketFactory.GetHashCode();
		}
		if (HasOutputSidePacket)
		{
			num ^= OutputSidePacket.GetHashCode();
		}
		if (HasExternalOutput)
		{
			num ^= ExternalOutput.GetHashCode();
		}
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
		if (HasPacketFactory)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(PacketFactory);
		}
		if (HasOutputSidePacket)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteString(OutputSidePacket);
		}
		if (options_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Options);
		}
		if (HasExternalOutput)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)210, (byte)62);
			((WriteContext)(ref output)).WriteString(ExternalOutput);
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
		if (HasPacketFactory)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PacketFactory);
		}
		if (HasOutputSidePacket)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OutputSidePacket);
		}
		if (HasExternalOutput)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ExternalOutput);
		}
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
	public void MergeFrom(PacketFactoryConfig other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasPacketFactory)
		{
			PacketFactory = other.PacketFactory;
		}
		if (other.HasOutputSidePacket)
		{
			OutputSidePacket = other.OutputSidePacket;
		}
		if (other.HasExternalOutput)
		{
			ExternalOutput = other.ExternalOutput;
		}
		if (other.options_ != null)
		{
			if (options_ == null)
			{
				Options = new PacketFactoryOptions();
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
				PacketFactory = ((ParseContext)(ref input)).ReadString();
				break;
			case 18u:
				OutputSidePacket = ((ParseContext)(ref input)).ReadString();
				break;
			case 26u:
				if (options_ == null)
				{
					Options = new PacketFactoryOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Options);
				break;
			case 8018u:
				ExternalOutput = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
