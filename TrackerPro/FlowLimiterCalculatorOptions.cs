using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FlowLimiterCalculatorOptions : IMessage<FlowLimiterCalculatorOptions>, IMessage, IEquatable<FlowLimiterCalculatorOptions>, IDeepCloneable<FlowLimiterCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, FlowLimiterCalculatorOptions> Ext = new Extension<CalculatorOptions, FlowLimiterCalculatorOptions>(326963320, FieldCodec.ForMessage<FlowLimiterCalculatorOptions>(2615706562u, Parser));
	}

	private static readonly MessageParser<FlowLimiterCalculatorOptions> _parser = new MessageParser<FlowLimiterCalculatorOptions>((Func<FlowLimiterCalculatorOptions>)(() => new FlowLimiterCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MaxInFlightFieldNumber = 1;

	private static readonly int MaxInFlightDefaultValue = 1;

	private int maxInFlight_;

	public const int MaxInQueueFieldNumber = 2;

	private static readonly int MaxInQueueDefaultValue = 0;

	private int maxInQueue_;

	public const int InFlightTimeoutFieldNumber = 3;

	private static readonly long InFlightTimeoutDefaultValue = 0L;

	private long inFlightTimeout_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FlowLimiterCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowLimiterCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxInFlight
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return maxInFlight_;
			}
			return MaxInFlightDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			maxInFlight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxInFlight => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxInQueue
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return maxInQueue_;
			}
			return MaxInQueueDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			maxInQueue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxInQueue => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long InFlightTimeout
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return inFlightTimeout_;
			}
			return InFlightTimeoutDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			inFlightTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInFlightTimeout => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowLimiterCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowLimiterCalculatorOptions(FlowLimiterCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		maxInFlight_ = other.maxInFlight_;
		maxInQueue_ = other.maxInQueue_;
		inFlightTimeout_ = other.inFlightTimeout_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowLimiterCalculatorOptions Clone()
	{
		return new FlowLimiterCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxInFlight()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxInQueue()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInFlightTimeout()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowLimiterCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowLimiterCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MaxInFlight != other.MaxInFlight)
		{
			return false;
		}
		if (MaxInQueue != other.MaxInQueue)
		{
			return false;
		}
		if (InFlightTimeout != other.InFlightTimeout)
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
		if (HasMaxInFlight)
		{
			num ^= MaxInFlight.GetHashCode();
		}
		if (HasMaxInQueue)
		{
			num ^= MaxInQueue.GetHashCode();
		}
		if (HasInFlightTimeout)
		{
			num ^= InFlightTimeout.GetHashCode();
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
		if (HasMaxInFlight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(MaxInFlight);
		}
		if (HasMaxInQueue)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(MaxInQueue);
		}
		if (HasInFlightTimeout)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt64(InFlightTimeout);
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
		if (HasMaxInFlight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxInFlight);
		}
		if (HasMaxInQueue)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxInQueue);
		}
		if (HasInFlightTimeout)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InFlightTimeout);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowLimiterCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasMaxInFlight)
			{
				MaxInFlight = other.MaxInFlight;
			}
			if (other.HasMaxInQueue)
			{
				MaxInQueue = other.MaxInQueue;
			}
			if (other.HasInFlightTimeout)
			{
				InFlightTimeout = other.InFlightTimeout;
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
				MaxInFlight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				MaxInQueue = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				InFlightTimeout = ((ParseContext)(ref input)).ReadInt64();
				break;
			}
		}
	}
}
