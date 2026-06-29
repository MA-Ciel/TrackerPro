using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class BoxTrackerOptions : IMessage<BoxTrackerOptions>, IMessage, IEquatable<BoxTrackerOptions>, IDeepCloneable<BoxTrackerOptions>, IBufferMessage
{
	private static readonly MessageParser<BoxTrackerOptions> _parser = new MessageParser<BoxTrackerOptions>((Func<BoxTrackerOptions>)(() => new BoxTrackerOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int CachingChunkSizeMsecFieldNumber = 1;

	private static readonly int CachingChunkSizeMsecDefaultValue = 2500;

	private int cachingChunkSizeMsec_;

	public const int CacheFileFormatFieldNumber = 2;

	private static readonly string CacheFileFormatDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("Y2h1bmtfJTA0ZA=="), 0, 10);

	private string cacheFileFormat_;

	public const int NumTrackingWorkersFieldNumber = 3;

	private static readonly int NumTrackingWorkersDefaultValue = 8;

	private int numTrackingWorkers_;

	public const int ReadChunkTimeoutMsecFieldNumber = 4;

	private static readonly int ReadChunkTimeoutMsecDefaultValue = 60000;

	private int readChunkTimeoutMsec_;

	public const int RecordPathStatesFieldNumber = 5;

	private static readonly bool RecordPathStatesDefaultValue = false;

	private bool recordPathStates_;

	public const int TrackStepOptionsFieldNumber = 6;

	private TrackStepOptions trackStepOptions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BoxTrackerOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BoxTrackerReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CachingChunkSizeMsec
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return cachingChunkSizeMsec_;
			}
			return CachingChunkSizeMsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			cachingChunkSizeMsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCachingChunkSizeMsec => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CacheFileFormat
	{
		get
		{
			return cacheFileFormat_ ?? CacheFileFormatDefaultValue;
		}
		set
		{
			cacheFileFormat_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCacheFileFormat => cacheFileFormat_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumTrackingWorkers
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return numTrackingWorkers_;
			}
			return NumTrackingWorkersDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			numTrackingWorkers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumTrackingWorkers => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReadChunkTimeoutMsec
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return readChunkTimeoutMsec_;
			}
			return ReadChunkTimeoutMsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			readChunkTimeoutMsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReadChunkTimeoutMsec => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RecordPathStates
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return recordPathStates_;
			}
			return RecordPathStatesDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			recordPathStates_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRecordPathStates => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackStepOptions TrackStepOptions
	{
		get
		{
			return trackStepOptions_;
		}
		set
		{
			trackStepOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxTrackerOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxTrackerOptions(BoxTrackerOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		cachingChunkSizeMsec_ = other.cachingChunkSizeMsec_;
		cacheFileFormat_ = other.cacheFileFormat_;
		numTrackingWorkers_ = other.numTrackingWorkers_;
		readChunkTimeoutMsec_ = other.readChunkTimeoutMsec_;
		recordPathStates_ = other.recordPathStates_;
		trackStepOptions_ = ((other.trackStepOptions_ != null) ? other.trackStepOptions_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxTrackerOptions Clone()
	{
		return new BoxTrackerOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCachingChunkSizeMsec()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCacheFileFormat()
	{
		cacheFileFormat_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumTrackingWorkers()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReadChunkTimeoutMsec()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRecordPathStates()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoxTrackerOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoxTrackerOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CachingChunkSizeMsec != other.CachingChunkSizeMsec)
		{
			return false;
		}
		if (CacheFileFormat != other.CacheFileFormat)
		{
			return false;
		}
		if (NumTrackingWorkers != other.NumTrackingWorkers)
		{
			return false;
		}
		if (ReadChunkTimeoutMsec != other.ReadChunkTimeoutMsec)
		{
			return false;
		}
		if (RecordPathStates != other.RecordPathStates)
		{
			return false;
		}
		if (!object.Equals(TrackStepOptions, other.TrackStepOptions))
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
		if (HasCachingChunkSizeMsec)
		{
			num ^= CachingChunkSizeMsec.GetHashCode();
		}
		if (HasCacheFileFormat)
		{
			num ^= CacheFileFormat.GetHashCode();
		}
		if (HasNumTrackingWorkers)
		{
			num ^= NumTrackingWorkers.GetHashCode();
		}
		if (HasReadChunkTimeoutMsec)
		{
			num ^= ReadChunkTimeoutMsec.GetHashCode();
		}
		if (HasRecordPathStates)
		{
			num ^= RecordPathStates.GetHashCode();
		}
		if (trackStepOptions_ != null)
		{
			num ^= TrackStepOptions.GetHashCode();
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
		if (HasCachingChunkSizeMsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(CachingChunkSizeMsec);
		}
		if (HasCacheFileFormat)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteString(CacheFileFormat);
		}
		if (HasNumTrackingWorkers)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(NumTrackingWorkers);
		}
		if (HasReadChunkTimeoutMsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(ReadChunkTimeoutMsec);
		}
		if (HasRecordPathStates)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(RecordPathStates);
		}
		if (trackStepOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)50);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)TrackStepOptions);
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
		if (HasCachingChunkSizeMsec)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CachingChunkSizeMsec);
		}
		if (HasCacheFileFormat)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CacheFileFormat);
		}
		if (HasNumTrackingWorkers)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumTrackingWorkers);
		}
		if (HasReadChunkTimeoutMsec)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReadChunkTimeoutMsec);
		}
		if (HasRecordPathStates)
		{
			num += 2;
		}
		if (trackStepOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrackStepOptions);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoxTrackerOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasCachingChunkSizeMsec)
		{
			CachingChunkSizeMsec = other.CachingChunkSizeMsec;
		}
		if (other.HasCacheFileFormat)
		{
			CacheFileFormat = other.CacheFileFormat;
		}
		if (other.HasNumTrackingWorkers)
		{
			NumTrackingWorkers = other.NumTrackingWorkers;
		}
		if (other.HasReadChunkTimeoutMsec)
		{
			ReadChunkTimeoutMsec = other.ReadChunkTimeoutMsec;
		}
		if (other.HasRecordPathStates)
		{
			RecordPathStates = other.RecordPathStates;
		}
		if (other.trackStepOptions_ != null)
		{
			if (trackStepOptions_ == null)
			{
				TrackStepOptions = new TrackStepOptions();
			}
			TrackStepOptions.MergeFrom(other.TrackStepOptions);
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
			case 8u:
				CachingChunkSizeMsec = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 18u:
				CacheFileFormat = ((ParseContext)(ref input)).ReadString();
				break;
			case 24u:
				NumTrackingWorkers = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				ReadChunkTimeoutMsec = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 40u:
				RecordPathStates = ((ParseContext)(ref input)).ReadBool();
				break;
			case 50u:
				if (trackStepOptions_ == null)
				{
					TrackStepOptions = new TrackStepOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)TrackStepOptions);
				break;
			}
		}
	}
}
