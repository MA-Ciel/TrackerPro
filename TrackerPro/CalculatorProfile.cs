using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class CalculatorProfile : IMessage<CalculatorProfile>, IMessage, IEquatable<CalculatorProfile>, IDeepCloneable<CalculatorProfile>, IBufferMessage
{
	private static readonly MessageParser<CalculatorProfile> _parser = new MessageParser<CalculatorProfile>((Func<CalculatorProfile>)(() => new CalculatorProfile()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NameFieldNumber = 1;

	private static readonly string NameDefaultValue = "";

	private string name_;

	public const int OpenRuntimeFieldNumber = 2;

	private static readonly long OpenRuntimeDefaultValue = 0L;

	private long openRuntime_;

	public const int CloseRuntimeFieldNumber = 3;

	private static readonly long CloseRuntimeDefaultValue = 0L;

	private long closeRuntime_;

	public const int ProcessRuntimeFieldNumber = 4;

	private TimeHistogram processRuntime_;

	public const int ProcessInputLatencyFieldNumber = 5;

	private TimeHistogram processInputLatency_;

	public const int ProcessOutputLatencyFieldNumber = 6;

	private TimeHistogram processOutputLatency_;

	public const int InputStreamProfilesFieldNumber = 7;

	private static readonly FieldCodec<StreamProfile> _repeated_inputStreamProfiles_codec = FieldCodec.ForMessage<StreamProfile>(58u, StreamProfile.Parser);

	private readonly RepeatedField<StreamProfile> inputStreamProfiles_ = new RepeatedField<StreamProfile>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CalculatorProfile> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorProfileReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_ ?? NameDefaultValue;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName => name_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OpenRuntime
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return openRuntime_;
			}
			return OpenRuntimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			openRuntime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOpenRuntime => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CloseRuntime
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return closeRuntime_;
			}
			return CloseRuntimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			closeRuntime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCloseRuntime => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeHistogram ProcessRuntime
	{
		get
		{
			return processRuntime_;
		}
		set
		{
			processRuntime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeHistogram ProcessInputLatency
	{
		get
		{
			return processInputLatency_;
		}
		set
		{
			processInputLatency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeHistogram ProcessOutputLatency
	{
		get
		{
			return processOutputLatency_;
		}
		set
		{
			processOutputLatency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<StreamProfile> InputStreamProfiles => inputStreamProfiles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorProfile()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorProfile(CalculatorProfile other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		name_ = other.name_;
		openRuntime_ = other.openRuntime_;
		closeRuntime_ = other.closeRuntime_;
		processRuntime_ = ((other.processRuntime_ != null) ? other.processRuntime_.Clone() : null);
		processInputLatency_ = ((other.processInputLatency_ != null) ? other.processInputLatency_.Clone() : null);
		processOutputLatency_ = ((other.processOutputLatency_ != null) ? other.processOutputLatency_.Clone() : null);
		inputStreamProfiles_ = other.inputStreamProfiles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorProfile Clone()
	{
		return new CalculatorProfile(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName()
	{
		name_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOpenRuntime()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCloseRuntime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalculatorProfile);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalculatorProfile other)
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
		if (OpenRuntime != other.OpenRuntime)
		{
			return false;
		}
		if (CloseRuntime != other.CloseRuntime)
		{
			return false;
		}
		if (!object.Equals(ProcessRuntime, other.ProcessRuntime))
		{
			return false;
		}
		if (!object.Equals(ProcessInputLatency, other.ProcessInputLatency))
		{
			return false;
		}
		if (!object.Equals(ProcessOutputLatency, other.ProcessOutputLatency))
		{
			return false;
		}
		if (!inputStreamProfiles_.Equals(other.inputStreamProfiles_))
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
		if (HasName)
		{
			num ^= Name.GetHashCode();
		}
		if (HasOpenRuntime)
		{
			num ^= OpenRuntime.GetHashCode();
		}
		if (HasCloseRuntime)
		{
			num ^= CloseRuntime.GetHashCode();
		}
		if (processRuntime_ != null)
		{
			num ^= ProcessRuntime.GetHashCode();
		}
		if (processInputLatency_ != null)
		{
			num ^= ProcessInputLatency.GetHashCode();
		}
		if (processOutputLatency_ != null)
		{
			num ^= ProcessOutputLatency.GetHashCode();
		}
		num ^= ((object)inputStreamProfiles_).GetHashCode();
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
		if (HasName)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(Name);
		}
		if (HasOpenRuntime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt64(OpenRuntime);
		}
		if (HasCloseRuntime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt64(CloseRuntime);
		}
		if (processRuntime_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ProcessRuntime);
		}
		if (processInputLatency_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ProcessInputLatency);
		}
		if (processOutputLatency_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)50);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ProcessOutputLatency);
		}
		inputStreamProfiles_.WriteTo(ref output, _repeated_inputStreamProfiles_codec);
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
		if (HasName)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HasOpenRuntime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenRuntime);
		}
		if (HasCloseRuntime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CloseRuntime);
		}
		if (processRuntime_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ProcessRuntime);
		}
		if (processInputLatency_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ProcessInputLatency);
		}
		if (processOutputLatency_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ProcessOutputLatency);
		}
		num += inputStreamProfiles_.CalculateSize(_repeated_inputStreamProfiles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CalculatorProfile other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasName)
		{
			Name = other.Name;
		}
		if (other.HasOpenRuntime)
		{
			OpenRuntime = other.OpenRuntime;
		}
		if (other.HasCloseRuntime)
		{
			CloseRuntime = other.CloseRuntime;
		}
		if (other.processRuntime_ != null)
		{
			if (processRuntime_ == null)
			{
				ProcessRuntime = new TimeHistogram();
			}
			ProcessRuntime.MergeFrom(other.ProcessRuntime);
		}
		if (other.processInputLatency_ != null)
		{
			if (processInputLatency_ == null)
			{
				ProcessInputLatency = new TimeHistogram();
			}
			ProcessInputLatency.MergeFrom(other.ProcessInputLatency);
		}
		if (other.processOutputLatency_ != null)
		{
			if (processOutputLatency_ == null)
			{
				ProcessOutputLatency = new TimeHistogram();
			}
			ProcessOutputLatency.MergeFrom(other.ProcessOutputLatency);
		}
		inputStreamProfiles_.Add((IEnumerable<StreamProfile>)other.inputStreamProfiles_);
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
				Name = ((ParseContext)(ref input)).ReadString();
				break;
			case 16u:
				OpenRuntime = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 24u:
				CloseRuntime = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 34u:
				if (processRuntime_ == null)
				{
					ProcessRuntime = new TimeHistogram();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ProcessRuntime);
				break;
			case 42u:
				if (processInputLatency_ == null)
				{
					ProcessInputLatency = new TimeHistogram();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ProcessInputLatency);
				break;
			case 50u:
				if (processOutputLatency_ == null)
				{
					ProcessOutputLatency = new TimeHistogram();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ProcessOutputLatency);
				break;
			case 58u:
				inputStreamProfiles_.AddEntriesFrom(ref input, _repeated_inputStreamProfiles_codec);
				break;
			}
		}
	}
}
