using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace TrackerPro;

public sealed class CalculatorGraphConfig : IMessage<CalculatorGraphConfig>, IMessage, IEquatable<CalculatorGraphConfig>, IDeepCloneable<CalculatorGraphConfig>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class Node : IMessage<Node>, IMessage, IEquatable<Node>, IDeepCloneable<Node>, IBufferMessage
		{
			private static readonly MessageParser<Node> _parser = new MessageParser<Node>((Func<Node>)(() => new Node()));

			private UnknownFieldSet _unknownFields;

			public const int NameFieldNumber = 1;

			private string name_ = "";

			public const int CalculatorFieldNumber = 2;

			private string calculator_ = "";

			public const int InputStreamFieldNumber = 3;

			private static readonly FieldCodec<string> _repeated_inputStream_codec = FieldCodec.ForString(26u);

			private readonly RepeatedField<string> inputStream_ = new RepeatedField<string>();

			public const int OutputStreamFieldNumber = 4;

			private static readonly FieldCodec<string> _repeated_outputStream_codec = FieldCodec.ForString(34u);

			private readonly RepeatedField<string> outputStream_ = new RepeatedField<string>();

			public const int InputSidePacketFieldNumber = 5;

			private static readonly FieldCodec<string> _repeated_inputSidePacket_codec = FieldCodec.ForString(42u);

			private readonly RepeatedField<string> inputSidePacket_ = new RepeatedField<string>();

			public const int OutputSidePacketFieldNumber = 6;

			private static readonly FieldCodec<string> _repeated_outputSidePacket_codec = FieldCodec.ForString(50u);

			private readonly RepeatedField<string> outputSidePacket_ = new RepeatedField<string>();

			public const int OptionsFieldNumber = 7;

			private CalculatorOptions options_;

			public const int NodeOptionsFieldNumber = 8;

			private static readonly FieldCodec<Any> _repeated_nodeOptions_codec = FieldCodec.ForMessage<Any>(66u, Any.Parser);

			private readonly RepeatedField<Any> nodeOptions_ = new RepeatedField<Any>();

			public const int SourceLayerFieldNumber = 9;

			private int sourceLayer_;

			public const int BufferSizeHintFieldNumber = 10;

			private int bufferSizeHint_;

			public const int InputStreamHandlerFieldNumber = 11;

			private InputStreamHandlerConfig inputStreamHandler_;

			public const int OutputStreamHandlerFieldNumber = 12;

			private OutputStreamHandlerConfig outputStreamHandler_;

			public const int InputStreamInfoFieldNumber = 13;

			private static readonly FieldCodec<InputStreamInfo> _repeated_inputStreamInfo_codec = FieldCodec.ForMessage<InputStreamInfo>(106u, TrackerPro.InputStreamInfo.Parser);

			private readonly RepeatedField<InputStreamInfo> inputStreamInfo_ = new RepeatedField<InputStreamInfo>();

			public const int ExecutorFieldNumber = 14;

			private string executor_ = "";

			public const int ProfilerConfigFieldNumber = 15;

			private ProfilerConfig profilerConfig_;

			public const int MaxInFlightFieldNumber = 16;

			private int maxInFlight_;

			public const int OptionValueFieldNumber = 17;

			private static readonly FieldCodec<string> _repeated_optionValue_codec = FieldCodec.ForString(138u);

			private readonly RepeatedField<string> optionValue_ = new RepeatedField<string>();

			public const int ExternalInputFieldNumber = 1005;

			private static readonly FieldCodec<string> _repeated_externalInput_codec = FieldCodec.ForString(8042u);

			private readonly RepeatedField<string> externalInput_ = new RepeatedField<string>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Node> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => CalculatorGraphConfig.Descriptor.NestedTypes[0];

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
			public string Calculator
			{
				get
				{
					return calculator_;
				}
				set
				{
					calculator_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<string> InputStream => inputStream_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<string> OutputStream => outputStream_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<string> InputSidePacket => inputSidePacket_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<string> OutputSidePacket => outputSidePacket_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CalculatorOptions Options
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
			public RepeatedField<Any> NodeOptions => nodeOptions_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int SourceLayer
			{
				get
				{
					return sourceLayer_;
				}
				set
				{
					sourceLayer_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int BufferSizeHint
			{
				get
				{
					return bufferSizeHint_;
				}
				set
				{
					bufferSizeHint_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public InputStreamHandlerConfig InputStreamHandler
			{
				get
				{
					return inputStreamHandler_;
				}
				set
				{
					inputStreamHandler_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OutputStreamHandlerConfig OutputStreamHandler
			{
				get
				{
					return outputStreamHandler_;
				}
				set
				{
					outputStreamHandler_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<InputStreamInfo> InputStreamInfo => inputStreamInfo_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string Executor
			{
				get
				{
					return executor_;
				}
				set
				{
					executor_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ProfilerConfig ProfilerConfig
			{
				get
				{
					return profilerConfig_;
				}
				set
				{
					profilerConfig_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MaxInFlight
			{
				get
				{
					return maxInFlight_;
				}
				set
				{
					maxInFlight_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<string> OptionValue => optionValue_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<string> ExternalInput => externalInput_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Node()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Node(Node other)
				: this()
			{
				name_ = other.name_;
				calculator_ = other.calculator_;
				inputStream_ = other.inputStream_.Clone();
				outputStream_ = other.outputStream_.Clone();
				inputSidePacket_ = other.inputSidePacket_.Clone();
				outputSidePacket_ = other.outputSidePacket_.Clone();
				options_ = ((other.options_ != null) ? other.options_.Clone() : null);
				nodeOptions_ = other.nodeOptions_.Clone();
				sourceLayer_ = other.sourceLayer_;
				bufferSizeHint_ = other.bufferSizeHint_;
				inputStreamHandler_ = ((other.inputStreamHandler_ != null) ? other.inputStreamHandler_.Clone() : null);
				outputStreamHandler_ = ((other.outputStreamHandler_ != null) ? other.outputStreamHandler_.Clone() : null);
				inputStreamInfo_ = other.inputStreamInfo_.Clone();
				executor_ = other.executor_;
				profilerConfig_ = ((other.profilerConfig_ != null) ? other.profilerConfig_.Clone() : null);
				maxInFlight_ = other.maxInFlight_;
				optionValue_ = other.optionValue_.Clone();
				externalInput_ = other.externalInput_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Node Clone()
			{
				return new Node(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Node);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Node other)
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
				if (Calculator != other.Calculator)
				{
					return false;
				}
				if (!inputStream_.Equals(other.inputStream_))
				{
					return false;
				}
				if (!outputStream_.Equals(other.outputStream_))
				{
					return false;
				}
				if (!inputSidePacket_.Equals(other.inputSidePacket_))
				{
					return false;
				}
				if (!outputSidePacket_.Equals(other.outputSidePacket_))
				{
					return false;
				}
				if (!object.Equals(Options, other.Options))
				{
					return false;
				}
				if (!nodeOptions_.Equals(other.nodeOptions_))
				{
					return false;
				}
				if (SourceLayer != other.SourceLayer)
				{
					return false;
				}
				if (BufferSizeHint != other.BufferSizeHint)
				{
					return false;
				}
				if (!object.Equals(InputStreamHandler, other.InputStreamHandler))
				{
					return false;
				}
				if (!object.Equals(OutputStreamHandler, other.OutputStreamHandler))
				{
					return false;
				}
				if (!inputStreamInfo_.Equals(other.inputStreamInfo_))
				{
					return false;
				}
				if (Executor != other.Executor)
				{
					return false;
				}
				if (!object.Equals(ProfilerConfig, other.ProfilerConfig))
				{
					return false;
				}
				if (MaxInFlight != other.MaxInFlight)
				{
					return false;
				}
				if (!optionValue_.Equals(other.optionValue_))
				{
					return false;
				}
				if (!externalInput_.Equals(other.externalInput_))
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
				if (Calculator.Length != 0)
				{
					num ^= Calculator.GetHashCode();
				}
				num ^= ((object)inputStream_).GetHashCode();
				num ^= ((object)outputStream_).GetHashCode();
				num ^= ((object)inputSidePacket_).GetHashCode();
				num ^= ((object)outputSidePacket_).GetHashCode();
				if (options_ != null)
				{
					num ^= Options.GetHashCode();
				}
				num ^= ((object)nodeOptions_).GetHashCode();
				if (SourceLayer != 0)
				{
					num ^= SourceLayer.GetHashCode();
				}
				if (BufferSizeHint != 0)
				{
					num ^= BufferSizeHint.GetHashCode();
				}
				if (inputStreamHandler_ != null)
				{
					num ^= InputStreamHandler.GetHashCode();
				}
				if (outputStreamHandler_ != null)
				{
					num ^= OutputStreamHandler.GetHashCode();
				}
				num ^= ((object)inputStreamInfo_).GetHashCode();
				if (Executor.Length != 0)
				{
					num ^= Executor.GetHashCode();
				}
				if (profilerConfig_ != null)
				{
					num ^= ProfilerConfig.GetHashCode();
				}
				if (MaxInFlight != 0)
				{
					num ^= MaxInFlight.GetHashCode();
				}
				num ^= ((object)optionValue_).GetHashCode();
				num ^= ((object)externalInput_).GetHashCode();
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
				if (Calculator.Length != 0)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)18);
					((WriteContext)(ref output)).WriteString(Calculator);
				}
				inputStream_.WriteTo(ref output, _repeated_inputStream_codec);
				outputStream_.WriteTo(ref output, _repeated_outputStream_codec);
				inputSidePacket_.WriteTo(ref output, _repeated_inputSidePacket_codec);
				outputSidePacket_.WriteTo(ref output, _repeated_outputSidePacket_codec);
				if (options_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)58);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Options);
				}
				nodeOptions_.WriteTo(ref output, _repeated_nodeOptions_codec);
				if (SourceLayer != 0)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)72);
					((WriteContext)(ref output)).WriteInt32(SourceLayer);
				}
				if (BufferSizeHint != 0)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)80);
					((WriteContext)(ref output)).WriteInt32(BufferSizeHint);
				}
				if (inputStreamHandler_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)90);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)InputStreamHandler);
				}
				if (outputStreamHandler_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)98);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)OutputStreamHandler);
				}
				inputStreamInfo_.WriteTo(ref output, _repeated_inputStreamInfo_codec);
				if (Executor.Length != 0)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)114);
					((WriteContext)(ref output)).WriteString(Executor);
				}
				if (profilerConfig_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)122);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)ProfilerConfig);
				}
				if (MaxInFlight != 0)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)1);
					((WriteContext)(ref output)).WriteInt32(MaxInFlight);
				}
				optionValue_.WriteTo(ref output, _repeated_optionValue_codec);
				externalInput_.WriteTo(ref output, _repeated_externalInput_codec);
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
				if (Calculator.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(Calculator);
				}
				num += inputStream_.CalculateSize(_repeated_inputStream_codec);
				num += outputStream_.CalculateSize(_repeated_outputStream_codec);
				num += inputSidePacket_.CalculateSize(_repeated_inputSidePacket_codec);
				num += outputSidePacket_.CalculateSize(_repeated_outputSidePacket_codec);
				if (options_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Options);
				}
				num += nodeOptions_.CalculateSize(_repeated_nodeOptions_codec);
				if (SourceLayer != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(SourceLayer);
				}
				if (BufferSizeHint != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BufferSizeHint);
				}
				if (inputStreamHandler_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InputStreamHandler);
				}
				if (outputStreamHandler_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OutputStreamHandler);
				}
				num += inputStreamInfo_.CalculateSize(_repeated_inputStreamInfo_codec);
				if (Executor.Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(Executor);
				}
				if (profilerConfig_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ProfilerConfig);
				}
				if (MaxInFlight != 0)
				{
					num += 2 + CodedOutputStream.ComputeInt32Size(MaxInFlight);
				}
				num += optionValue_.CalculateSize(_repeated_optionValue_codec);
				num += externalInput_.CalculateSize(_repeated_externalInput_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Node other)
			{
				if (other == null)
				{
					return;
				}
				if (other.Name.Length != 0)
				{
					Name = other.Name;
				}
				if (other.Calculator.Length != 0)
				{
					Calculator = other.Calculator;
				}
				inputStream_.Add((IEnumerable<string>)other.inputStream_);
				outputStream_.Add((IEnumerable<string>)other.outputStream_);
				inputSidePacket_.Add((IEnumerable<string>)other.inputSidePacket_);
				outputSidePacket_.Add((IEnumerable<string>)other.outputSidePacket_);
				if (other.options_ != null)
				{
					if (options_ == null)
					{
						Options = new CalculatorOptions();
					}
					Options.MergeFrom(other.Options);
				}
				nodeOptions_.Add((IEnumerable<Any>)other.nodeOptions_);
				if (other.SourceLayer != 0)
				{
					SourceLayer = other.SourceLayer;
				}
				if (other.BufferSizeHint != 0)
				{
					BufferSizeHint = other.BufferSizeHint;
				}
				if (other.inputStreamHandler_ != null)
				{
					if (inputStreamHandler_ == null)
					{
						InputStreamHandler = new InputStreamHandlerConfig();
					}
					InputStreamHandler.MergeFrom(other.InputStreamHandler);
				}
				if (other.outputStreamHandler_ != null)
				{
					if (outputStreamHandler_ == null)
					{
						OutputStreamHandler = new OutputStreamHandlerConfig();
					}
					OutputStreamHandler.MergeFrom(other.OutputStreamHandler);
				}
				inputStreamInfo_.Add((IEnumerable<InputStreamInfo>)other.inputStreamInfo_);
				if (other.Executor.Length != 0)
				{
					Executor = other.Executor;
				}
				if (other.profilerConfig_ != null)
				{
					if (profilerConfig_ == null)
					{
						ProfilerConfig = new ProfilerConfig();
					}
					ProfilerConfig.MergeFrom(other.ProfilerConfig);
				}
				if (other.MaxInFlight != 0)
				{
					MaxInFlight = other.MaxInFlight;
				}
				optionValue_.Add((IEnumerable<string>)other.optionValue_);
				externalInput_.Add((IEnumerable<string>)other.externalInput_);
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
					case 18u:
						Calculator = ((ParseContext)(ref input)).ReadString();
						break;
					case 26u:
						inputStream_.AddEntriesFrom(ref input, _repeated_inputStream_codec);
						break;
					case 34u:
						outputStream_.AddEntriesFrom(ref input, _repeated_outputStream_codec);
						break;
					case 42u:
						inputSidePacket_.AddEntriesFrom(ref input, _repeated_inputSidePacket_codec);
						break;
					case 50u:
						outputSidePacket_.AddEntriesFrom(ref input, _repeated_outputSidePacket_codec);
						break;
					case 58u:
						if (options_ == null)
						{
							Options = new CalculatorOptions();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)Options);
						break;
					case 66u:
						nodeOptions_.AddEntriesFrom(ref input, _repeated_nodeOptions_codec);
						break;
					case 72u:
						SourceLayer = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 80u:
						BufferSizeHint = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 90u:
						if (inputStreamHandler_ == null)
						{
							InputStreamHandler = new InputStreamHandlerConfig();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)InputStreamHandler);
						break;
					case 98u:
						if (outputStreamHandler_ == null)
						{
							OutputStreamHandler = new OutputStreamHandlerConfig();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)OutputStreamHandler);
						break;
					case 106u:
						inputStreamInfo_.AddEntriesFrom(ref input, _repeated_inputStreamInfo_codec);
						break;
					case 114u:
						Executor = ((ParseContext)(ref input)).ReadString();
						break;
					case 122u:
						if (profilerConfig_ == null)
						{
							ProfilerConfig = new ProfilerConfig();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)ProfilerConfig);
						break;
					case 128u:
						MaxInFlight = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 138u:
						optionValue_.AddEntriesFrom(ref input, _repeated_optionValue_codec);
						break;
					case 8042u:
						externalInput_.AddEntriesFrom(ref input, _repeated_externalInput_codec);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<CalculatorGraphConfig> _parser = new MessageParser<CalculatorGraphConfig>((Func<CalculatorGraphConfig>)(() => new CalculatorGraphConfig()));

	private UnknownFieldSet _unknownFields;

	public const int NodeFieldNumber = 1;

	private static readonly FieldCodec<Types.Node> _repeated_node_codec = FieldCodec.ForMessage<Types.Node>(10u, Types.Node.Parser);

	private readonly RepeatedField<Types.Node> node_ = new RepeatedField<Types.Node>();

	public const int PacketFactoryFieldNumber = 6;

	private static readonly FieldCodec<PacketFactoryConfig> _repeated_packetFactory_codec = FieldCodec.ForMessage<PacketFactoryConfig>(50u, PacketFactoryConfig.Parser);

	private readonly RepeatedField<PacketFactoryConfig> packetFactory_ = new RepeatedField<PacketFactoryConfig>();

	public const int PacketGeneratorFieldNumber = 7;

	private static readonly FieldCodec<PacketGeneratorConfig> _repeated_packetGenerator_codec = FieldCodec.ForMessage<PacketGeneratorConfig>(58u, PacketGeneratorConfig.Parser);

	private readonly RepeatedField<PacketGeneratorConfig> packetGenerator_ = new RepeatedField<PacketGeneratorConfig>();

	public const int NumThreadsFieldNumber = 8;

	private int numThreads_;

	public const int StatusHandlerFieldNumber = 9;

	private static readonly FieldCodec<StatusHandlerConfig> _repeated_statusHandler_codec = FieldCodec.ForMessage<StatusHandlerConfig>(74u, StatusHandlerConfig.Parser);

	private readonly RepeatedField<StatusHandlerConfig> statusHandler_ = new RepeatedField<StatusHandlerConfig>();

	public const int InputStreamFieldNumber = 10;

	private static readonly FieldCodec<string> _repeated_inputStream_codec = FieldCodec.ForString(82u);

	private readonly RepeatedField<string> inputStream_ = new RepeatedField<string>();

	public const int OutputStreamFieldNumber = 15;

	private static readonly FieldCodec<string> _repeated_outputStream_codec = FieldCodec.ForString(122u);

	private readonly RepeatedField<string> outputStream_ = new RepeatedField<string>();

	public const int InputSidePacketFieldNumber = 16;

	private static readonly FieldCodec<string> _repeated_inputSidePacket_codec = FieldCodec.ForString(130u);

	private readonly RepeatedField<string> inputSidePacket_ = new RepeatedField<string>();

	public const int OutputSidePacketFieldNumber = 17;

	private static readonly FieldCodec<string> _repeated_outputSidePacket_codec = FieldCodec.ForString(138u);

	private readonly RepeatedField<string> outputSidePacket_ = new RepeatedField<string>();

	public const int MaxQueueSizeFieldNumber = 11;

	private int maxQueueSize_;

	public const int ReportDeadlockFieldNumber = 21;

	private bool reportDeadlock_;

	public const int InputStreamHandlerFieldNumber = 12;

	private InputStreamHandlerConfig inputStreamHandler_;

	public const int OutputStreamHandlerFieldNumber = 13;

	private OutputStreamHandlerConfig outputStreamHandler_;

	public const int ExecutorFieldNumber = 14;

	private static readonly FieldCodec<ExecutorConfig> _repeated_executor_codec = FieldCodec.ForMessage<ExecutorConfig>(114u, ExecutorConfig.Parser);

	private readonly RepeatedField<ExecutorConfig> executor_ = new RepeatedField<ExecutorConfig>();

	public const int ProfilerConfigFieldNumber = 18;

	private ProfilerConfig profilerConfig_;

	public const int PackageFieldNumber = 19;

	private string package_ = "";

	public const int TypeFieldNumber = 20;

	private string type_ = "";

	public const int OptionsFieldNumber = 1001;

	private MediaPipeOptions options_;

	public const int GraphOptionsFieldNumber = 1002;

	private static readonly FieldCodec<Any> _repeated_graphOptions_codec = FieldCodec.ForMessage<Any>(8018u, Any.Parser);

	private readonly RepeatedField<Any> graphOptions_ = new RepeatedField<Any>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CalculatorGraphConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.Node> Node => node_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PacketFactoryConfig> PacketFactory => packetFactory_;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PacketGeneratorConfig> PacketGenerator => packetGenerator_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumThreads
	{
		get
		{
			return numThreads_;
		}
		set
		{
			numThreads_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<StatusHandlerConfig> StatusHandler => statusHandler_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> InputStream => inputStream_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> OutputStream => outputStream_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> InputSidePacket => inputSidePacket_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> OutputSidePacket => outputSidePacket_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxQueueSize
	{
		get
		{
			return maxQueueSize_;
		}
		set
		{
			maxQueueSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReportDeadlock
	{
		get
		{
			return reportDeadlock_;
		}
		set
		{
			reportDeadlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InputStreamHandlerConfig InputStreamHandler
	{
		get
		{
			return inputStreamHandler_;
		}
		set
		{
			inputStreamHandler_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OutputStreamHandlerConfig OutputStreamHandler
	{
		get
		{
			return outputStreamHandler_;
		}
		set
		{
			outputStreamHandler_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ExecutorConfig> Executor => executor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ProfilerConfig ProfilerConfig
	{
		get
		{
			return profilerConfig_;
		}
		set
		{
			profilerConfig_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Package
	{
		get
		{
			return package_;
		}
		set
		{
			package_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MediaPipeOptions Options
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
	public RepeatedField<Any> GraphOptions => graphOptions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorGraphConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorGraphConfig(CalculatorGraphConfig other)
		: this()
	{
		node_ = other.node_.Clone();
		packetFactory_ = other.packetFactory_.Clone();
		packetGenerator_ = other.packetGenerator_.Clone();
		numThreads_ = other.numThreads_;
		statusHandler_ = other.statusHandler_.Clone();
		inputStream_ = other.inputStream_.Clone();
		outputStream_ = other.outputStream_.Clone();
		inputSidePacket_ = other.inputSidePacket_.Clone();
		outputSidePacket_ = other.outputSidePacket_.Clone();
		maxQueueSize_ = other.maxQueueSize_;
		reportDeadlock_ = other.reportDeadlock_;
		inputStreamHandler_ = ((other.inputStreamHandler_ != null) ? other.inputStreamHandler_.Clone() : null);
		outputStreamHandler_ = ((other.outputStreamHandler_ != null) ? other.outputStreamHandler_.Clone() : null);
		executor_ = other.executor_.Clone();
		profilerConfig_ = ((other.profilerConfig_ != null) ? other.profilerConfig_.Clone() : null);
		package_ = other.package_;
		type_ = other.type_;
		options_ = ((other.options_ != null) ? other.options_.Clone() : null);
		graphOptions_ = other.graphOptions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CalculatorGraphConfig Clone()
	{
		return new CalculatorGraphConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CalculatorGraphConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CalculatorGraphConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!node_.Equals(other.node_))
		{
			return false;
		}
		if (!packetFactory_.Equals(other.packetFactory_))
		{
			return false;
		}
		if (!packetGenerator_.Equals(other.packetGenerator_))
		{
			return false;
		}
		if (NumThreads != other.NumThreads)
		{
			return false;
		}
		if (!statusHandler_.Equals(other.statusHandler_))
		{
			return false;
		}
		if (!inputStream_.Equals(other.inputStream_))
		{
			return false;
		}
		if (!outputStream_.Equals(other.outputStream_))
		{
			return false;
		}
		if (!inputSidePacket_.Equals(other.inputSidePacket_))
		{
			return false;
		}
		if (!outputSidePacket_.Equals(other.outputSidePacket_))
		{
			return false;
		}
		if (MaxQueueSize != other.MaxQueueSize)
		{
			return false;
		}
		if (ReportDeadlock != other.ReportDeadlock)
		{
			return false;
		}
		if (!object.Equals(InputStreamHandler, other.InputStreamHandler))
		{
			return false;
		}
		if (!object.Equals(OutputStreamHandler, other.OutputStreamHandler))
		{
			return false;
		}
		if (!executor_.Equals(other.executor_))
		{
			return false;
		}
		if (!object.Equals(ProfilerConfig, other.ProfilerConfig))
		{
			return false;
		}
		if (Package != other.Package)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!object.Equals(Options, other.Options))
		{
			return false;
		}
		if (!graphOptions_.Equals(other.graphOptions_))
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
		num ^= ((object)node_).GetHashCode();
		num ^= ((object)packetFactory_).GetHashCode();
		num ^= ((object)packetGenerator_).GetHashCode();
		if (NumThreads != 0)
		{
			num ^= NumThreads.GetHashCode();
		}
		num ^= ((object)statusHandler_).GetHashCode();
		num ^= ((object)inputStream_).GetHashCode();
		num ^= ((object)outputStream_).GetHashCode();
		num ^= ((object)inputSidePacket_).GetHashCode();
		num ^= ((object)outputSidePacket_).GetHashCode();
		if (MaxQueueSize != 0)
		{
			num ^= MaxQueueSize.GetHashCode();
		}
		if (ReportDeadlock)
		{
			num ^= ReportDeadlock.GetHashCode();
		}
		if (inputStreamHandler_ != null)
		{
			num ^= InputStreamHandler.GetHashCode();
		}
		if (outputStreamHandler_ != null)
		{
			num ^= OutputStreamHandler.GetHashCode();
		}
		num ^= ((object)executor_).GetHashCode();
		if (profilerConfig_ != null)
		{
			num ^= ProfilerConfig.GetHashCode();
		}
		if (Package.Length != 0)
		{
			num ^= Package.GetHashCode();
		}
		if (Type.Length != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (options_ != null)
		{
			num ^= Options.GetHashCode();
		}
		num ^= ((object)graphOptions_).GetHashCode();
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
		node_.WriteTo(ref output, _repeated_node_codec);
		packetFactory_.WriteTo(ref output, _repeated_packetFactory_codec);
		packetGenerator_.WriteTo(ref output, _repeated_packetGenerator_codec);
		if (NumThreads != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteInt32(NumThreads);
		}
		statusHandler_.WriteTo(ref output, _repeated_statusHandler_codec);
		inputStream_.WriteTo(ref output, _repeated_inputStream_codec);
		if (MaxQueueSize != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt32(MaxQueueSize);
		}
		if (inputStreamHandler_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)98);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)InputStreamHandler);
		}
		if (outputStreamHandler_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)106);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)OutputStreamHandler);
		}
		executor_.WriteTo(ref output, _repeated_executor_codec);
		outputStream_.WriteTo(ref output, _repeated_outputStream_codec);
		inputSidePacket_.WriteTo(ref output, _repeated_inputSidePacket_codec);
		outputSidePacket_.WriteTo(ref output, _repeated_outputSidePacket_codec);
		if (profilerConfig_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)146, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ProfilerConfig);
		}
		if (Package.Length != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)154, (byte)1);
			((WriteContext)(ref output)).WriteString(Package);
		}
		if (Type.Length != 0)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)162, (byte)1);
			((WriteContext)(ref output)).WriteString(Type);
		}
		if (ReportDeadlock)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)168, (byte)1);
			((WriteContext)(ref output)).WriteBool(ReportDeadlock);
		}
		if (options_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)202, (byte)62);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Options);
		}
		graphOptions_.WriteTo(ref output, _repeated_graphOptions_codec);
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
		num += node_.CalculateSize(_repeated_node_codec);
		num += packetFactory_.CalculateSize(_repeated_packetFactory_codec);
		num += packetGenerator_.CalculateSize(_repeated_packetGenerator_codec);
		if (NumThreads != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumThreads);
		}
		num += statusHandler_.CalculateSize(_repeated_statusHandler_codec);
		num += inputStream_.CalculateSize(_repeated_inputStream_codec);
		num += outputStream_.CalculateSize(_repeated_outputStream_codec);
		num += inputSidePacket_.CalculateSize(_repeated_inputSidePacket_codec);
		num += outputSidePacket_.CalculateSize(_repeated_outputSidePacket_codec);
		if (MaxQueueSize != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxQueueSize);
		}
		if (ReportDeadlock)
		{
			num += 3;
		}
		if (inputStreamHandler_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InputStreamHandler);
		}
		if (outputStreamHandler_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OutputStreamHandler);
		}
		num += executor_.CalculateSize(_repeated_executor_codec);
		if (profilerConfig_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ProfilerConfig);
		}
		if (Package.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Package);
		}
		if (Type.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Type);
		}
		if (options_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Options);
		}
		num += graphOptions_.CalculateSize(_repeated_graphOptions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CalculatorGraphConfig other)
	{
		if (other == null)
		{
			return;
		}
		node_.Add((IEnumerable<Types.Node>)other.node_);
		packetFactory_.Add((IEnumerable<PacketFactoryConfig>)other.packetFactory_);
		packetGenerator_.Add((IEnumerable<PacketGeneratorConfig>)other.packetGenerator_);
		if (other.NumThreads != 0)
		{
			NumThreads = other.NumThreads;
		}
		statusHandler_.Add((IEnumerable<StatusHandlerConfig>)other.statusHandler_);
		inputStream_.Add((IEnumerable<string>)other.inputStream_);
		outputStream_.Add((IEnumerable<string>)other.outputStream_);
		inputSidePacket_.Add((IEnumerable<string>)other.inputSidePacket_);
		outputSidePacket_.Add((IEnumerable<string>)other.outputSidePacket_);
		if (other.MaxQueueSize != 0)
		{
			MaxQueueSize = other.MaxQueueSize;
		}
		if (other.ReportDeadlock)
		{
			ReportDeadlock = other.ReportDeadlock;
		}
		if (other.inputStreamHandler_ != null)
		{
			if (inputStreamHandler_ == null)
			{
				InputStreamHandler = new InputStreamHandlerConfig();
			}
			InputStreamHandler.MergeFrom(other.InputStreamHandler);
		}
		if (other.outputStreamHandler_ != null)
		{
			if (outputStreamHandler_ == null)
			{
				OutputStreamHandler = new OutputStreamHandlerConfig();
			}
			OutputStreamHandler.MergeFrom(other.OutputStreamHandler);
		}
		executor_.Add((IEnumerable<ExecutorConfig>)other.executor_);
		if (other.profilerConfig_ != null)
		{
			if (profilerConfig_ == null)
			{
				ProfilerConfig = new ProfilerConfig();
			}
			ProfilerConfig.MergeFrom(other.ProfilerConfig);
		}
		if (other.Package.Length != 0)
		{
			Package = other.Package;
		}
		if (other.Type.Length != 0)
		{
			Type = other.Type;
		}
		if (other.options_ != null)
		{
			if (options_ == null)
			{
				Options = new MediaPipeOptions();
			}
			Options.MergeFrom(other.Options);
		}
		graphOptions_.Add((IEnumerable<Any>)other.graphOptions_);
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
				node_.AddEntriesFrom(ref input, _repeated_node_codec);
				break;
			case 50u:
				packetFactory_.AddEntriesFrom(ref input, _repeated_packetFactory_codec);
				break;
			case 58u:
				packetGenerator_.AddEntriesFrom(ref input, _repeated_packetGenerator_codec);
				break;
			case 64u:
				NumThreads = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 74u:
				statusHandler_.AddEntriesFrom(ref input, _repeated_statusHandler_codec);
				break;
			case 82u:
				inputStream_.AddEntriesFrom(ref input, _repeated_inputStream_codec);
				break;
			case 88u:
				MaxQueueSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 98u:
				if (inputStreamHandler_ == null)
				{
					InputStreamHandler = new InputStreamHandlerConfig();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)InputStreamHandler);
				break;
			case 106u:
				if (outputStreamHandler_ == null)
				{
					OutputStreamHandler = new OutputStreamHandlerConfig();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)OutputStreamHandler);
				break;
			case 114u:
				executor_.AddEntriesFrom(ref input, _repeated_executor_codec);
				break;
			case 122u:
				outputStream_.AddEntriesFrom(ref input, _repeated_outputStream_codec);
				break;
			case 130u:
				inputSidePacket_.AddEntriesFrom(ref input, _repeated_inputSidePacket_codec);
				break;
			case 138u:
				outputSidePacket_.AddEntriesFrom(ref input, _repeated_outputSidePacket_codec);
				break;
			case 146u:
				if (profilerConfig_ == null)
				{
					ProfilerConfig = new ProfilerConfig();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ProfilerConfig);
				break;
			case 154u:
				Package = ((ParseContext)(ref input)).ReadString();
				break;
			case 162u:
				Type = ((ParseContext)(ref input)).ReadString();
				break;
			case 168u:
				ReportDeadlock = ((ParseContext)(ref input)).ReadBool();
				break;
			case 8010u:
				if (options_ == null)
				{
					Options = new MediaPipeOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Options);
				break;
			case 8018u:
				graphOptions_.AddEntriesFrom(ref input, _repeated_graphOptions_codec);
				break;
			}
		}
	}
}
