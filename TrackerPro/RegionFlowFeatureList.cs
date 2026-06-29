using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RegionFlowFeatureList : IMessage<RegionFlowFeatureList>, IMessage, IEquatable<RegionFlowFeatureList>, IDeepCloneable<RegionFlowFeatureList>, IBufferMessage
{
	private static readonly MessageParser<RegionFlowFeatureList> _parser = new MessageParser<RegionFlowFeatureList>((Func<RegionFlowFeatureList>)(() => new RegionFlowFeatureList()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FeatureFieldNumber = 1;

	private static readonly FieldCodec<RegionFlowFeature> _repeated_feature_codec = FieldCodec.ForMessage<RegionFlowFeature>(10u, RegionFlowFeature.Parser);

	private readonly RepeatedField<RegionFlowFeature> feature_ = new RepeatedField<RegionFlowFeature>();

	public const int FrameWidthFieldNumber = 2;

	private static readonly int FrameWidthDefaultValue = 0;

	private int frameWidth_;

	public const int FrameHeightFieldNumber = 3;

	private static readonly int FrameHeightDefaultValue = 0;

	private int frameHeight_;

	public const int UnstableFieldNumber = 4;

	private static readonly bool UnstableDefaultValue = false;

	private bool unstable_;

	public const int DistanceFromBorderFieldNumber = 5;

	private static readonly int DistanceFromBorderDefaultValue = 0;

	private int distanceFromBorder_;

	public const int BlurScoreFieldNumber = 6;

	private static readonly float BlurScoreDefaultValue = 0f;

	private float blurScore_;

	public const int LongTracksFieldNumber = 7;

	private static readonly bool LongTracksDefaultValue = false;

	private bool longTracks_;

	public const int FracLongFeaturesRejectedFieldNumber = 8;

	private static readonly float FracLongFeaturesRejectedDefaultValue = 0f;

	private float fracLongFeaturesRejected_;

	public const int VisualConsistencyFieldNumber = 9;

	private static readonly float VisualConsistencyDefaultValue = -1f;

	private float visualConsistency_;

	public const int TimestampUsecFieldNumber = 10;

	private static readonly long TimestampUsecDefaultValue = 0L;

	private long timestampUsec_;

	public const int MatchFrameFieldNumber = 11;

	private static readonly int MatchFrameDefaultValue = 0;

	private int matchFrame_;

	public const int IsDuplicatedFieldNumber = 12;

	private static readonly bool IsDuplicatedDefaultValue = false;

	private bool isDuplicated_;

	public const int ActivelyDiscardedTrackedIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_activelyDiscardedTrackedIds_codec = FieldCodec.ForInt32(104u);

	private readonly RepeatedField<int> activelyDiscardedTrackedIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RegionFlowFeatureList> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RegionFlowReflection.Descriptor.MessageTypes[5];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RegionFlowFeature> Feature => feature_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return frameWidth_;
			}
			return FrameWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			frameWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return frameHeight_;
			}
			return FrameHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			frameHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Unstable
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return unstable_;
			}
			return UnstableDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			unstable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnstable => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DistanceFromBorder
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return distanceFromBorder_;
			}
			return DistanceFromBorderDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			distanceFromBorder_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDistanceFromBorder => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BlurScore
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return blurScore_;
			}
			return BlurScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			blurScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBlurScore => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LongTracks
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return longTracks_;
			}
			return LongTracksDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			longTracks_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLongTracks => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FracLongFeaturesRejected
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return fracLongFeaturesRejected_;
			}
			return FracLongFeaturesRejectedDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			fracLongFeaturesRejected_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFracLongFeaturesRejected => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VisualConsistency
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return visualConsistency_;
			}
			return VisualConsistencyDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			visualConsistency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisualConsistency => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimestampUsec
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return timestampUsec_;
			}
			return TimestampUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			timestampUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimestampUsec => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MatchFrame
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return matchFrame_;
			}
			return MatchFrameDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			matchFrame_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMatchFrame => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDuplicated
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return isDuplicated_;
			}
			return IsDuplicatedDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			isDuplicated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsDuplicated => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ActivelyDiscardedTrackedIds => activelyDiscardedTrackedIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFeatureList()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFeatureList(RegionFlowFeatureList other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		feature_ = other.feature_.Clone();
		frameWidth_ = other.frameWidth_;
		frameHeight_ = other.frameHeight_;
		unstable_ = other.unstable_;
		distanceFromBorder_ = other.distanceFromBorder_;
		blurScore_ = other.blurScore_;
		longTracks_ = other.longTracks_;
		fracLongFeaturesRejected_ = other.fracLongFeaturesRejected_;
		visualConsistency_ = other.visualConsistency_;
		timestampUsec_ = other.timestampUsec_;
		matchFrame_ = other.matchFrame_;
		isDuplicated_ = other.isDuplicated_;
		activelyDiscardedTrackedIds_ = other.activelyDiscardedTrackedIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFeatureList Clone()
	{
		return new RegionFlowFeatureList(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnstable()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDistanceFromBorder()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBlurScore()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLongTracks()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFracLongFeaturesRejected()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisualConsistency()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimestampUsec()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMatchFrame()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsDuplicated()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RegionFlowFeatureList);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RegionFlowFeatureList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!feature_.Equals(other.feature_))
		{
			return false;
		}
		if (FrameWidth != other.FrameWidth)
		{
			return false;
		}
		if (FrameHeight != other.FrameHeight)
		{
			return false;
		}
		if (Unstable != other.Unstable)
		{
			return false;
		}
		if (DistanceFromBorder != other.DistanceFromBorder)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BlurScore, other.BlurScore))
		{
			return false;
		}
		if (LongTracks != other.LongTracks)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracLongFeaturesRejected, other.FracLongFeaturesRejected))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VisualConsistency, other.VisualConsistency))
		{
			return false;
		}
		if (TimestampUsec != other.TimestampUsec)
		{
			return false;
		}
		if (MatchFrame != other.MatchFrame)
		{
			return false;
		}
		if (IsDuplicated != other.IsDuplicated)
		{
			return false;
		}
		if (!activelyDiscardedTrackedIds_.Equals(other.activelyDiscardedTrackedIds_))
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
		num ^= ((object)feature_).GetHashCode();
		if (HasFrameWidth)
		{
			num ^= FrameWidth.GetHashCode();
		}
		if (HasFrameHeight)
		{
			num ^= FrameHeight.GetHashCode();
		}
		if (HasUnstable)
		{
			num ^= Unstable.GetHashCode();
		}
		if (HasDistanceFromBorder)
		{
			num ^= DistanceFromBorder.GetHashCode();
		}
		if (HasBlurScore)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BlurScore);
		}
		if (HasLongTracks)
		{
			num ^= LongTracks.GetHashCode();
		}
		if (HasFracLongFeaturesRejected)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracLongFeaturesRejected);
		}
		if (HasVisualConsistency)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VisualConsistency);
		}
		if (HasTimestampUsec)
		{
			num ^= TimestampUsec.GetHashCode();
		}
		if (HasMatchFrame)
		{
			num ^= MatchFrame.GetHashCode();
		}
		if (HasIsDuplicated)
		{
			num ^= IsDuplicated.GetHashCode();
		}
		num ^= ((object)activelyDiscardedTrackedIds_).GetHashCode();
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
		feature_.WriteTo(ref output, _repeated_feature_codec);
		if (HasFrameWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(FrameWidth);
		}
		if (HasFrameHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(FrameHeight);
		}
		if (HasUnstable)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(Unstable);
		}
		if (HasDistanceFromBorder)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(DistanceFromBorder);
		}
		if (HasBlurScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(BlurScore);
		}
		if (HasLongTracks)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteBool(LongTracks);
		}
		if (HasFracLongFeaturesRejected)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(FracLongFeaturesRejected);
		}
		if (HasVisualConsistency)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(VisualConsistency);
		}
		if (HasTimestampUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteInt64(TimestampUsec);
		}
		if (HasMatchFrame)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt32(MatchFrame);
		}
		if (HasIsDuplicated)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteBool(IsDuplicated);
		}
		activelyDiscardedTrackedIds_.WriteTo(ref output, _repeated_activelyDiscardedTrackedIds_codec);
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
		num += feature_.CalculateSize(_repeated_feature_codec);
		if (HasFrameWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameWidth);
		}
		if (HasFrameHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameHeight);
		}
		if (HasUnstable)
		{
			num += 2;
		}
		if (HasDistanceFromBorder)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DistanceFromBorder);
		}
		if (HasBlurScore)
		{
			num += 5;
		}
		if (HasLongTracks)
		{
			num += 2;
		}
		if (HasFracLongFeaturesRejected)
		{
			num += 5;
		}
		if (HasVisualConsistency)
		{
			num += 5;
		}
		if (HasTimestampUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimestampUsec);
		}
		if (HasMatchFrame)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchFrame);
		}
		if (HasIsDuplicated)
		{
			num += 2;
		}
		num += activelyDiscardedTrackedIds_.CalculateSize(_repeated_activelyDiscardedTrackedIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RegionFlowFeatureList other)
	{
		if (other != null)
		{
			feature_.Add((IEnumerable<RegionFlowFeature>)other.feature_);
			if (other.HasFrameWidth)
			{
				FrameWidth = other.FrameWidth;
			}
			if (other.HasFrameHeight)
			{
				FrameHeight = other.FrameHeight;
			}
			if (other.HasUnstable)
			{
				Unstable = other.Unstable;
			}
			if (other.HasDistanceFromBorder)
			{
				DistanceFromBorder = other.DistanceFromBorder;
			}
			if (other.HasBlurScore)
			{
				BlurScore = other.BlurScore;
			}
			if (other.HasLongTracks)
			{
				LongTracks = other.LongTracks;
			}
			if (other.HasFracLongFeaturesRejected)
			{
				FracLongFeaturesRejected = other.FracLongFeaturesRejected;
			}
			if (other.HasVisualConsistency)
			{
				VisualConsistency = other.VisualConsistency;
			}
			if (other.HasTimestampUsec)
			{
				TimestampUsec = other.TimestampUsec;
			}
			if (other.HasMatchFrame)
			{
				MatchFrame = other.MatchFrame;
			}
			if (other.HasIsDuplicated)
			{
				IsDuplicated = other.IsDuplicated;
			}
			activelyDiscardedTrackedIds_.Add((IEnumerable<int>)other.activelyDiscardedTrackedIds_);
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
				feature_.AddEntriesFrom(ref input, _repeated_feature_codec);
				break;
			case 16u:
				FrameWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				FrameHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				Unstable = ((ParseContext)(ref input)).ReadBool();
				break;
			case 40u:
				DistanceFromBorder = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 53u:
				BlurScore = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 56u:
				LongTracks = ((ParseContext)(ref input)).ReadBool();
				break;
			case 69u:
				FracLongFeaturesRejected = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 77u:
				VisualConsistency = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 80u:
				TimestampUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 88u:
				MatchFrame = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 96u:
				IsDuplicated = ((ParseContext)(ref input)).ReadBool();
				break;
			case 104u:
			case 106u:
				activelyDiscardedTrackedIds_.AddEntriesFrom(ref input, _repeated_activelyDiscardedTrackedIds_codec);
				break;
			}
		}
	}
}
