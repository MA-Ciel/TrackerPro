using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class BoxTrackerCalculatorOptions : IMessage<BoxTrackerCalculatorOptions>, IMessage, IEquatable<BoxTrackerCalculatorOptions>, IDeepCloneable<BoxTrackerCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, BoxTrackerCalculatorOptions> Ext = new Extension<CalculatorOptions, BoxTrackerCalculatorOptions>(268767860, FieldCodec.ForMessage<BoxTrackerCalculatorOptions>(2150142882u, Parser));
	}

	private static readonly MessageParser<BoxTrackerCalculatorOptions> _parser = new MessageParser<BoxTrackerCalculatorOptions>((Func<BoxTrackerCalculatorOptions>)(() => new BoxTrackerCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TrackerOptionsFieldNumber = 1;

	private BoxTrackerOptions trackerOptions_;

	public const int InitialPositionFieldNumber = 2;

	private TimedBoxProtoList initialPosition_;

	public const int VisualizeTrackingDataFieldNumber = 3;

	private static readonly bool VisualizeTrackingDataDefaultValue = false;

	private bool visualizeTrackingData_;

	public const int VisualizeStateFieldNumber = 4;

	private static readonly bool VisualizeStateDefaultValue = false;

	private bool visualizeState_;

	public const int VisualizeInternalStateFieldNumber = 5;

	private static readonly bool VisualizeInternalStateDefaultValue = false;

	private bool visualizeInternalState_;

	public const int StreamingTrackDataCacheSizeFieldNumber = 6;

	private static readonly int StreamingTrackDataCacheSizeDefaultValue = 0;

	private int streamingTrackDataCacheSize_;

	public const int StartPosTransitionFramesFieldNumber = 7;

	private static readonly int StartPosTransitionFramesDefaultValue = 0;

	private int startPosTransitionFrames_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BoxTrackerCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BoxTrackerCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxTrackerOptions TrackerOptions
	{
		get
		{
			return trackerOptions_;
		}
		set
		{
			trackerOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimedBoxProtoList InitialPosition
	{
		get
		{
			return initialPosition_;
		}
		set
		{
			initialPosition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool VisualizeTrackingData
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return visualizeTrackingData_;
			}
			return VisualizeTrackingDataDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			visualizeTrackingData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisualizeTrackingData => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool VisualizeState
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return visualizeState_;
			}
			return VisualizeStateDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			visualizeState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisualizeState => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool VisualizeInternalState
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return visualizeInternalState_;
			}
			return VisualizeInternalStateDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			visualizeInternalState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisualizeInternalState => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StreamingTrackDataCacheSize
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return streamingTrackDataCacheSize_;
			}
			return StreamingTrackDataCacheSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			streamingTrackDataCacheSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStreamingTrackDataCacheSize => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartPosTransitionFrames
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return startPosTransitionFrames_;
			}
			return StartPosTransitionFramesDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			startPosTransitionFrames_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStartPosTransitionFrames => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxTrackerCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxTrackerCalculatorOptions(BoxTrackerCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		trackerOptions_ = ((other.trackerOptions_ != null) ? other.trackerOptions_.Clone() : null);
		initialPosition_ = ((other.initialPosition_ != null) ? other.initialPosition_.Clone() : null);
		visualizeTrackingData_ = other.visualizeTrackingData_;
		visualizeState_ = other.visualizeState_;
		visualizeInternalState_ = other.visualizeInternalState_;
		streamingTrackDataCacheSize_ = other.streamingTrackDataCacheSize_;
		startPosTransitionFrames_ = other.startPosTransitionFrames_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxTrackerCalculatorOptions Clone()
	{
		return new BoxTrackerCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisualizeTrackingData()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisualizeState()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisualizeInternalState()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStreamingTrackDataCacheSize()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStartPosTransitionFrames()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoxTrackerCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoxTrackerCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TrackerOptions, other.TrackerOptions))
		{
			return false;
		}
		if (!object.Equals(InitialPosition, other.InitialPosition))
		{
			return false;
		}
		if (VisualizeTrackingData != other.VisualizeTrackingData)
		{
			return false;
		}
		if (VisualizeState != other.VisualizeState)
		{
			return false;
		}
		if (VisualizeInternalState != other.VisualizeInternalState)
		{
			return false;
		}
		if (StreamingTrackDataCacheSize != other.StreamingTrackDataCacheSize)
		{
			return false;
		}
		if (StartPosTransitionFrames != other.StartPosTransitionFrames)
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
		if (trackerOptions_ != null)
		{
			num ^= TrackerOptions.GetHashCode();
		}
		if (initialPosition_ != null)
		{
			num ^= InitialPosition.GetHashCode();
		}
		if (HasVisualizeTrackingData)
		{
			num ^= VisualizeTrackingData.GetHashCode();
		}
		if (HasVisualizeState)
		{
			num ^= VisualizeState.GetHashCode();
		}
		if (HasVisualizeInternalState)
		{
			num ^= VisualizeInternalState.GetHashCode();
		}
		if (HasStreamingTrackDataCacheSize)
		{
			num ^= StreamingTrackDataCacheSize.GetHashCode();
		}
		if (HasStartPosTransitionFrames)
		{
			num ^= StartPosTransitionFrames.GetHashCode();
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
		if (trackerOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)TrackerOptions);
		}
		if (initialPosition_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)InitialPosition);
		}
		if (HasVisualizeTrackingData)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(VisualizeTrackingData);
		}
		if (HasVisualizeState)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(VisualizeState);
		}
		if (HasVisualizeInternalState)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(VisualizeInternalState);
		}
		if (HasStreamingTrackDataCacheSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteInt32(StreamingTrackDataCacheSize);
		}
		if (HasStartPosTransitionFrames)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteInt32(StartPosTransitionFrames);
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
		if (trackerOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrackerOptions);
		}
		if (initialPosition_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InitialPosition);
		}
		if (HasVisualizeTrackingData)
		{
			num += 2;
		}
		if (HasVisualizeState)
		{
			num += 2;
		}
		if (HasVisualizeInternalState)
		{
			num += 2;
		}
		if (HasStreamingTrackDataCacheSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StreamingTrackDataCacheSize);
		}
		if (HasStartPosTransitionFrames)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartPosTransitionFrames);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoxTrackerCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.trackerOptions_ != null)
		{
			if (trackerOptions_ == null)
			{
				TrackerOptions = new BoxTrackerOptions();
			}
			TrackerOptions.MergeFrom(other.TrackerOptions);
		}
		if (other.initialPosition_ != null)
		{
			if (initialPosition_ == null)
			{
				InitialPosition = new TimedBoxProtoList();
			}
			InitialPosition.MergeFrom(other.InitialPosition);
		}
		if (other.HasVisualizeTrackingData)
		{
			VisualizeTrackingData = other.VisualizeTrackingData;
		}
		if (other.HasVisualizeState)
		{
			VisualizeState = other.VisualizeState;
		}
		if (other.HasVisualizeInternalState)
		{
			VisualizeInternalState = other.VisualizeInternalState;
		}
		if (other.HasStreamingTrackDataCacheSize)
		{
			StreamingTrackDataCacheSize = other.StreamingTrackDataCacheSize;
		}
		if (other.HasStartPosTransitionFrames)
		{
			StartPosTransitionFrames = other.StartPosTransitionFrames;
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
				if (trackerOptions_ == null)
				{
					TrackerOptions = new BoxTrackerOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)TrackerOptions);
				break;
			case 18u:
				if (initialPosition_ == null)
				{
					InitialPosition = new TimedBoxProtoList();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)InitialPosition);
				break;
			case 24u:
				VisualizeTrackingData = ((ParseContext)(ref input)).ReadBool();
				break;
			case 32u:
				VisualizeState = ((ParseContext)(ref input)).ReadBool();
				break;
			case 40u:
				VisualizeInternalState = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				StreamingTrackDataCacheSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 56u:
				StartPosTransitionFrames = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
