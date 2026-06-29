using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackingOptions : IExtendableMessage<TrackingOptions>, IMessage<TrackingOptions>, IMessage, IEquatable<TrackingOptions>, IDeepCloneable<TrackingOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum FlowDirection
		{
			[OriginalName("FORWARD")]
			Forward = 1,
			[OriginalName("BACKWARD")]
			Backward,
			[OriginalName("CONSECUTIVELY")]
			Consecutively
		}

		public enum TrackingPolicy
		{
			[OriginalName("POLICY_SINGLE_FRAME")]
			PolicySingleFrame = 1,
			[OriginalName("POLICY_MULTI_FRAME")]
			PolicyMultiFrame,
			[OriginalName("POLICY_LONG_TRACKS")]
			PolicyLongTracks
		}

		public enum CornerExtractionMethod
		{
			[OriginalName("EXTRACTION_HARRIS")]
			ExtractionHarris = 1,
			[OriginalName("EXTRACTION_MIN_EIG_VAL")]
			ExtractionMinEigVal,
			[OriginalName("EXTRACTION_FAST")]
			ExtractionFast
		}

		public enum KltTrackerImplementation
		{
			[OriginalName("UNSPECIFIED")]
			Unspecified,
			[OriginalName("KLT_OPENCV")]
			KltOpencv
		}

		public sealed class MinEigValExtractionSettings : IMessage<MinEigValExtractionSettings>, IMessage, IEquatable<MinEigValExtractionSettings>, IDeepCloneable<MinEigValExtractionSettings>, IBufferMessage
		{
			private static readonly MessageParser<MinEigValExtractionSettings> _parser = new MessageParser<MinEigValExtractionSettings>((Func<MinEigValExtractionSettings>)(() => new MinEigValExtractionSettings()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int FeatureQualityLevelFieldNumber = 1;

			private static readonly float FeatureQualityLevelDefaultValue = 0.01f;

			private float featureQualityLevel_;

			public const int AdaptiveLowestQualityLevelFieldNumber = 2;

			private static readonly float AdaptiveLowestQualityLevelDefaultValue = 8E-05f;

			private float adaptiveLowestQualityLevel_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MinEigValExtractionSettings> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TrackingOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FeatureQualityLevel
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return featureQualityLevel_;
					}
					return FeatureQualityLevelDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					featureQualityLevel_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFeatureQualityLevel => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float AdaptiveLowestQualityLevel
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return adaptiveLowestQualityLevel_;
					}
					return AdaptiveLowestQualityLevelDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					adaptiveLowestQualityLevel_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasAdaptiveLowestQualityLevel => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MinEigValExtractionSettings()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MinEigValExtractionSettings(MinEigValExtractionSettings other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				featureQualityLevel_ = other.featureQualityLevel_;
				adaptiveLowestQualityLevel_ = other.adaptiveLowestQualityLevel_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MinEigValExtractionSettings Clone()
			{
				return new MinEigValExtractionSettings(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFeatureQualityLevel()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearAdaptiveLowestQualityLevel()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as MinEigValExtractionSettings);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MinEigValExtractionSettings other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FeatureQualityLevel, other.FeatureQualityLevel))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AdaptiveLowestQualityLevel, other.AdaptiveLowestQualityLevel))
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
				if (HasFeatureQualityLevel)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FeatureQualityLevel);
				}
				if (HasAdaptiveLowestQualityLevel)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AdaptiveLowestQualityLevel);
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
				if (HasFeatureQualityLevel)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(FeatureQualityLevel);
				}
				if (HasAdaptiveLowestQualityLevel)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(AdaptiveLowestQualityLevel);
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
				if (HasFeatureQualityLevel)
				{
					num += 5;
				}
				if (HasAdaptiveLowestQualityLevel)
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
			public void MergeFrom(MinEigValExtractionSettings other)
			{
				if (other != null)
				{
					if (other.HasFeatureQualityLevel)
					{
						FeatureQualityLevel = other.FeatureQualityLevel;
					}
					if (other.HasAdaptiveLowestQualityLevel)
					{
						AdaptiveLowestQualityLevel = other.AdaptiveLowestQualityLevel;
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
					case 13u:
						FeatureQualityLevel = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						AdaptiveLowestQualityLevel = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class HarrisExtractionSettings : IMessage<HarrisExtractionSettings>, IMessage, IEquatable<HarrisExtractionSettings>, IDeepCloneable<HarrisExtractionSettings>, IBufferMessage
		{
			private static readonly MessageParser<HarrisExtractionSettings> _parser = new MessageParser<HarrisExtractionSettings>((Func<HarrisExtractionSettings>)(() => new HarrisExtractionSettings()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int FeatureQualityLevelFieldNumber = 1;

			private static readonly float FeatureQualityLevelDefaultValue = 0.00025f;

			private float featureQualityLevel_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HarrisExtractionSettings> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TrackingOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FeatureQualityLevel
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return featureQualityLevel_;
					}
					return FeatureQualityLevelDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					featureQualityLevel_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFeatureQualityLevel => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HarrisExtractionSettings()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HarrisExtractionSettings(HarrisExtractionSettings other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				featureQualityLevel_ = other.featureQualityLevel_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HarrisExtractionSettings Clone()
			{
				return new HarrisExtractionSettings(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFeatureQualityLevel()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as HarrisExtractionSettings);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HarrisExtractionSettings other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FeatureQualityLevel, other.FeatureQualityLevel))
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
				if (HasFeatureQualityLevel)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FeatureQualityLevel);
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
				if (HasFeatureQualityLevel)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(FeatureQualityLevel);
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
				if (HasFeatureQualityLevel)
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
			public void MergeFrom(HarrisExtractionSettings other)
			{
				if (other != null)
				{
					if (other.HasFeatureQualityLevel)
					{
						FeatureQualityLevel = other.FeatureQualityLevel;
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
					if (num != 13)
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
					}
					else
					{
						FeatureQualityLevel = ((ParseContext)(ref input)).ReadFloat();
					}
				}
			}
		}

		public sealed class FastExtractionSettings : IMessage<FastExtractionSettings>, IMessage, IEquatable<FastExtractionSettings>, IDeepCloneable<FastExtractionSettings>, IBufferMessage
		{
			private static readonly MessageParser<FastExtractionSettings> _parser = new MessageParser<FastExtractionSettings>((Func<FastExtractionSettings>)(() => new FastExtractionSettings()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ThresholdFieldNumber = 1;

			private static readonly int ThresholdDefaultValue = 10;

			private int threshold_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FastExtractionSettings> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TrackingOptions.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Threshold
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return threshold_;
					}
					return ThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					threshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasThreshold => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FastExtractionSettings()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FastExtractionSettings(FastExtractionSettings other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				threshold_ = other.threshold_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FastExtractionSettings Clone()
			{
				return new FastExtractionSettings(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearThreshold()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as FastExtractionSettings);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FastExtractionSettings other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Threshold != other.Threshold)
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
				if (HasThreshold)
				{
					num ^= Threshold.GetHashCode();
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
				if (HasThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(Threshold);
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
				if (HasThreshold)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Threshold);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FastExtractionSettings other)
			{
				if (other != null)
				{
					if (other.HasThreshold)
					{
						Threshold = other.Threshold;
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
					if (num != 8)
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
					}
					else
					{
						Threshold = ((ParseContext)(ref input)).ReadInt32();
					}
				}
			}
		}
	}

	private static readonly MessageParser<TrackingOptions> _parser = new MessageParser<TrackingOptions>((Func<TrackingOptions>)(() => new TrackingOptions()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<TrackingOptions> _extensions;

	private int _hasBits0;

	public const int InternalTrackingDirectionFieldNumber = 19;

	private static readonly Types.FlowDirection InternalTrackingDirectionDefaultValue = Types.FlowDirection.Backward;

	private Types.FlowDirection internalTrackingDirection_;

	public const int OutputFlowDirectionFieldNumber = 20;

	private static readonly Types.FlowDirection OutputFlowDirectionDefaultValue = Types.FlowDirection.Backward;

	private Types.FlowDirection outputFlowDirection_;

	public const int TrackingPolicyFieldNumber = 25;

	private static readonly Types.TrackingPolicy TrackingPolicyDefaultValue = Types.TrackingPolicy.PolicySingleFrame;

	private Types.TrackingPolicy trackingPolicy_;

	public const int MultiFramesToTrackFieldNumber = 1;

	private static readonly int MultiFramesToTrackDefaultValue = 1;

	private int multiFramesToTrack_;

	public const int LongTracksMaxFramesFieldNumber = 26;

	private static readonly int LongTracksMaxFramesDefaultValue = 300;

	private int longTracksMaxFrames_;

	public const int MaxFeaturesFieldNumber = 2;

	private static readonly int MaxFeaturesDefaultValue = 2000;

	private int maxFeatures_;

	public const int CornerExtractionMethodFieldNumber = 27;

	private static readonly Types.CornerExtractionMethod CornerExtractionMethodDefaultValue = Types.CornerExtractionMethod.ExtractionMinEigVal;

	private Types.CornerExtractionMethod cornerExtractionMethod_;

	public const int MinEigValSettingsFieldNumber = 28;

	private Types.MinEigValExtractionSettings minEigValSettings_;

	public const int HarrisSettingsFieldNumber = 29;

	private Types.HarrisExtractionSettings harrisSettings_;

	public const int FastSettingsFieldNumber = 31;

	private Types.FastExtractionSettings fastSettings_;

	public const int TrackingWindowSizeFieldNumber = 4;

	private static readonly int TrackingWindowSizeDefaultValue = 10;

	private int trackingWindowSize_;

	public const int TrackingIterationsFieldNumber = 5;

	private static readonly int TrackingIterationsDefaultValue = 10;

	private int trackingIterations_;

	public const int FractionalTrackingDistanceFieldNumber = 6;

	private static readonly float FractionalTrackingDistanceDefaultValue = 0.15f;

	private float fractionalTrackingDistance_;

	public const int AdaptiveTrackingDistanceFieldNumber = 24;

	private static readonly bool AdaptiveTrackingDistanceDefaultValue = false;

	private bool adaptiveTrackingDistance_;

	public const int MinFeatureDistanceFieldNumber = 7;

	private static readonly float MinFeatureDistanceDefaultValue = 7f;

	private float minFeatureDistance_;

	public const int DistanceDownscaleSqrtFieldNumber = 21;

	private static readonly bool DistanceDownscaleSqrtDefaultValue = true;

	private bool distanceDownscaleSqrt_;

	public const int AdaptiveGoodFeaturesToTrackFieldNumber = 8;

	private static readonly bool AdaptiveGoodFeaturesToTrackDefaultValue = true;

	private bool adaptiveGoodFeaturesToTrack_;

	public const int AdaptiveFeaturesBlockSizeFieldNumber = 9;

	private static readonly float AdaptiveFeaturesBlockSizeDefaultValue = 0.26f;

	private float adaptiveFeaturesBlockSize_;

	public const int AdaptiveFeaturesLevelsFieldNumber = 10;

	private static readonly int AdaptiveFeaturesLevelsDefaultValue = 1;

	private int adaptiveFeaturesLevels_;

	public const int AdaptiveExtractionLevelsFieldNumber = 22;

	private static readonly int AdaptiveExtractionLevelsDefaultValue = 1;

	private int adaptiveExtractionLevels_;

	public const int AdaptiveExtractionLevelsLowestSizeFieldNumber = 23;

	private static readonly int AdaptiveExtractionLevelsLowestSizeDefaultValue = 0;

	private int adaptiveExtractionLevelsLowestSize_;

	public const int SyntheticZeroMotionGridStepFieldNumber = 13;

	private static readonly float SyntheticZeroMotionGridStepDefaultValue = 0.04f;

	private float syntheticZeroMotionGridStep_;

	public const int WideBaselineMatchingFieldNumber = 14;

	private static readonly bool WideBaselineMatchingDefaultValue = false;

	private bool wideBaselineMatching_;

	public const int RatioTestThresholdFieldNumber = 15;

	private static readonly float RatioTestThresholdDefaultValue = 0.8f;

	private float ratioTestThreshold_;

	public const int RefineWideBaselineMatchesFieldNumber = 16;

	private static readonly bool RefineWideBaselineMatchesDefaultValue = false;

	private bool refineWideBaselineMatches_;

	public const int ReuseFeaturesMaxFrameDistanceFieldNumber = 17;

	private static readonly int ReuseFeaturesMaxFrameDistanceDefaultValue = 0;

	private int reuseFeaturesMaxFrameDistance_;

	public const int ReuseFeaturesMinSurvivedFracFieldNumber = 18;

	private static readonly float ReuseFeaturesMinSurvivedFracDefaultValue = 0.7f;

	private float reuseFeaturesMinSurvivedFrac_;

	public const int UseCvTrackingAlgorithmFieldNumber = 30;

	private static readonly bool UseCvTrackingAlgorithmDefaultValue = true;

	private bool useCvTrackingAlgorithm_;

	public const int KltTrackerImplementationFieldNumber = 32;

	private static readonly Types.KltTrackerImplementation KltTrackerImplementationDefaultValue = Types.KltTrackerImplementation.KltOpencv;

	private Types.KltTrackerImplementation kltTrackerImplementation_;

	private ExtensionSet<TrackingOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackingOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RegionFlowComputationReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FlowDirection InternalTrackingDirection
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return internalTrackingDirection_;
			}
			return InternalTrackingDirectionDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			internalTrackingDirection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInternalTrackingDirection => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FlowDirection OutputFlowDirection
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000u) != 0)
			{
				return outputFlowDirection_;
			}
			return OutputFlowDirectionDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			outputFlowDirection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputFlowDirection => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.TrackingPolicy TrackingPolicy
	{
		get
		{
			if (((uint)_hasBits0 & 0x200000u) != 0)
			{
				return trackingPolicy_;
			}
			return TrackingPolicyDefaultValue;
		}
		set
		{
			_hasBits0 |= 2097152;
			trackingPolicy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackingPolicy => (_hasBits0 & 0x200000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MultiFramesToTrack
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return multiFramesToTrack_;
			}
			return MultiFramesToTrackDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			multiFramesToTrack_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMultiFramesToTrack => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LongTracksMaxFrames
	{
		get
		{
			if (((uint)_hasBits0 & 0x400000u) != 0)
			{
				return longTracksMaxFrames_;
			}
			return LongTracksMaxFramesDefaultValue;
		}
		set
		{
			_hasBits0 |= 4194304;
			longTracksMaxFrames_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLongTracksMaxFrames => (_hasBits0 & 0x400000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxFeatures
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return maxFeatures_;
			}
			return MaxFeaturesDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			maxFeatures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxFeatures => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.CornerExtractionMethod CornerExtractionMethod
	{
		get
		{
			if (((uint)_hasBits0 & 0x800000u) != 0)
			{
				return cornerExtractionMethod_;
			}
			return CornerExtractionMethodDefaultValue;
		}
		set
		{
			_hasBits0 |= 8388608;
			cornerExtractionMethod_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCornerExtractionMethod => (_hasBits0 & 0x800000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MinEigValExtractionSettings MinEigValSettings
	{
		get
		{
			return minEigValSettings_;
		}
		set
		{
			minEigValSettings_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.HarrisExtractionSettings HarrisSettings
	{
		get
		{
			return harrisSettings_;
		}
		set
		{
			harrisSettings_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FastExtractionSettings FastSettings
	{
		get
		{
			return fastSettings_;
		}
		set
		{
			fastSettings_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrackingWindowSize
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return trackingWindowSize_;
			}
			return TrackingWindowSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			trackingWindowSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackingWindowSize => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrackingIterations
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return trackingIterations_;
			}
			return TrackingIterationsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			trackingIterations_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackingIterations => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FractionalTrackingDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return fractionalTrackingDistance_;
			}
			return FractionalTrackingDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			fractionalTrackingDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFractionalTrackingDistance => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AdaptiveTrackingDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x100000u) != 0)
			{
				return adaptiveTrackingDistance_;
			}
			return AdaptiveTrackingDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			adaptiveTrackingDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAdaptiveTrackingDistance => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinFeatureDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return minFeatureDistance_;
			}
			return MinFeatureDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			minFeatureDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinFeatureDistance => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DistanceDownscaleSqrt
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000u) != 0)
			{
				return distanceDownscaleSqrt_;
			}
			return DistanceDownscaleSqrtDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			distanceDownscaleSqrt_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDistanceDownscaleSqrt => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AdaptiveGoodFeaturesToTrack
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return adaptiveGoodFeaturesToTrack_;
			}
			return AdaptiveGoodFeaturesToTrackDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			adaptiveGoodFeaturesToTrack_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAdaptiveGoodFeaturesToTrack => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AdaptiveFeaturesBlockSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return adaptiveFeaturesBlockSize_;
			}
			return AdaptiveFeaturesBlockSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			adaptiveFeaturesBlockSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAdaptiveFeaturesBlockSize => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AdaptiveFeaturesLevels
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return adaptiveFeaturesLevels_;
			}
			return AdaptiveFeaturesLevelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			adaptiveFeaturesLevels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAdaptiveFeaturesLevels => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AdaptiveExtractionLevels
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000u) != 0)
			{
				return adaptiveExtractionLevels_;
			}
			return AdaptiveExtractionLevelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			adaptiveExtractionLevels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAdaptiveExtractionLevels => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AdaptiveExtractionLevelsLowestSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000u) != 0)
			{
				return adaptiveExtractionLevelsLowestSize_;
			}
			return AdaptiveExtractionLevelsLowestSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			adaptiveExtractionLevelsLowestSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAdaptiveExtractionLevelsLowestSize => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SyntheticZeroMotionGridStep
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return syntheticZeroMotionGridStep_;
			}
			return SyntheticZeroMotionGridStepDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			syntheticZeroMotionGridStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSyntheticZeroMotionGridStep => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool WideBaselineMatching
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return wideBaselineMatching_;
			}
			return WideBaselineMatchingDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			wideBaselineMatching_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWideBaselineMatching => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RatioTestThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return ratioTestThreshold_;
			}
			return RatioTestThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			ratioTestThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRatioTestThreshold => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RefineWideBaselineMatches
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return refineWideBaselineMatches_;
			}
			return RefineWideBaselineMatchesDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			refineWideBaselineMatches_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRefineWideBaselineMatches => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReuseFeaturesMaxFrameDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return reuseFeaturesMaxFrameDistance_;
			}
			return ReuseFeaturesMaxFrameDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			reuseFeaturesMaxFrameDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReuseFeaturesMaxFrameDistance => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ReuseFeaturesMinSurvivedFrac
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return reuseFeaturesMinSurvivedFrac_;
			}
			return ReuseFeaturesMinSurvivedFracDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			reuseFeaturesMinSurvivedFrac_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReuseFeaturesMinSurvivedFrac => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseCvTrackingAlgorithm
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000000u) != 0)
			{
				return useCvTrackingAlgorithm_;
			}
			return UseCvTrackingAlgorithmDefaultValue;
		}
		set
		{
			_hasBits0 |= 16777216;
			useCvTrackingAlgorithm_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseCvTrackingAlgorithm => (_hasBits0 & 0x1000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.KltTrackerImplementation KltTrackerImplementation
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000000u) != 0)
			{
				return kltTrackerImplementation_;
			}
			return KltTrackerImplementationDefaultValue;
		}
		set
		{
			_hasBits0 |= 33554432;
			kltTrackerImplementation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKltTrackerImplementation => (_hasBits0 & 0x2000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingOptions(TrackingOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		internalTrackingDirection_ = other.internalTrackingDirection_;
		outputFlowDirection_ = other.outputFlowDirection_;
		trackingPolicy_ = other.trackingPolicy_;
		multiFramesToTrack_ = other.multiFramesToTrack_;
		longTracksMaxFrames_ = other.longTracksMaxFrames_;
		maxFeatures_ = other.maxFeatures_;
		cornerExtractionMethod_ = other.cornerExtractionMethod_;
		minEigValSettings_ = ((other.minEigValSettings_ != null) ? other.minEigValSettings_.Clone() : null);
		harrisSettings_ = ((other.harrisSettings_ != null) ? other.harrisSettings_.Clone() : null);
		fastSettings_ = ((other.fastSettings_ != null) ? other.fastSettings_.Clone() : null);
		trackingWindowSize_ = other.trackingWindowSize_;
		trackingIterations_ = other.trackingIterations_;
		fractionalTrackingDistance_ = other.fractionalTrackingDistance_;
		adaptiveTrackingDistance_ = other.adaptiveTrackingDistance_;
		minFeatureDistance_ = other.minFeatureDistance_;
		distanceDownscaleSqrt_ = other.distanceDownscaleSqrt_;
		adaptiveGoodFeaturesToTrack_ = other.adaptiveGoodFeaturesToTrack_;
		adaptiveFeaturesBlockSize_ = other.adaptiveFeaturesBlockSize_;
		adaptiveFeaturesLevels_ = other.adaptiveFeaturesLevels_;
		adaptiveExtractionLevels_ = other.adaptiveExtractionLevels_;
		adaptiveExtractionLevelsLowestSize_ = other.adaptiveExtractionLevelsLowestSize_;
		syntheticZeroMotionGridStep_ = other.syntheticZeroMotionGridStep_;
		wideBaselineMatching_ = other.wideBaselineMatching_;
		ratioTestThreshold_ = other.ratioTestThreshold_;
		refineWideBaselineMatches_ = other.refineWideBaselineMatches_;
		reuseFeaturesMaxFrameDistance_ = other.reuseFeaturesMaxFrameDistance_;
		reuseFeaturesMinSurvivedFrac_ = other.reuseFeaturesMinSurvivedFrac_;
		useCvTrackingAlgorithm_ = other.useCvTrackingAlgorithm_;
		kltTrackerImplementation_ = other.kltTrackerImplementation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<TrackingOptions>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingOptions Clone()
	{
		return new TrackingOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInternalTrackingDirection()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputFlowDirection()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackingPolicy()
	{
		_hasBits0 &= -2097153;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMultiFramesToTrack()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLongTracksMaxFrames()
	{
		_hasBits0 &= -4194305;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxFeatures()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCornerExtractionMethod()
	{
		_hasBits0 &= -8388609;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackingWindowSize()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackingIterations()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFractionalTrackingDistance()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAdaptiveTrackingDistance()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinFeatureDistance()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDistanceDownscaleSqrt()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAdaptiveGoodFeaturesToTrack()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAdaptiveFeaturesBlockSize()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAdaptiveFeaturesLevels()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAdaptiveExtractionLevels()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAdaptiveExtractionLevelsLowestSize()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSyntheticZeroMotionGridStep()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWideBaselineMatching()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRatioTestThreshold()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRefineWideBaselineMatches()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReuseFeaturesMaxFrameDistance()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReuseFeaturesMinSurvivedFrac()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseCvTrackingAlgorithm()
	{
		_hasBits0 &= -16777217;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKltTrackerImplementation()
	{
		_hasBits0 &= -33554433;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackingOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackingOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InternalTrackingDirection != other.InternalTrackingDirection)
		{
			return false;
		}
		if (OutputFlowDirection != other.OutputFlowDirection)
		{
			return false;
		}
		if (TrackingPolicy != other.TrackingPolicy)
		{
			return false;
		}
		if (MultiFramesToTrack != other.MultiFramesToTrack)
		{
			return false;
		}
		if (LongTracksMaxFrames != other.LongTracksMaxFrames)
		{
			return false;
		}
		if (MaxFeatures != other.MaxFeatures)
		{
			return false;
		}
		if (CornerExtractionMethod != other.CornerExtractionMethod)
		{
			return false;
		}
		if (!object.Equals(MinEigValSettings, other.MinEigValSettings))
		{
			return false;
		}
		if (!object.Equals(HarrisSettings, other.HarrisSettings))
		{
			return false;
		}
		if (!object.Equals(FastSettings, other.FastSettings))
		{
			return false;
		}
		if (TrackingWindowSize != other.TrackingWindowSize)
		{
			return false;
		}
		if (TrackingIterations != other.TrackingIterations)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FractionalTrackingDistance, other.FractionalTrackingDistance))
		{
			return false;
		}
		if (AdaptiveTrackingDistance != other.AdaptiveTrackingDistance)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinFeatureDistance, other.MinFeatureDistance))
		{
			return false;
		}
		if (DistanceDownscaleSqrt != other.DistanceDownscaleSqrt)
		{
			return false;
		}
		if (AdaptiveGoodFeaturesToTrack != other.AdaptiveGoodFeaturesToTrack)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AdaptiveFeaturesBlockSize, other.AdaptiveFeaturesBlockSize))
		{
			return false;
		}
		if (AdaptiveFeaturesLevels != other.AdaptiveFeaturesLevels)
		{
			return false;
		}
		if (AdaptiveExtractionLevels != other.AdaptiveExtractionLevels)
		{
			return false;
		}
		if (AdaptiveExtractionLevelsLowestSize != other.AdaptiveExtractionLevelsLowestSize)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SyntheticZeroMotionGridStep, other.SyntheticZeroMotionGridStep))
		{
			return false;
		}
		if (WideBaselineMatching != other.WideBaselineMatching)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RatioTestThreshold, other.RatioTestThreshold))
		{
			return false;
		}
		if (RefineWideBaselineMatches != other.RefineWideBaselineMatches)
		{
			return false;
		}
		if (ReuseFeaturesMaxFrameDistance != other.ReuseFeaturesMaxFrameDistance)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ReuseFeaturesMinSurvivedFrac, other.ReuseFeaturesMinSurvivedFrac))
		{
			return false;
		}
		if (UseCvTrackingAlgorithm != other.UseCvTrackingAlgorithm)
		{
			return false;
		}
		if (KltTrackerImplementation != other.KltTrackerImplementation)
		{
			return false;
		}
		if (!object.Equals(_extensions, other._extensions))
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
		if (HasInternalTrackingDirection)
		{
			num ^= InternalTrackingDirection.GetHashCode();
		}
		if (HasOutputFlowDirection)
		{
			num ^= OutputFlowDirection.GetHashCode();
		}
		if (HasTrackingPolicy)
		{
			num ^= TrackingPolicy.GetHashCode();
		}
		if (HasMultiFramesToTrack)
		{
			num ^= MultiFramesToTrack.GetHashCode();
		}
		if (HasLongTracksMaxFrames)
		{
			num ^= LongTracksMaxFrames.GetHashCode();
		}
		if (HasMaxFeatures)
		{
			num ^= MaxFeatures.GetHashCode();
		}
		if (HasCornerExtractionMethod)
		{
			num ^= CornerExtractionMethod.GetHashCode();
		}
		if (minEigValSettings_ != null)
		{
			num ^= MinEigValSettings.GetHashCode();
		}
		if (harrisSettings_ != null)
		{
			num ^= HarrisSettings.GetHashCode();
		}
		if (fastSettings_ != null)
		{
			num ^= FastSettings.GetHashCode();
		}
		if (HasTrackingWindowSize)
		{
			num ^= TrackingWindowSize.GetHashCode();
		}
		if (HasTrackingIterations)
		{
			num ^= TrackingIterations.GetHashCode();
		}
		if (HasFractionalTrackingDistance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FractionalTrackingDistance);
		}
		if (HasAdaptiveTrackingDistance)
		{
			num ^= AdaptiveTrackingDistance.GetHashCode();
		}
		if (HasMinFeatureDistance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinFeatureDistance);
		}
		if (HasDistanceDownscaleSqrt)
		{
			num ^= DistanceDownscaleSqrt.GetHashCode();
		}
		if (HasAdaptiveGoodFeaturesToTrack)
		{
			num ^= AdaptiveGoodFeaturesToTrack.GetHashCode();
		}
		if (HasAdaptiveFeaturesBlockSize)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AdaptiveFeaturesBlockSize);
		}
		if (HasAdaptiveFeaturesLevels)
		{
			num ^= AdaptiveFeaturesLevels.GetHashCode();
		}
		if (HasAdaptiveExtractionLevels)
		{
			num ^= AdaptiveExtractionLevels.GetHashCode();
		}
		if (HasAdaptiveExtractionLevelsLowestSize)
		{
			num ^= AdaptiveExtractionLevelsLowestSize.GetHashCode();
		}
		if (HasSyntheticZeroMotionGridStep)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SyntheticZeroMotionGridStep);
		}
		if (HasWideBaselineMatching)
		{
			num ^= WideBaselineMatching.GetHashCode();
		}
		if (HasRatioTestThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RatioTestThreshold);
		}
		if (HasRefineWideBaselineMatches)
		{
			num ^= RefineWideBaselineMatches.GetHashCode();
		}
		if (HasReuseFeaturesMaxFrameDistance)
		{
			num ^= ReuseFeaturesMaxFrameDistance.GetHashCode();
		}
		if (HasReuseFeaturesMinSurvivedFrac)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ReuseFeaturesMinSurvivedFrac);
		}
		if (HasUseCvTrackingAlgorithm)
		{
			num ^= UseCvTrackingAlgorithm.GetHashCode();
		}
		if (HasKltTrackerImplementation)
		{
			num ^= KltTrackerImplementation.GetHashCode();
		}
		if (_extensions != null)
		{
			num ^= ((object)_extensions).GetHashCode();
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
		if (HasMultiFramesToTrack)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(MultiFramesToTrack);
		}
		if (HasMaxFeatures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(MaxFeatures);
		}
		if (HasTrackingWindowSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(TrackingWindowSize);
		}
		if (HasTrackingIterations)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(TrackingIterations);
		}
		if (HasFractionalTrackingDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(FractionalTrackingDistance);
		}
		if (HasMinFeatureDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(MinFeatureDistance);
		}
		if (HasAdaptiveGoodFeaturesToTrack)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteBool(AdaptiveGoodFeaturesToTrack);
		}
		if (HasAdaptiveFeaturesBlockSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(AdaptiveFeaturesBlockSize);
		}
		if (HasAdaptiveFeaturesLevels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteInt32(AdaptiveFeaturesLevels);
		}
		if (HasSyntheticZeroMotionGridStep)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)109);
			((WriteContext)(ref output)).WriteFloat(SyntheticZeroMotionGridStep);
		}
		if (HasWideBaselineMatching)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)112);
			((WriteContext)(ref output)).WriteBool(WideBaselineMatching);
		}
		if (HasRatioTestThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)125);
			((WriteContext)(ref output)).WriteFloat(RatioTestThreshold);
		}
		if (HasRefineWideBaselineMatches)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)1);
			((WriteContext)(ref output)).WriteBool(RefineWideBaselineMatches);
		}
		if (HasReuseFeaturesMaxFrameDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)1);
			((WriteContext)(ref output)).WriteInt32(ReuseFeaturesMaxFrameDistance);
		}
		if (HasReuseFeaturesMinSurvivedFrac)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)149, (byte)1);
			((WriteContext)(ref output)).WriteFloat(ReuseFeaturesMinSurvivedFrac);
		}
		if (HasInternalTrackingDirection)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)152, (byte)1);
			((WriteContext)(ref output)).WriteEnum((int)InternalTrackingDirection);
		}
		if (HasOutputFlowDirection)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)160, (byte)1);
			((WriteContext)(ref output)).WriteEnum((int)OutputFlowDirection);
		}
		if (HasDistanceDownscaleSqrt)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)168, (byte)1);
			((WriteContext)(ref output)).WriteBool(DistanceDownscaleSqrt);
		}
		if (HasAdaptiveExtractionLevels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)176, (byte)1);
			((WriteContext)(ref output)).WriteInt32(AdaptiveExtractionLevels);
		}
		if (HasAdaptiveExtractionLevelsLowestSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)184, (byte)1);
			((WriteContext)(ref output)).WriteInt32(AdaptiveExtractionLevelsLowestSize);
		}
		if (HasAdaptiveTrackingDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)192, (byte)1);
			((WriteContext)(ref output)).WriteBool(AdaptiveTrackingDistance);
		}
		if (HasTrackingPolicy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)200, (byte)1);
			((WriteContext)(ref output)).WriteEnum((int)TrackingPolicy);
		}
		if (HasLongTracksMaxFrames)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)208, (byte)1);
			((WriteContext)(ref output)).WriteInt32(LongTracksMaxFrames);
		}
		if (HasCornerExtractionMethod)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)216, (byte)1);
			((WriteContext)(ref output)).WriteEnum((int)CornerExtractionMethod);
		}
		if (minEigValSettings_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)226, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MinEigValSettings);
		}
		if (harrisSettings_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)234, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)HarrisSettings);
		}
		if (HasUseCvTrackingAlgorithm)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)240, (byte)1);
			((WriteContext)(ref output)).WriteBool(UseCvTrackingAlgorithm);
		}
		if (fastSettings_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)250, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)FastSettings);
		}
		if (HasKltTrackerImplementation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)2);
			((WriteContext)(ref output)).WriteEnum((int)KltTrackerImplementation);
		}
		if (_extensions != null)
		{
			_extensions.WriteTo(ref output);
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
		if (HasInternalTrackingDirection)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)InternalTrackingDirection);
		}
		if (HasOutputFlowDirection)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)OutputFlowDirection);
		}
		if (HasTrackingPolicy)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)TrackingPolicy);
		}
		if (HasMultiFramesToTrack)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MultiFramesToTrack);
		}
		if (HasLongTracksMaxFrames)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LongTracksMaxFrames);
		}
		if (HasMaxFeatures)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFeatures);
		}
		if (HasCornerExtractionMethod)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)CornerExtractionMethod);
		}
		if (minEigValSettings_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MinEigValSettings);
		}
		if (harrisSettings_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HarrisSettings);
		}
		if (fastSettings_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FastSettings);
		}
		if (HasTrackingWindowSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrackingWindowSize);
		}
		if (HasTrackingIterations)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrackingIterations);
		}
		if (HasFractionalTrackingDistance)
		{
			num += 5;
		}
		if (HasAdaptiveTrackingDistance)
		{
			num += 3;
		}
		if (HasMinFeatureDistance)
		{
			num += 5;
		}
		if (HasDistanceDownscaleSqrt)
		{
			num += 3;
		}
		if (HasAdaptiveGoodFeaturesToTrack)
		{
			num += 2;
		}
		if (HasAdaptiveFeaturesBlockSize)
		{
			num += 5;
		}
		if (HasAdaptiveFeaturesLevels)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AdaptiveFeaturesLevels);
		}
		if (HasAdaptiveExtractionLevels)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AdaptiveExtractionLevels);
		}
		if (HasAdaptiveExtractionLevelsLowestSize)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(AdaptiveExtractionLevelsLowestSize);
		}
		if (HasSyntheticZeroMotionGridStep)
		{
			num += 5;
		}
		if (HasWideBaselineMatching)
		{
			num += 2;
		}
		if (HasRatioTestThreshold)
		{
			num += 5;
		}
		if (HasRefineWideBaselineMatches)
		{
			num += 3;
		}
		if (HasReuseFeaturesMaxFrameDistance)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ReuseFeaturesMaxFrameDistance);
		}
		if (HasReuseFeaturesMinSurvivedFrac)
		{
			num += 6;
		}
		if (HasUseCvTrackingAlgorithm)
		{
			num += 3;
		}
		if (HasKltTrackerImplementation)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)KltTrackerImplementation);
		}
		if (_extensions != null)
		{
			num += _extensions.CalculateSize();
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackingOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasInternalTrackingDirection)
		{
			InternalTrackingDirection = other.InternalTrackingDirection;
		}
		if (other.HasOutputFlowDirection)
		{
			OutputFlowDirection = other.OutputFlowDirection;
		}
		if (other.HasTrackingPolicy)
		{
			TrackingPolicy = other.TrackingPolicy;
		}
		if (other.HasMultiFramesToTrack)
		{
			MultiFramesToTrack = other.MultiFramesToTrack;
		}
		if (other.HasLongTracksMaxFrames)
		{
			LongTracksMaxFrames = other.LongTracksMaxFrames;
		}
		if (other.HasMaxFeatures)
		{
			MaxFeatures = other.MaxFeatures;
		}
		if (other.HasCornerExtractionMethod)
		{
			CornerExtractionMethod = other.CornerExtractionMethod;
		}
		if (other.minEigValSettings_ != null)
		{
			if (minEigValSettings_ == null)
			{
				MinEigValSettings = new Types.MinEigValExtractionSettings();
			}
			MinEigValSettings.MergeFrom(other.MinEigValSettings);
		}
		if (other.harrisSettings_ != null)
		{
			if (harrisSettings_ == null)
			{
				HarrisSettings = new Types.HarrisExtractionSettings();
			}
			HarrisSettings.MergeFrom(other.HarrisSettings);
		}
		if (other.fastSettings_ != null)
		{
			if (fastSettings_ == null)
			{
				FastSettings = new Types.FastExtractionSettings();
			}
			FastSettings.MergeFrom(other.FastSettings);
		}
		if (other.HasTrackingWindowSize)
		{
			TrackingWindowSize = other.TrackingWindowSize;
		}
		if (other.HasTrackingIterations)
		{
			TrackingIterations = other.TrackingIterations;
		}
		if (other.HasFractionalTrackingDistance)
		{
			FractionalTrackingDistance = other.FractionalTrackingDistance;
		}
		if (other.HasAdaptiveTrackingDistance)
		{
			AdaptiveTrackingDistance = other.AdaptiveTrackingDistance;
		}
		if (other.HasMinFeatureDistance)
		{
			MinFeatureDistance = other.MinFeatureDistance;
		}
		if (other.HasDistanceDownscaleSqrt)
		{
			DistanceDownscaleSqrt = other.DistanceDownscaleSqrt;
		}
		if (other.HasAdaptiveGoodFeaturesToTrack)
		{
			AdaptiveGoodFeaturesToTrack = other.AdaptiveGoodFeaturesToTrack;
		}
		if (other.HasAdaptiveFeaturesBlockSize)
		{
			AdaptiveFeaturesBlockSize = other.AdaptiveFeaturesBlockSize;
		}
		if (other.HasAdaptiveFeaturesLevels)
		{
			AdaptiveFeaturesLevels = other.AdaptiveFeaturesLevels;
		}
		if (other.HasAdaptiveExtractionLevels)
		{
			AdaptiveExtractionLevels = other.AdaptiveExtractionLevels;
		}
		if (other.HasAdaptiveExtractionLevelsLowestSize)
		{
			AdaptiveExtractionLevelsLowestSize = other.AdaptiveExtractionLevelsLowestSize;
		}
		if (other.HasSyntheticZeroMotionGridStep)
		{
			SyntheticZeroMotionGridStep = other.SyntheticZeroMotionGridStep;
		}
		if (other.HasWideBaselineMatching)
		{
			WideBaselineMatching = other.WideBaselineMatching;
		}
		if (other.HasRatioTestThreshold)
		{
			RatioTestThreshold = other.RatioTestThreshold;
		}
		if (other.HasRefineWideBaselineMatches)
		{
			RefineWideBaselineMatches = other.RefineWideBaselineMatches;
		}
		if (other.HasReuseFeaturesMaxFrameDistance)
		{
			ReuseFeaturesMaxFrameDistance = other.ReuseFeaturesMaxFrameDistance;
		}
		if (other.HasReuseFeaturesMinSurvivedFrac)
		{
			ReuseFeaturesMinSurvivedFrac = other.ReuseFeaturesMinSurvivedFrac;
		}
		if (other.HasUseCvTrackingAlgorithm)
		{
			UseCvTrackingAlgorithm = other.UseCvTrackingAlgorithm;
		}
		if (other.HasKltTrackerImplementation)
		{
			KltTrackerImplementation = other.KltTrackerImplementation;
		}
		ExtensionSet.MergeFrom<TrackingOptions>(ref _extensions, other._extensions);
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
				if (!ExtensionSet.TryMergeFieldFrom<TrackingOptions>(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
				break;
			case 8u:
				MultiFramesToTrack = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				MaxFeatures = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				TrackingWindowSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 40u:
				TrackingIterations = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 53u:
				FractionalTrackingDistance = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				MinFeatureDistance = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 64u:
				AdaptiveGoodFeaturesToTrack = ((ParseContext)(ref input)).ReadBool();
				break;
			case 77u:
				AdaptiveFeaturesBlockSize = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 80u:
				AdaptiveFeaturesLevels = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 109u:
				SyntheticZeroMotionGridStep = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 112u:
				WideBaselineMatching = ((ParseContext)(ref input)).ReadBool();
				break;
			case 125u:
				RatioTestThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 128u:
				RefineWideBaselineMatches = ((ParseContext)(ref input)).ReadBool();
				break;
			case 136u:
				ReuseFeaturesMaxFrameDistance = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 149u:
				ReuseFeaturesMinSurvivedFrac = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 152u:
				InternalTrackingDirection = (Types.FlowDirection)((ParseContext)(ref input)).ReadEnum();
				break;
			case 160u:
				OutputFlowDirection = (Types.FlowDirection)((ParseContext)(ref input)).ReadEnum();
				break;
			case 168u:
				DistanceDownscaleSqrt = ((ParseContext)(ref input)).ReadBool();
				break;
			case 176u:
				AdaptiveExtractionLevels = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 184u:
				AdaptiveExtractionLevelsLowestSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 192u:
				AdaptiveTrackingDistance = ((ParseContext)(ref input)).ReadBool();
				break;
			case 200u:
				TrackingPolicy = (Types.TrackingPolicy)((ParseContext)(ref input)).ReadEnum();
				break;
			case 208u:
				LongTracksMaxFrames = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 216u:
				CornerExtractionMethod = (Types.CornerExtractionMethod)((ParseContext)(ref input)).ReadEnum();
				break;
			case 226u:
				if (minEigValSettings_ == null)
				{
					MinEigValSettings = new Types.MinEigValExtractionSettings();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MinEigValSettings);
				break;
			case 234u:
				if (harrisSettings_ == null)
				{
					HarrisSettings = new Types.HarrisExtractionSettings();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)HarrisSettings);
				break;
			case 240u:
				UseCvTrackingAlgorithm = ((ParseContext)(ref input)).ReadBool();
				break;
			case 250u:
				if (fastSettings_ == null)
				{
					FastSettings = new Types.FastExtractionSettings();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)FastSettings);
				break;
			case 256u:
				KltTrackerImplementation = (Types.KltTrackerImplementation)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<TrackingOptions, TValue> extension)
	{
		return ExtensionSet.Get<TrackingOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<TrackingOptions, TValue> extension)
	{
		return ExtensionSet.Get<TrackingOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<TrackingOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<TrackingOptions, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<TrackingOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set<TrackingOptions, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<TrackingOptions, TValue> extension)
	{
		return ExtensionSet.Has<TrackingOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<TrackingOptions, TValue> extension)
	{
		ExtensionSet.Clear<TrackingOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<TrackingOptions, TValue> extension)
	{
		ExtensionSet.Clear<TrackingOptions, TValue>(ref _extensions, extension);
	}
}
