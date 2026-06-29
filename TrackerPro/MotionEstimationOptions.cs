using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MotionEstimationOptions : IExtendableMessage<MotionEstimationOptions>, IMessage<MotionEstimationOptions>, IMessage, IEquatable<MotionEstimationOptions>, IDeepCloneable<MotionEstimationOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum LinearSimilarityEstimation
		{
			[OriginalName("ESTIMATION_LS_NONE")]
			EstimationLsNone = 0,
			[OriginalName("ESTIMATION_LS_L2")]
			EstimationLsL2 = 1,
			[OriginalName("ESTIMATION_LS_IRLS")]
			EstimationLsIrls = 4,
			[OriginalName("ESTIMATION_LS_L2_RANSAC")]
			EstimationLsL2Ransac = 2,
			[OriginalName("ESTIMATION_LS_L1")]
			EstimationLsL1 = 3
		}

		public enum AffineEstimation
		{
			[OriginalName("ESTIMATION_AFFINE_NONE")]
			EstimationAffineNone,
			[OriginalName("ESTIMATION_AFFINE_L2")]
			EstimationAffineL2,
			[OriginalName("ESTIMATION_AFFINE_IRLS")]
			EstimationAffineIrls
		}

		public enum HomographyEstimation
		{
			[OriginalName("ESTIMATION_HOMOG_NONE")]
			EstimationHomogNone,
			[OriginalName("ESTIMATION_HOMOG_L2")]
			EstimationHomogL2,
			[OriginalName("ESTIMATION_HOMOG_IRLS")]
			EstimationHomogIrls
		}

		public enum MixtureHomographyEstimation
		{
			[OriginalName("ESTIMATION_HOMOG_MIX_NONE")]
			EstimationHomogMixNone,
			[OriginalName("ESTIMATION_HOMOG_MIX_L2")]
			EstimationHomogMixL2,
			[OriginalName("ESTIMATION_HOMOG_MIX_IRLS")]
			EstimationHomogMixIrls
		}

		public enum EstimationPolicy
		{
			[OriginalName("INDEPENDENT_PARALLEL")]
			IndependentParallel = 1,
			[OriginalName("TEMPORAL_IRLS_MASK")]
			TemporalIrlsMask = 2,
			[OriginalName("TEMPORAL_LONG_FEATURE_BIAS")]
			TemporalLongFeatureBias = 4,
			[OriginalName("JOINTLY_FROM_TRACKS")]
			JointlyFromTracks = 3
		}

		public enum MixtureModelMode
		{
			[OriginalName("FULL_MIXTURE")]
			FullMixture,
			[OriginalName("TRANSLATION_MIXTURE")]
			TranslationMixture,
			[OriginalName("SKEW_ROTATION_MIXTURE")]
			SkewRotationMixture
		}

		public enum IRLSWeightFilter
		{
			[OriginalName("IRLS_FILTER_NONE")]
			IrlsFilterNone,
			[OriginalName("IRLS_FILTER_TEXTURE")]
			IrlsFilterTexture,
			[OriginalName("IRLS_FILTER_CORNER_RESPONSE")]
			IrlsFilterCornerResponse
		}

		public enum HomographyIrlsWeightInitialization
		{
			[OriginalName("IRLS_WEIGHT_CONSTANT_ONE")]
			IrlsWeightConstantOne = 1,
			[OriginalName("IRLS_WEIGHT_CENTER_GAUSSIAN")]
			IrlsWeightCenterGaussian,
			[OriginalName("IRLS_WEIGHT_PERIMETER_GAUSSIAN")]
			IrlsWeightPerimeterGaussian
		}

		public sealed class IrlsOutlierInitialization : IMessage<IrlsOutlierInitialization>, IMessage, IEquatable<IrlsOutlierInitialization>, IDeepCloneable<IrlsOutlierInitialization>, IBufferMessage
		{
			private static readonly MessageParser<IrlsOutlierInitialization> _parser = new MessageParser<IrlsOutlierInitialization>((Func<IrlsOutlierInitialization>)(() => new IrlsOutlierInitialization()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ActivatedFieldNumber = 1;

			private static readonly bool ActivatedDefaultValue = false;

			private bool activated_;

			public const int RoundsFieldNumber = 2;

			private static readonly int RoundsDefaultValue = 100;

			private int rounds_;

			public const int CutoffFieldNumber = 3;

			private static readonly float CutoffDefaultValue = 0.003f;

			private float cutoff_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IrlsOutlierInitialization> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Activated
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return activated_;
					}
					return ActivatedDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					activated_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasActivated => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Rounds
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return rounds_;
					}
					return RoundsDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					rounds_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRounds => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Cutoff
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return cutoff_;
					}
					return CutoffDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					cutoff_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCutoff => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsOutlierInitialization()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsOutlierInitialization(IrlsOutlierInitialization other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				activated_ = other.activated_;
				rounds_ = other.rounds_;
				cutoff_ = other.cutoff_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsOutlierInitialization Clone()
			{
				return new IrlsOutlierInitialization(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearActivated()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRounds()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCutoff()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as IrlsOutlierInitialization);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IrlsOutlierInitialization other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Activated != other.Activated)
				{
					return false;
				}
				if (Rounds != other.Rounds)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Cutoff, other.Cutoff))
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
				if (HasActivated)
				{
					num ^= Activated.GetHashCode();
				}
				if (HasRounds)
				{
					num ^= Rounds.GetHashCode();
				}
				if (HasCutoff)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Cutoff);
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
				if (HasActivated)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteBool(Activated);
				}
				if (HasRounds)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(Rounds);
				}
				if (HasCutoff)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(Cutoff);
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
				if (HasActivated)
				{
					num += 2;
				}
				if (HasRounds)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Rounds);
				}
				if (HasCutoff)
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
			public void MergeFrom(IrlsOutlierInitialization other)
			{
				if (other != null)
				{
					if (other.HasActivated)
					{
						Activated = other.Activated;
					}
					if (other.HasRounds)
					{
						Rounds = other.Rounds;
					}
					if (other.HasCutoff)
					{
						Cutoff = other.Cutoff;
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
						Activated = ((ParseContext)(ref input)).ReadBool();
						break;
					case 16u:
						Rounds = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 29u:
						Cutoff = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class LongFeatureInitialization : IMessage<LongFeatureInitialization>, IMessage, IEquatable<LongFeatureInitialization>, IDeepCloneable<LongFeatureInitialization>, IBufferMessage
		{
			private static readonly MessageParser<LongFeatureInitialization> _parser = new MessageParser<LongFeatureInitialization>((Func<LongFeatureInitialization>)(() => new LongFeatureInitialization()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ActivatedFieldNumber = 1;

			private static readonly bool ActivatedDefaultValue = false;

			private bool activated_;

			public const int MinLengthPercentileFieldNumber = 2;

			private static readonly float MinLengthPercentileDefaultValue = 0.95f;

			private float minLengthPercentile_;

			public const int UpweightMultiplierFieldNumber = 3;

			private static readonly float UpweightMultiplierDefaultValue = 5f;

			private float upweightMultiplier_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LongFeatureInitialization> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Activated
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return activated_;
					}
					return ActivatedDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					activated_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasActivated => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinLengthPercentile
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return minLengthPercentile_;
					}
					return MinLengthPercentileDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					minLengthPercentile_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinLengthPercentile => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float UpweightMultiplier
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return upweightMultiplier_;
					}
					return UpweightMultiplierDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					upweightMultiplier_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasUpweightMultiplier => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LongFeatureInitialization()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LongFeatureInitialization(LongFeatureInitialization other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				activated_ = other.activated_;
				minLengthPercentile_ = other.minLengthPercentile_;
				upweightMultiplier_ = other.upweightMultiplier_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LongFeatureInitialization Clone()
			{
				return new LongFeatureInitialization(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearActivated()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinLengthPercentile()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearUpweightMultiplier()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as LongFeatureInitialization);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LongFeatureInitialization other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Activated != other.Activated)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinLengthPercentile, other.MinLengthPercentile))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(UpweightMultiplier, other.UpweightMultiplier))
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
				if (HasActivated)
				{
					num ^= Activated.GetHashCode();
				}
				if (HasMinLengthPercentile)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinLengthPercentile);
				}
				if (HasUpweightMultiplier)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(UpweightMultiplier);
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
				if (HasActivated)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteBool(Activated);
				}
				if (HasMinLengthPercentile)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(MinLengthPercentile);
				}
				if (HasUpweightMultiplier)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(UpweightMultiplier);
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
				if (HasActivated)
				{
					num += 2;
				}
				if (HasMinLengthPercentile)
				{
					num += 5;
				}
				if (HasUpweightMultiplier)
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
			public void MergeFrom(LongFeatureInitialization other)
			{
				if (other != null)
				{
					if (other.HasActivated)
					{
						Activated = other.Activated;
					}
					if (other.HasMinLengthPercentile)
					{
						MinLengthPercentile = other.MinLengthPercentile;
					}
					if (other.HasUpweightMultiplier)
					{
						UpweightMultiplier = other.UpweightMultiplier;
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
						Activated = ((ParseContext)(ref input)).ReadBool();
						break;
					case 21u:
						MinLengthPercentile = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						UpweightMultiplier = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class IrlsMaskOptions : IExtendableMessage<IrlsMaskOptions>, IMessage<IrlsMaskOptions>, IMessage, IEquatable<IrlsMaskOptions>, IDeepCloneable<IrlsMaskOptions>, IBufferMessage
		{
			private static readonly MessageParser<IrlsMaskOptions> _parser = new MessageParser<IrlsMaskOptions>((Func<IrlsMaskOptions>)(() => new IrlsMaskOptions()));

			private UnknownFieldSet _unknownFields;

			private ExtensionSet<IrlsMaskOptions> _extensions;

			private int _hasBits0;

			public const int DecayFieldNumber = 2;

			private static readonly float DecayDefaultValue = 0.7f;

			private float decay_;

			public const int InlierScoreFieldNumber = 3;

			private static readonly float InlierScoreDefaultValue = 0.4f;

			private float inlierScore_;

			public const int BaseScoreFieldNumber = 4;

			private static readonly float BaseScoreDefaultValue = 0.2f;

			private float baseScore_;

			public const int MinTranslationNormFieldNumber = 5;

			private static readonly float MinTranslationNormDefaultValue = 0.002f;

			private float minTranslationNorm_;

			public const int TranslationBlendAlphaFieldNumber = 6;

			private static readonly float TranslationBlendAlphaDefaultValue = 0.7f;

			private float translationBlendAlpha_;

			public const int TranslationPriorIncreaseFieldNumber = 7;

			private static readonly float TranslationPriorIncreaseDefaultValue = 0.2f;

			private float translationPriorIncrease_;

			private ExtensionSet<IrlsMaskOptions> _Extensions => _extensions;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IrlsMaskOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Decay
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return decay_;
					}
					return DecayDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					decay_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDecay => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float InlierScore
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return inlierScore_;
					}
					return InlierScoreDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					inlierScore_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasInlierScore => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float BaseScore
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return baseScore_;
					}
					return BaseScoreDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					baseScore_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBaseScore => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinTranslationNorm
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return minTranslationNorm_;
					}
					return MinTranslationNormDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					minTranslationNorm_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinTranslationNorm => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float TranslationBlendAlpha
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return translationBlendAlpha_;
					}
					return TranslationBlendAlphaDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					translationBlendAlpha_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTranslationBlendAlpha => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float TranslationPriorIncrease
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return translationPriorIncrease_;
					}
					return TranslationPriorIncreaseDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					translationPriorIncrease_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTranslationPriorIncrease => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsMaskOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsMaskOptions(IrlsMaskOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				decay_ = other.decay_;
				inlierScore_ = other.inlierScore_;
				baseScore_ = other.baseScore_;
				minTranslationNorm_ = other.minTranslationNorm_;
				translationBlendAlpha_ = other.translationBlendAlpha_;
				translationPriorIncrease_ = other.translationPriorIncrease_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
				_extensions = ExtensionSet.Clone<IrlsMaskOptions>(other._extensions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsMaskOptions Clone()
			{
				return new IrlsMaskOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDecay()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearInlierScore()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBaseScore()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinTranslationNorm()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTranslationBlendAlpha()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTranslationPriorIncrease()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as IrlsMaskOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IrlsMaskOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Decay, other.Decay))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierScore, other.InlierScore))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BaseScore, other.BaseScore))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinTranslationNorm, other.MinTranslationNorm))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TranslationBlendAlpha, other.TranslationBlendAlpha))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TranslationPriorIncrease, other.TranslationPriorIncrease))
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
				if (HasDecay)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Decay);
				}
				if (HasInlierScore)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierScore);
				}
				if (HasBaseScore)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BaseScore);
				}
				if (HasMinTranslationNorm)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinTranslationNorm);
				}
				if (HasTranslationBlendAlpha)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TranslationBlendAlpha);
				}
				if (HasTranslationPriorIncrease)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TranslationPriorIncrease);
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
				if (HasDecay)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(Decay);
				}
				if (HasInlierScore)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(InlierScore);
				}
				if (HasBaseScore)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(BaseScore);
				}
				if (HasMinTranslationNorm)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(MinTranslationNorm);
				}
				if (HasTranslationBlendAlpha)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)53);
					((WriteContext)(ref output)).WriteFloat(TranslationBlendAlpha);
				}
				if (HasTranslationPriorIncrease)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)61);
					((WriteContext)(ref output)).WriteFloat(TranslationPriorIncrease);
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
				if (HasDecay)
				{
					num += 5;
				}
				if (HasInlierScore)
				{
					num += 5;
				}
				if (HasBaseScore)
				{
					num += 5;
				}
				if (HasMinTranslationNorm)
				{
					num += 5;
				}
				if (HasTranslationBlendAlpha)
				{
					num += 5;
				}
				if (HasTranslationPriorIncrease)
				{
					num += 5;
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
			public void MergeFrom(IrlsMaskOptions other)
			{
				if (other != null)
				{
					if (other.HasDecay)
					{
						Decay = other.Decay;
					}
					if (other.HasInlierScore)
					{
						InlierScore = other.InlierScore;
					}
					if (other.HasBaseScore)
					{
						BaseScore = other.BaseScore;
					}
					if (other.HasMinTranslationNorm)
					{
						MinTranslationNorm = other.MinTranslationNorm;
					}
					if (other.HasTranslationBlendAlpha)
					{
						TranslationBlendAlpha = other.TranslationBlendAlpha;
					}
					if (other.HasTranslationPriorIncrease)
					{
						TranslationPriorIncrease = other.TranslationPriorIncrease;
					}
					ExtensionSet.MergeFrom<IrlsMaskOptions>(ref _extensions, other._extensions);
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
					case 21u:
						Decay = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 29u:
						InlierScore = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 37u:
						BaseScore = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 45u:
						MinTranslationNorm = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 53u:
						TranslationBlendAlpha = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 61u:
						TranslationPriorIncrease = ((ParseContext)(ref input)).ReadFloat();
						continue;
					}
					if (!ExtensionSet.TryMergeFieldFrom<IrlsMaskOptions>(ref _extensions, ref input))
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
					}
				}
			}

			public TValue GetExtension<TValue>(Extension<IrlsMaskOptions, TValue> extension)
			{
				return ExtensionSet.Get<IrlsMaskOptions, TValue>(ref _extensions, extension);
			}

			public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<IrlsMaskOptions, TValue> extension)
			{
				return ExtensionSet.Get<IrlsMaskOptions, TValue>(ref _extensions, extension);
			}

			public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<IrlsMaskOptions, TValue> extension)
			{
				return ExtensionSet.GetOrInitialize<IrlsMaskOptions, TValue>(ref _extensions, extension);
			}

			public void SetExtension<TValue>(Extension<IrlsMaskOptions, TValue> extension, TValue value)
			{
				ExtensionSet.Set<IrlsMaskOptions, TValue>(ref _extensions, extension, value);
			}

			public bool HasExtension<TValue>(Extension<IrlsMaskOptions, TValue> extension)
			{
				return ExtensionSet.Has<IrlsMaskOptions, TValue>(ref _extensions, extension);
			}

			public void ClearExtension<TValue>(Extension<IrlsMaskOptions, TValue> extension)
			{
				ExtensionSet.Clear<IrlsMaskOptions, TValue>(ref _extensions, extension);
			}

			public void ClearExtension<TValue>(RepeatedExtension<IrlsMaskOptions, TValue> extension)
			{
				ExtensionSet.Clear<IrlsMaskOptions, TValue>(ref _extensions, extension);
			}
		}

		public sealed class JointTrackEstimationOptions : IMessage<JointTrackEstimationOptions>, IMessage, IEquatable<JointTrackEstimationOptions>, IDeepCloneable<JointTrackEstimationOptions>, IBufferMessage
		{
			private static readonly MessageParser<JointTrackEstimationOptions> _parser = new MessageParser<JointTrackEstimationOptions>((Func<JointTrackEstimationOptions>)(() => new JointTrackEstimationOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int NumMotionModelsFieldNumber = 1;

			private static readonly int NumMotionModelsDefaultValue = 3;

			private int numMotionModels_;

			public const int MotionStrideFieldNumber = 2;

			private static readonly int MotionStrideDefaultValue = 15;

			private int motionStride_;

			public const int TemporalSmoothingFieldNumber = 3;

			private static readonly bool TemporalSmoothingDefaultValue = false;

			private bool temporalSmoothing_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JointTrackEstimationOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[3];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NumMotionModels
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return numMotionModels_;
					}
					return NumMotionModelsDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					numMotionModels_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumMotionModels => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MotionStride
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return motionStride_;
					}
					return MotionStrideDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					motionStride_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMotionStride => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool TemporalSmoothing
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return temporalSmoothing_;
					}
					return TemporalSmoothingDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					temporalSmoothing_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTemporalSmoothing => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JointTrackEstimationOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JointTrackEstimationOptions(JointTrackEstimationOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				numMotionModels_ = other.numMotionModels_;
				motionStride_ = other.motionStride_;
				temporalSmoothing_ = other.temporalSmoothing_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JointTrackEstimationOptions Clone()
			{
				return new JointTrackEstimationOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumMotionModels()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMotionStride()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTemporalSmoothing()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as JointTrackEstimationOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JointTrackEstimationOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (NumMotionModels != other.NumMotionModels)
				{
					return false;
				}
				if (MotionStride != other.MotionStride)
				{
					return false;
				}
				if (TemporalSmoothing != other.TemporalSmoothing)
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
				if (HasNumMotionModels)
				{
					num ^= NumMotionModels.GetHashCode();
				}
				if (HasMotionStride)
				{
					num ^= MotionStride.GetHashCode();
				}
				if (HasTemporalSmoothing)
				{
					num ^= TemporalSmoothing.GetHashCode();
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
				if (HasNumMotionModels)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(NumMotionModels);
				}
				if (HasMotionStride)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(MotionStride);
				}
				if (HasTemporalSmoothing)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteBool(TemporalSmoothing);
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
				if (HasNumMotionModels)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NumMotionModels);
				}
				if (HasMotionStride)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MotionStride);
				}
				if (HasTemporalSmoothing)
				{
					num += 2;
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JointTrackEstimationOptions other)
			{
				if (other != null)
				{
					if (other.HasNumMotionModels)
					{
						NumMotionModels = other.NumMotionModels;
					}
					if (other.HasMotionStride)
					{
						MotionStride = other.MotionStride;
					}
					if (other.HasTemporalSmoothing)
					{
						TemporalSmoothing = other.TemporalSmoothing;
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
						NumMotionModels = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						MotionStride = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						TemporalSmoothing = ((ParseContext)(ref input)).ReadBool();
						break;
					}
				}
			}
		}

		public sealed class LongFeatureBiasOptions : IMessage<LongFeatureBiasOptions>, IMessage, IEquatable<LongFeatureBiasOptions>, IDeepCloneable<LongFeatureBiasOptions>, IBufferMessage
		{
			private static readonly MessageParser<LongFeatureBiasOptions> _parser = new MessageParser<LongFeatureBiasOptions>((Func<LongFeatureBiasOptions>)(() => new LongFeatureBiasOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int TotalRoundsFieldNumber = 13;

			private static readonly int TotalRoundsDefaultValue = 1;

			private int totalRounds_;

			public const int InlierBiasFieldNumber = 1;

			private static readonly float InlierBiasDefaultValue = 0.98f;

			private float inlierBias_;

			public const int OutlierBiasFieldNumber = 2;

			private static readonly float OutlierBiasDefaultValue = 0.7f;

			private float outlierBias_;

			public const int NumIrlsObservationsFieldNumber = 3;

			private static readonly int NumIrlsObservationsDefaultValue = 10;

			private int numIrlsObservations_;

			public const int MaxIrlsChangeRatioFieldNumber = 4;

			private static readonly float MaxIrlsChangeRatioDefaultValue = 10f;

			private float maxIrlsChangeRatio_;

			public const int InlierIrlsWeightFieldNumber = 5;

			private static readonly float InlierIrlsWeightDefaultValue = 0.2f;

			private float inlierIrlsWeight_;

			public const int BiasStdevFieldNumber = 12;

			private static readonly float BiasStdevDefaultValue = 1f;

			private float biasStdev_;

			public const int UseSpatialBiasFieldNumber = 6;

			private static readonly bool UseSpatialBiasDefaultValue = true;

			private bool useSpatialBias_;

			public const int GridSizeFieldNumber = 7;

			private static readonly float GridSizeDefaultValue = 0.04f;

			private float gridSize_;

			public const int SpatialSigmaFieldNumber = 8;

			private static readonly float SpatialSigmaDefaultValue = 0.02f;

			private float spatialSigma_;

			public const int ColorSigmaFieldNumber = 9;

			private static readonly float ColorSigmaDefaultValue = 20f;

			private float colorSigma_;

			public const int LongTrackThresholdFieldNumber = 10;

			private static readonly int LongTrackThresholdDefaultValue = 30;

			private int longTrackThreshold_;

			public const int LongTrackConfidenceFractionFieldNumber = 11;

			private static readonly float LongTrackConfidenceFractionDefaultValue = 0.25f;

			private float longTrackConfidenceFraction_;

			public const int SeedPriorsFromBiasFieldNumber = 14;

			private static readonly bool SeedPriorsFromBiasDefaultValue = false;

			private bool seedPriorsFromBias_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LongFeatureBiasOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[4];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int TotalRounds
			{
				get
				{
					if (((uint)_hasBits0 & 0x1000u) != 0)
					{
						return totalRounds_;
					}
					return TotalRoundsDefaultValue;
				}
				set
				{
					_hasBits0 |= 4096;
					totalRounds_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTotalRounds => (_hasBits0 & 0x1000) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float InlierBias
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return inlierBias_;
					}
					return InlierBiasDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					inlierBias_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasInlierBias => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float OutlierBias
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return outlierBias_;
					}
					return OutlierBiasDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					outlierBias_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasOutlierBias => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NumIrlsObservations
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return numIrlsObservations_;
					}
					return NumIrlsObservationsDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					numIrlsObservations_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumIrlsObservations => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MaxIrlsChangeRatio
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return maxIrlsChangeRatio_;
					}
					return MaxIrlsChangeRatioDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					maxIrlsChangeRatio_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxIrlsChangeRatio => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float InlierIrlsWeight
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return inlierIrlsWeight_;
					}
					return InlierIrlsWeightDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					inlierIrlsWeight_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasInlierIrlsWeight => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float BiasStdev
			{
				get
				{
					if (((uint)_hasBits0 & 0x800u) != 0)
					{
						return biasStdev_;
					}
					return BiasStdevDefaultValue;
				}
				set
				{
					_hasBits0 |= 2048;
					biasStdev_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBiasStdev => (_hasBits0 & 0x800) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool UseSpatialBias
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return useSpatialBias_;
					}
					return UseSpatialBiasDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					useSpatialBias_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasUseSpatialBias => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float GridSize
			{
				get
				{
					if (((uint)_hasBits0 & 0x40u) != 0)
					{
						return gridSize_;
					}
					return GridSizeDefaultValue;
				}
				set
				{
					_hasBits0 |= 64;
					gridSize_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasGridSize => (_hasBits0 & 0x40) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float SpatialSigma
			{
				get
				{
					if (((uint)_hasBits0 & 0x80u) != 0)
					{
						return spatialSigma_;
					}
					return SpatialSigmaDefaultValue;
				}
				set
				{
					_hasBits0 |= 128;
					spatialSigma_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasSpatialSigma => (_hasBits0 & 0x80) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float ColorSigma
			{
				get
				{
					if (((uint)_hasBits0 & 0x100u) != 0)
					{
						return colorSigma_;
					}
					return ColorSigmaDefaultValue;
				}
				set
				{
					_hasBits0 |= 256;
					colorSigma_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasColorSigma => (_hasBits0 & 0x100) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int LongTrackThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 0x200u) != 0)
					{
						return longTrackThreshold_;
					}
					return LongTrackThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 512;
					longTrackThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLongTrackThreshold => (_hasBits0 & 0x200) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LongTrackConfidenceFraction
			{
				get
				{
					if (((uint)_hasBits0 & 0x400u) != 0)
					{
						return longTrackConfidenceFraction_;
					}
					return LongTrackConfidenceFractionDefaultValue;
				}
				set
				{
					_hasBits0 |= 1024;
					longTrackConfidenceFraction_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLongTrackConfidenceFraction => (_hasBits0 & 0x400) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool SeedPriorsFromBias
			{
				get
				{
					if (((uint)_hasBits0 & 0x2000u) != 0)
					{
						return seedPriorsFromBias_;
					}
					return SeedPriorsFromBiasDefaultValue;
				}
				set
				{
					_hasBits0 |= 8192;
					seedPriorsFromBias_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasSeedPriorsFromBias => (_hasBits0 & 0x2000) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LongFeatureBiasOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LongFeatureBiasOptions(LongFeatureBiasOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				totalRounds_ = other.totalRounds_;
				inlierBias_ = other.inlierBias_;
				outlierBias_ = other.outlierBias_;
				numIrlsObservations_ = other.numIrlsObservations_;
				maxIrlsChangeRatio_ = other.maxIrlsChangeRatio_;
				inlierIrlsWeight_ = other.inlierIrlsWeight_;
				biasStdev_ = other.biasStdev_;
				useSpatialBias_ = other.useSpatialBias_;
				gridSize_ = other.gridSize_;
				spatialSigma_ = other.spatialSigma_;
				colorSigma_ = other.colorSigma_;
				longTrackThreshold_ = other.longTrackThreshold_;
				longTrackConfidenceFraction_ = other.longTrackConfidenceFraction_;
				seedPriorsFromBias_ = other.seedPriorsFromBias_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LongFeatureBiasOptions Clone()
			{
				return new LongFeatureBiasOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTotalRounds()
			{
				_hasBits0 &= -4097;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearInlierBias()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearOutlierBias()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumIrlsObservations()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxIrlsChangeRatio()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearInlierIrlsWeight()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBiasStdev()
			{
				_hasBits0 &= -2049;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearUseSpatialBias()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearGridSize()
			{
				_hasBits0 &= -65;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearSpatialSigma()
			{
				_hasBits0 &= -129;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearColorSigma()
			{
				_hasBits0 &= -257;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLongTrackThreshold()
			{
				_hasBits0 &= -513;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLongTrackConfidenceFraction()
			{
				_hasBits0 &= -1025;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearSeedPriorsFromBias()
			{
				_hasBits0 &= -8193;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as LongFeatureBiasOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LongFeatureBiasOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (TotalRounds != other.TotalRounds)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierBias, other.InlierBias))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(OutlierBias, other.OutlierBias))
				{
					return false;
				}
				if (NumIrlsObservations != other.NumIrlsObservations)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxIrlsChangeRatio, other.MaxIrlsChangeRatio))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierIrlsWeight, other.InlierIrlsWeight))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BiasStdev, other.BiasStdev))
				{
					return false;
				}
				if (UseSpatialBias != other.UseSpatialBias)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(GridSize, other.GridSize))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SpatialSigma, other.SpatialSigma))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ColorSigma, other.ColorSigma))
				{
					return false;
				}
				if (LongTrackThreshold != other.LongTrackThreshold)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LongTrackConfidenceFraction, other.LongTrackConfidenceFraction))
				{
					return false;
				}
				if (SeedPriorsFromBias != other.SeedPriorsFromBias)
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
				if (HasTotalRounds)
				{
					num ^= TotalRounds.GetHashCode();
				}
				if (HasInlierBias)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierBias);
				}
				if (HasOutlierBias)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(OutlierBias);
				}
				if (HasNumIrlsObservations)
				{
					num ^= NumIrlsObservations.GetHashCode();
				}
				if (HasMaxIrlsChangeRatio)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxIrlsChangeRatio);
				}
				if (HasInlierIrlsWeight)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierIrlsWeight);
				}
				if (HasBiasStdev)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BiasStdev);
				}
				if (HasUseSpatialBias)
				{
					num ^= UseSpatialBias.GetHashCode();
				}
				if (HasGridSize)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(GridSize);
				}
				if (HasSpatialSigma)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SpatialSigma);
				}
				if (HasColorSigma)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ColorSigma);
				}
				if (HasLongTrackThreshold)
				{
					num ^= LongTrackThreshold.GetHashCode();
				}
				if (HasLongTrackConfidenceFraction)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LongTrackConfidenceFraction);
				}
				if (HasSeedPriorsFromBias)
				{
					num ^= SeedPriorsFromBias.GetHashCode();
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
				if (HasInlierBias)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(InlierBias);
				}
				if (HasOutlierBias)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(OutlierBias);
				}
				if (HasNumIrlsObservations)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(NumIrlsObservations);
				}
				if (HasMaxIrlsChangeRatio)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(MaxIrlsChangeRatio);
				}
				if (HasInlierIrlsWeight)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(InlierIrlsWeight);
				}
				if (HasUseSpatialBias)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)48);
					((WriteContext)(ref output)).WriteBool(UseSpatialBias);
				}
				if (HasGridSize)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)61);
					((WriteContext)(ref output)).WriteFloat(GridSize);
				}
				if (HasSpatialSigma)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)69);
					((WriteContext)(ref output)).WriteFloat(SpatialSigma);
				}
				if (HasColorSigma)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)77);
					((WriteContext)(ref output)).WriteFloat(ColorSigma);
				}
				if (HasLongTrackThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)80);
					((WriteContext)(ref output)).WriteInt32(LongTrackThreshold);
				}
				if (HasLongTrackConfidenceFraction)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)93);
					((WriteContext)(ref output)).WriteFloat(LongTrackConfidenceFraction);
				}
				if (HasBiasStdev)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)101);
					((WriteContext)(ref output)).WriteFloat(BiasStdev);
				}
				if (HasTotalRounds)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)104);
					((WriteContext)(ref output)).WriteInt32(TotalRounds);
				}
				if (HasSeedPriorsFromBias)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)112);
					((WriteContext)(ref output)).WriteBool(SeedPriorsFromBias);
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
				if (HasTotalRounds)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(TotalRounds);
				}
				if (HasInlierBias)
				{
					num += 5;
				}
				if (HasOutlierBias)
				{
					num += 5;
				}
				if (HasNumIrlsObservations)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NumIrlsObservations);
				}
				if (HasMaxIrlsChangeRatio)
				{
					num += 5;
				}
				if (HasInlierIrlsWeight)
				{
					num += 5;
				}
				if (HasBiasStdev)
				{
					num += 5;
				}
				if (HasUseSpatialBias)
				{
					num += 2;
				}
				if (HasGridSize)
				{
					num += 5;
				}
				if (HasSpatialSigma)
				{
					num += 5;
				}
				if (HasColorSigma)
				{
					num += 5;
				}
				if (HasLongTrackThreshold)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(LongTrackThreshold);
				}
				if (HasLongTrackConfidenceFraction)
				{
					num += 5;
				}
				if (HasSeedPriorsFromBias)
				{
					num += 2;
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LongFeatureBiasOptions other)
			{
				if (other != null)
				{
					if (other.HasTotalRounds)
					{
						TotalRounds = other.TotalRounds;
					}
					if (other.HasInlierBias)
					{
						InlierBias = other.InlierBias;
					}
					if (other.HasOutlierBias)
					{
						OutlierBias = other.OutlierBias;
					}
					if (other.HasNumIrlsObservations)
					{
						NumIrlsObservations = other.NumIrlsObservations;
					}
					if (other.HasMaxIrlsChangeRatio)
					{
						MaxIrlsChangeRatio = other.MaxIrlsChangeRatio;
					}
					if (other.HasInlierIrlsWeight)
					{
						InlierIrlsWeight = other.InlierIrlsWeight;
					}
					if (other.HasBiasStdev)
					{
						BiasStdev = other.BiasStdev;
					}
					if (other.HasUseSpatialBias)
					{
						UseSpatialBias = other.UseSpatialBias;
					}
					if (other.HasGridSize)
					{
						GridSize = other.GridSize;
					}
					if (other.HasSpatialSigma)
					{
						SpatialSigma = other.SpatialSigma;
					}
					if (other.HasColorSigma)
					{
						ColorSigma = other.ColorSigma;
					}
					if (other.HasLongTrackThreshold)
					{
						LongTrackThreshold = other.LongTrackThreshold;
					}
					if (other.HasLongTrackConfidenceFraction)
					{
						LongTrackConfidenceFraction = other.LongTrackConfidenceFraction;
					}
					if (other.HasSeedPriorsFromBias)
					{
						SeedPriorsFromBias = other.SeedPriorsFromBias;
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
						InlierBias = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						OutlierBias = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 24u:
						NumIrlsObservations = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 37u:
						MaxIrlsChangeRatio = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						InlierIrlsWeight = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 48u:
						UseSpatialBias = ((ParseContext)(ref input)).ReadBool();
						break;
					case 61u:
						GridSize = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 69u:
						SpatialSigma = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 77u:
						ColorSigma = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 80u:
						LongTrackThreshold = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 93u:
						LongTrackConfidenceFraction = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 101u:
						BiasStdev = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 104u:
						TotalRounds = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 112u:
						SeedPriorsFromBias = ((ParseContext)(ref input)).ReadBool();
						break;
					}
				}
			}
		}

		public sealed class TranslationBounds : IMessage<TranslationBounds>, IMessage, IEquatable<TranslationBounds>, IDeepCloneable<TranslationBounds>, IBufferMessage
		{
			private static readonly MessageParser<TranslationBounds> _parser = new MessageParser<TranslationBounds>((Func<TranslationBounds>)(() => new TranslationBounds()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MinFeaturesFieldNumber = 1;

			private static readonly int MinFeaturesDefaultValue = 3;

			private int minFeatures_;

			public const int FracMaxMotionMagnitudeFieldNumber = 2;

			private static readonly float FracMaxMotionMagnitudeDefaultValue = 0.15f;

			private float fracMaxMotionMagnitude_;

			public const int MaxMotionStdevThresholdFieldNumber = 4;

			private static readonly float MaxMotionStdevThresholdDefaultValue = 0.01f;

			private float maxMotionStdevThreshold_;

			public const int MaxMotionStdevFieldNumber = 3;

			private static readonly float MaxMotionStdevDefaultValue = 0.065f;

			private float maxMotionStdev_;

			public const int MaxAccelerationFieldNumber = 5;

			private static readonly float MaxAccelerationDefaultValue = 20f;

			private float maxAcceleration_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<TranslationBounds> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[5];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MinFeatures
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return minFeatures_;
					}
					return MinFeaturesDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					minFeatures_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinFeatures => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FracMaxMotionMagnitude
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return fracMaxMotionMagnitude_;
					}
					return FracMaxMotionMagnitudeDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					fracMaxMotionMagnitude_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFracMaxMotionMagnitude => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MaxMotionStdevThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return maxMotionStdevThreshold_;
					}
					return MaxMotionStdevThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					maxMotionStdevThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxMotionStdevThreshold => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MaxMotionStdev
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return maxMotionStdev_;
					}
					return MaxMotionStdevDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					maxMotionStdev_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxMotionStdev => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MaxAcceleration
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return maxAcceleration_;
					}
					return MaxAccelerationDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					maxAcceleration_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxAcceleration => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TranslationBounds()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TranslationBounds(TranslationBounds other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				minFeatures_ = other.minFeatures_;
				fracMaxMotionMagnitude_ = other.fracMaxMotionMagnitude_;
				maxMotionStdevThreshold_ = other.maxMotionStdevThreshold_;
				maxMotionStdev_ = other.maxMotionStdev_;
				maxAcceleration_ = other.maxAcceleration_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TranslationBounds Clone()
			{
				return new TranslationBounds(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinFeatures()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFracMaxMotionMagnitude()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxMotionStdevThreshold()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxMotionStdev()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxAcceleration()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as TranslationBounds);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(TranslationBounds other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (MinFeatures != other.MinFeatures)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracMaxMotionMagnitude, other.FracMaxMotionMagnitude))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxMotionStdevThreshold, other.MaxMotionStdevThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxMotionStdev, other.MaxMotionStdev))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxAcceleration, other.MaxAcceleration))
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
				if (HasMinFeatures)
				{
					num ^= MinFeatures.GetHashCode();
				}
				if (HasFracMaxMotionMagnitude)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracMaxMotionMagnitude);
				}
				if (HasMaxMotionStdevThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxMotionStdevThreshold);
				}
				if (HasMaxMotionStdev)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxMotionStdev);
				}
				if (HasMaxAcceleration)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxAcceleration);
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
				if (HasMinFeatures)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(MinFeatures);
				}
				if (HasFracMaxMotionMagnitude)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(FracMaxMotionMagnitude);
				}
				if (HasMaxMotionStdev)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(MaxMotionStdev);
				}
				if (HasMaxMotionStdevThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(MaxMotionStdevThreshold);
				}
				if (HasMaxAcceleration)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(MaxAcceleration);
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
				if (HasMinFeatures)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MinFeatures);
				}
				if (HasFracMaxMotionMagnitude)
				{
					num += 5;
				}
				if (HasMaxMotionStdevThreshold)
				{
					num += 5;
				}
				if (HasMaxMotionStdev)
				{
					num += 5;
				}
				if (HasMaxAcceleration)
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
			public void MergeFrom(TranslationBounds other)
			{
				if (other != null)
				{
					if (other.HasMinFeatures)
					{
						MinFeatures = other.MinFeatures;
					}
					if (other.HasFracMaxMotionMagnitude)
					{
						FracMaxMotionMagnitude = other.FracMaxMotionMagnitude;
					}
					if (other.HasMaxMotionStdevThreshold)
					{
						MaxMotionStdevThreshold = other.MaxMotionStdevThreshold;
					}
					if (other.HasMaxMotionStdev)
					{
						MaxMotionStdev = other.MaxMotionStdev;
					}
					if (other.HasMaxAcceleration)
					{
						MaxAcceleration = other.MaxAcceleration;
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
						MinFeatures = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 21u:
						FracMaxMotionMagnitude = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						MaxMotionStdev = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						MaxMotionStdevThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						MaxAcceleration = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class SimilarityBounds : IMessage<SimilarityBounds>, IMessage, IEquatable<SimilarityBounds>, IDeepCloneable<SimilarityBounds>, IBufferMessage
		{
			private static readonly MessageParser<SimilarityBounds> _parser = new MessageParser<SimilarityBounds>((Func<SimilarityBounds>)(() => new SimilarityBounds()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int OnlyStableInputFieldNumber = 1;

			private static readonly bool OnlyStableInputDefaultValue = true;

			private bool onlyStableInput_;

			public const int MinInlierFractionFieldNumber = 2;

			private static readonly float MinInlierFractionDefaultValue = 0.2f;

			private float minInlierFraction_;

			public const int MinInliersFieldNumber = 3;

			private static readonly float MinInliersDefaultValue = 30f;

			private float minInliers_;

			public const int LowerScaleFieldNumber = 4;

			private static readonly float LowerScaleDefaultValue = 0.8f;

			private float lowerScale_;

			public const int UpperScaleFieldNumber = 5;

			private static readonly float UpperScaleDefaultValue = 1.25f;

			private float upperScale_;

			public const int LimitRotationFieldNumber = 6;

			private static readonly float LimitRotationDefaultValue = 0.25f;

			private float limitRotation_;

			public const int InlierThresholdFieldNumber = 7;

			private static readonly float InlierThresholdDefaultValue = 4f;

			private float inlierThreshold_;

			public const int FracInlierThresholdFieldNumber = 8;

			private static readonly float FracInlierThresholdDefaultValue = 0f;

			private float fracInlierThreshold_;

			public const int StrictInlierThresholdFieldNumber = 9;

			private static readonly float StrictInlierThresholdDefaultValue = 0.5f;

			private float strictInlierThreshold_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<SimilarityBounds> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[6];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool OnlyStableInput
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return onlyStableInput_;
					}
					return OnlyStableInputDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					onlyStableInput_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasOnlyStableInput => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinInlierFraction
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return minInlierFraction_;
					}
					return MinInlierFractionDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					minInlierFraction_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinInlierFraction => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinInliers
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return minInliers_;
					}
					return MinInliersDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					minInliers_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinInliers => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LowerScale
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return lowerScale_;
					}
					return LowerScaleDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					lowerScale_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLowerScale => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float UpperScale
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return upperScale_;
					}
					return UpperScaleDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					upperScale_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasUpperScale => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LimitRotation
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return limitRotation_;
					}
					return LimitRotationDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					limitRotation_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLimitRotation => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float InlierThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 0x40u) != 0)
					{
						return inlierThreshold_;
					}
					return InlierThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 64;
					inlierThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasInlierThreshold => (_hasBits0 & 0x40) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FracInlierThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 0x80u) != 0)
					{
						return fracInlierThreshold_;
					}
					return FracInlierThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 128;
					fracInlierThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFracInlierThreshold => (_hasBits0 & 0x80) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float StrictInlierThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 0x100u) != 0)
					{
						return strictInlierThreshold_;
					}
					return StrictInlierThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 256;
					strictInlierThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStrictInlierThreshold => (_hasBits0 & 0x100) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SimilarityBounds()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SimilarityBounds(SimilarityBounds other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				onlyStableInput_ = other.onlyStableInput_;
				minInlierFraction_ = other.minInlierFraction_;
				minInliers_ = other.minInliers_;
				lowerScale_ = other.lowerScale_;
				upperScale_ = other.upperScale_;
				limitRotation_ = other.limitRotation_;
				inlierThreshold_ = other.inlierThreshold_;
				fracInlierThreshold_ = other.fracInlierThreshold_;
				strictInlierThreshold_ = other.strictInlierThreshold_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SimilarityBounds Clone()
			{
				return new SimilarityBounds(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearOnlyStableInput()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinInlierFraction()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinInliers()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLowerScale()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearUpperScale()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLimitRotation()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearInlierThreshold()
			{
				_hasBits0 &= -65;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFracInlierThreshold()
			{
				_hasBits0 &= -129;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStrictInlierThreshold()
			{
				_hasBits0 &= -257;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as SimilarityBounds);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(SimilarityBounds other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (OnlyStableInput != other.OnlyStableInput)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinInlierFraction, other.MinInlierFraction))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinInliers, other.MinInliers))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LowerScale, other.LowerScale))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(UpperScale, other.UpperScale))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LimitRotation, other.LimitRotation))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierThreshold, other.InlierThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracInlierThreshold, other.FracInlierThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StrictInlierThreshold, other.StrictInlierThreshold))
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
				if (HasOnlyStableInput)
				{
					num ^= OnlyStableInput.GetHashCode();
				}
				if (HasMinInlierFraction)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinInlierFraction);
				}
				if (HasMinInliers)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinInliers);
				}
				if (HasLowerScale)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LowerScale);
				}
				if (HasUpperScale)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(UpperScale);
				}
				if (HasLimitRotation)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LimitRotation);
				}
				if (HasInlierThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierThreshold);
				}
				if (HasFracInlierThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracInlierThreshold);
				}
				if (HasStrictInlierThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StrictInlierThreshold);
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
				if (HasOnlyStableInput)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteBool(OnlyStableInput);
				}
				if (HasMinInlierFraction)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(MinInlierFraction);
				}
				if (HasMinInliers)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(MinInliers);
				}
				if (HasLowerScale)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(LowerScale);
				}
				if (HasUpperScale)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(UpperScale);
				}
				if (HasLimitRotation)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)53);
					((WriteContext)(ref output)).WriteFloat(LimitRotation);
				}
				if (HasInlierThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)61);
					((WriteContext)(ref output)).WriteFloat(InlierThreshold);
				}
				if (HasFracInlierThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)69);
					((WriteContext)(ref output)).WriteFloat(FracInlierThreshold);
				}
				if (HasStrictInlierThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)77);
					((WriteContext)(ref output)).WriteFloat(StrictInlierThreshold);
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
				if (HasOnlyStableInput)
				{
					num += 2;
				}
				if (HasMinInlierFraction)
				{
					num += 5;
				}
				if (HasMinInliers)
				{
					num += 5;
				}
				if (HasLowerScale)
				{
					num += 5;
				}
				if (HasUpperScale)
				{
					num += 5;
				}
				if (HasLimitRotation)
				{
					num += 5;
				}
				if (HasInlierThreshold)
				{
					num += 5;
				}
				if (HasFracInlierThreshold)
				{
					num += 5;
				}
				if (HasStrictInlierThreshold)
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
			public void MergeFrom(SimilarityBounds other)
			{
				if (other != null)
				{
					if (other.HasOnlyStableInput)
					{
						OnlyStableInput = other.OnlyStableInput;
					}
					if (other.HasMinInlierFraction)
					{
						MinInlierFraction = other.MinInlierFraction;
					}
					if (other.HasMinInliers)
					{
						MinInliers = other.MinInliers;
					}
					if (other.HasLowerScale)
					{
						LowerScale = other.LowerScale;
					}
					if (other.HasUpperScale)
					{
						UpperScale = other.UpperScale;
					}
					if (other.HasLimitRotation)
					{
						LimitRotation = other.LimitRotation;
					}
					if (other.HasInlierThreshold)
					{
						InlierThreshold = other.InlierThreshold;
					}
					if (other.HasFracInlierThreshold)
					{
						FracInlierThreshold = other.FracInlierThreshold;
					}
					if (other.HasStrictInlierThreshold)
					{
						StrictInlierThreshold = other.StrictInlierThreshold;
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
						OnlyStableInput = ((ParseContext)(ref input)).ReadBool();
						break;
					case 21u:
						MinInlierFraction = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						MinInliers = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						LowerScale = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						UpperScale = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 53u:
						LimitRotation = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 61u:
						InlierThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 69u:
						FracInlierThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 77u:
						StrictInlierThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class HomographyBounds : IMessage<HomographyBounds>, IMessage, IEquatable<HomographyBounds>, IDeepCloneable<HomographyBounds>, IBufferMessage
		{
			private static readonly MessageParser<HomographyBounds> _parser = new MessageParser<HomographyBounds>((Func<HomographyBounds>)(() => new HomographyBounds()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int LowerScaleFieldNumber = 1;

			private static readonly float LowerScaleDefaultValue = 0.8f;

			private float lowerScale_;

			public const int UpperScaleFieldNumber = 2;

			private static readonly float UpperScaleDefaultValue = 1.25f;

			private float upperScale_;

			public const int LimitRotationFieldNumber = 3;

			private static readonly float LimitRotationDefaultValue = 0.25f;

			private float limitRotation_;

			public const int LimitPerspectiveFieldNumber = 4;

			private static readonly float LimitPerspectiveDefaultValue = 0.0004f;

			private float limitPerspective_;

			public const int RegistrationThresholdFieldNumber = 5;

			private static readonly float RegistrationThresholdDefaultValue = 0.1f;

			private float registrationThreshold_;

			public const int FracRegistrationThresholdFieldNumber = 8;

			private static readonly float FracRegistrationThresholdDefaultValue = 0f;

			private float fracRegistrationThreshold_;

			public const int MinInlierCoverageFieldNumber = 6;

			private static readonly float MinInlierCoverageDefaultValue = 0.3f;

			private float minInlierCoverage_;

			public const int FracInlierThresholdFieldNumber = 7;

			private static readonly float FracInlierThresholdDefaultValue = 0.002f;

			private float fracInlierThreshold_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HomographyBounds> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[7];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LowerScale
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return lowerScale_;
					}
					return LowerScaleDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					lowerScale_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLowerScale => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float UpperScale
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return upperScale_;
					}
					return UpperScaleDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					upperScale_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasUpperScale => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LimitRotation
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return limitRotation_;
					}
					return LimitRotationDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					limitRotation_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLimitRotation => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LimitPerspective
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return limitPerspective_;
					}
					return LimitPerspectiveDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					limitPerspective_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLimitPerspective => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float RegistrationThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return registrationThreshold_;
					}
					return RegistrationThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					registrationThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRegistrationThreshold => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FracRegistrationThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 0x80u) != 0)
					{
						return fracRegistrationThreshold_;
					}
					return FracRegistrationThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 128;
					fracRegistrationThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFracRegistrationThreshold => (_hasBits0 & 0x80) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinInlierCoverage
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return minInlierCoverage_;
					}
					return MinInlierCoverageDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					minInlierCoverage_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinInlierCoverage => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FracInlierThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 0x40u) != 0)
					{
						return fracInlierThreshold_;
					}
					return FracInlierThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 64;
					fracInlierThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFracInlierThreshold => (_hasBits0 & 0x40) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HomographyBounds()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HomographyBounds(HomographyBounds other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				lowerScale_ = other.lowerScale_;
				upperScale_ = other.upperScale_;
				limitRotation_ = other.limitRotation_;
				limitPerspective_ = other.limitPerspective_;
				registrationThreshold_ = other.registrationThreshold_;
				fracRegistrationThreshold_ = other.fracRegistrationThreshold_;
				minInlierCoverage_ = other.minInlierCoverage_;
				fracInlierThreshold_ = other.fracInlierThreshold_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HomographyBounds Clone()
			{
				return new HomographyBounds(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLowerScale()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearUpperScale()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLimitRotation()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLimitPerspective()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRegistrationThreshold()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFracRegistrationThreshold()
			{
				_hasBits0 &= -129;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinInlierCoverage()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFracInlierThreshold()
			{
				_hasBits0 &= -65;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as HomographyBounds);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HomographyBounds other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LowerScale, other.LowerScale))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(UpperScale, other.UpperScale))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LimitRotation, other.LimitRotation))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LimitPerspective, other.LimitPerspective))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RegistrationThreshold, other.RegistrationThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracRegistrationThreshold, other.FracRegistrationThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinInlierCoverage, other.MinInlierCoverage))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracInlierThreshold, other.FracInlierThreshold))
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
				if (HasLowerScale)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LowerScale);
				}
				if (HasUpperScale)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(UpperScale);
				}
				if (HasLimitRotation)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LimitRotation);
				}
				if (HasLimitPerspective)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LimitPerspective);
				}
				if (HasRegistrationThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RegistrationThreshold);
				}
				if (HasFracRegistrationThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracRegistrationThreshold);
				}
				if (HasMinInlierCoverage)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinInlierCoverage);
				}
				if (HasFracInlierThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracInlierThreshold);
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
				if (HasLowerScale)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(LowerScale);
				}
				if (HasUpperScale)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(UpperScale);
				}
				if (HasLimitRotation)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(LimitRotation);
				}
				if (HasLimitPerspective)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(LimitPerspective);
				}
				if (HasRegistrationThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(RegistrationThreshold);
				}
				if (HasMinInlierCoverage)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)53);
					((WriteContext)(ref output)).WriteFloat(MinInlierCoverage);
				}
				if (HasFracInlierThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)61);
					((WriteContext)(ref output)).WriteFloat(FracInlierThreshold);
				}
				if (HasFracRegistrationThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)69);
					((WriteContext)(ref output)).WriteFloat(FracRegistrationThreshold);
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
				if (HasLowerScale)
				{
					num += 5;
				}
				if (HasUpperScale)
				{
					num += 5;
				}
				if (HasLimitRotation)
				{
					num += 5;
				}
				if (HasLimitPerspective)
				{
					num += 5;
				}
				if (HasRegistrationThreshold)
				{
					num += 5;
				}
				if (HasFracRegistrationThreshold)
				{
					num += 5;
				}
				if (HasMinInlierCoverage)
				{
					num += 5;
				}
				if (HasFracInlierThreshold)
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
			public void MergeFrom(HomographyBounds other)
			{
				if (other != null)
				{
					if (other.HasLowerScale)
					{
						LowerScale = other.LowerScale;
					}
					if (other.HasUpperScale)
					{
						UpperScale = other.UpperScale;
					}
					if (other.HasLimitRotation)
					{
						LimitRotation = other.LimitRotation;
					}
					if (other.HasLimitPerspective)
					{
						LimitPerspective = other.LimitPerspective;
					}
					if (other.HasRegistrationThreshold)
					{
						RegistrationThreshold = other.RegistrationThreshold;
					}
					if (other.HasFracRegistrationThreshold)
					{
						FracRegistrationThreshold = other.FracRegistrationThreshold;
					}
					if (other.HasMinInlierCoverage)
					{
						MinInlierCoverage = other.MinInlierCoverage;
					}
					if (other.HasFracInlierThreshold)
					{
						FracInlierThreshold = other.FracInlierThreshold;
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
						LowerScale = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						UpperScale = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						LimitRotation = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						LimitPerspective = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						RegistrationThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 53u:
						MinInlierCoverage = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 61u:
						FracInlierThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 69u:
						FracRegistrationThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class MixtureHomographyBounds : IMessage<MixtureHomographyBounds>, IMessage, IEquatable<MixtureHomographyBounds>, IDeepCloneable<MixtureHomographyBounds>, IBufferMessage
		{
			private static readonly MessageParser<MixtureHomographyBounds> _parser = new MessageParser<MixtureHomographyBounds>((Func<MixtureHomographyBounds>)(() => new MixtureHomographyBounds()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MinInlierCoverageFieldNumber = 1;

			private static readonly float MinInlierCoverageDefaultValue = 0.4f;

			private float minInlierCoverage_;

			public const int MaxAdjacentOutlierBlocksFieldNumber = 2;

			private static readonly int MaxAdjacentOutlierBlocksDefaultValue = 5;

			private int maxAdjacentOutlierBlocks_;

			public const int MaxAdjacentEmptyBlocksFieldNumber = 3;

			private static readonly int MaxAdjacentEmptyBlocksDefaultValue = 3;

			private int maxAdjacentEmptyBlocks_;

			public const int FracInlierThresholdFieldNumber = 7;

			private static readonly float FracInlierThresholdDefaultValue = 0.0025f;

			private float fracInlierThreshold_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MixtureHomographyBounds> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[8];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinInlierCoverage
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return minInlierCoverage_;
					}
					return MinInlierCoverageDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					minInlierCoverage_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinInlierCoverage => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MaxAdjacentOutlierBlocks
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return maxAdjacentOutlierBlocks_;
					}
					return MaxAdjacentOutlierBlocksDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					maxAdjacentOutlierBlocks_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxAdjacentOutlierBlocks => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MaxAdjacentEmptyBlocks
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return maxAdjacentEmptyBlocks_;
					}
					return MaxAdjacentEmptyBlocksDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					maxAdjacentEmptyBlocks_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxAdjacentEmptyBlocks => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FracInlierThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return fracInlierThreshold_;
					}
					return FracInlierThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					fracInlierThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFracInlierThreshold => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MixtureHomographyBounds()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MixtureHomographyBounds(MixtureHomographyBounds other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				minInlierCoverage_ = other.minInlierCoverage_;
				maxAdjacentOutlierBlocks_ = other.maxAdjacentOutlierBlocks_;
				maxAdjacentEmptyBlocks_ = other.maxAdjacentEmptyBlocks_;
				fracInlierThreshold_ = other.fracInlierThreshold_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MixtureHomographyBounds Clone()
			{
				return new MixtureHomographyBounds(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinInlierCoverage()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxAdjacentOutlierBlocks()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxAdjacentEmptyBlocks()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFracInlierThreshold()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as MixtureHomographyBounds);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MixtureHomographyBounds other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinInlierCoverage, other.MinInlierCoverage))
				{
					return false;
				}
				if (MaxAdjacentOutlierBlocks != other.MaxAdjacentOutlierBlocks)
				{
					return false;
				}
				if (MaxAdjacentEmptyBlocks != other.MaxAdjacentEmptyBlocks)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracInlierThreshold, other.FracInlierThreshold))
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
				if (HasMinInlierCoverage)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinInlierCoverage);
				}
				if (HasMaxAdjacentOutlierBlocks)
				{
					num ^= MaxAdjacentOutlierBlocks.GetHashCode();
				}
				if (HasMaxAdjacentEmptyBlocks)
				{
					num ^= MaxAdjacentEmptyBlocks.GetHashCode();
				}
				if (HasFracInlierThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracInlierThreshold);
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
				if (HasMinInlierCoverage)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(MinInlierCoverage);
				}
				if (HasMaxAdjacentOutlierBlocks)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(MaxAdjacentOutlierBlocks);
				}
				if (HasMaxAdjacentEmptyBlocks)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(MaxAdjacentEmptyBlocks);
				}
				if (HasFracInlierThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)61);
					((WriteContext)(ref output)).WriteFloat(FracInlierThreshold);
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
				if (HasMinInlierCoverage)
				{
					num += 5;
				}
				if (HasMaxAdjacentOutlierBlocks)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MaxAdjacentOutlierBlocks);
				}
				if (HasMaxAdjacentEmptyBlocks)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MaxAdjacentEmptyBlocks);
				}
				if (HasFracInlierThreshold)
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
			public void MergeFrom(MixtureHomographyBounds other)
			{
				if (other != null)
				{
					if (other.HasMinInlierCoverage)
					{
						MinInlierCoverage = other.MinInlierCoverage;
					}
					if (other.HasMaxAdjacentOutlierBlocks)
					{
						MaxAdjacentOutlierBlocks = other.MaxAdjacentOutlierBlocks;
					}
					if (other.HasMaxAdjacentEmptyBlocks)
					{
						MaxAdjacentEmptyBlocks = other.MaxAdjacentEmptyBlocks;
					}
					if (other.HasFracInlierThreshold)
					{
						FracInlierThreshold = other.FracInlierThreshold;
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
						MinInlierCoverage = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 16u:
						MaxAdjacentOutlierBlocks = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						MaxAdjacentEmptyBlocks = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 61u:
						FracInlierThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class OverlayDetectionOptions : IMessage<OverlayDetectionOptions>, IMessage, IEquatable<OverlayDetectionOptions>, IDeepCloneable<OverlayDetectionOptions>, IBufferMessage
		{
			private static readonly MessageParser<OverlayDetectionOptions> _parser = new MessageParser<OverlayDetectionOptions>((Func<OverlayDetectionOptions>)(() => new OverlayDetectionOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int AnalysisMaskSizeFieldNumber = 1;

			private static readonly int AnalysisMaskSizeDefaultValue = 10;

			private int analysisMaskSize_;

			public const int StrictNearZeroMotionFieldNumber = 2;

			private static readonly float StrictNearZeroMotionDefaultValue = 0.2f;

			private float strictNearZeroMotion_;

			public const int StrictMaxTranslationRatioFieldNumber = 3;

			private static readonly float StrictMaxTranslationRatioDefaultValue = 0.2f;

			private float strictMaxTranslationRatio_;

			public const int StrictMinTexturednessFieldNumber = 5;

			private static readonly float StrictMinTexturednessDefaultValue = 0.1f;

			private float strictMinTexturedness_;

			public const int LooseNearZeroMotionFieldNumber = 4;

			private static readonly float LooseNearZeroMotionDefaultValue = 1f;

			private float looseNearZeroMotion_;

			public const int OverlayMinRatioFieldNumber = 6;

			private static readonly float OverlayMinRatioDefaultValue = 0.3f;

			private float overlayMinRatio_;

			public const int OverlayMinFeaturesFieldNumber = 7;

			private static readonly float OverlayMinFeaturesDefaultValue = 10f;

			private float overlayMinFeatures_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OverlayDetectionOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[9];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int AnalysisMaskSize
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return analysisMaskSize_;
					}
					return AnalysisMaskSizeDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					analysisMaskSize_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasAnalysisMaskSize => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float StrictNearZeroMotion
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return strictNearZeroMotion_;
					}
					return StrictNearZeroMotionDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					strictNearZeroMotion_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStrictNearZeroMotion => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float StrictMaxTranslationRatio
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return strictMaxTranslationRatio_;
					}
					return StrictMaxTranslationRatioDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					strictMaxTranslationRatio_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStrictMaxTranslationRatio => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float StrictMinTexturedness
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return strictMinTexturedness_;
					}
					return StrictMinTexturednessDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					strictMinTexturedness_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStrictMinTexturedness => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LooseNearZeroMotion
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return looseNearZeroMotion_;
					}
					return LooseNearZeroMotionDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					looseNearZeroMotion_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLooseNearZeroMotion => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float OverlayMinRatio
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return overlayMinRatio_;
					}
					return OverlayMinRatioDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					overlayMinRatio_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasOverlayMinRatio => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float OverlayMinFeatures
			{
				get
				{
					if (((uint)_hasBits0 & 0x40u) != 0)
					{
						return overlayMinFeatures_;
					}
					return OverlayMinFeaturesDefaultValue;
				}
				set
				{
					_hasBits0 |= 64;
					overlayMinFeatures_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasOverlayMinFeatures => (_hasBits0 & 0x40) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OverlayDetectionOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OverlayDetectionOptions(OverlayDetectionOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				analysisMaskSize_ = other.analysisMaskSize_;
				strictNearZeroMotion_ = other.strictNearZeroMotion_;
				strictMaxTranslationRatio_ = other.strictMaxTranslationRatio_;
				strictMinTexturedness_ = other.strictMinTexturedness_;
				looseNearZeroMotion_ = other.looseNearZeroMotion_;
				overlayMinRatio_ = other.overlayMinRatio_;
				overlayMinFeatures_ = other.overlayMinFeatures_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OverlayDetectionOptions Clone()
			{
				return new OverlayDetectionOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearAnalysisMaskSize()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStrictNearZeroMotion()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStrictMaxTranslationRatio()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStrictMinTexturedness()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLooseNearZeroMotion()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearOverlayMinRatio()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearOverlayMinFeatures()
			{
				_hasBits0 &= -65;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as OverlayDetectionOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OverlayDetectionOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (AnalysisMaskSize != other.AnalysisMaskSize)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StrictNearZeroMotion, other.StrictNearZeroMotion))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StrictMaxTranslationRatio, other.StrictMaxTranslationRatio))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StrictMinTexturedness, other.StrictMinTexturedness))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LooseNearZeroMotion, other.LooseNearZeroMotion))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(OverlayMinRatio, other.OverlayMinRatio))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(OverlayMinFeatures, other.OverlayMinFeatures))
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
				if (HasAnalysisMaskSize)
				{
					num ^= AnalysisMaskSize.GetHashCode();
				}
				if (HasStrictNearZeroMotion)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StrictNearZeroMotion);
				}
				if (HasStrictMaxTranslationRatio)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StrictMaxTranslationRatio);
				}
				if (HasStrictMinTexturedness)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StrictMinTexturedness);
				}
				if (HasLooseNearZeroMotion)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LooseNearZeroMotion);
				}
				if (HasOverlayMinRatio)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(OverlayMinRatio);
				}
				if (HasOverlayMinFeatures)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(OverlayMinFeatures);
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
				if (HasAnalysisMaskSize)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(AnalysisMaskSize);
				}
				if (HasStrictNearZeroMotion)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(StrictNearZeroMotion);
				}
				if (HasStrictMaxTranslationRatio)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(StrictMaxTranslationRatio);
				}
				if (HasLooseNearZeroMotion)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(LooseNearZeroMotion);
				}
				if (HasStrictMinTexturedness)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(StrictMinTexturedness);
				}
				if (HasOverlayMinRatio)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)53);
					((WriteContext)(ref output)).WriteFloat(OverlayMinRatio);
				}
				if (HasOverlayMinFeatures)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)61);
					((WriteContext)(ref output)).WriteFloat(OverlayMinFeatures);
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
				if (HasAnalysisMaskSize)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(AnalysisMaskSize);
				}
				if (HasStrictNearZeroMotion)
				{
					num += 5;
				}
				if (HasStrictMaxTranslationRatio)
				{
					num += 5;
				}
				if (HasStrictMinTexturedness)
				{
					num += 5;
				}
				if (HasLooseNearZeroMotion)
				{
					num += 5;
				}
				if (HasOverlayMinRatio)
				{
					num += 5;
				}
				if (HasOverlayMinFeatures)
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
			public void MergeFrom(OverlayDetectionOptions other)
			{
				if (other != null)
				{
					if (other.HasAnalysisMaskSize)
					{
						AnalysisMaskSize = other.AnalysisMaskSize;
					}
					if (other.HasStrictNearZeroMotion)
					{
						StrictNearZeroMotion = other.StrictNearZeroMotion;
					}
					if (other.HasStrictMaxTranslationRatio)
					{
						StrictMaxTranslationRatio = other.StrictMaxTranslationRatio;
					}
					if (other.HasStrictMinTexturedness)
					{
						StrictMinTexturedness = other.StrictMinTexturedness;
					}
					if (other.HasLooseNearZeroMotion)
					{
						LooseNearZeroMotion = other.LooseNearZeroMotion;
					}
					if (other.HasOverlayMinRatio)
					{
						OverlayMinRatio = other.OverlayMinRatio;
					}
					if (other.HasOverlayMinFeatures)
					{
						OverlayMinFeatures = other.OverlayMinFeatures;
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
						AnalysisMaskSize = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 21u:
						StrictNearZeroMotion = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						StrictMaxTranslationRatio = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						LooseNearZeroMotion = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						StrictMinTexturedness = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 53u:
						OverlayMinRatio = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 61u:
						OverlayMinFeatures = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class ShotBoundaryOptions : IMessage<ShotBoundaryOptions>, IMessage, IEquatable<ShotBoundaryOptions>, IDeepCloneable<ShotBoundaryOptions>, IBufferMessage
		{
			private static readonly MessageParser<ShotBoundaryOptions> _parser = new MessageParser<ShotBoundaryOptions>((Func<ShotBoundaryOptions>)(() => new ShotBoundaryOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MotionConsistencyThresholdFieldNumber = 1;

			private static readonly float MotionConsistencyThresholdDefaultValue = 0.02f;

			private float motionConsistencyThreshold_;

			public const int AppearanceConsistencyThresholdFieldNumber = 2;

			private static readonly float AppearanceConsistencyThresholdDefaultValue = 0.075f;

			private float appearanceConsistencyThreshold_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ShotBoundaryOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionEstimationOptions.Descriptor.NestedTypes[10];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MotionConsistencyThreshold
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return motionConsistencyThreshold_;
					}
					return MotionConsistencyThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					motionConsistencyThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMotionConsistencyThreshold => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float AppearanceConsistencyThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return appearanceConsistencyThreshold_;
					}
					return AppearanceConsistencyThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					appearanceConsistencyThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasAppearanceConsistencyThreshold => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ShotBoundaryOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ShotBoundaryOptions(ShotBoundaryOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				motionConsistencyThreshold_ = other.motionConsistencyThreshold_;
				appearanceConsistencyThreshold_ = other.appearanceConsistencyThreshold_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ShotBoundaryOptions Clone()
			{
				return new ShotBoundaryOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMotionConsistencyThreshold()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearAppearanceConsistencyThreshold()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as ShotBoundaryOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ShotBoundaryOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MotionConsistencyThreshold, other.MotionConsistencyThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AppearanceConsistencyThreshold, other.AppearanceConsistencyThreshold))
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
				if (HasMotionConsistencyThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MotionConsistencyThreshold);
				}
				if (HasAppearanceConsistencyThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AppearanceConsistencyThreshold);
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
				if (HasMotionConsistencyThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(MotionConsistencyThreshold);
				}
				if (HasAppearanceConsistencyThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(AppearanceConsistencyThreshold);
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
				if (HasMotionConsistencyThreshold)
				{
					num += 5;
				}
				if (HasAppearanceConsistencyThreshold)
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
			public void MergeFrom(ShotBoundaryOptions other)
			{
				if (other != null)
				{
					if (other.HasMotionConsistencyThreshold)
					{
						MotionConsistencyThreshold = other.MotionConsistencyThreshold;
					}
					if (other.HasAppearanceConsistencyThreshold)
					{
						AppearanceConsistencyThreshold = other.AppearanceConsistencyThreshold;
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
						MotionConsistencyThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						AppearanceConsistencyThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<MotionEstimationOptions> _parser = new MessageParser<MotionEstimationOptions>((Func<MotionEstimationOptions>)(() => new MotionEstimationOptions()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<MotionEstimationOptions> _extensions;

	private int _hasBits0;

	private int _hasBits1;

	public const int EstimateTranslationIrlsFieldNumber = 1;

	private static readonly bool EstimateTranslationIrlsDefaultValue = true;

	private bool estimateTranslationIrls_;

	public const int LinearSimilarityEstimationFieldNumber = 3;

	private static readonly Types.LinearSimilarityEstimation LinearSimilarityEstimationDefaultValue = Types.LinearSimilarityEstimation.EstimationLsIrls;

	private Types.LinearSimilarityEstimation linearSimilarityEstimation_;

	public const int AffineEstimationFieldNumber = 30;

	private static readonly Types.AffineEstimation AffineEstimationDefaultValue = Types.AffineEstimation.EstimationAffineNone;

	private Types.AffineEstimation affineEstimation_;

	public const int HomographyEstimationFieldNumber = 5;

	private static readonly Types.HomographyEstimation HomographyEstimationDefaultValue = Types.HomographyEstimation.EstimationHomogIrls;

	private Types.HomographyEstimation homographyEstimation_;

	public const int HomographyExactDenominatorScalingFieldNumber = 53;

	private static readonly bool HomographyExactDenominatorScalingDefaultValue = false;

	private bool homographyExactDenominatorScaling_;

	public const int UseExactHomographyEstimationFieldNumber = 54;

	private static readonly bool UseExactHomographyEstimationDefaultValue = true;

	private bool useExactHomographyEstimation_;

	public const int UseHighestAccuracyForNormalEquationsFieldNumber = 55;

	private static readonly bool UseHighestAccuracyForNormalEquationsDefaultValue = true;

	private bool useHighestAccuracyForNormalEquations_;

	public const int HomographyPerspectiveRegularizerFieldNumber = 61;

	private static readonly float HomographyPerspectiveRegularizerDefaultValue = 0f;

	private float homographyPerspectiveRegularizer_;

	public const int MixHomographyEstimationFieldNumber = 12;

	private static readonly Types.MixtureHomographyEstimation MixHomographyEstimationDefaultValue = Types.MixtureHomographyEstimation.EstimationHomogMixNone;

	private Types.MixtureHomographyEstimation mixHomographyEstimation_;

	public const int NumMixturesFieldNumber = 13;

	private static readonly int NumMixturesDefaultValue = 10;

	private int numMixtures_;

	public const int MixtureRowSigmaFieldNumber = 14;

	private static readonly float MixtureRowSigmaDefaultValue = 0.1f;

	private float mixtureRowSigma_;

	public const int MixtureRegularizerFieldNumber = 15;

	private static readonly float MixtureRegularizerDefaultValue = 0.0001f;

	private float mixtureRegularizer_;

	public const int MixtureRegularizerLevelsFieldNumber = 42;

	private static readonly float MixtureRegularizerLevelsDefaultValue = 3f;

	private float mixtureRegularizerLevels_;

	public const int MixtureRegularizerBaseFieldNumber = 43;

	private static readonly float MixtureRegularizerBaseDefaultValue = 2.2f;

	private float mixtureRegularizerBase_;

	public const int MixtureRsAnalysisLevelFieldNumber = 44;

	private static readonly int MixtureRsAnalysisLevelDefaultValue = 2;

	private int mixtureRsAnalysisLevel_;

	public const int IrlsRoundsFieldNumber = 17;

	private static readonly int IrlsRoundsDefaultValue = 10;

	private int irlsRounds_;

	public const int IrlsPriorScaleFieldNumber = 50;

	private static readonly float IrlsPriorScaleDefaultValue = 0.2f;

	private float irlsPriorScale_;

	public const int IrlsMotionMagnitudeFractionFieldNumber = 31;

	private static readonly float IrlsMotionMagnitudeFractionDefaultValue = 0.08f;

	private float irlsMotionMagnitudeFraction_;

	public const int IrlsMixtureFractionScaleFieldNumber = 68;

	private static readonly float IrlsMixtureFractionScaleDefaultValue = 1.5f;

	private float irlsMixtureFractionScale_;

	public const int IrlsWeightsPreinitializedFieldNumber = 39;

	private static readonly bool IrlsWeightsPreinitializedDefaultValue = false;

	private bool irlsWeightsPreinitialized_;

	public const int FilterInitializedIrlsWeightsFieldNumber = 67;

	private static readonly bool FilterInitializedIrlsWeightsDefaultValue = false;

	private bool filterInitializedIrlsWeights_;

	public const int IrlsInitializationFieldNumber = 56;

	private Types.IrlsOutlierInitialization irlsInitialization_;

	public const int FeatureDensityNormalizationFieldNumber = 62;

	private static readonly bool FeatureDensityNormalizationDefaultValue = false;

	private bool featureDensityNormalization_;

	public const int FeatureMaskSizeFieldNumber = 63;

	private static readonly int FeatureMaskSizeDefaultValue = 10;

	private int featureMaskSize_;

	public const int LongFeatureInitializationFieldNumber = 66;

	private Types.LongFeatureInitialization longFeatureInitialization_;

	public const int IrlsMaskOptionsFieldNumber = 57;

	private Types.IrlsMaskOptions irlsMaskOptions_;

	public const int JointTrackEstimationFieldNumber = 59;

	private Types.JointTrackEstimationOptions jointTrackEstimation_;

	public const int LongFeatureBiasOptionsFieldNumber = 64;

	private Types.LongFeatureBiasOptions longFeatureBiasOptions_;

	public const int EstimationPolicyFieldNumber = 58;

	private static readonly Types.EstimationPolicy EstimationPolicyDefaultValue = Types.EstimationPolicy.IndependentParallel;

	private Types.EstimationPolicy estimationPolicy_;

	public const int CoverageGridSizeFieldNumber = 51;

	private static readonly int CoverageGridSizeDefaultValue = 10;

	private int coverageGridSize_;

	public const int MixtureModelModeFieldNumber = 23;

	private static readonly Types.MixtureModelMode MixtureModelModeDefaultValue = Types.MixtureModelMode.SkewRotationMixture;

	private Types.MixtureModelMode mixtureModelMode_;

	public const int UseOnlyLinSimInliersForHomographyFieldNumber = 6;

	private static readonly bool UseOnlyLinSimInliersForHomographyDefaultValue = true;

	private bool useOnlyLinSimInliersForHomography_;

	public const int LinSimInlierThresholdFieldNumber = 20;

	private static readonly float LinSimInlierThresholdDefaultValue = 0.003f;

	private float linSimInlierThreshold_;

	public const int StableTranslationBoundsFieldNumber = 32;

	private Types.TranslationBounds stableTranslationBounds_;

	public const int StableSimilarityBoundsFieldNumber = 33;

	private Types.SimilarityBounds stableSimilarityBounds_;

	public const int StableHomographyBoundsFieldNumber = 11;

	private Types.HomographyBounds stableHomographyBounds_;

	public const int StableMixtureHomographyBoundsFieldNumber = 34;

	private Types.MixtureHomographyBounds stableMixtureHomographyBounds_;

	public const int StrictCoverageScaleFieldNumber = 41;

	private static readonly float StrictCoverageScaleDefaultValue = 1.333f;

	private float strictCoverageScale_;

	public const int LabelEmptyFramesAsValidFieldNumber = 22;

	private static readonly bool LabelEmptyFramesAsValidDefaultValue = true;

	private bool labelEmptyFramesAsValid_;

	public const int FeatureGridSizeFieldNumber = 24;

	private static readonly float FeatureGridSizeDefaultValue = 0.05f;

	private float featureGridSize_;

	public const int SpatialSigmaFieldNumber = 25;

	private static readonly float SpatialSigmaDefaultValue = 0.01f;

	private float spatialSigma_;

	public const int TemporalIrlsDiameterFieldNumber = 26;

	private static readonly int TemporalIrlsDiameterDefaultValue = 20;

	private int temporalIrlsDiameter_;

	public const int TemporalSigmaFieldNumber = 27;

	private static readonly float TemporalSigmaDefaultValue = 5f;

	private float temporalSigma_;

	public const int FeatureSigmaFieldNumber = 28;

	private static readonly float FeatureSigmaDefaultValue = 30f;

	private float featureSigma_;

	public const int Filter5TapsFieldNumber = 29;

	private static readonly bool Filter5TapsDefaultValue = false;

	private bool filter5Taps_;

	public const int FrameConfidenceWeightingFieldNumber = 48;

	private static readonly bool FrameConfidenceWeightingDefaultValue = true;

	private bool frameConfidenceWeighting_;

	public const int ResetConfidenceThresholdFieldNumber = 49;

	private static readonly float ResetConfidenceThresholdDefaultValue = 0.4f;

	private float resetConfidenceThreshold_;

	public const int IrlsWeightFilterFieldNumber = 35;

	private static readonly Types.IRLSWeightFilter IrlsWeightFilterDefaultValue = Types.IRLSWeightFilter.IrlsFilterNone;

	private Types.IRLSWeightFilter irlsWeightFilter_;

	public const int OverlayDetectionFieldNumber = 36;

	private static readonly bool OverlayDetectionDefaultValue = false;

	private bool overlayDetection_;

	public const int OverlayAnalysisChunkSizeFieldNumber = 37;

	private static readonly int OverlayAnalysisChunkSizeDefaultValue = 8;

	private int overlayAnalysisChunkSize_;

	public const int OverlayDetectionOptionsFieldNumber = 38;

	private Types.OverlayDetectionOptions overlayDetectionOptions_;

	public const int ShotBoundaryOptionsFieldNumber = 60;

	private Types.ShotBoundaryOptions shotBoundaryOptions_;

	public const int OutputRefinedIrlsWeightsFieldNumber = 40;

	private static readonly bool OutputRefinedIrlsWeightsDefaultValue = true;

	private bool outputRefinedIrlsWeights_;

	public const int HomographyIrlsWeightInitializationFieldNumber = 45;

	private static readonly Types.HomographyIrlsWeightInitialization HomographyIrlsWeightInitializationDefaultValue = Types.HomographyIrlsWeightInitialization.IrlsWeightPerimeterGaussian;

	private Types.HomographyIrlsWeightInitialization homographyIrlsWeightInitialization_;

	public const int IrlsUseL0NormFieldNumber = 46;

	private static readonly bool IrlsUseL0NormDefaultValue = true;

	private bool irlsUseL0Norm_;

	public const int DomainLimitedIrlsScalingFieldNumber = 65;

	private static readonly bool DomainLimitedIrlsScalingDefaultValue = false;

	private bool domainLimitedIrlsScaling_;

	public const int DeactivateStableMotionEstimationFieldNumber = 47;

	private static readonly bool DeactivateStableMotionEstimationDefaultValue = false;

	private bool deactivateStableMotionEstimation_;

	public const int ProjectValidMotionsDownFieldNumber = 52;

	private static readonly bool ProjectValidMotionsDownDefaultValue = false;

	private bool projectValidMotionsDown_;

	public const int EstimateSimilarityFieldNumber = 2;

	private static readonly bool EstimateSimilarityDefaultValue = false;

	private bool estimateSimilarity_;

	private ExtensionSet<MotionEstimationOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotionEstimationOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionEstimationReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EstimateTranslationIrls
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return estimateTranslationIrls_;
			}
			return EstimateTranslationIrlsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			estimateTranslationIrls_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEstimateTranslationIrls => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.LinearSimilarityEstimation LinearSimilarityEstimation
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return linearSimilarityEstimation_;
			}
			return LinearSimilarityEstimationDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			linearSimilarityEstimation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLinearSimilarityEstimation => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.AffineEstimation AffineEstimation
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000u) != 0)
			{
				return affineEstimation_;
			}
			return AffineEstimationDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			affineEstimation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAffineEstimation => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.HomographyEstimation HomographyEstimation
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return homographyEstimation_;
			}
			return HomographyEstimationDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			homographyEstimation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHomographyEstimation => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HomographyExactDenominatorScaling
	{
		get
		{
			if (((uint)_hasBits1 & 0x40u) != 0)
			{
				return homographyExactDenominatorScaling_;
			}
			return HomographyExactDenominatorScalingDefaultValue;
		}
		set
		{
			_hasBits1 |= 64;
			homographyExactDenominatorScaling_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHomographyExactDenominatorScaling => (_hasBits1 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseExactHomographyEstimation
	{
		get
		{
			if (((uint)_hasBits1 & 0x80u) != 0)
			{
				return useExactHomographyEstimation_;
			}
			return UseExactHomographyEstimationDefaultValue;
		}
		set
		{
			_hasBits1 |= 128;
			useExactHomographyEstimation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseExactHomographyEstimation => (_hasBits1 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseHighestAccuracyForNormalEquations
	{
		get
		{
			if (((uint)_hasBits1 & 0x100u) != 0)
			{
				return useHighestAccuracyForNormalEquations_;
			}
			return UseHighestAccuracyForNormalEquationsDefaultValue;
		}
		set
		{
			_hasBits1 |= 256;
			useHighestAccuracyForNormalEquations_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseHighestAccuracyForNormalEquations => (_hasBits1 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HomographyPerspectiveRegularizer
	{
		get
		{
			if (((uint)_hasBits1 & 0x400u) != 0)
			{
				return homographyPerspectiveRegularizer_;
			}
			return HomographyPerspectiveRegularizerDefaultValue;
		}
		set
		{
			_hasBits1 |= 1024;
			homographyPerspectiveRegularizer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHomographyPerspectiveRegularizer => (_hasBits1 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MixtureHomographyEstimation MixHomographyEstimation
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return mixHomographyEstimation_;
			}
			return MixHomographyEstimationDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			mixHomographyEstimation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixHomographyEstimation => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumMixtures
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return numMixtures_;
			}
			return NumMixturesDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			numMixtures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumMixtures => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MixtureRowSigma
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return mixtureRowSigma_;
			}
			return MixtureRowSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			mixtureRowSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixtureRowSigma => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MixtureRegularizer
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return mixtureRegularizer_;
			}
			return MixtureRegularizerDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			mixtureRegularizer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixtureRegularizer => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MixtureRegularizerLevels
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000000u) != 0)
			{
				return mixtureRegularizerLevels_;
			}
			return MixtureRegularizerLevelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 134217728;
			mixtureRegularizerLevels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixtureRegularizerLevels => (_hasBits0 & 0x8000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MixtureRegularizerBase
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000000u) != 0)
			{
				return mixtureRegularizerBase_;
			}
			return MixtureRegularizerBaseDefaultValue;
		}
		set
		{
			_hasBits0 |= 268435456;
			mixtureRegularizerBase_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixtureRegularizerBase => (_hasBits0 & 0x10000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MixtureRsAnalysisLevel
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000000u) != 0)
			{
				return mixtureRsAnalysisLevel_;
			}
			return MixtureRsAnalysisLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 536870912;
			mixtureRsAnalysisLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixtureRsAnalysisLevel => (_hasBits0 & 0x20000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IrlsRounds
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return irlsRounds_;
			}
			return IrlsRoundsDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			irlsRounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsRounds => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float IrlsPriorScale
	{
		get
		{
			if (((uint)_hasBits1 & 8u) != 0)
			{
				return irlsPriorScale_;
			}
			return IrlsPriorScaleDefaultValue;
		}
		set
		{
			_hasBits1 |= 8;
			irlsPriorScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsPriorScale => (_hasBits1 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float IrlsMotionMagnitudeFraction
	{
		get
		{
			if (((uint)_hasBits0 & 0x100000u) != 0)
			{
				return irlsMotionMagnitudeFraction_;
			}
			return IrlsMotionMagnitudeFractionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			irlsMotionMagnitudeFraction_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsMotionMagnitudeFraction => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float IrlsMixtureFractionScale
	{
		get
		{
			if (((uint)_hasBits1 & 0x8000u) != 0)
			{
				return irlsMixtureFractionScale_;
			}
			return IrlsMixtureFractionScaleDefaultValue;
		}
		set
		{
			_hasBits1 |= 32768;
			irlsMixtureFractionScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsMixtureFractionScale => (_hasBits1 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IrlsWeightsPreinitialized
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000000u) != 0)
			{
				return irlsWeightsPreinitialized_;
			}
			return IrlsWeightsPreinitializedDefaultValue;
		}
		set
		{
			_hasBits0 |= 16777216;
			irlsWeightsPreinitialized_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsWeightsPreinitialized => (_hasBits0 & 0x1000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FilterInitializedIrlsWeights
	{
		get
		{
			if (((uint)_hasBits1 & 0x4000u) != 0)
			{
				return filterInitializedIrlsWeights_;
			}
			return FilterInitializedIrlsWeightsDefaultValue;
		}
		set
		{
			_hasBits1 |= 16384;
			filterInitializedIrlsWeights_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFilterInitializedIrlsWeights => (_hasBits1 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.IrlsOutlierInitialization IrlsInitialization
	{
		get
		{
			return irlsInitialization_;
		}
		set
		{
			irlsInitialization_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FeatureDensityNormalization
	{
		get
		{
			if (((uint)_hasBits1 & 0x800u) != 0)
			{
				return featureDensityNormalization_;
			}
			return FeatureDensityNormalizationDefaultValue;
		}
		set
		{
			_hasBits1 |= 2048;
			featureDensityNormalization_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFeatureDensityNormalization => (_hasBits1 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FeatureMaskSize
	{
		get
		{
			if (((uint)_hasBits1 & 0x1000u) != 0)
			{
				return featureMaskSize_;
			}
			return FeatureMaskSizeDefaultValue;
		}
		set
		{
			_hasBits1 |= 4096;
			featureMaskSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFeatureMaskSize => (_hasBits1 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.LongFeatureInitialization LongFeatureInitialization
	{
		get
		{
			return longFeatureInitialization_;
		}
		set
		{
			longFeatureInitialization_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.IrlsMaskOptions IrlsMaskOptions
	{
		get
		{
			return irlsMaskOptions_;
		}
		set
		{
			irlsMaskOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.JointTrackEstimationOptions JointTrackEstimation
	{
		get
		{
			return jointTrackEstimation_;
		}
		set
		{
			jointTrackEstimation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.LongFeatureBiasOptions LongFeatureBiasOptions
	{
		get
		{
			return longFeatureBiasOptions_;
		}
		set
		{
			longFeatureBiasOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.EstimationPolicy EstimationPolicy
	{
		get
		{
			if (((uint)_hasBits1 & 0x200u) != 0)
			{
				return estimationPolicy_;
			}
			return EstimationPolicyDefaultValue;
		}
		set
		{
			_hasBits1 |= 512;
			estimationPolicy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEstimationPolicy => (_hasBits1 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CoverageGridSize
	{
		get
		{
			if (((uint)_hasBits1 & 0x10u) != 0)
			{
				return coverageGridSize_;
			}
			return CoverageGridSizeDefaultValue;
		}
		set
		{
			_hasBits1 |= 16;
			coverageGridSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCoverageGridSize => (_hasBits1 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MixtureModelMode MixtureModelMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return mixtureModelMode_;
			}
			return MixtureModelModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			mixtureModelMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixtureModelMode => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseOnlyLinSimInliersForHomography
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return useOnlyLinSimInliersForHomography_;
			}
			return UseOnlyLinSimInliersForHomographyDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			useOnlyLinSimInliersForHomography_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseOnlyLinSimInliersForHomography => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LinSimInlierThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return linSimInlierThreshold_;
			}
			return LinSimInlierThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			linSimInlierThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLinSimInlierThreshold => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.TranslationBounds StableTranslationBounds
	{
		get
		{
			return stableTranslationBounds_;
		}
		set
		{
			stableTranslationBounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.SimilarityBounds StableSimilarityBounds
	{
		get
		{
			return stableSimilarityBounds_;
		}
		set
		{
			stableSimilarityBounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.HomographyBounds StableHomographyBounds
	{
		get
		{
			return stableHomographyBounds_;
		}
		set
		{
			stableHomographyBounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MixtureHomographyBounds StableMixtureHomographyBounds
	{
		get
		{
			return stableMixtureHomographyBounds_;
		}
		set
		{
			stableMixtureHomographyBounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StrictCoverageScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000000u) != 0)
			{
				return strictCoverageScale_;
			}
			return StrictCoverageScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 67108864;
			strictCoverageScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStrictCoverageScale => (_hasBits0 & 0x4000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LabelEmptyFramesAsValid
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return labelEmptyFramesAsValid_;
			}
			return LabelEmptyFramesAsValidDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			labelEmptyFramesAsValid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLabelEmptyFramesAsValid => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FeatureGridSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return featureGridSize_;
			}
			return FeatureGridSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			featureGridSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFeatureGridSize => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SpatialSigma
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return spatialSigma_;
			}
			return SpatialSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			spatialSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSpatialSigma => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TemporalIrlsDiameter
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return temporalIrlsDiameter_;
			}
			return TemporalIrlsDiameterDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			temporalIrlsDiameter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTemporalIrlsDiameter => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TemporalSigma
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000u) != 0)
			{
				return temporalSigma_;
			}
			return TemporalSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			temporalSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTemporalSigma => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FeatureSigma
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000u) != 0)
			{
				return featureSigma_;
			}
			return FeatureSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			featureSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFeatureSigma => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Filter5Taps
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000u) != 0)
			{
				return filter5Taps_;
			}
			return Filter5TapsDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			filter5Taps_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFilter5Taps => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FrameConfidenceWeighting
	{
		get
		{
			if (((uint)_hasBits1 & 2u) != 0)
			{
				return frameConfidenceWeighting_;
			}
			return FrameConfidenceWeightingDefaultValue;
		}
		set
		{
			_hasBits1 |= 2;
			frameConfidenceWeighting_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameConfidenceWeighting => (_hasBits1 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ResetConfidenceThreshold
	{
		get
		{
			if (((uint)_hasBits1 & 4u) != 0)
			{
				return resetConfidenceThreshold_;
			}
			return ResetConfidenceThresholdDefaultValue;
		}
		set
		{
			_hasBits1 |= 4;
			resetConfidenceThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasResetConfidenceThreshold => (_hasBits1 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.IRLSWeightFilter IrlsWeightFilter
	{
		get
		{
			if (((uint)_hasBits0 & 0x200000u) != 0)
			{
				return irlsWeightFilter_;
			}
			return IrlsWeightFilterDefaultValue;
		}
		set
		{
			_hasBits0 |= 2097152;
			irlsWeightFilter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsWeightFilter => (_hasBits0 & 0x200000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OverlayDetection
	{
		get
		{
			if (((uint)_hasBits0 & 0x400000u) != 0)
			{
				return overlayDetection_;
			}
			return OverlayDetectionDefaultValue;
		}
		set
		{
			_hasBits0 |= 4194304;
			overlayDetection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOverlayDetection => (_hasBits0 & 0x400000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OverlayAnalysisChunkSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x800000u) != 0)
			{
				return overlayAnalysisChunkSize_;
			}
			return OverlayAnalysisChunkSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8388608;
			overlayAnalysisChunkSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOverlayAnalysisChunkSize => (_hasBits0 & 0x800000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.OverlayDetectionOptions OverlayDetectionOptions
	{
		get
		{
			return overlayDetectionOptions_;
		}
		set
		{
			overlayDetectionOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ShotBoundaryOptions ShotBoundaryOptions
	{
		get
		{
			return shotBoundaryOptions_;
		}
		set
		{
			shotBoundaryOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OutputRefinedIrlsWeights
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000000u) != 0)
			{
				return outputRefinedIrlsWeights_;
			}
			return OutputRefinedIrlsWeightsDefaultValue;
		}
		set
		{
			_hasBits0 |= 33554432;
			outputRefinedIrlsWeights_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputRefinedIrlsWeights => (_hasBits0 & 0x2000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.HomographyIrlsWeightInitialization HomographyIrlsWeightInitialization
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000000u) != 0)
			{
				return homographyIrlsWeightInitialization_;
			}
			return HomographyIrlsWeightInitializationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1073741824;
			homographyIrlsWeightInitialization_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHomographyIrlsWeightInitialization => (_hasBits0 & 0x40000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IrlsUseL0Norm
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000000u) != 0)
			{
				return irlsUseL0Norm_;
			}
			return IrlsUseL0NormDefaultValue;
		}
		set
		{
			_hasBits0 |= int.MinValue;
			irlsUseL0Norm_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsUseL0Norm => (_hasBits0 & int.MinValue) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DomainLimitedIrlsScaling
	{
		get
		{
			if (((uint)_hasBits1 & 0x2000u) != 0)
			{
				return domainLimitedIrlsScaling_;
			}
			return DomainLimitedIrlsScalingDefaultValue;
		}
		set
		{
			_hasBits1 |= 8192;
			domainLimitedIrlsScaling_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDomainLimitedIrlsScaling => (_hasBits1 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DeactivateStableMotionEstimation
	{
		get
		{
			if (((uint)_hasBits1 & (true ? 1u : 0u)) != 0)
			{
				return deactivateStableMotionEstimation_;
			}
			return DeactivateStableMotionEstimationDefaultValue;
		}
		set
		{
			_hasBits1 |= 1;
			deactivateStableMotionEstimation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDeactivateStableMotionEstimation => (_hasBits1 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ProjectValidMotionsDown
	{
		get
		{
			if (((uint)_hasBits1 & 0x20u) != 0)
			{
				return projectValidMotionsDown_;
			}
			return ProjectValidMotionsDownDefaultValue;
		}
		set
		{
			_hasBits1 |= 32;
			projectValidMotionsDown_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProjectValidMotionsDown => (_hasBits1 & 0x20) != 0;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EstimateSimilarity
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return estimateSimilarity_;
			}
			return EstimateSimilarityDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			estimateSimilarity_ = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEstimateSimilarity => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionEstimationOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionEstimationOptions(MotionEstimationOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		_hasBits1 = other._hasBits1;
		estimateTranslationIrls_ = other.estimateTranslationIrls_;
		linearSimilarityEstimation_ = other.linearSimilarityEstimation_;
		affineEstimation_ = other.affineEstimation_;
		homographyEstimation_ = other.homographyEstimation_;
		homographyExactDenominatorScaling_ = other.homographyExactDenominatorScaling_;
		useExactHomographyEstimation_ = other.useExactHomographyEstimation_;
		useHighestAccuracyForNormalEquations_ = other.useHighestAccuracyForNormalEquations_;
		homographyPerspectiveRegularizer_ = other.homographyPerspectiveRegularizer_;
		mixHomographyEstimation_ = other.mixHomographyEstimation_;
		numMixtures_ = other.numMixtures_;
		mixtureRowSigma_ = other.mixtureRowSigma_;
		mixtureRegularizer_ = other.mixtureRegularizer_;
		mixtureRegularizerLevels_ = other.mixtureRegularizerLevels_;
		mixtureRegularizerBase_ = other.mixtureRegularizerBase_;
		mixtureRsAnalysisLevel_ = other.mixtureRsAnalysisLevel_;
		irlsRounds_ = other.irlsRounds_;
		irlsPriorScale_ = other.irlsPriorScale_;
		irlsMotionMagnitudeFraction_ = other.irlsMotionMagnitudeFraction_;
		irlsMixtureFractionScale_ = other.irlsMixtureFractionScale_;
		irlsWeightsPreinitialized_ = other.irlsWeightsPreinitialized_;
		filterInitializedIrlsWeights_ = other.filterInitializedIrlsWeights_;
		irlsInitialization_ = ((other.irlsInitialization_ != null) ? other.irlsInitialization_.Clone() : null);
		featureDensityNormalization_ = other.featureDensityNormalization_;
		featureMaskSize_ = other.featureMaskSize_;
		longFeatureInitialization_ = ((other.longFeatureInitialization_ != null) ? other.longFeatureInitialization_.Clone() : null);
		irlsMaskOptions_ = ((other.irlsMaskOptions_ != null) ? other.irlsMaskOptions_.Clone() : null);
		jointTrackEstimation_ = ((other.jointTrackEstimation_ != null) ? other.jointTrackEstimation_.Clone() : null);
		longFeatureBiasOptions_ = ((other.longFeatureBiasOptions_ != null) ? other.longFeatureBiasOptions_.Clone() : null);
		estimationPolicy_ = other.estimationPolicy_;
		coverageGridSize_ = other.coverageGridSize_;
		mixtureModelMode_ = other.mixtureModelMode_;
		useOnlyLinSimInliersForHomography_ = other.useOnlyLinSimInliersForHomography_;
		linSimInlierThreshold_ = other.linSimInlierThreshold_;
		stableTranslationBounds_ = ((other.stableTranslationBounds_ != null) ? other.stableTranslationBounds_.Clone() : null);
		stableSimilarityBounds_ = ((other.stableSimilarityBounds_ != null) ? other.stableSimilarityBounds_.Clone() : null);
		stableHomographyBounds_ = ((other.stableHomographyBounds_ != null) ? other.stableHomographyBounds_.Clone() : null);
		stableMixtureHomographyBounds_ = ((other.stableMixtureHomographyBounds_ != null) ? other.stableMixtureHomographyBounds_.Clone() : null);
		strictCoverageScale_ = other.strictCoverageScale_;
		labelEmptyFramesAsValid_ = other.labelEmptyFramesAsValid_;
		featureGridSize_ = other.featureGridSize_;
		spatialSigma_ = other.spatialSigma_;
		temporalIrlsDiameter_ = other.temporalIrlsDiameter_;
		temporalSigma_ = other.temporalSigma_;
		featureSigma_ = other.featureSigma_;
		filter5Taps_ = other.filter5Taps_;
		frameConfidenceWeighting_ = other.frameConfidenceWeighting_;
		resetConfidenceThreshold_ = other.resetConfidenceThreshold_;
		irlsWeightFilter_ = other.irlsWeightFilter_;
		overlayDetection_ = other.overlayDetection_;
		overlayAnalysisChunkSize_ = other.overlayAnalysisChunkSize_;
		overlayDetectionOptions_ = ((other.overlayDetectionOptions_ != null) ? other.overlayDetectionOptions_.Clone() : null);
		shotBoundaryOptions_ = ((other.shotBoundaryOptions_ != null) ? other.shotBoundaryOptions_.Clone() : null);
		outputRefinedIrlsWeights_ = other.outputRefinedIrlsWeights_;
		homographyIrlsWeightInitialization_ = other.homographyIrlsWeightInitialization_;
		irlsUseL0Norm_ = other.irlsUseL0Norm_;
		domainLimitedIrlsScaling_ = other.domainLimitedIrlsScaling_;
		deactivateStableMotionEstimation_ = other.deactivateStableMotionEstimation_;
		projectValidMotionsDown_ = other.projectValidMotionsDown_;
		estimateSimilarity_ = other.estimateSimilarity_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<MotionEstimationOptions>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionEstimationOptions Clone()
	{
		return new MotionEstimationOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEstimateTranslationIrls()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLinearSimilarityEstimation()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAffineEstimation()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHomographyEstimation()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHomographyExactDenominatorScaling()
	{
		_hasBits1 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseExactHomographyEstimation()
	{
		_hasBits1 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseHighestAccuracyForNormalEquations()
	{
		_hasBits1 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHomographyPerspectiveRegularizer()
	{
		_hasBits1 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixHomographyEstimation()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumMixtures()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixtureRowSigma()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixtureRegularizer()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixtureRegularizerLevels()
	{
		_hasBits0 &= -134217729;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixtureRegularizerBase()
	{
		_hasBits0 &= -268435457;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixtureRsAnalysisLevel()
	{
		_hasBits0 &= -536870913;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsRounds()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsPriorScale()
	{
		_hasBits1 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsMotionMagnitudeFraction()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsMixtureFractionScale()
	{
		_hasBits1 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsWeightsPreinitialized()
	{
		_hasBits0 &= -16777217;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFilterInitializedIrlsWeights()
	{
		_hasBits1 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFeatureDensityNormalization()
	{
		_hasBits1 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFeatureMaskSize()
	{
		_hasBits1 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEstimationPolicy()
	{
		_hasBits1 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCoverageGridSize()
	{
		_hasBits1 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixtureModelMode()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseOnlyLinSimInliersForHomography()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLinSimInlierThreshold()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStrictCoverageScale()
	{
		_hasBits0 &= -67108865;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabelEmptyFramesAsValid()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFeatureGridSize()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSpatialSigma()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTemporalIrlsDiameter()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTemporalSigma()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFeatureSigma()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFilter5Taps()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameConfidenceWeighting()
	{
		_hasBits1 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearResetConfidenceThreshold()
	{
		_hasBits1 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsWeightFilter()
	{
		_hasBits0 &= -2097153;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOverlayDetection()
	{
		_hasBits0 &= -4194305;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOverlayAnalysisChunkSize()
	{
		_hasBits0 &= -8388609;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputRefinedIrlsWeights()
	{
		_hasBits0 &= -33554433;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHomographyIrlsWeightInitialization()
	{
		_hasBits0 &= -1073741825;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsUseL0Norm()
	{
		_hasBits0 &= int.MaxValue;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDomainLimitedIrlsScaling()
	{
		_hasBits1 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDeactivateStableMotionEstimation()
	{
		_hasBits1 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProjectValidMotionsDown()
	{
		_hasBits1 &= -33;
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEstimateSimilarity()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotionEstimationOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotionEstimationOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EstimateTranslationIrls != other.EstimateTranslationIrls)
		{
			return false;
		}
		if (LinearSimilarityEstimation != other.LinearSimilarityEstimation)
		{
			return false;
		}
		if (AffineEstimation != other.AffineEstimation)
		{
			return false;
		}
		if (HomographyEstimation != other.HomographyEstimation)
		{
			return false;
		}
		if (HomographyExactDenominatorScaling != other.HomographyExactDenominatorScaling)
		{
			return false;
		}
		if (UseExactHomographyEstimation != other.UseExactHomographyEstimation)
		{
			return false;
		}
		if (UseHighestAccuracyForNormalEquations != other.UseHighestAccuracyForNormalEquations)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HomographyPerspectiveRegularizer, other.HomographyPerspectiveRegularizer))
		{
			return false;
		}
		if (MixHomographyEstimation != other.MixHomographyEstimation)
		{
			return false;
		}
		if (NumMixtures != other.NumMixtures)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MixtureRowSigma, other.MixtureRowSigma))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MixtureRegularizer, other.MixtureRegularizer))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MixtureRegularizerLevels, other.MixtureRegularizerLevels))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MixtureRegularizerBase, other.MixtureRegularizerBase))
		{
			return false;
		}
		if (MixtureRsAnalysisLevel != other.MixtureRsAnalysisLevel)
		{
			return false;
		}
		if (IrlsRounds != other.IrlsRounds)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(IrlsPriorScale, other.IrlsPriorScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(IrlsMotionMagnitudeFraction, other.IrlsMotionMagnitudeFraction))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(IrlsMixtureFractionScale, other.IrlsMixtureFractionScale))
		{
			return false;
		}
		if (IrlsWeightsPreinitialized != other.IrlsWeightsPreinitialized)
		{
			return false;
		}
		if (FilterInitializedIrlsWeights != other.FilterInitializedIrlsWeights)
		{
			return false;
		}
		if (!object.Equals(IrlsInitialization, other.IrlsInitialization))
		{
			return false;
		}
		if (FeatureDensityNormalization != other.FeatureDensityNormalization)
		{
			return false;
		}
		if (FeatureMaskSize != other.FeatureMaskSize)
		{
			return false;
		}
		if (!object.Equals(LongFeatureInitialization, other.LongFeatureInitialization))
		{
			return false;
		}
		if (!object.Equals(IrlsMaskOptions, other.IrlsMaskOptions))
		{
			return false;
		}
		if (!object.Equals(JointTrackEstimation, other.JointTrackEstimation))
		{
			return false;
		}
		if (!object.Equals(LongFeatureBiasOptions, other.LongFeatureBiasOptions))
		{
			return false;
		}
		if (EstimationPolicy != other.EstimationPolicy)
		{
			return false;
		}
		if (CoverageGridSize != other.CoverageGridSize)
		{
			return false;
		}
		if (MixtureModelMode != other.MixtureModelMode)
		{
			return false;
		}
		if (UseOnlyLinSimInliersForHomography != other.UseOnlyLinSimInliersForHomography)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LinSimInlierThreshold, other.LinSimInlierThreshold))
		{
			return false;
		}
		if (!object.Equals(StableTranslationBounds, other.StableTranslationBounds))
		{
			return false;
		}
		if (!object.Equals(StableSimilarityBounds, other.StableSimilarityBounds))
		{
			return false;
		}
		if (!object.Equals(StableHomographyBounds, other.StableHomographyBounds))
		{
			return false;
		}
		if (!object.Equals(StableMixtureHomographyBounds, other.StableMixtureHomographyBounds))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StrictCoverageScale, other.StrictCoverageScale))
		{
			return false;
		}
		if (LabelEmptyFramesAsValid != other.LabelEmptyFramesAsValid)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FeatureGridSize, other.FeatureGridSize))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SpatialSigma, other.SpatialSigma))
		{
			return false;
		}
		if (TemporalIrlsDiameter != other.TemporalIrlsDiameter)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TemporalSigma, other.TemporalSigma))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FeatureSigma, other.FeatureSigma))
		{
			return false;
		}
		if (Filter5Taps != other.Filter5Taps)
		{
			return false;
		}
		if (FrameConfidenceWeighting != other.FrameConfidenceWeighting)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ResetConfidenceThreshold, other.ResetConfidenceThreshold))
		{
			return false;
		}
		if (IrlsWeightFilter != other.IrlsWeightFilter)
		{
			return false;
		}
		if (OverlayDetection != other.OverlayDetection)
		{
			return false;
		}
		if (OverlayAnalysisChunkSize != other.OverlayAnalysisChunkSize)
		{
			return false;
		}
		if (!object.Equals(OverlayDetectionOptions, other.OverlayDetectionOptions))
		{
			return false;
		}
		if (!object.Equals(ShotBoundaryOptions, other.ShotBoundaryOptions))
		{
			return false;
		}
		if (OutputRefinedIrlsWeights != other.OutputRefinedIrlsWeights)
		{
			return false;
		}
		if (HomographyIrlsWeightInitialization != other.HomographyIrlsWeightInitialization)
		{
			return false;
		}
		if (IrlsUseL0Norm != other.IrlsUseL0Norm)
		{
			return false;
		}
		if (DomainLimitedIrlsScaling != other.DomainLimitedIrlsScaling)
		{
			return false;
		}
		if (DeactivateStableMotionEstimation != other.DeactivateStableMotionEstimation)
		{
			return false;
		}
		if (ProjectValidMotionsDown != other.ProjectValidMotionsDown)
		{
			return false;
		}
		if (EstimateSimilarity != other.EstimateSimilarity)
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
		if (HasEstimateTranslationIrls)
		{
			num ^= EstimateTranslationIrls.GetHashCode();
		}
		if (HasLinearSimilarityEstimation)
		{
			num ^= LinearSimilarityEstimation.GetHashCode();
		}
		if (HasAffineEstimation)
		{
			num ^= AffineEstimation.GetHashCode();
		}
		if (HasHomographyEstimation)
		{
			num ^= HomographyEstimation.GetHashCode();
		}
		if (HasHomographyExactDenominatorScaling)
		{
			num ^= HomographyExactDenominatorScaling.GetHashCode();
		}
		if (HasUseExactHomographyEstimation)
		{
			num ^= UseExactHomographyEstimation.GetHashCode();
		}
		if (HasUseHighestAccuracyForNormalEquations)
		{
			num ^= UseHighestAccuracyForNormalEquations.GetHashCode();
		}
		if (HasHomographyPerspectiveRegularizer)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HomographyPerspectiveRegularizer);
		}
		if (HasMixHomographyEstimation)
		{
			num ^= MixHomographyEstimation.GetHashCode();
		}
		if (HasNumMixtures)
		{
			num ^= NumMixtures.GetHashCode();
		}
		if (HasMixtureRowSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MixtureRowSigma);
		}
		if (HasMixtureRegularizer)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MixtureRegularizer);
		}
		if (HasMixtureRegularizerLevels)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MixtureRegularizerLevels);
		}
		if (HasMixtureRegularizerBase)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MixtureRegularizerBase);
		}
		if (HasMixtureRsAnalysisLevel)
		{
			num ^= MixtureRsAnalysisLevel.GetHashCode();
		}
		if (HasIrlsRounds)
		{
			num ^= IrlsRounds.GetHashCode();
		}
		if (HasIrlsPriorScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(IrlsPriorScale);
		}
		if (HasIrlsMotionMagnitudeFraction)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(IrlsMotionMagnitudeFraction);
		}
		if (HasIrlsMixtureFractionScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(IrlsMixtureFractionScale);
		}
		if (HasIrlsWeightsPreinitialized)
		{
			num ^= IrlsWeightsPreinitialized.GetHashCode();
		}
		if (HasFilterInitializedIrlsWeights)
		{
			num ^= FilterInitializedIrlsWeights.GetHashCode();
		}
		if (irlsInitialization_ != null)
		{
			num ^= IrlsInitialization.GetHashCode();
		}
		if (HasFeatureDensityNormalization)
		{
			num ^= FeatureDensityNormalization.GetHashCode();
		}
		if (HasFeatureMaskSize)
		{
			num ^= FeatureMaskSize.GetHashCode();
		}
		if (longFeatureInitialization_ != null)
		{
			num ^= LongFeatureInitialization.GetHashCode();
		}
		if (irlsMaskOptions_ != null)
		{
			num ^= IrlsMaskOptions.GetHashCode();
		}
		if (jointTrackEstimation_ != null)
		{
			num ^= JointTrackEstimation.GetHashCode();
		}
		if (longFeatureBiasOptions_ != null)
		{
			num ^= LongFeatureBiasOptions.GetHashCode();
		}
		if (HasEstimationPolicy)
		{
			num ^= EstimationPolicy.GetHashCode();
		}
		if (HasCoverageGridSize)
		{
			num ^= CoverageGridSize.GetHashCode();
		}
		if (HasMixtureModelMode)
		{
			num ^= MixtureModelMode.GetHashCode();
		}
		if (HasUseOnlyLinSimInliersForHomography)
		{
			num ^= UseOnlyLinSimInliersForHomography.GetHashCode();
		}
		if (HasLinSimInlierThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LinSimInlierThreshold);
		}
		if (stableTranslationBounds_ != null)
		{
			num ^= StableTranslationBounds.GetHashCode();
		}
		if (stableSimilarityBounds_ != null)
		{
			num ^= StableSimilarityBounds.GetHashCode();
		}
		if (stableHomographyBounds_ != null)
		{
			num ^= StableHomographyBounds.GetHashCode();
		}
		if (stableMixtureHomographyBounds_ != null)
		{
			num ^= StableMixtureHomographyBounds.GetHashCode();
		}
		if (HasStrictCoverageScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StrictCoverageScale);
		}
		if (HasLabelEmptyFramesAsValid)
		{
			num ^= LabelEmptyFramesAsValid.GetHashCode();
		}
		if (HasFeatureGridSize)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FeatureGridSize);
		}
		if (HasSpatialSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SpatialSigma);
		}
		if (HasTemporalIrlsDiameter)
		{
			num ^= TemporalIrlsDiameter.GetHashCode();
		}
		if (HasTemporalSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TemporalSigma);
		}
		if (HasFeatureSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FeatureSigma);
		}
		if (HasFilter5Taps)
		{
			num ^= Filter5Taps.GetHashCode();
		}
		if (HasFrameConfidenceWeighting)
		{
			num ^= FrameConfidenceWeighting.GetHashCode();
		}
		if (HasResetConfidenceThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ResetConfidenceThreshold);
		}
		if (HasIrlsWeightFilter)
		{
			num ^= IrlsWeightFilter.GetHashCode();
		}
		if (HasOverlayDetection)
		{
			num ^= OverlayDetection.GetHashCode();
		}
		if (HasOverlayAnalysisChunkSize)
		{
			num ^= OverlayAnalysisChunkSize.GetHashCode();
		}
		if (overlayDetectionOptions_ != null)
		{
			num ^= OverlayDetectionOptions.GetHashCode();
		}
		if (shotBoundaryOptions_ != null)
		{
			num ^= ShotBoundaryOptions.GetHashCode();
		}
		if (HasOutputRefinedIrlsWeights)
		{
			num ^= OutputRefinedIrlsWeights.GetHashCode();
		}
		if (HasHomographyIrlsWeightInitialization)
		{
			num ^= HomographyIrlsWeightInitialization.GetHashCode();
		}
		if (HasIrlsUseL0Norm)
		{
			num ^= IrlsUseL0Norm.GetHashCode();
		}
		if (HasDomainLimitedIrlsScaling)
		{
			num ^= DomainLimitedIrlsScaling.GetHashCode();
		}
		if (HasDeactivateStableMotionEstimation)
		{
			num ^= DeactivateStableMotionEstimation.GetHashCode();
		}
		if (HasProjectValidMotionsDown)
		{
			num ^= ProjectValidMotionsDown.GetHashCode();
		}
		if (HasEstimateSimilarity)
		{
			num ^= EstimateSimilarity.GetHashCode();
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
		if (HasEstimateTranslationIrls)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(EstimateTranslationIrls);
		}
		if (HasEstimateSimilarity)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(EstimateSimilarity);
		}
		if (HasLinearSimilarityEstimation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteEnum((int)LinearSimilarityEstimation);
		}
		if (HasHomographyEstimation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteEnum((int)HomographyEstimation);
		}
		if (HasUseOnlyLinSimInliersForHomography)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(UseOnlyLinSimInliersForHomography);
		}
		if (stableHomographyBounds_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)90);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)StableHomographyBounds);
		}
		if (HasMixHomographyEstimation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteEnum((int)MixHomographyEstimation);
		}
		if (HasNumMixtures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)104);
			((WriteContext)(ref output)).WriteInt32(NumMixtures);
		}
		if (HasMixtureRowSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)117);
			((WriteContext)(ref output)).WriteFloat(MixtureRowSigma);
		}
		if (HasMixtureRegularizer)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)125);
			((WriteContext)(ref output)).WriteFloat(MixtureRegularizer);
		}
		if (HasIrlsRounds)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)1);
			((WriteContext)(ref output)).WriteInt32(IrlsRounds);
		}
		if (HasLinSimInlierThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)165, (byte)1);
			((WriteContext)(ref output)).WriteFloat(LinSimInlierThreshold);
		}
		if (HasLabelEmptyFramesAsValid)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)176, (byte)1);
			((WriteContext)(ref output)).WriteBool(LabelEmptyFramesAsValid);
		}
		if (HasMixtureModelMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)184, (byte)1);
			((WriteContext)(ref output)).WriteEnum((int)MixtureModelMode);
		}
		if (HasFeatureGridSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)197, (byte)1);
			((WriteContext)(ref output)).WriteFloat(FeatureGridSize);
		}
		if (HasSpatialSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)205, (byte)1);
			((WriteContext)(ref output)).WriteFloat(SpatialSigma);
		}
		if (HasTemporalIrlsDiameter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)208, (byte)1);
			((WriteContext)(ref output)).WriteInt32(TemporalIrlsDiameter);
		}
		if (HasTemporalSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)221, (byte)1);
			((WriteContext)(ref output)).WriteFloat(TemporalSigma);
		}
		if (HasFeatureSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)229, (byte)1);
			((WriteContext)(ref output)).WriteFloat(FeatureSigma);
		}
		if (HasFilter5Taps)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)232, (byte)1);
			((WriteContext)(ref output)).WriteBool(Filter5Taps);
		}
		if (HasAffineEstimation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)240, (byte)1);
			((WriteContext)(ref output)).WriteEnum((int)AffineEstimation);
		}
		if (HasIrlsMotionMagnitudeFraction)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)253, (byte)1);
			((WriteContext)(ref output)).WriteFloat(IrlsMotionMagnitudeFraction);
		}
		if (stableTranslationBounds_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)130, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)StableTranslationBounds);
		}
		if (stableSimilarityBounds_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)138, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)StableSimilarityBounds);
		}
		if (stableMixtureHomographyBounds_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)146, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)StableMixtureHomographyBounds);
		}
		if (HasIrlsWeightFilter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)152, (byte)2);
			((WriteContext)(ref output)).WriteEnum((int)IrlsWeightFilter);
		}
		if (HasOverlayDetection)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)160, (byte)2);
			((WriteContext)(ref output)).WriteBool(OverlayDetection);
		}
		if (HasOverlayAnalysisChunkSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)168, (byte)2);
			((WriteContext)(ref output)).WriteInt32(OverlayAnalysisChunkSize);
		}
		if (overlayDetectionOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)178, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)OverlayDetectionOptions);
		}
		if (HasIrlsWeightsPreinitialized)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)184, (byte)2);
			((WriteContext)(ref output)).WriteBool(IrlsWeightsPreinitialized);
		}
		if (HasOutputRefinedIrlsWeights)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)192, (byte)2);
			((WriteContext)(ref output)).WriteBool(OutputRefinedIrlsWeights);
		}
		if (HasStrictCoverageScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)205, (byte)2);
			((WriteContext)(ref output)).WriteFloat(StrictCoverageScale);
		}
		if (HasMixtureRegularizerLevels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)213, (byte)2);
			((WriteContext)(ref output)).WriteFloat(MixtureRegularizerLevels);
		}
		if (HasMixtureRegularizerBase)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)221, (byte)2);
			((WriteContext)(ref output)).WriteFloat(MixtureRegularizerBase);
		}
		if (HasMixtureRsAnalysisLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)224, (byte)2);
			((WriteContext)(ref output)).WriteInt32(MixtureRsAnalysisLevel);
		}
		if (HasHomographyIrlsWeightInitialization)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)232, (byte)2);
			((WriteContext)(ref output)).WriteEnum((int)HomographyIrlsWeightInitialization);
		}
		if (HasIrlsUseL0Norm)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)240, (byte)2);
			((WriteContext)(ref output)).WriteBool(IrlsUseL0Norm);
		}
		if (HasDeactivateStableMotionEstimation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)248, (byte)2);
			((WriteContext)(ref output)).WriteBool(DeactivateStableMotionEstimation);
		}
		if (HasFrameConfidenceWeighting)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)3);
			((WriteContext)(ref output)).WriteBool(FrameConfidenceWeighting);
		}
		if (HasResetConfidenceThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)141, (byte)3);
			((WriteContext)(ref output)).WriteFloat(ResetConfidenceThreshold);
		}
		if (HasIrlsPriorScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)149, (byte)3);
			((WriteContext)(ref output)).WriteFloat(IrlsPriorScale);
		}
		if (HasCoverageGridSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)152, (byte)3);
			((WriteContext)(ref output)).WriteInt32(CoverageGridSize);
		}
		if (HasProjectValidMotionsDown)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)160, (byte)3);
			((WriteContext)(ref output)).WriteBool(ProjectValidMotionsDown);
		}
		if (HasHomographyExactDenominatorScaling)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)168, (byte)3);
			((WriteContext)(ref output)).WriteBool(HomographyExactDenominatorScaling);
		}
		if (HasUseExactHomographyEstimation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)176, (byte)3);
			((WriteContext)(ref output)).WriteBool(UseExactHomographyEstimation);
		}
		if (HasUseHighestAccuracyForNormalEquations)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)184, (byte)3);
			((WriteContext)(ref output)).WriteBool(UseHighestAccuracyForNormalEquations);
		}
		if (irlsInitialization_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)194, (byte)3);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)IrlsInitialization);
		}
		if (irlsMaskOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)202, (byte)3);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)IrlsMaskOptions);
		}
		if (HasEstimationPolicy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)208, (byte)3);
			((WriteContext)(ref output)).WriteEnum((int)EstimationPolicy);
		}
		if (jointTrackEstimation_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)218, (byte)3);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)JointTrackEstimation);
		}
		if (shotBoundaryOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)226, (byte)3);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ShotBoundaryOptions);
		}
		if (HasHomographyPerspectiveRegularizer)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)237, (byte)3);
			((WriteContext)(ref output)).WriteFloat(HomographyPerspectiveRegularizer);
		}
		if (HasFeatureDensityNormalization)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)240, (byte)3);
			((WriteContext)(ref output)).WriteBool(FeatureDensityNormalization);
		}
		if (HasFeatureMaskSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)248, (byte)3);
			((WriteContext)(ref output)).WriteInt32(FeatureMaskSize);
		}
		if (longFeatureBiasOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)130, (byte)4);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)LongFeatureBiasOptions);
		}
		if (HasDomainLimitedIrlsScaling)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)4);
			((WriteContext)(ref output)).WriteBool(DomainLimitedIrlsScaling);
		}
		if (longFeatureInitialization_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)146, (byte)4);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)LongFeatureInitialization);
		}
		if (HasFilterInitializedIrlsWeights)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)152, (byte)4);
			((WriteContext)(ref output)).WriteBool(FilterInitializedIrlsWeights);
		}
		if (HasIrlsMixtureFractionScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)165, (byte)4);
			((WriteContext)(ref output)).WriteFloat(IrlsMixtureFractionScale);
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
		if (HasEstimateTranslationIrls)
		{
			num += 2;
		}
		if (HasLinearSimilarityEstimation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LinearSimilarityEstimation);
		}
		if (HasAffineEstimation)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)AffineEstimation);
		}
		if (HasHomographyEstimation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HomographyEstimation);
		}
		if (HasHomographyExactDenominatorScaling)
		{
			num += 3;
		}
		if (HasUseExactHomographyEstimation)
		{
			num += 3;
		}
		if (HasUseHighestAccuracyForNormalEquations)
		{
			num += 3;
		}
		if (HasHomographyPerspectiveRegularizer)
		{
			num += 6;
		}
		if (HasMixHomographyEstimation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MixHomographyEstimation);
		}
		if (HasNumMixtures)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumMixtures);
		}
		if (HasMixtureRowSigma)
		{
			num += 5;
		}
		if (HasMixtureRegularizer)
		{
			num += 5;
		}
		if (HasMixtureRegularizerLevels)
		{
			num += 6;
		}
		if (HasMixtureRegularizerBase)
		{
			num += 6;
		}
		if (HasMixtureRsAnalysisLevel)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MixtureRsAnalysisLevel);
		}
		if (HasIrlsRounds)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(IrlsRounds);
		}
		if (HasIrlsPriorScale)
		{
			num += 6;
		}
		if (HasIrlsMotionMagnitudeFraction)
		{
			num += 6;
		}
		if (HasIrlsMixtureFractionScale)
		{
			num += 6;
		}
		if (HasIrlsWeightsPreinitialized)
		{
			num += 3;
		}
		if (HasFilterInitializedIrlsWeights)
		{
			num += 3;
		}
		if (irlsInitialization_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IrlsInitialization);
		}
		if (HasFeatureDensityNormalization)
		{
			num += 3;
		}
		if (HasFeatureMaskSize)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FeatureMaskSize);
		}
		if (longFeatureInitialization_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LongFeatureInitialization);
		}
		if (irlsMaskOptions_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IrlsMaskOptions);
		}
		if (jointTrackEstimation_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)JointTrackEstimation);
		}
		if (longFeatureBiasOptions_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LongFeatureBiasOptions);
		}
		if (HasEstimationPolicy)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)EstimationPolicy);
		}
		if (HasCoverageGridSize)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CoverageGridSize);
		}
		if (HasMixtureModelMode)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)MixtureModelMode);
		}
		if (HasUseOnlyLinSimInliersForHomography)
		{
			num += 2;
		}
		if (HasLinSimInlierThreshold)
		{
			num += 6;
		}
		if (stableTranslationBounds_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StableTranslationBounds);
		}
		if (stableSimilarityBounds_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StableSimilarityBounds);
		}
		if (stableHomographyBounds_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StableHomographyBounds);
		}
		if (stableMixtureHomographyBounds_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StableMixtureHomographyBounds);
		}
		if (HasStrictCoverageScale)
		{
			num += 6;
		}
		if (HasLabelEmptyFramesAsValid)
		{
			num += 3;
		}
		if (HasFeatureGridSize)
		{
			num += 6;
		}
		if (HasSpatialSigma)
		{
			num += 6;
		}
		if (HasTemporalIrlsDiameter)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TemporalIrlsDiameter);
		}
		if (HasTemporalSigma)
		{
			num += 6;
		}
		if (HasFeatureSigma)
		{
			num += 6;
		}
		if (HasFilter5Taps)
		{
			num += 3;
		}
		if (HasFrameConfidenceWeighting)
		{
			num += 3;
		}
		if (HasResetConfidenceThreshold)
		{
			num += 6;
		}
		if (HasIrlsWeightFilter)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)IrlsWeightFilter);
		}
		if (HasOverlayDetection)
		{
			num += 3;
		}
		if (HasOverlayAnalysisChunkSize)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OverlayAnalysisChunkSize);
		}
		if (overlayDetectionOptions_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OverlayDetectionOptions);
		}
		if (shotBoundaryOptions_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShotBoundaryOptions);
		}
		if (HasOutputRefinedIrlsWeights)
		{
			num += 3;
		}
		if (HasHomographyIrlsWeightInitialization)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)HomographyIrlsWeightInitialization);
		}
		if (HasIrlsUseL0Norm)
		{
			num += 3;
		}
		if (HasDomainLimitedIrlsScaling)
		{
			num += 3;
		}
		if (HasDeactivateStableMotionEstimation)
		{
			num += 3;
		}
		if (HasProjectValidMotionsDown)
		{
			num += 3;
		}
		if (HasEstimateSimilarity)
		{
			num += 2;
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
	public void MergeFrom(MotionEstimationOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasEstimateTranslationIrls)
		{
			EstimateTranslationIrls = other.EstimateTranslationIrls;
		}
		if (other.HasLinearSimilarityEstimation)
		{
			LinearSimilarityEstimation = other.LinearSimilarityEstimation;
		}
		if (other.HasAffineEstimation)
		{
			AffineEstimation = other.AffineEstimation;
		}
		if (other.HasHomographyEstimation)
		{
			HomographyEstimation = other.HomographyEstimation;
		}
		if (other.HasHomographyExactDenominatorScaling)
		{
			HomographyExactDenominatorScaling = other.HomographyExactDenominatorScaling;
		}
		if (other.HasUseExactHomographyEstimation)
		{
			UseExactHomographyEstimation = other.UseExactHomographyEstimation;
		}
		if (other.HasUseHighestAccuracyForNormalEquations)
		{
			UseHighestAccuracyForNormalEquations = other.UseHighestAccuracyForNormalEquations;
		}
		if (other.HasHomographyPerspectiveRegularizer)
		{
			HomographyPerspectiveRegularizer = other.HomographyPerspectiveRegularizer;
		}
		if (other.HasMixHomographyEstimation)
		{
			MixHomographyEstimation = other.MixHomographyEstimation;
		}
		if (other.HasNumMixtures)
		{
			NumMixtures = other.NumMixtures;
		}
		if (other.HasMixtureRowSigma)
		{
			MixtureRowSigma = other.MixtureRowSigma;
		}
		if (other.HasMixtureRegularizer)
		{
			MixtureRegularizer = other.MixtureRegularizer;
		}
		if (other.HasMixtureRegularizerLevels)
		{
			MixtureRegularizerLevels = other.MixtureRegularizerLevels;
		}
		if (other.HasMixtureRegularizerBase)
		{
			MixtureRegularizerBase = other.MixtureRegularizerBase;
		}
		if (other.HasMixtureRsAnalysisLevel)
		{
			MixtureRsAnalysisLevel = other.MixtureRsAnalysisLevel;
		}
		if (other.HasIrlsRounds)
		{
			IrlsRounds = other.IrlsRounds;
		}
		if (other.HasIrlsPriorScale)
		{
			IrlsPriorScale = other.IrlsPriorScale;
		}
		if (other.HasIrlsMotionMagnitudeFraction)
		{
			IrlsMotionMagnitudeFraction = other.IrlsMotionMagnitudeFraction;
		}
		if (other.HasIrlsMixtureFractionScale)
		{
			IrlsMixtureFractionScale = other.IrlsMixtureFractionScale;
		}
		if (other.HasIrlsWeightsPreinitialized)
		{
			IrlsWeightsPreinitialized = other.IrlsWeightsPreinitialized;
		}
		if (other.HasFilterInitializedIrlsWeights)
		{
			FilterInitializedIrlsWeights = other.FilterInitializedIrlsWeights;
		}
		if (other.irlsInitialization_ != null)
		{
			if (irlsInitialization_ == null)
			{
				IrlsInitialization = new Types.IrlsOutlierInitialization();
			}
			IrlsInitialization.MergeFrom(other.IrlsInitialization);
		}
		if (other.HasFeatureDensityNormalization)
		{
			FeatureDensityNormalization = other.FeatureDensityNormalization;
		}
		if (other.HasFeatureMaskSize)
		{
			FeatureMaskSize = other.FeatureMaskSize;
		}
		if (other.longFeatureInitialization_ != null)
		{
			if (longFeatureInitialization_ == null)
			{
				LongFeatureInitialization = new Types.LongFeatureInitialization();
			}
			LongFeatureInitialization.MergeFrom(other.LongFeatureInitialization);
		}
		if (other.irlsMaskOptions_ != null)
		{
			if (irlsMaskOptions_ == null)
			{
				IrlsMaskOptions = new Types.IrlsMaskOptions();
			}
			IrlsMaskOptions.MergeFrom(other.IrlsMaskOptions);
		}
		if (other.jointTrackEstimation_ != null)
		{
			if (jointTrackEstimation_ == null)
			{
				JointTrackEstimation = new Types.JointTrackEstimationOptions();
			}
			JointTrackEstimation.MergeFrom(other.JointTrackEstimation);
		}
		if (other.longFeatureBiasOptions_ != null)
		{
			if (longFeatureBiasOptions_ == null)
			{
				LongFeatureBiasOptions = new Types.LongFeatureBiasOptions();
			}
			LongFeatureBiasOptions.MergeFrom(other.LongFeatureBiasOptions);
		}
		if (other.HasEstimationPolicy)
		{
			EstimationPolicy = other.EstimationPolicy;
		}
		if (other.HasCoverageGridSize)
		{
			CoverageGridSize = other.CoverageGridSize;
		}
		if (other.HasMixtureModelMode)
		{
			MixtureModelMode = other.MixtureModelMode;
		}
		if (other.HasUseOnlyLinSimInliersForHomography)
		{
			UseOnlyLinSimInliersForHomography = other.UseOnlyLinSimInliersForHomography;
		}
		if (other.HasLinSimInlierThreshold)
		{
			LinSimInlierThreshold = other.LinSimInlierThreshold;
		}
		if (other.stableTranslationBounds_ != null)
		{
			if (stableTranslationBounds_ == null)
			{
				StableTranslationBounds = new Types.TranslationBounds();
			}
			StableTranslationBounds.MergeFrom(other.StableTranslationBounds);
		}
		if (other.stableSimilarityBounds_ != null)
		{
			if (stableSimilarityBounds_ == null)
			{
				StableSimilarityBounds = new Types.SimilarityBounds();
			}
			StableSimilarityBounds.MergeFrom(other.StableSimilarityBounds);
		}
		if (other.stableHomographyBounds_ != null)
		{
			if (stableHomographyBounds_ == null)
			{
				StableHomographyBounds = new Types.HomographyBounds();
			}
			StableHomographyBounds.MergeFrom(other.StableHomographyBounds);
		}
		if (other.stableMixtureHomographyBounds_ != null)
		{
			if (stableMixtureHomographyBounds_ == null)
			{
				StableMixtureHomographyBounds = new Types.MixtureHomographyBounds();
			}
			StableMixtureHomographyBounds.MergeFrom(other.StableMixtureHomographyBounds);
		}
		if (other.HasStrictCoverageScale)
		{
			StrictCoverageScale = other.StrictCoverageScale;
		}
		if (other.HasLabelEmptyFramesAsValid)
		{
			LabelEmptyFramesAsValid = other.LabelEmptyFramesAsValid;
		}
		if (other.HasFeatureGridSize)
		{
			FeatureGridSize = other.FeatureGridSize;
		}
		if (other.HasSpatialSigma)
		{
			SpatialSigma = other.SpatialSigma;
		}
		if (other.HasTemporalIrlsDiameter)
		{
			TemporalIrlsDiameter = other.TemporalIrlsDiameter;
		}
		if (other.HasTemporalSigma)
		{
			TemporalSigma = other.TemporalSigma;
		}
		if (other.HasFeatureSigma)
		{
			FeatureSigma = other.FeatureSigma;
		}
		if (other.HasFilter5Taps)
		{
			Filter5Taps = other.Filter5Taps;
		}
		if (other.HasFrameConfidenceWeighting)
		{
			FrameConfidenceWeighting = other.FrameConfidenceWeighting;
		}
		if (other.HasResetConfidenceThreshold)
		{
			ResetConfidenceThreshold = other.ResetConfidenceThreshold;
		}
		if (other.HasIrlsWeightFilter)
		{
			IrlsWeightFilter = other.IrlsWeightFilter;
		}
		if (other.HasOverlayDetection)
		{
			OverlayDetection = other.OverlayDetection;
		}
		if (other.HasOverlayAnalysisChunkSize)
		{
			OverlayAnalysisChunkSize = other.OverlayAnalysisChunkSize;
		}
		if (other.overlayDetectionOptions_ != null)
		{
			if (overlayDetectionOptions_ == null)
			{
				OverlayDetectionOptions = new Types.OverlayDetectionOptions();
			}
			OverlayDetectionOptions.MergeFrom(other.OverlayDetectionOptions);
		}
		if (other.shotBoundaryOptions_ != null)
		{
			if (shotBoundaryOptions_ == null)
			{
				ShotBoundaryOptions = new Types.ShotBoundaryOptions();
			}
			ShotBoundaryOptions.MergeFrom(other.ShotBoundaryOptions);
		}
		if (other.HasOutputRefinedIrlsWeights)
		{
			OutputRefinedIrlsWeights = other.OutputRefinedIrlsWeights;
		}
		if (other.HasHomographyIrlsWeightInitialization)
		{
			HomographyIrlsWeightInitialization = other.HomographyIrlsWeightInitialization;
		}
		if (other.HasIrlsUseL0Norm)
		{
			IrlsUseL0Norm = other.IrlsUseL0Norm;
		}
		if (other.HasDomainLimitedIrlsScaling)
		{
			DomainLimitedIrlsScaling = other.DomainLimitedIrlsScaling;
		}
		if (other.HasDeactivateStableMotionEstimation)
		{
			DeactivateStableMotionEstimation = other.DeactivateStableMotionEstimation;
		}
		if (other.HasProjectValidMotionsDown)
		{
			ProjectValidMotionsDown = other.ProjectValidMotionsDown;
		}
		if (other.HasEstimateSimilarity)
		{
			EstimateSimilarity = other.EstimateSimilarity;
		}
		ExtensionSet.MergeFrom<MotionEstimationOptions>(ref _extensions, other._extensions);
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
				if (!ExtensionSet.TryMergeFieldFrom<MotionEstimationOptions>(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
				break;
			case 8u:
				EstimateTranslationIrls = ((ParseContext)(ref input)).ReadBool();
				break;
			case 16u:
				EstimateSimilarity = ((ParseContext)(ref input)).ReadBool();
				break;
			case 24u:
				LinearSimilarityEstimation = (Types.LinearSimilarityEstimation)((ParseContext)(ref input)).ReadEnum();
				break;
			case 40u:
				HomographyEstimation = (Types.HomographyEstimation)((ParseContext)(ref input)).ReadEnum();
				break;
			case 48u:
				UseOnlyLinSimInliersForHomography = ((ParseContext)(ref input)).ReadBool();
				break;
			case 90u:
				if (stableHomographyBounds_ == null)
				{
					StableHomographyBounds = new Types.HomographyBounds();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)StableHomographyBounds);
				break;
			case 96u:
				MixHomographyEstimation = (Types.MixtureHomographyEstimation)((ParseContext)(ref input)).ReadEnum();
				break;
			case 104u:
				NumMixtures = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 117u:
				MixtureRowSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 125u:
				MixtureRegularizer = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 136u:
				IrlsRounds = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 165u:
				LinSimInlierThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 176u:
				LabelEmptyFramesAsValid = ((ParseContext)(ref input)).ReadBool();
				break;
			case 184u:
				MixtureModelMode = (Types.MixtureModelMode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 197u:
				FeatureGridSize = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 205u:
				SpatialSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 208u:
				TemporalIrlsDiameter = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 221u:
				TemporalSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 229u:
				FeatureSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 232u:
				Filter5Taps = ((ParseContext)(ref input)).ReadBool();
				break;
			case 240u:
				AffineEstimation = (Types.AffineEstimation)((ParseContext)(ref input)).ReadEnum();
				break;
			case 253u:
				IrlsMotionMagnitudeFraction = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 258u:
				if (stableTranslationBounds_ == null)
				{
					StableTranslationBounds = new Types.TranslationBounds();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)StableTranslationBounds);
				break;
			case 266u:
				if (stableSimilarityBounds_ == null)
				{
					StableSimilarityBounds = new Types.SimilarityBounds();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)StableSimilarityBounds);
				break;
			case 274u:
				if (stableMixtureHomographyBounds_ == null)
				{
					StableMixtureHomographyBounds = new Types.MixtureHomographyBounds();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)StableMixtureHomographyBounds);
				break;
			case 280u:
				IrlsWeightFilter = (Types.IRLSWeightFilter)((ParseContext)(ref input)).ReadEnum();
				break;
			case 288u:
				OverlayDetection = ((ParseContext)(ref input)).ReadBool();
				break;
			case 296u:
				OverlayAnalysisChunkSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 306u:
				if (overlayDetectionOptions_ == null)
				{
					OverlayDetectionOptions = new Types.OverlayDetectionOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)OverlayDetectionOptions);
				break;
			case 312u:
				IrlsWeightsPreinitialized = ((ParseContext)(ref input)).ReadBool();
				break;
			case 320u:
				OutputRefinedIrlsWeights = ((ParseContext)(ref input)).ReadBool();
				break;
			case 333u:
				StrictCoverageScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 341u:
				MixtureRegularizerLevels = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 349u:
				MixtureRegularizerBase = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 352u:
				MixtureRsAnalysisLevel = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 360u:
				HomographyIrlsWeightInitialization = (Types.HomographyIrlsWeightInitialization)((ParseContext)(ref input)).ReadEnum();
				break;
			case 368u:
				IrlsUseL0Norm = ((ParseContext)(ref input)).ReadBool();
				break;
			case 376u:
				DeactivateStableMotionEstimation = ((ParseContext)(ref input)).ReadBool();
				break;
			case 384u:
				FrameConfidenceWeighting = ((ParseContext)(ref input)).ReadBool();
				break;
			case 397u:
				ResetConfidenceThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 405u:
				IrlsPriorScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 408u:
				CoverageGridSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 416u:
				ProjectValidMotionsDown = ((ParseContext)(ref input)).ReadBool();
				break;
			case 424u:
				HomographyExactDenominatorScaling = ((ParseContext)(ref input)).ReadBool();
				break;
			case 432u:
				UseExactHomographyEstimation = ((ParseContext)(ref input)).ReadBool();
				break;
			case 440u:
				UseHighestAccuracyForNormalEquations = ((ParseContext)(ref input)).ReadBool();
				break;
			case 450u:
				if (irlsInitialization_ == null)
				{
					IrlsInitialization = new Types.IrlsOutlierInitialization();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)IrlsInitialization);
				break;
			case 458u:
				if (irlsMaskOptions_ == null)
				{
					IrlsMaskOptions = new Types.IrlsMaskOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)IrlsMaskOptions);
				break;
			case 464u:
				EstimationPolicy = (Types.EstimationPolicy)((ParseContext)(ref input)).ReadEnum();
				break;
			case 474u:
				if (jointTrackEstimation_ == null)
				{
					JointTrackEstimation = new Types.JointTrackEstimationOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)JointTrackEstimation);
				break;
			case 482u:
				if (shotBoundaryOptions_ == null)
				{
					ShotBoundaryOptions = new Types.ShotBoundaryOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ShotBoundaryOptions);
				break;
			case 493u:
				HomographyPerspectiveRegularizer = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 496u:
				FeatureDensityNormalization = ((ParseContext)(ref input)).ReadBool();
				break;
			case 504u:
				FeatureMaskSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 514u:
				if (longFeatureBiasOptions_ == null)
				{
					LongFeatureBiasOptions = new Types.LongFeatureBiasOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)LongFeatureBiasOptions);
				break;
			case 520u:
				DomainLimitedIrlsScaling = ((ParseContext)(ref input)).ReadBool();
				break;
			case 530u:
				if (longFeatureInitialization_ == null)
				{
					LongFeatureInitialization = new Types.LongFeatureInitialization();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)LongFeatureInitialization);
				break;
			case 536u:
				FilterInitializedIrlsWeights = ((ParseContext)(ref input)).ReadBool();
				break;
			case 549u:
				IrlsMixtureFractionScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<MotionEstimationOptions, TValue> extension)
	{
		return ExtensionSet.Get<MotionEstimationOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<MotionEstimationOptions, TValue> extension)
	{
		return ExtensionSet.Get<MotionEstimationOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<MotionEstimationOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<MotionEstimationOptions, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<MotionEstimationOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set<MotionEstimationOptions, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<MotionEstimationOptions, TValue> extension)
	{
		return ExtensionSet.Has<MotionEstimationOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<MotionEstimationOptions, TValue> extension)
	{
		ExtensionSet.Clear<MotionEstimationOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<MotionEstimationOptions, TValue> extension)
	{
		ExtensionSet.Clear<MotionEstimationOptions, TValue>(ref _extensions, extension);
	}
}
