using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MultiStreamTimeSeriesHeader : IMessage<MultiStreamTimeSeriesHeader>, IMessage, IEquatable<MultiStreamTimeSeriesHeader>, IDeepCloneable<MultiStreamTimeSeriesHeader>, IBufferMessage
{
	private static readonly MessageParser<MultiStreamTimeSeriesHeader> _parser = new MessageParser<MultiStreamTimeSeriesHeader>((Func<MultiStreamTimeSeriesHeader>)(() => new MultiStreamTimeSeriesHeader()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TimeSeriesHeaderFieldNumber = 1;

	private TimeSeriesHeader timeSeriesHeader_;

	public const int NumStreamsFieldNumber = 2;

	private static readonly int NumStreamsDefaultValue = 0;

	private int numStreams_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MultiStreamTimeSeriesHeader> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TimeSeriesHeaderReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeSeriesHeader TimeSeriesHeader
	{
		get
		{
			return timeSeriesHeader_;
		}
		set
		{
			timeSeriesHeader_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumStreams
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numStreams_;
			}
			return NumStreamsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numStreams_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumStreams => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MultiStreamTimeSeriesHeader()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MultiStreamTimeSeriesHeader(MultiStreamTimeSeriesHeader other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		timeSeriesHeader_ = ((other.timeSeriesHeader_ != null) ? other.timeSeriesHeader_.Clone() : null);
		numStreams_ = other.numStreams_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MultiStreamTimeSeriesHeader Clone()
	{
		return new MultiStreamTimeSeriesHeader(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumStreams()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MultiStreamTimeSeriesHeader);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MultiStreamTimeSeriesHeader other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TimeSeriesHeader, other.TimeSeriesHeader))
		{
			return false;
		}
		if (NumStreams != other.NumStreams)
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
		if (timeSeriesHeader_ != null)
		{
			num ^= TimeSeriesHeader.GetHashCode();
		}
		if (HasNumStreams)
		{
			num ^= NumStreams.GetHashCode();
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
		if (timeSeriesHeader_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)TimeSeriesHeader);
		}
		if (HasNumStreams)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(NumStreams);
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
		if (timeSeriesHeader_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TimeSeriesHeader);
		}
		if (HasNumStreams)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumStreams);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MultiStreamTimeSeriesHeader other)
	{
		if (other == null)
		{
			return;
		}
		if (other.timeSeriesHeader_ != null)
		{
			if (timeSeriesHeader_ == null)
			{
				TimeSeriesHeader = new TimeSeriesHeader();
			}
			TimeSeriesHeader.MergeFrom(other.TimeSeriesHeader);
		}
		if (other.HasNumStreams)
		{
			NumStreams = other.NumStreams;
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
				if (timeSeriesHeader_ == null)
				{
					TimeSeriesHeader = new TimeSeriesHeader();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)TimeSeriesHeader);
				break;
			case 16u:
				NumStreams = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
