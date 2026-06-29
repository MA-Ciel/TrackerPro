using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackingData : IMessage<TrackingData>, IMessage, IEquatable<TrackingData>, IDeepCloneable<TrackingData>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum FrameFlags
		{
			[OriginalName("FLAG_PROFILE_BASELINE")]
			FlagProfileBaseline = 0,
			[OriginalName("FLAG_PROFILE_HIGH")]
			FlagProfileHigh = 1,
			[OriginalName("FLAG_HIGH_FIDELITY_VECTORS")]
			FlagHighFidelityVectors = 2,
			[OriginalName("FLAG_BACKGROUND_UNSTABLE")]
			FlagBackgroundUnstable = 4,
			[OriginalName("FLAG_DUPLICATED")]
			FlagDuplicated = 8,
			[OriginalName("FLAG_CHUNK_BOUNDARY")]
			FlagChunkBoundary = 0x10
		}

		public sealed class MotionData : IMessage<MotionData>, IMessage, IEquatable<MotionData>, IDeepCloneable<MotionData>, IBufferMessage
		{
			private static readonly MessageParser<MotionData> _parser = new MessageParser<MotionData>((Func<MotionData>)(() => new MotionData()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int NumElementsFieldNumber = 1;

			private static readonly int NumElementsDefaultValue = 0;

			private int numElements_;

			public const int VectorDataFieldNumber = 2;

			private static readonly FieldCodec<float> _repeated_vectorData_codec = FieldCodec.ForFloat(18u);

			private readonly RepeatedField<float> vectorData_ = new RepeatedField<float>();

			public const int TrackIdFieldNumber = 3;

			private static readonly FieldCodec<int> _repeated_trackId_codec = FieldCodec.ForInt32(26u);

			private readonly RepeatedField<int> trackId_ = new RepeatedField<int>();

			public const int RowIndicesFieldNumber = 4;

			private static readonly FieldCodec<int> _repeated_rowIndices_codec = FieldCodec.ForInt32(34u);

			private readonly RepeatedField<int> rowIndices_ = new RepeatedField<int>();

			public const int ColStartsFieldNumber = 5;

			private static readonly FieldCodec<int> _repeated_colStarts_codec = FieldCodec.ForInt32(42u);

			private readonly RepeatedField<int> colStarts_ = new RepeatedField<int>();

			public const int FeatureDescriptorsFieldNumber = 6;

			private static readonly FieldCodec<BinaryFeatureDescriptor> _repeated_featureDescriptors_codec = FieldCodec.ForMessage<BinaryFeatureDescriptor>(50u, BinaryFeatureDescriptor.Parser);

			private readonly RepeatedField<BinaryFeatureDescriptor> featureDescriptors_ = new RepeatedField<BinaryFeatureDescriptor>();

			public const int ActivelyDiscardedTrackedIdsFieldNumber = 7;

			private static readonly FieldCodec<int> _repeated_activelyDiscardedTrackedIds_codec = FieldCodec.ForInt32(56u);

			private readonly RepeatedField<int> activelyDiscardedTrackedIds_ = new RepeatedField<int>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MotionData> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TrackingData.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NumElements
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return numElements_;
					}
					return NumElementsDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					numElements_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumElements => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<float> VectorData => vectorData_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<int> TrackId => trackId_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<int> RowIndices => rowIndices_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<int> ColStarts => colStarts_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<BinaryFeatureDescriptor> FeatureDescriptors => featureDescriptors_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<int> ActivelyDiscardedTrackedIds => activelyDiscardedTrackedIds_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MotionData()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MotionData(MotionData other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				numElements_ = other.numElements_;
				vectorData_ = other.vectorData_.Clone();
				trackId_ = other.trackId_.Clone();
				rowIndices_ = other.rowIndices_.Clone();
				colStarts_ = other.colStarts_.Clone();
				featureDescriptors_ = other.featureDescriptors_.Clone();
				activelyDiscardedTrackedIds_ = other.activelyDiscardedTrackedIds_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MotionData Clone()
			{
				return new MotionData(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumElements()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as MotionData);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MotionData other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (NumElements != other.NumElements)
				{
					return false;
				}
				if (!vectorData_.Equals(other.vectorData_))
				{
					return false;
				}
				if (!trackId_.Equals(other.trackId_))
				{
					return false;
				}
				if (!rowIndices_.Equals(other.rowIndices_))
				{
					return false;
				}
				if (!colStarts_.Equals(other.colStarts_))
				{
					return false;
				}
				if (!featureDescriptors_.Equals(other.featureDescriptors_))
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
				if (HasNumElements)
				{
					num ^= NumElements.GetHashCode();
				}
				num ^= ((object)vectorData_).GetHashCode();
				num ^= ((object)trackId_).GetHashCode();
				num ^= ((object)rowIndices_).GetHashCode();
				num ^= ((object)colStarts_).GetHashCode();
				num ^= ((object)featureDescriptors_).GetHashCode();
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
				if (HasNumElements)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(NumElements);
				}
				vectorData_.WriteTo(ref output, _repeated_vectorData_codec);
				trackId_.WriteTo(ref output, _repeated_trackId_codec);
				rowIndices_.WriteTo(ref output, _repeated_rowIndices_codec);
				colStarts_.WriteTo(ref output, _repeated_colStarts_codec);
				featureDescriptors_.WriteTo(ref output, _repeated_featureDescriptors_codec);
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
				if (HasNumElements)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NumElements);
				}
				num += vectorData_.CalculateSize(_repeated_vectorData_codec);
				num += trackId_.CalculateSize(_repeated_trackId_codec);
				num += rowIndices_.CalculateSize(_repeated_rowIndices_codec);
				num += colStarts_.CalculateSize(_repeated_colStarts_codec);
				num += featureDescriptors_.CalculateSize(_repeated_featureDescriptors_codec);
				num += activelyDiscardedTrackedIds_.CalculateSize(_repeated_activelyDiscardedTrackedIds_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MotionData other)
			{
				if (other != null)
				{
					if (other.HasNumElements)
					{
						NumElements = other.NumElements;
					}
					vectorData_.Add((IEnumerable<float>)other.vectorData_);
					trackId_.Add((IEnumerable<int>)other.trackId_);
					rowIndices_.Add((IEnumerable<int>)other.rowIndices_);
					colStarts_.Add((IEnumerable<int>)other.colStarts_);
					featureDescriptors_.Add((IEnumerable<BinaryFeatureDescriptor>)other.featureDescriptors_);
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
					case 8u:
						NumElements = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 18u:
					case 21u:
						vectorData_.AddEntriesFrom(ref input, _repeated_vectorData_codec);
						break;
					case 24u:
					case 26u:
						trackId_.AddEntriesFrom(ref input, _repeated_trackId_codec);
						break;
					case 32u:
					case 34u:
						rowIndices_.AddEntriesFrom(ref input, _repeated_rowIndices_codec);
						break;
					case 40u:
					case 42u:
						colStarts_.AddEntriesFrom(ref input, _repeated_colStarts_codec);
						break;
					case 50u:
						featureDescriptors_.AddEntriesFrom(ref input, _repeated_featureDescriptors_codec);
						break;
					case 56u:
					case 58u:
						activelyDiscardedTrackedIds_.AddEntriesFrom(ref input, _repeated_activelyDiscardedTrackedIds_codec);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<TrackingData> _parser = new MessageParser<TrackingData>((Func<TrackingData>)(() => new TrackingData()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FrameFlagsFieldNumber = 1;

	private static readonly int FrameFlagsDefaultValue = 0;

	private int frameFlags_;

	public const int DomainWidthFieldNumber = 2;

	private static readonly int DomainWidthDefaultValue = 0;

	private int domainWidth_;

	public const int DomainHeightFieldNumber = 3;

	private static readonly int DomainHeightDefaultValue = 0;

	private int domainHeight_;

	public const int FrameAspectFieldNumber = 6;

	private static readonly float FrameAspectDefaultValue = 1f;

	private float frameAspect_;

	public const int BackgroundModelFieldNumber = 4;

	private Homography backgroundModel_;

	public const int MotionDataFieldNumber = 5;

	private Types.MotionData motionData_;

	public const int GlobalFeatureCountFieldNumber = 7;

	private static readonly uint GlobalFeatureCountDefaultValue = 0u;

	private uint globalFeatureCount_;

	public const int AverageMotionMagnitudeFieldNumber = 8;

	private static readonly float AverageMotionMagnitudeDefaultValue = 0f;

	private float averageMotionMagnitude_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackingData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowPackagerReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameFlags
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return frameFlags_;
			}
			return FrameFlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			frameFlags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameFlags => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DomainWidth
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return domainWidth_;
			}
			return DomainWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			domainWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDomainWidth => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DomainHeight
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return domainHeight_;
			}
			return DomainHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			domainHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDomainHeight => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FrameAspect
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return frameAspect_;
			}
			return FrameAspectDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			frameAspect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameAspect => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Homography BackgroundModel
	{
		get
		{
			return backgroundModel_;
		}
		set
		{
			backgroundModel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MotionData MotionData
	{
		get
		{
			return motionData_;
		}
		set
		{
			motionData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GlobalFeatureCount
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return globalFeatureCount_;
			}
			return GlobalFeatureCountDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			globalFeatureCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGlobalFeatureCount => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AverageMotionMagnitude
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return averageMotionMagnitude_;
			}
			return AverageMotionMagnitudeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			averageMotionMagnitude_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAverageMotionMagnitude => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingData(TrackingData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		frameFlags_ = other.frameFlags_;
		domainWidth_ = other.domainWidth_;
		domainHeight_ = other.domainHeight_;
		frameAspect_ = other.frameAspect_;
		backgroundModel_ = ((other.backgroundModel_ != null) ? other.backgroundModel_.Clone() : null);
		motionData_ = ((other.motionData_ != null) ? other.motionData_.Clone() : null);
		globalFeatureCount_ = other.globalFeatureCount_;
		averageMotionMagnitude_ = other.averageMotionMagnitude_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingData Clone()
	{
		return new TrackingData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameFlags()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDomainWidth()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDomainHeight()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameAspect()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGlobalFeatureCount()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAverageMotionMagnitude()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackingData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackingData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FrameFlags != other.FrameFlags)
		{
			return false;
		}
		if (DomainWidth != other.DomainWidth)
		{
			return false;
		}
		if (DomainHeight != other.DomainHeight)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FrameAspect, other.FrameAspect))
		{
			return false;
		}
		if (!object.Equals(BackgroundModel, other.BackgroundModel))
		{
			return false;
		}
		if (!object.Equals(MotionData, other.MotionData))
		{
			return false;
		}
		if (GlobalFeatureCount != other.GlobalFeatureCount)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AverageMotionMagnitude, other.AverageMotionMagnitude))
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
		if (HasFrameFlags)
		{
			num ^= FrameFlags.GetHashCode();
		}
		if (HasDomainWidth)
		{
			num ^= DomainWidth.GetHashCode();
		}
		if (HasDomainHeight)
		{
			num ^= DomainHeight.GetHashCode();
		}
		if (HasFrameAspect)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FrameAspect);
		}
		if (backgroundModel_ != null)
		{
			num ^= BackgroundModel.GetHashCode();
		}
		if (motionData_ != null)
		{
			num ^= MotionData.GetHashCode();
		}
		if (HasGlobalFeatureCount)
		{
			num ^= GlobalFeatureCount.GetHashCode();
		}
		if (HasAverageMotionMagnitude)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AverageMotionMagnitude);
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
		if (HasFrameFlags)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(FrameFlags);
		}
		if (HasDomainWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(DomainWidth);
		}
		if (HasDomainHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(DomainHeight);
		}
		if (backgroundModel_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)BackgroundModel);
		}
		if (motionData_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MotionData);
		}
		if (HasFrameAspect)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(FrameAspect);
		}
		if (HasGlobalFeatureCount)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteUInt32(GlobalFeatureCount);
		}
		if (HasAverageMotionMagnitude)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(AverageMotionMagnitude);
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
		if (HasFrameFlags)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameFlags);
		}
		if (HasDomainWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DomainWidth);
		}
		if (HasDomainHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DomainHeight);
		}
		if (HasFrameAspect)
		{
			num += 5;
		}
		if (backgroundModel_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BackgroundModel);
		}
		if (motionData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotionData);
		}
		if (HasGlobalFeatureCount)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GlobalFeatureCount);
		}
		if (HasAverageMotionMagnitude)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackingData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasFrameFlags)
		{
			FrameFlags = other.FrameFlags;
		}
		if (other.HasDomainWidth)
		{
			DomainWidth = other.DomainWidth;
		}
		if (other.HasDomainHeight)
		{
			DomainHeight = other.DomainHeight;
		}
		if (other.HasFrameAspect)
		{
			FrameAspect = other.FrameAspect;
		}
		if (other.backgroundModel_ != null)
		{
			if (backgroundModel_ == null)
			{
				BackgroundModel = new Homography();
			}
			BackgroundModel.MergeFrom(other.BackgroundModel);
		}
		if (other.motionData_ != null)
		{
			if (motionData_ == null)
			{
				MotionData = new Types.MotionData();
			}
			MotionData.MergeFrom(other.MotionData);
		}
		if (other.HasGlobalFeatureCount)
		{
			GlobalFeatureCount = other.GlobalFeatureCount;
		}
		if (other.HasAverageMotionMagnitude)
		{
			AverageMotionMagnitude = other.AverageMotionMagnitude;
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
				FrameFlags = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				DomainWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				DomainHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 34u:
				if (backgroundModel_ == null)
				{
					BackgroundModel = new Homography();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)BackgroundModel);
				break;
			case 42u:
				if (motionData_ == null)
				{
					MotionData = new Types.MotionData();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MotionData);
				break;
			case 53u:
				FrameAspect = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 56u:
				GlobalFeatureCount = ((ParseContext)(ref input)).ReadUInt32();
				break;
			case 69u:
				AverageMotionMagnitude = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
