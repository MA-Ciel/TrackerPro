using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FrameSelectionResult : IMessage<FrameSelectionResult>, IMessage, IEquatable<FrameSelectionResult>, IDeepCloneable<FrameSelectionResult>, IBufferMessage
{
	private static readonly MessageParser<FrameSelectionResult> _parser = new MessageParser<FrameSelectionResult>((Func<FrameSelectionResult>)(() => new FrameSelectionResult()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TimestampFieldNumber = 1;

	private static readonly long TimestampDefaultValue = 0L;

	private long timestamp_;

	public const int FrameIdxFieldNumber = 2;

	private static readonly int FrameIdxDefaultValue = 0;

	private int frameIdx_;

	public const int CameraMotionFieldNumber = 3;

	private CameraMotion cameraMotion_;

	public const int FeaturesFieldNumber = 4;

	private RegionFlowFeatureList features_;

	public const int ProcessedFromTimestampFieldNumber = 5;

	private static readonly long ProcessedFromTimestampDefaultValue = -1L;

	private long processedFromTimestamp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FrameSelectionResult> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FrameSelectionReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Timestamp
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return timestamp_;
			}
			return TimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			timestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimestamp => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameIdx
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return frameIdx_;
			}
			return FrameIdxDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			frameIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameIdx => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraMotion CameraMotion
	{
		get
		{
			return cameraMotion_;
		}
		set
		{
			cameraMotion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFeatureList Features
	{
		get
		{
			return features_;
		}
		set
		{
			features_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ProcessedFromTimestamp
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return processedFromTimestamp_;
			}
			return ProcessedFromTimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			processedFromTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProcessedFromTimestamp => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionResult()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionResult(FrameSelectionResult other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		timestamp_ = other.timestamp_;
		frameIdx_ = other.frameIdx_;
		cameraMotion_ = ((other.cameraMotion_ != null) ? other.cameraMotion_.Clone() : null);
		features_ = ((other.features_ != null) ? other.features_.Clone() : null);
		processedFromTimestamp_ = other.processedFromTimestamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionResult Clone()
	{
		return new FrameSelectionResult(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimestamp()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameIdx()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProcessedFromTimestamp()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FrameSelectionResult);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FrameSelectionResult other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Timestamp != other.Timestamp)
		{
			return false;
		}
		if (FrameIdx != other.FrameIdx)
		{
			return false;
		}
		if (!object.Equals(CameraMotion, other.CameraMotion))
		{
			return false;
		}
		if (!object.Equals(Features, other.Features))
		{
			return false;
		}
		if (ProcessedFromTimestamp != other.ProcessedFromTimestamp)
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
		if (HasTimestamp)
		{
			num ^= Timestamp.GetHashCode();
		}
		if (HasFrameIdx)
		{
			num ^= FrameIdx.GetHashCode();
		}
		if (cameraMotion_ != null)
		{
			num ^= CameraMotion.GetHashCode();
		}
		if (features_ != null)
		{
			num ^= Features.GetHashCode();
		}
		if (HasProcessedFromTimestamp)
		{
			num ^= ProcessedFromTimestamp.GetHashCode();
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
		if (HasTimestamp)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt64(Timestamp);
		}
		if (HasFrameIdx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(FrameIdx);
		}
		if (cameraMotion_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)CameraMotion);
		}
		if (features_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Features);
		}
		if (HasProcessedFromTimestamp)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt64(ProcessedFromTimestamp);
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
		if (HasTimestamp)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Timestamp);
		}
		if (HasFrameIdx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameIdx);
		}
		if (cameraMotion_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CameraMotion);
		}
		if (features_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Features);
		}
		if (HasProcessedFromTimestamp)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ProcessedFromTimestamp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FrameSelectionResult other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasTimestamp)
		{
			Timestamp = other.Timestamp;
		}
		if (other.HasFrameIdx)
		{
			FrameIdx = other.FrameIdx;
		}
		if (other.cameraMotion_ != null)
		{
			if (cameraMotion_ == null)
			{
				CameraMotion = new CameraMotion();
			}
			CameraMotion.MergeFrom(other.CameraMotion);
		}
		if (other.features_ != null)
		{
			if (features_ == null)
			{
				Features = new RegionFlowFeatureList();
			}
			Features.MergeFrom(other.Features);
		}
		if (other.HasProcessedFromTimestamp)
		{
			ProcessedFromTimestamp = other.ProcessedFromTimestamp;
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
				Timestamp = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 16u:
				FrameIdx = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 26u:
				if (cameraMotion_ == null)
				{
					CameraMotion = new CameraMotion();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)CameraMotion);
				break;
			case 34u:
				if (features_ == null)
				{
					Features = new RegionFlowFeatureList();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Features);
				break;
			case 40u:
				ProcessedFromTimestamp = ((ParseContext)(ref input)).ReadInt64();
				break;
			}
		}
	}
}
