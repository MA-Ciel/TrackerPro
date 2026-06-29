using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ToneEstimationOptions : IMessage<ToneEstimationOptions>, IMessage, IEquatable<ToneEstimationOptions>, IDeepCloneable<ToneEstimationOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum DownsampleMode
		{
			[OriginalName("DOWNSAMPLE_NONE")]
			DownsampleNone = 1,
			[OriginalName("DOWNSAMPLE_TO_MAX_SIZE")]
			DownsampleToMaxSize,
			[OriginalName("DOWNSAMPLE_BY_FACTOR")]
			DownsampleByFactor,
			[OriginalName("DOWNSAMPLE_TO_MIN_SIZE")]
			DownsampleToMinSize
		}

		public sealed class GainBiasBounds : IMessage<GainBiasBounds>, IMessage, IEquatable<GainBiasBounds>, IDeepCloneable<GainBiasBounds>, IBufferMessage
		{
			private static readonly MessageParser<GainBiasBounds> _parser = new MessageParser<GainBiasBounds>((Func<GainBiasBounds>)(() => new GainBiasBounds()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MinInlierFractionFieldNumber = 1;

			private static readonly float MinInlierFractionDefaultValue = 0.75f;

			private float minInlierFraction_;

			public const int MinInlierWeightFieldNumber = 2;

			private static readonly float MinInlierWeightDefaultValue = 0.5f;

			private float minInlierWeight_;

			public const int LowerGainFieldNumber = 3;

			private static readonly float LowerGainDefaultValue = 0.75f;

			private float lowerGain_;

			public const int UpperGainFieldNumber = 4;

			private static readonly float UpperGainDefaultValue = 1.334f;

			private float upperGain_;

			public const int LowerBiasFieldNumber = 5;

			private static readonly float LowerBiasDefaultValue = -0.2f;

			private float lowerBias_;

			public const int UpperBiasFieldNumber = 6;

			private static readonly float UpperBiasDefaultValue = 0.2f;

			private float upperBias_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GainBiasBounds> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ToneEstimationOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinInlierFraction
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return minInlierFraction_;
					}
					return MinInlierFractionDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					minInlierFraction_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinInlierFraction => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinInlierWeight
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return minInlierWeight_;
					}
					return MinInlierWeightDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					minInlierWeight_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinInlierWeight => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LowerGain
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return lowerGain_;
					}
					return LowerGainDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					lowerGain_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLowerGain => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float UpperGain
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return upperGain_;
					}
					return UpperGainDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					upperGain_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasUpperGain => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float LowerBias
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return lowerBias_;
					}
					return LowerBiasDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					lowerBias_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLowerBias => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float UpperBias
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return upperBias_;
					}
					return UpperBiasDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					upperBias_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasUpperBias => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GainBiasBounds()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GainBiasBounds(GainBiasBounds other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				minInlierFraction_ = other.minInlierFraction_;
				minInlierWeight_ = other.minInlierWeight_;
				lowerGain_ = other.lowerGain_;
				upperGain_ = other.upperGain_;
				lowerBias_ = other.lowerBias_;
				upperBias_ = other.upperBias_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GainBiasBounds Clone()
			{
				return new GainBiasBounds(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinInlierFraction()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinInlierWeight()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLowerGain()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearUpperGain()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLowerBias()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearUpperBias()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as GainBiasBounds);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GainBiasBounds other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinInlierFraction, other.MinInlierFraction))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinInlierWeight, other.MinInlierWeight))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LowerGain, other.LowerGain))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(UpperGain, other.UpperGain))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LowerBias, other.LowerBias))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(UpperBias, other.UpperBias))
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
				if (HasMinInlierFraction)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinInlierFraction);
				}
				if (HasMinInlierWeight)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinInlierWeight);
				}
				if (HasLowerGain)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LowerGain);
				}
				if (HasUpperGain)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(UpperGain);
				}
				if (HasLowerBias)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LowerBias);
				}
				if (HasUpperBias)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(UpperBias);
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
				if (HasMinInlierFraction)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(MinInlierFraction);
				}
				if (HasMinInlierWeight)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(MinInlierWeight);
				}
				if (HasLowerGain)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(LowerGain);
				}
				if (HasUpperGain)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(UpperGain);
				}
				if (HasLowerBias)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(LowerBias);
				}
				if (HasUpperBias)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)53);
					((WriteContext)(ref output)).WriteFloat(UpperBias);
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
				if (HasMinInlierFraction)
				{
					num += 5;
				}
				if (HasMinInlierWeight)
				{
					num += 5;
				}
				if (HasLowerGain)
				{
					num += 5;
				}
				if (HasUpperGain)
				{
					num += 5;
				}
				if (HasLowerBias)
				{
					num += 5;
				}
				if (HasUpperBias)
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
			public void MergeFrom(GainBiasBounds other)
			{
				if (other != null)
				{
					if (other.HasMinInlierFraction)
					{
						MinInlierFraction = other.MinInlierFraction;
					}
					if (other.HasMinInlierWeight)
					{
						MinInlierWeight = other.MinInlierWeight;
					}
					if (other.HasLowerGain)
					{
						LowerGain = other.LowerGain;
					}
					if (other.HasUpperGain)
					{
						UpperGain = other.UpperGain;
					}
					if (other.HasLowerBias)
					{
						LowerBias = other.LowerBias;
					}
					if (other.HasUpperBias)
					{
						UpperBias = other.UpperBias;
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
						MinInlierFraction = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						MinInlierWeight = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						LowerGain = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						UpperGain = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						LowerBias = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 53u:
						UpperBias = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<ToneEstimationOptions> _parser = new MessageParser<ToneEstimationOptions>((Func<ToneEstimationOptions>)(() => new ToneEstimationOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ToneMatchOptionsFieldNumber = 1;

	private ToneMatchOptions toneMatchOptions_;

	public const int ClipMaskOptionsFieldNumber = 2;

	private ClipMaskOptions clipMaskOptions_;

	public const int StatsLowPercentileFieldNumber = 3;

	private static readonly float StatsLowPercentileDefaultValue = 0.05f;

	private float statsLowPercentile_;

	public const int StatsLowMidPercentileFieldNumber = 4;

	private static readonly float StatsLowMidPercentileDefaultValue = 0.2f;

	private float statsLowMidPercentile_;

	public const int StatsMidPercentileFieldNumber = 5;

	private static readonly float StatsMidPercentileDefaultValue = 0.5f;

	private float statsMidPercentile_;

	public const int StatsHighMidPercentileFieldNumber = 6;

	private static readonly float StatsHighMidPercentileDefaultValue = 0.8f;

	private float statsHighMidPercentile_;

	public const int StatsHighPercentileFieldNumber = 7;

	private static readonly float StatsHighPercentileDefaultValue = 0.95f;

	private float statsHighPercentile_;

	public const int IrlsIterationsFieldNumber = 8;

	private static readonly int IrlsIterationsDefaultValue = 10;

	private int irlsIterations_;

	public const int StableGainBiasBoundsFieldNumber = 9;

	private Types.GainBiasBounds stableGainBiasBounds_;

	public const int DownsampleModeFieldNumber = 10;

	private static readonly Types.DownsampleMode DownsampleModeDefaultValue = Types.DownsampleMode.DownsampleNone;

	private Types.DownsampleMode downsampleMode_;

	public const int DownsamplingSizeFieldNumber = 11;

	private static readonly int DownsamplingSizeDefaultValue = 256;

	private int downsamplingSize_;

	public const int DownsampleFactorFieldNumber = 12;

	private static readonly float DownsampleFactorDefaultValue = 2f;

	private float downsampleFactor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ToneEstimationOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ToneEstimationReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneMatchOptions ToneMatchOptions
	{
		get
		{
			return toneMatchOptions_;
		}
		set
		{
			toneMatchOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClipMaskOptions ClipMaskOptions
	{
		get
		{
			return clipMaskOptions_;
		}
		set
		{
			clipMaskOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StatsLowPercentile
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return statsLowPercentile_;
			}
			return StatsLowPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			statsLowPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStatsLowPercentile => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StatsLowMidPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return statsLowMidPercentile_;
			}
			return StatsLowMidPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			statsLowMidPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStatsLowMidPercentile => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StatsMidPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return statsMidPercentile_;
			}
			return StatsMidPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			statsMidPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStatsMidPercentile => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StatsHighMidPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return statsHighMidPercentile_;
			}
			return StatsHighMidPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			statsHighMidPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStatsHighMidPercentile => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StatsHighPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return statsHighPercentile_;
			}
			return StatsHighPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			statsHighPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStatsHighPercentile => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IrlsIterations
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return irlsIterations_;
			}
			return IrlsIterationsDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			irlsIterations_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsIterations => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.GainBiasBounds StableGainBiasBounds
	{
		get
		{
			return stableGainBiasBounds_;
		}
		set
		{
			stableGainBiasBounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.DownsampleMode DownsampleMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return downsampleMode_;
			}
			return DownsampleModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			downsampleMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDownsampleMode => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DownsamplingSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return downsamplingSize_;
			}
			return DownsamplingSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			downsamplingSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDownsamplingSize => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DownsampleFactor
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return downsampleFactor_;
			}
			return DownsampleFactorDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			downsampleFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDownsampleFactor => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneEstimationOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneEstimationOptions(ToneEstimationOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		toneMatchOptions_ = ((other.toneMatchOptions_ != null) ? other.toneMatchOptions_.Clone() : null);
		clipMaskOptions_ = ((other.clipMaskOptions_ != null) ? other.clipMaskOptions_.Clone() : null);
		statsLowPercentile_ = other.statsLowPercentile_;
		statsLowMidPercentile_ = other.statsLowMidPercentile_;
		statsMidPercentile_ = other.statsMidPercentile_;
		statsHighMidPercentile_ = other.statsHighMidPercentile_;
		statsHighPercentile_ = other.statsHighPercentile_;
		irlsIterations_ = other.irlsIterations_;
		stableGainBiasBounds_ = ((other.stableGainBiasBounds_ != null) ? other.stableGainBiasBounds_.Clone() : null);
		downsampleMode_ = other.downsampleMode_;
		downsamplingSize_ = other.downsamplingSize_;
		downsampleFactor_ = other.downsampleFactor_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneEstimationOptions Clone()
	{
		return new ToneEstimationOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStatsLowPercentile()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStatsLowMidPercentile()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStatsMidPercentile()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStatsHighMidPercentile()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStatsHighPercentile()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsIterations()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDownsampleMode()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDownsamplingSize()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDownsampleFactor()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ToneEstimationOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ToneEstimationOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ToneMatchOptions, other.ToneMatchOptions))
		{
			return false;
		}
		if (!object.Equals(ClipMaskOptions, other.ClipMaskOptions))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StatsLowPercentile, other.StatsLowPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StatsLowMidPercentile, other.StatsLowMidPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StatsMidPercentile, other.StatsMidPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StatsHighMidPercentile, other.StatsHighMidPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StatsHighPercentile, other.StatsHighPercentile))
		{
			return false;
		}
		if (IrlsIterations != other.IrlsIterations)
		{
			return false;
		}
		if (!object.Equals(StableGainBiasBounds, other.StableGainBiasBounds))
		{
			return false;
		}
		if (DownsampleMode != other.DownsampleMode)
		{
			return false;
		}
		if (DownsamplingSize != other.DownsamplingSize)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DownsampleFactor, other.DownsampleFactor))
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
		if (toneMatchOptions_ != null)
		{
			num ^= ToneMatchOptions.GetHashCode();
		}
		if (clipMaskOptions_ != null)
		{
			num ^= ClipMaskOptions.GetHashCode();
		}
		if (HasStatsLowPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StatsLowPercentile);
		}
		if (HasStatsLowMidPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StatsLowMidPercentile);
		}
		if (HasStatsMidPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StatsMidPercentile);
		}
		if (HasStatsHighMidPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StatsHighMidPercentile);
		}
		if (HasStatsHighPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StatsHighPercentile);
		}
		if (HasIrlsIterations)
		{
			num ^= IrlsIterations.GetHashCode();
		}
		if (stableGainBiasBounds_ != null)
		{
			num ^= StableGainBiasBounds.GetHashCode();
		}
		if (HasDownsampleMode)
		{
			num ^= DownsampleMode.GetHashCode();
		}
		if (HasDownsamplingSize)
		{
			num ^= DownsamplingSize.GetHashCode();
		}
		if (HasDownsampleFactor)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DownsampleFactor);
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
		if (toneMatchOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ToneMatchOptions);
		}
		if (clipMaskOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ClipMaskOptions);
		}
		if (HasStatsLowPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(StatsLowPercentile);
		}
		if (HasStatsLowMidPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(StatsLowMidPercentile);
		}
		if (HasStatsMidPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(StatsMidPercentile);
		}
		if (HasStatsHighMidPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(StatsHighMidPercentile);
		}
		if (HasStatsHighPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(StatsHighPercentile);
		}
		if (HasIrlsIterations)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteInt32(IrlsIterations);
		}
		if (stableGainBiasBounds_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)74);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)StableGainBiasBounds);
		}
		if (HasDownsampleMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteEnum((int)DownsampleMode);
		}
		if (HasDownsamplingSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt32(DownsamplingSize);
		}
		if (HasDownsampleFactor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)101);
			((WriteContext)(ref output)).WriteFloat(DownsampleFactor);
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
		if (toneMatchOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ToneMatchOptions);
		}
		if (clipMaskOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ClipMaskOptions);
		}
		if (HasStatsLowPercentile)
		{
			num += 5;
		}
		if (HasStatsLowMidPercentile)
		{
			num += 5;
		}
		if (HasStatsMidPercentile)
		{
			num += 5;
		}
		if (HasStatsHighMidPercentile)
		{
			num += 5;
		}
		if (HasStatsHighPercentile)
		{
			num += 5;
		}
		if (HasIrlsIterations)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IrlsIterations);
		}
		if (stableGainBiasBounds_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StableGainBiasBounds);
		}
		if (HasDownsampleMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DownsampleMode);
		}
		if (HasDownsamplingSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DownsamplingSize);
		}
		if (HasDownsampleFactor)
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
	public void MergeFrom(ToneEstimationOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.toneMatchOptions_ != null)
		{
			if (toneMatchOptions_ == null)
			{
				ToneMatchOptions = new ToneMatchOptions();
			}
			ToneMatchOptions.MergeFrom(other.ToneMatchOptions);
		}
		if (other.clipMaskOptions_ != null)
		{
			if (clipMaskOptions_ == null)
			{
				ClipMaskOptions = new ClipMaskOptions();
			}
			ClipMaskOptions.MergeFrom(other.ClipMaskOptions);
		}
		if (other.HasStatsLowPercentile)
		{
			StatsLowPercentile = other.StatsLowPercentile;
		}
		if (other.HasStatsLowMidPercentile)
		{
			StatsLowMidPercentile = other.StatsLowMidPercentile;
		}
		if (other.HasStatsMidPercentile)
		{
			StatsMidPercentile = other.StatsMidPercentile;
		}
		if (other.HasStatsHighMidPercentile)
		{
			StatsHighMidPercentile = other.StatsHighMidPercentile;
		}
		if (other.HasStatsHighPercentile)
		{
			StatsHighPercentile = other.StatsHighPercentile;
		}
		if (other.HasIrlsIterations)
		{
			IrlsIterations = other.IrlsIterations;
		}
		if (other.stableGainBiasBounds_ != null)
		{
			if (stableGainBiasBounds_ == null)
			{
				StableGainBiasBounds = new Types.GainBiasBounds();
			}
			StableGainBiasBounds.MergeFrom(other.StableGainBiasBounds);
		}
		if (other.HasDownsampleMode)
		{
			DownsampleMode = other.DownsampleMode;
		}
		if (other.HasDownsamplingSize)
		{
			DownsamplingSize = other.DownsamplingSize;
		}
		if (other.HasDownsampleFactor)
		{
			DownsampleFactor = other.DownsampleFactor;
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
				if (toneMatchOptions_ == null)
				{
					ToneMatchOptions = new ToneMatchOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ToneMatchOptions);
				break;
			case 18u:
				if (clipMaskOptions_ == null)
				{
					ClipMaskOptions = new ClipMaskOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ClipMaskOptions);
				break;
			case 29u:
				StatsLowPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				StatsLowMidPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				StatsMidPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				StatsHighMidPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				StatsHighPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 64u:
				IrlsIterations = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 74u:
				if (stableGainBiasBounds_ == null)
				{
					StableGainBiasBounds = new Types.GainBiasBounds();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)StableGainBiasBounds);
				break;
			case 80u:
				DownsampleMode = (Types.DownsampleMode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 88u:
				DownsamplingSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 101u:
				DownsampleFactor = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
