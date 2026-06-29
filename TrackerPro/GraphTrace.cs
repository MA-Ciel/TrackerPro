using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class GraphTrace : IMessage<GraphTrace>, IMessage, IEquatable<GraphTrace>, IDeepCloneable<GraphTrace>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum EventType
		{
			[OriginalName("UNKNOWN")]
			Unknown,
			[OriginalName("OPEN")]
			Open,
			[OriginalName("PROCESS")]
			Process,
			[OriginalName("CLOSE")]
			Close,
			[OriginalName("NOT_READY")]
			NotReady,
			[OriginalName("READY_FOR_PROCESS")]
			ReadyForProcess,
			[OriginalName("READY_FOR_CLOSE")]
			ReadyForClose,
			[OriginalName("THROTTLED")]
			Throttled,
			[OriginalName("UNTHROTTLED")]
			Unthrottled,
			[OriginalName("CPU_TASK_USER")]
			CpuTaskUser,
			[OriginalName("CPU_TASK_SYSTEM")]
			CpuTaskSystem,
			[OriginalName("GPU_TASK")]
			GpuTask,
			[OriginalName("DSP_TASK")]
			DspTask,
			[OriginalName("TPU_TASK")]
			TpuTask,
			[OriginalName("GPU_CALIBRATION")]
			GpuCalibration,
			[OriginalName("PACKET_QUEUED")]
			PacketQueued,
			[OriginalName("GPU_TASK_INVOKE")]
			GpuTaskInvoke,
			[OriginalName("TPU_TASK_INVOKE")]
			TpuTaskInvoke,
			[OriginalName("CPU_TASK_INVOKE")]
			CpuTaskInvoke,
			[OriginalName("GPU_TASK_INVOKE_ADVANCED")]
			GpuTaskInvokeAdvanced,
			[OriginalName("TPU_TASK_INVOKE_ASYNC")]
			TpuTaskInvokeAsync
		}

		public sealed class StreamTrace : IMessage<StreamTrace>, IMessage, IEquatable<StreamTrace>, IDeepCloneable<StreamTrace>, IBufferMessage
		{
			private static readonly MessageParser<StreamTrace> _parser = new MessageParser<StreamTrace>((Func<StreamTrace>)(() => new StreamTrace()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int StartTimeFieldNumber = 1;

			private static readonly long StartTimeDefaultValue = 0L;

			private long startTime_;

			public const int FinishTimeFieldNumber = 2;

			private static readonly long FinishTimeDefaultValue = 0L;

			private long finishTime_;

			public const int PacketTimestampFieldNumber = 3;

			private static readonly long PacketTimestampDefaultValue = 0L;

			private long packetTimestamp_;

			public const int StreamIdFieldNumber = 4;

			private static readonly int StreamIdDefaultValue = 0;

			private int streamId_;

			public const int PacketIdFieldNumber = 5;

			private static readonly long PacketIdDefaultValue = 0L;

			private long packetId_;

			public const int EventDataFieldNumber = 6;

			private static readonly long EventDataDefaultValue = 0L;

			private long eventData_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<StreamTrace> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => GraphTrace.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long StartTime
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return startTime_;
					}
					return StartTimeDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					startTime_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStartTime => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long FinishTime
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return finishTime_;
					}
					return FinishTimeDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					finishTime_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFinishTime => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long PacketTimestamp
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return packetTimestamp_;
					}
					return PacketTimestampDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					packetTimestamp_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasPacketTimestamp => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int StreamId
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return streamId_;
					}
					return StreamIdDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					streamId_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStreamId => (_hasBits0 & 8) != 0;

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long PacketId
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return packetId_;
					}
					return PacketIdDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					packetId_ = value;
				}
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasPacketId => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long EventData
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return eventData_;
					}
					return EventDataDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					eventData_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEventData => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public StreamTrace()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public StreamTrace(StreamTrace other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				startTime_ = other.startTime_;
				finishTime_ = other.finishTime_;
				packetTimestamp_ = other.packetTimestamp_;
				streamId_ = other.streamId_;
				packetId_ = other.packetId_;
				eventData_ = other.eventData_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public StreamTrace Clone()
			{
				return new StreamTrace(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStartTime()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFinishTime()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearPacketTimestamp()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStreamId()
			{
				_hasBits0 &= -9;
			}

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearPacketId()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEventData()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as StreamTrace);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(StreamTrace other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (StartTime != other.StartTime)
				{
					return false;
				}
				if (FinishTime != other.FinishTime)
				{
					return false;
				}
				if (PacketTimestamp != other.PacketTimestamp)
				{
					return false;
				}
				if (StreamId != other.StreamId)
				{
					return false;
				}
				if (PacketId != other.PacketId)
				{
					return false;
				}
				if (EventData != other.EventData)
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
				if (HasStartTime)
				{
					num ^= StartTime.GetHashCode();
				}
				if (HasFinishTime)
				{
					num ^= FinishTime.GetHashCode();
				}
				if (HasPacketTimestamp)
				{
					num ^= PacketTimestamp.GetHashCode();
				}
				if (HasStreamId)
				{
					num ^= StreamId.GetHashCode();
				}
				if (HasPacketId)
				{
					num ^= PacketId.GetHashCode();
				}
				if (HasEventData)
				{
					num ^= EventData.GetHashCode();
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
				if (HasStartTime)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt64(StartTime);
				}
				if (HasFinishTime)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt64(FinishTime);
				}
				if (HasPacketTimestamp)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt64(PacketTimestamp);
				}
				if (HasStreamId)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteInt32(StreamId);
				}
				if (HasPacketId)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteInt64(PacketId);
				}
				if (HasEventData)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)48);
					((WriteContext)(ref output)).WriteInt64(EventData);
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
				if (HasStartTime)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
				}
				if (HasFinishTime)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(FinishTime);
				}
				if (HasPacketTimestamp)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(PacketTimestamp);
				}
				if (HasStreamId)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(StreamId);
				}
				if (HasPacketId)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(PacketId);
				}
				if (HasEventData)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(EventData);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(StreamTrace other)
			{
				if (other != null)
				{
					if (other.HasStartTime)
					{
						StartTime = other.StartTime;
					}
					if (other.HasFinishTime)
					{
						FinishTime = other.FinishTime;
					}
					if (other.HasPacketTimestamp)
					{
						PacketTimestamp = other.PacketTimestamp;
					}
					if (other.HasStreamId)
					{
						StreamId = other.StreamId;
					}
					if (other.HasPacketId)
					{
						PacketId = other.PacketId;
					}
					if (other.HasEventData)
					{
						EventData = other.EventData;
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
						StartTime = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 16u:
						FinishTime = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 24u:
						PacketTimestamp = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 32u:
						StreamId = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 40u:
						PacketId = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 48u:
						EventData = ((ParseContext)(ref input)).ReadInt64();
						break;
					}
				}
			}
		}

		public sealed class CalculatorTrace : IMessage<CalculatorTrace>, IMessage, IEquatable<CalculatorTrace>, IDeepCloneable<CalculatorTrace>, IBufferMessage
		{
			private static readonly MessageParser<CalculatorTrace> _parser = new MessageParser<CalculatorTrace>((Func<CalculatorTrace>)(() => new CalculatorTrace()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int NodeIdFieldNumber = 1;

			private static readonly int NodeIdDefaultValue = 0;

			private int nodeId_;

			public const int InputTimestampFieldNumber = 2;

			private static readonly long InputTimestampDefaultValue = 0L;

			private long inputTimestamp_;

			public const int EventTypeFieldNumber = 3;

			private static readonly EventType EventTypeDefaultValue = EventType.Unknown;

			private EventType eventType_;

			public const int StartTimeFieldNumber = 4;

			private static readonly long StartTimeDefaultValue = 0L;

			private long startTime_;

			public const int FinishTimeFieldNumber = 5;

			private static readonly long FinishTimeDefaultValue = 0L;

			private long finishTime_;

			public const int InputTraceFieldNumber = 6;

			private static readonly FieldCodec<StreamTrace> _repeated_inputTrace_codec = FieldCodec.ForMessage<StreamTrace>(50u, StreamTrace.Parser);

			private readonly RepeatedField<StreamTrace> inputTrace_ = new RepeatedField<StreamTrace>();

			public const int OutputTraceFieldNumber = 7;

			private static readonly FieldCodec<StreamTrace> _repeated_outputTrace_codec = FieldCodec.ForMessage<StreamTrace>(58u, StreamTrace.Parser);

			private readonly RepeatedField<StreamTrace> outputTrace_ = new RepeatedField<StreamTrace>();

			public const int ThreadIdFieldNumber = 8;

			private static readonly int ThreadIdDefaultValue = 0;

			private int threadId_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CalculatorTrace> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => GraphTrace.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NodeId
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return nodeId_;
					}
					return NodeIdDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					nodeId_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNodeId => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long InputTimestamp
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return inputTimestamp_;
					}
					return InputTimestampDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					inputTimestamp_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasInputTimestamp => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EventType EventType
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return eventType_;
					}
					return EventTypeDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					eventType_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasEventType => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long StartTime
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return startTime_;
					}
					return StartTimeDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					startTime_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStartTime => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long FinishTime
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return finishTime_;
					}
					return FinishTimeDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					finishTime_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFinishTime => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<StreamTrace> InputTrace => inputTrace_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<StreamTrace> OutputTrace => outputTrace_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int ThreadId
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return threadId_;
					}
					return ThreadIdDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					threadId_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasThreadId => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CalculatorTrace()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CalculatorTrace(CalculatorTrace other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				nodeId_ = other.nodeId_;
				inputTimestamp_ = other.inputTimestamp_;
				eventType_ = other.eventType_;
				startTime_ = other.startTime_;
				finishTime_ = other.finishTime_;
				inputTrace_ = other.inputTrace_.Clone();
				outputTrace_ = other.outputTrace_.Clone();
				threadId_ = other.threadId_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CalculatorTrace Clone()
			{
				return new CalculatorTrace(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNodeId()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearInputTimestamp()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearEventType()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStartTime()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFinishTime()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearThreadId()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as CalculatorTrace);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CalculatorTrace other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (NodeId != other.NodeId)
				{
					return false;
				}
				if (InputTimestamp != other.InputTimestamp)
				{
					return false;
				}
				if (EventType != other.EventType)
				{
					return false;
				}
				if (StartTime != other.StartTime)
				{
					return false;
				}
				if (FinishTime != other.FinishTime)
				{
					return false;
				}
				if (!inputTrace_.Equals(other.inputTrace_))
				{
					return false;
				}
				if (!outputTrace_.Equals(other.outputTrace_))
				{
					return false;
				}
				if (ThreadId != other.ThreadId)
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
				if (HasNodeId)
				{
					num ^= NodeId.GetHashCode();
				}
				if (HasInputTimestamp)
				{
					num ^= InputTimestamp.GetHashCode();
				}
				if (HasEventType)
				{
					num ^= EventType.GetHashCode();
				}
				if (HasStartTime)
				{
					num ^= StartTime.GetHashCode();
				}
				if (HasFinishTime)
				{
					num ^= FinishTime.GetHashCode();
				}
				num ^= ((object)inputTrace_).GetHashCode();
				num ^= ((object)outputTrace_).GetHashCode();
				if (HasThreadId)
				{
					num ^= ThreadId.GetHashCode();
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
				if (HasNodeId)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(NodeId);
				}
				if (HasInputTimestamp)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt64(InputTimestamp);
				}
				if (HasEventType)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteEnum((int)EventType);
				}
				if (HasStartTime)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteInt64(StartTime);
				}
				if (HasFinishTime)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteInt64(FinishTime);
				}
				inputTrace_.WriteTo(ref output, _repeated_inputTrace_codec);
				outputTrace_.WriteTo(ref output, _repeated_outputTrace_codec);
				if (HasThreadId)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)64);
					((WriteContext)(ref output)).WriteInt32(ThreadId);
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
				if (HasNodeId)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
				}
				if (HasInputTimestamp)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(InputTimestamp);
				}
				if (HasEventType)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
				}
				if (HasStartTime)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
				}
				if (HasFinishTime)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(FinishTime);
				}
				num += inputTrace_.CalculateSize(_repeated_inputTrace_codec);
				num += outputTrace_.CalculateSize(_repeated_outputTrace_codec);
				if (HasThreadId)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(ThreadId);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CalculatorTrace other)
			{
				if (other != null)
				{
					if (other.HasNodeId)
					{
						NodeId = other.NodeId;
					}
					if (other.HasInputTimestamp)
					{
						InputTimestamp = other.InputTimestamp;
					}
					if (other.HasEventType)
					{
						EventType = other.EventType;
					}
					if (other.HasStartTime)
					{
						StartTime = other.StartTime;
					}
					if (other.HasFinishTime)
					{
						FinishTime = other.FinishTime;
					}
					inputTrace_.Add((IEnumerable<StreamTrace>)other.inputTrace_);
					outputTrace_.Add((IEnumerable<StreamTrace>)other.outputTrace_);
					if (other.HasThreadId)
					{
						ThreadId = other.ThreadId;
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
						NodeId = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						InputTimestamp = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 24u:
						EventType = (EventType)((ParseContext)(ref input)).ReadEnum();
						break;
					case 32u:
						StartTime = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 40u:
						FinishTime = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 50u:
						inputTrace_.AddEntriesFrom(ref input, _repeated_inputTrace_codec);
						break;
					case 58u:
						outputTrace_.AddEntriesFrom(ref input, _repeated_outputTrace_codec);
						break;
					case 64u:
						ThreadId = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<GraphTrace> _parser = new MessageParser<GraphTrace>((Func<GraphTrace>)(() => new GraphTrace()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int BaseTimeFieldNumber = 1;

	private static readonly long BaseTimeDefaultValue = 0L;

	private long baseTime_;

	public const int BaseTimestampFieldNumber = 2;

	private static readonly long BaseTimestampDefaultValue = 0L;

	private long baseTimestamp_;

	public const int CalculatorNameFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_calculatorName_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> calculatorName_ = new RepeatedField<string>();

	public const int StreamNameFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_streamName_codec = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> streamName_ = new RepeatedField<string>();

	public const int CalculatorTraceFieldNumber = 5;

	private static readonly FieldCodec<Types.CalculatorTrace> _repeated_calculatorTrace_codec = FieldCodec.ForMessage<Types.CalculatorTrace>(42u, Types.CalculatorTrace.Parser);

	private readonly RepeatedField<Types.CalculatorTrace> calculatorTrace_ = new RepeatedField<Types.CalculatorTrace>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GraphTrace> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CalculatorProfileReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BaseTime
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return baseTime_;
			}
			return BaseTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			baseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBaseTime => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BaseTimestamp
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return baseTimestamp_;
			}
			return BaseTimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			baseTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBaseTimestamp => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> CalculatorName => calculatorName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> StreamName => streamName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.CalculatorTrace> CalculatorTrace => calculatorTrace_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphTrace()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphTrace(GraphTrace other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		baseTime_ = other.baseTime_;
		baseTimestamp_ = other.baseTimestamp_;
		calculatorName_ = other.calculatorName_.Clone();
		streamName_ = other.streamName_.Clone();
		calculatorTrace_ = other.calculatorTrace_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GraphTrace Clone()
	{
		return new GraphTrace(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBaseTime()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBaseTimestamp()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GraphTrace);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GraphTrace other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BaseTime != other.BaseTime)
		{
			return false;
		}
		if (BaseTimestamp != other.BaseTimestamp)
		{
			return false;
		}
		if (!calculatorName_.Equals(other.calculatorName_))
		{
			return false;
		}
		if (!streamName_.Equals(other.streamName_))
		{
			return false;
		}
		if (!calculatorTrace_.Equals(other.calculatorTrace_))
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
		if (HasBaseTime)
		{
			num ^= BaseTime.GetHashCode();
		}
		if (HasBaseTimestamp)
		{
			num ^= BaseTimestamp.GetHashCode();
		}
		num ^= ((object)calculatorName_).GetHashCode();
		num ^= ((object)streamName_).GetHashCode();
		num ^= ((object)calculatorTrace_).GetHashCode();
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
		if (HasBaseTime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt64(BaseTime);
		}
		if (HasBaseTimestamp)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt64(BaseTimestamp);
		}
		calculatorName_.WriteTo(ref output, _repeated_calculatorName_codec);
		streamName_.WriteTo(ref output, _repeated_streamName_codec);
		calculatorTrace_.WriteTo(ref output, _repeated_calculatorTrace_codec);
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
		if (HasBaseTime)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BaseTime);
		}
		if (HasBaseTimestamp)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BaseTimestamp);
		}
		num += calculatorName_.CalculateSize(_repeated_calculatorName_codec);
		num += streamName_.CalculateSize(_repeated_streamName_codec);
		num += calculatorTrace_.CalculateSize(_repeated_calculatorTrace_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GraphTrace other)
	{
		if (other != null)
		{
			if (other.HasBaseTime)
			{
				BaseTime = other.BaseTime;
			}
			if (other.HasBaseTimestamp)
			{
				BaseTimestamp = other.BaseTimestamp;
			}
			calculatorName_.Add((IEnumerable<string>)other.calculatorName_);
			streamName_.Add((IEnumerable<string>)other.streamName_);
			calculatorTrace_.Add((IEnumerable<Types.CalculatorTrace>)other.calculatorTrace_);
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
				BaseTime = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 16u:
				BaseTimestamp = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 26u:
				calculatorName_.AddEntriesFrom(ref input, _repeated_calculatorName_codec);
				break;
			case 34u:
				streamName_.AddEntriesFrom(ref input, _repeated_streamName_codec);
				break;
			case 42u:
				calculatorTrace_.AddEntriesFrom(ref input, _repeated_calculatorTrace_codec);
				break;
			}
		}
	}
}
