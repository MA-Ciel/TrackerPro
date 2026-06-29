using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class Detection : IMessage<Detection>, IMessage, IEquatable<Detection>, IDeepCloneable<Detection>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class AssociatedDetection : IMessage<AssociatedDetection>, IMessage, IEquatable<AssociatedDetection>, IDeepCloneable<AssociatedDetection>, IBufferMessage
		{
			private static readonly MessageParser<AssociatedDetection> _parser = new MessageParser<AssociatedDetection>((Func<AssociatedDetection>)(() => new AssociatedDetection()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int IdFieldNumber = 1;

			private static readonly int IdDefaultValue = 0;

			private int id_;

			public const int ConfidenceFieldNumber = 2;

			private static readonly float ConfidenceDefaultValue = 0f;

			private float confidence_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<AssociatedDetection> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => Detection.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Id
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return id_;
					}
					return IdDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					id_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasId => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Confidence
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return confidence_;
					}
					return ConfidenceDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					confidence_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasConfidence => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AssociatedDetection()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AssociatedDetection(AssociatedDetection other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				id_ = other.id_;
				confidence_ = other.confidence_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AssociatedDetection Clone()
			{
				return new AssociatedDetection(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearId()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearConfidence()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as AssociatedDetection);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AssociatedDetection other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Id != other.Id)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Confidence, other.Confidence))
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
				if (HasId)
				{
					num ^= Id.GetHashCode();
				}
				if (HasConfidence)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Confidence);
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
				if (HasId)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(Id);
				}
				if (HasConfidence)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(Confidence);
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
				if (HasId)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Id);
				}
				if (HasConfidence)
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
			public void MergeFrom(AssociatedDetection other)
			{
				if (other != null)
				{
					if (other.HasId)
					{
						Id = other.Id;
					}
					if (other.HasConfidence)
					{
						Confidence = other.Confidence;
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
						Id = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 21u:
						Confidence = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<Detection> _parser = new MessageParser<Detection>((Func<Detection>)(() => new Detection()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LabelFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_label_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> label_ = new RepeatedField<string>();

	public const int LabelIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_labelId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> labelId_ = new RepeatedField<int>();

	public const int ScoreFieldNumber = 3;

	private static readonly FieldCodec<float> _repeated_score_codec = FieldCodec.ForFloat(26u);

	private readonly RepeatedField<float> score_ = new RepeatedField<float>();

	public const int LocationDataFieldNumber = 4;

	private LocationData locationData_;

	public const int FeatureTagFieldNumber = 5;

	private static readonly string FeatureTagDefaultValue = "";

	private string featureTag_;

	public const int TrackIdFieldNumber = 6;

	private static readonly string TrackIdDefaultValue = "";

	private string trackId_;

	public const int DetectionIdFieldNumber = 7;

	private static readonly long DetectionIdDefaultValue = 0L;

	private long detectionId_;

	public const int AssociatedDetectionsFieldNumber = 8;

	private static readonly FieldCodec<Types.AssociatedDetection> _repeated_associatedDetections_codec = FieldCodec.ForMessage<Types.AssociatedDetection>(66u, Types.AssociatedDetection.Parser);

	private readonly RepeatedField<Types.AssociatedDetection> associatedDetections_ = new RepeatedField<Types.AssociatedDetection>();

	public const int DisplayNameFieldNumber = 9;

	private static readonly FieldCodec<string> _repeated_displayName_codec = FieldCodec.ForString(74u);

	private readonly RepeatedField<string> displayName_ = new RepeatedField<string>();

	public const int TimestampUsecFieldNumber = 10;

	private static readonly long TimestampUsecDefaultValue = 0L;

	private long timestampUsec_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Detection> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DetectionReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> Label => label_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LabelId => labelId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> Score => score_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LocationData LocationData
	{
		get
		{
			return locationData_;
		}
		set
		{
			locationData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FeatureTag
	{
		get
		{
			return featureTag_ ?? FeatureTagDefaultValue;
		}
		set
		{
			featureTag_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFeatureTag => featureTag_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TrackId
	{
		get
		{
			return trackId_ ?? TrackIdDefaultValue;
		}
		set
		{
			trackId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackId => trackId_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DetectionId
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return detectionId_;
			}
			return DetectionIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			detectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDetectionId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.AssociatedDetection> AssociatedDetections => associatedDetections_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> DisplayName => displayName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimestampUsec
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return timestampUsec_;
			}
			return TimestampUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			timestampUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimestampUsec => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Detection()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Detection(Detection other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		label_ = other.label_.Clone();
		labelId_ = other.labelId_.Clone();
		score_ = other.score_.Clone();
		locationData_ = ((other.locationData_ != null) ? other.locationData_.Clone() : null);
		featureTag_ = other.featureTag_;
		trackId_ = other.trackId_;
		detectionId_ = other.detectionId_;
		associatedDetections_ = other.associatedDetections_.Clone();
		displayName_ = other.displayName_.Clone();
		timestampUsec_ = other.timestampUsec_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Detection Clone()
	{
		return new Detection(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFeatureTag()
	{
		featureTag_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackId()
	{
		trackId_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDetectionId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimestampUsec()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Detection);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Detection other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!label_.Equals(other.label_))
		{
			return false;
		}
		if (!labelId_.Equals(other.labelId_))
		{
			return false;
		}
		if (!score_.Equals(other.score_))
		{
			return false;
		}
		if (!object.Equals(LocationData, other.LocationData))
		{
			return false;
		}
		if (FeatureTag != other.FeatureTag)
		{
			return false;
		}
		if (TrackId != other.TrackId)
		{
			return false;
		}
		if (DetectionId != other.DetectionId)
		{
			return false;
		}
		if (!associatedDetections_.Equals(other.associatedDetections_))
		{
			return false;
		}
		if (!displayName_.Equals(other.displayName_))
		{
			return false;
		}
		if (TimestampUsec != other.TimestampUsec)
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
		num ^= ((object)label_).GetHashCode();
		num ^= ((object)labelId_).GetHashCode();
		num ^= ((object)score_).GetHashCode();
		if (locationData_ != null)
		{
			num ^= LocationData.GetHashCode();
		}
		if (HasFeatureTag)
		{
			num ^= FeatureTag.GetHashCode();
		}
		if (HasTrackId)
		{
			num ^= TrackId.GetHashCode();
		}
		if (HasDetectionId)
		{
			num ^= DetectionId.GetHashCode();
		}
		num ^= ((object)associatedDetections_).GetHashCode();
		num ^= ((object)displayName_).GetHashCode();
		if (HasTimestampUsec)
		{
			num ^= TimestampUsec.GetHashCode();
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
		label_.WriteTo(ref output, _repeated_label_codec);
		labelId_.WriteTo(ref output, _repeated_labelId_codec);
		score_.WriteTo(ref output, _repeated_score_codec);
		if (locationData_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)LocationData);
		}
		if (HasFeatureTag)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteString(FeatureTag);
		}
		if (HasTrackId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)50);
			((WriteContext)(ref output)).WriteString(TrackId);
		}
		if (HasDetectionId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteInt64(DetectionId);
		}
		associatedDetections_.WriteTo(ref output, _repeated_associatedDetections_codec);
		displayName_.WriteTo(ref output, _repeated_displayName_codec);
		if (HasTimestampUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteInt64(TimestampUsec);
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
		num += label_.CalculateSize(_repeated_label_codec);
		num += labelId_.CalculateSize(_repeated_labelId_codec);
		num += score_.CalculateSize(_repeated_score_codec);
		if (locationData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LocationData);
		}
		if (HasFeatureTag)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FeatureTag);
		}
		if (HasTrackId)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TrackId);
		}
		if (HasDetectionId)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DetectionId);
		}
		num += associatedDetections_.CalculateSize(_repeated_associatedDetections_codec);
		num += displayName_.CalculateSize(_repeated_displayName_codec);
		if (HasTimestampUsec)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TimestampUsec);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Detection other)
	{
		if (other == null)
		{
			return;
		}
		label_.Add((IEnumerable<string>)other.label_);
		labelId_.Add((IEnumerable<int>)other.labelId_);
		score_.Add((IEnumerable<float>)other.score_);
		if (other.locationData_ != null)
		{
			if (locationData_ == null)
			{
				LocationData = new LocationData();
			}
			LocationData.MergeFrom(other.LocationData);
		}
		if (other.HasFeatureTag)
		{
			FeatureTag = other.FeatureTag;
		}
		if (other.HasTrackId)
		{
			TrackId = other.TrackId;
		}
		if (other.HasDetectionId)
		{
			DetectionId = other.DetectionId;
		}
		associatedDetections_.Add((IEnumerable<Types.AssociatedDetection>)other.associatedDetections_);
		displayName_.Add((IEnumerable<string>)other.displayName_);
		if (other.HasTimestampUsec)
		{
			TimestampUsec = other.TimestampUsec;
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
				label_.AddEntriesFrom(ref input, _repeated_label_codec);
				break;
			case 16u:
			case 18u:
				labelId_.AddEntriesFrom(ref input, _repeated_labelId_codec);
				break;
			case 26u:
			case 29u:
				score_.AddEntriesFrom(ref input, _repeated_score_codec);
				break;
			case 34u:
				if (locationData_ == null)
				{
					LocationData = new LocationData();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)LocationData);
				break;
			case 42u:
				FeatureTag = ((ParseContext)(ref input)).ReadString();
				break;
			case 50u:
				TrackId = ((ParseContext)(ref input)).ReadString();
				break;
			case 56u:
				DetectionId = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 66u:
				associatedDetections_.AddEntriesFrom(ref input, _repeated_associatedDetections_codec);
				break;
			case 74u:
				displayName_.AddEntriesFrom(ref input, _repeated_displayName_codec);
				break;
			case 80u:
				TimestampUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			}
		}
	}
}
