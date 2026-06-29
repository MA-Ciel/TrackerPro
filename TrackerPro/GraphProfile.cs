using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class GraphProfile : IMessage<GraphProfile>, IMessage, IEquatable<GraphProfile>, IDeepCloneable<GraphProfile>, IBufferMessage
{
	private static readonly MessageParser<GraphProfile> _parser = new MessageParser<GraphProfile>((Func<GraphProfile>)(() => new GraphProfile()));

	private UnknownFieldSet _unknownFields;

	public const int GraphTraceFieldNumber = 1;

	private static readonly FieldCodec<GraphTrace> _repeated_graphTrace_codec = FieldCodec.ForMessage<GraphTrace>(10u, TrackerPro.GraphTrace.Parser);

	private readonly RepeatedField<GraphTrace> graphTrace_ = new RepeatedField<GraphTrace>();

	public const int CalculatorProfilesFieldNumber = 2;

	private static readonly FieldCodec<CalculatorProfile> _repeated_calculatorProfiles_codec = FieldCodec.ForMessage<CalculatorProfile>(18u, CalculatorProfile.Parser);

	private readonly RepeatedField<CalculatorProfile> calculatorProfiles_ = new RepeatedField<CalculatorProfile>();

	public const int ConfigFieldNumber = 3;

	private CalculatorGraphConfig config_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GraphProfile> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorProfileReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GraphTrace> GraphTrace => graphTrace_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CalculatorProfile> CalculatorProfiles => calculatorProfiles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorGraphConfig Config
	{
		get
		{
			return config_;
		}
		set
		{
			config_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphProfile()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphProfile(GraphProfile other)
		: this()
	{
		graphTrace_ = other.graphTrace_.Clone();
		calculatorProfiles_ = other.calculatorProfiles_.Clone();
		config_ = ((other.config_ != null) ? other.config_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphProfile Clone()
	{
		return new GraphProfile(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GraphProfile);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GraphProfile other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!graphTrace_.Equals(other.graphTrace_))
		{
			return false;
		}
		if (!calculatorProfiles_.Equals(other.calculatorProfiles_))
		{
			return false;
		}
		if (!object.Equals(Config, other.Config))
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
		num ^= ((object)graphTrace_).GetHashCode();
		num ^= ((object)calculatorProfiles_).GetHashCode();
		if (config_ != null)
		{
			num ^= Config.GetHashCode();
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
		graphTrace_.WriteTo(ref output, _repeated_graphTrace_codec);
		calculatorProfiles_.WriteTo(ref output, _repeated_calculatorProfiles_codec);
		if (config_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Config);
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
		num += graphTrace_.CalculateSize(_repeated_graphTrace_codec);
		num += calculatorProfiles_.CalculateSize(_repeated_calculatorProfiles_codec);
		if (config_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Config);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GraphProfile other)
	{
		if (other == null)
		{
			return;
		}
		graphTrace_.Add((IEnumerable<GraphTrace>)other.graphTrace_);
		calculatorProfiles_.Add((IEnumerable<CalculatorProfile>)other.calculatorProfiles_);
		if (other.config_ != null)
		{
			if (config_ == null)
			{
				Config = new CalculatorGraphConfig();
			}
			Config.MergeFrom(other.Config);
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
				graphTrace_.AddEntriesFrom(ref input, _repeated_graphTrace_codec);
				break;
			case 18u:
				calculatorProfiles_.AddEntriesFrom(ref input, _repeated_calculatorProfiles_codec);
				break;
			case 26u:
				if (config_ == null)
				{
					Config = new CalculatorGraphConfig();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Config);
				break;
			}
		}
	}
}
