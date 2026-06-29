using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class InputCollection : IMessage<InputCollection>, IMessage, IEquatable<InputCollection>, IDeepCloneable<InputCollection>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum InputType
		{
			[OriginalName("UNKNOWN")]
			Unknown,
			[OriginalName("RECORDIO")]
			Recordio,
			[OriginalName("FOREIGN_RECORDIO")]
			ForeignRecordio,
			[OriginalName("FOREIGN_CSV_TEXT")]
			ForeignCsvText,
			[OriginalName("INVALID_UPPER_BOUND")]
			InvalidUpperBound
		}
	}

	private static readonly MessageParser<InputCollection> _parser = new MessageParser<InputCollection>((Func<InputCollection>)(() => new InputCollection()));

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string name_ = "";

	public const int SidePacketNameFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_sidePacketName_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> sidePacketName_ = new RepeatedField<string>();

	public const int ExternalInputNameFieldNumber = 1002;

	private static readonly FieldCodec<string> _repeated_externalInputName_codec = FieldCodec.ForString(8018u);

	private readonly RepeatedField<string> externalInputName_ = new RepeatedField<string>();

	public const int InputTypeFieldNumber = 3;

	private Types.InputType inputType_;

	public const int FileNameFieldNumber = 4;

	private string fileName_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<InputCollection> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> SidePacketName => sidePacketName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ExternalInputName => externalInputName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.InputType InputType
	{
		get
		{
			return inputType_;
		}
		set
		{
			inputType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FileName
	{
		get
		{
			return fileName_;
		}
		set
		{
			fileName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputCollection()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputCollection(InputCollection other)
		: this()
	{
		name_ = other.name_;
		sidePacketName_ = other.sidePacketName_.Clone();
		externalInputName_ = other.externalInputName_.Clone();
		inputType_ = other.inputType_;
		fileName_ = other.fileName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputCollection Clone()
	{
		return new InputCollection(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InputCollection);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InputCollection other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (!sidePacketName_.Equals(other.sidePacketName_))
		{
			return false;
		}
		if (!externalInputName_.Equals(other.externalInputName_))
		{
			return false;
		}
		if (InputType != other.InputType)
		{
			return false;
		}
		if (FileName != other.FileName)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		num ^= ((object)sidePacketName_).GetHashCode();
		num ^= ((object)externalInputName_).GetHashCode();
		if (InputType != 0)
		{
			num ^= InputType.GetHashCode();
		}
		if (FileName.Length != 0)
		{
			num ^= FileName.GetHashCode();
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
		if (Name.Length != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(Name);
		}
		sidePacketName_.WriteTo(ref output, _repeated_sidePacketName_codec);
		if (InputType != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteEnum((int)InputType);
		}
		if (FileName.Length != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteString(FileName);
		}
		externalInputName_.WriteTo(ref output, _repeated_externalInputName_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		num += sidePacketName_.CalculateSize(_repeated_sidePacketName_codec);
		num += externalInputName_.CalculateSize(_repeated_externalInputName_codec);
		if (InputType != 0)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InputType);
		}
		if (FileName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FileName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InputCollection other)
	{
		if (other != null)
		{
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			sidePacketName_.Add((IEnumerable<string>)other.sidePacketName_);
			externalInputName_.Add((IEnumerable<string>)other.externalInputName_);
			if (other.InputType != 0)
			{
				InputType = other.InputType;
			}
			if (other.FileName.Length != 0)
			{
				FileName = other.FileName;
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
				Name = ((ParseContext)(ref input)).ReadString();
				break;
			case 18u:
				sidePacketName_.AddEntriesFrom(ref input, _repeated_sidePacketName_codec);
				break;
			case 24u:
				InputType = (Types.InputType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 34u:
				FileName = ((ParseContext)(ref input)).ReadString();
				break;
			case 8018u:
				externalInputName_.AddEntriesFrom(ref input, _repeated_externalInputName_codec);
				break;
			}
		}
	}
}
