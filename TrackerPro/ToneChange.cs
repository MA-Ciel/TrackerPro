using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ToneChange : IMessage<ToneChange>, IMessage, IEquatable<ToneChange>, IDeepCloneable<ToneChange>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Type
		{
			[OriginalName("VALID")]
			Valid = 0,
			[OriginalName("INVALID")]
			Invalid = 10
		}

		public sealed class StabilityStats : IMessage<StabilityStats>, IMessage, IEquatable<StabilityStats>, IDeepCloneable<StabilityStats>, IBufferMessage
		{
			private static readonly MessageParser<StabilityStats> _parser = new MessageParser<StabilityStats>((Func<StabilityStats>)(() => new StabilityStats()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int NumInliersFieldNumber = 1;

			private static readonly int NumInliersDefaultValue = 0;

			private int numInliers_;

			public const int InlierFractionFieldNumber = 2;

			private static readonly float InlierFractionDefaultValue = 0f;

			private float inlierFraction_;

			public const int InlierWeightFieldNumber = 3;

			private static readonly double InlierWeightDefaultValue = 0.0;

			private double inlierWeight_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<StabilityStats> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => ToneChange.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NumInliers
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return numInliers_;
					}
					return NumInliersDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					numInliers_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumInliers => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float InlierFraction
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return inlierFraction_;
					}
					return InlierFractionDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					inlierFraction_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasInlierFraction => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double InlierWeight
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return inlierWeight_;
					}
					return InlierWeightDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					inlierWeight_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasInlierWeight => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public StabilityStats()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public StabilityStats(StabilityStats other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				numInliers_ = other.numInliers_;
				inlierFraction_ = other.inlierFraction_;
				inlierWeight_ = other.inlierWeight_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public StabilityStats Clone()
			{
				return new StabilityStats(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumInliers()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearInlierFraction()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearInlierWeight()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as StabilityStats);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(StabilityStats other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (NumInliers != other.NumInliers)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierFraction, other.InlierFraction))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(InlierWeight, other.InlierWeight))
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
				if (HasNumInliers)
				{
					num ^= NumInliers.GetHashCode();
				}
				if (HasInlierFraction)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierFraction);
				}
				if (HasInlierWeight)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(InlierWeight);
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
				if (HasNumInliers)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(NumInliers);
				}
				if (HasInlierFraction)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(InlierFraction);
				}
				if (HasInlierWeight)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)25);
					((WriteContext)(ref output)).WriteDouble(InlierWeight);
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
				if (HasNumInliers)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NumInliers);
				}
				if (HasInlierFraction)
				{
					num += 5;
				}
				if (HasInlierWeight)
				{
					num += 9;
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(StabilityStats other)
			{
				if (other != null)
				{
					if (other.HasNumInliers)
					{
						NumInliers = other.NumInliers;
					}
					if (other.HasInlierFraction)
					{
						InlierFraction = other.InlierFraction;
					}
					if (other.HasInlierWeight)
					{
						InlierWeight = other.InlierWeight;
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
						NumInliers = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 21u:
						InlierFraction = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 25u:
						InlierWeight = ((ParseContext)(ref input)).ReadDouble();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<ToneChange> _parser = new MessageParser<ToneChange>((Func<ToneChange>)(() => new ToneChange()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GainBiasFieldNumber = 1;

	private GainBiasModel gainBias_;

	public const int AffineFieldNumber = 2;

	private AffineToneModel affine_;

	public const int MixtureGainBiasFieldNumber = 3;

	private MixtureGainBiasModel mixtureGainBias_;

	public const int MixtureAffineFieldNumber = 4;

	private MixtureAffineToneModel mixtureAffine_;

	public const int MixtureDomainSigmaFieldNumber = 5;

	private static readonly float MixtureDomainSigmaDefaultValue = 0f;

	private float mixtureDomainSigma_;

	public const int FracClippedFieldNumber = 6;

	private static readonly float FracClippedDefaultValue = 0f;

	private float fracClipped_;

	public const int LowPercentileFieldNumber = 8;

	private static readonly float LowPercentileDefaultValue = 0f;

	private float lowPercentile_;

	public const int LowMidPercentileFieldNumber = 9;

	private static readonly float LowMidPercentileDefaultValue = 0f;

	private float lowMidPercentile_;

	public const int MidPercentileFieldNumber = 10;

	private static readonly float MidPercentileDefaultValue = 0f;

	private float midPercentile_;

	public const int HighMidPercentileFieldNumber = 11;

	private static readonly float HighMidPercentileDefaultValue = 0f;

	private float highMidPercentile_;

	public const int HighPercentileFieldNumber = 12;

	private static readonly float HighPercentileDefaultValue = 0f;

	private float highPercentile_;

	public const int LogDomainFieldNumber = 13;

	private static readonly bool LogDomainDefaultValue = false;

	private bool logDomain_;

	public const int TypeFieldNumber = 14;

	private static readonly Types.Type TypeDefaultValue = Types.Type.Valid;

	private Types.Type type_;

	public const int StabilityStatsFieldNumber = 15;

	private Types.StabilityStats stabilityStats_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ToneChange> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ToneEstimationReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GainBiasModel GainBias
	{
		get
		{
			return gainBias_;
		}
		set
		{
			gainBias_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineToneModel Affine
	{
		get
		{
			return affine_;
		}
		set
		{
			affine_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixtureGainBiasModel MixtureGainBias
	{
		get
		{
			return mixtureGainBias_;
		}
		set
		{
			mixtureGainBias_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixtureAffineToneModel MixtureAffine
	{
		get
		{
			return mixtureAffine_;
		}
		set
		{
			mixtureAffine_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MixtureDomainSigma
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return mixtureDomainSigma_;
			}
			return MixtureDomainSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			mixtureDomainSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixtureDomainSigma => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FracClipped
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return fracClipped_;
			}
			return FracClippedDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			fracClipped_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFracClipped => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LowPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return lowPercentile_;
			}
			return LowPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			lowPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLowPercentile => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LowMidPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return lowMidPercentile_;
			}
			return LowMidPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			lowMidPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLowMidPercentile => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MidPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return midPercentile_;
			}
			return MidPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			midPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMidPercentile => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HighMidPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return highMidPercentile_;
			}
			return HighMidPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			highMidPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighMidPercentile => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HighPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return highPercentile_;
			}
			return HighPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			highPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighPercentile => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LogDomain
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return logDomain_;
			}
			return LogDomainDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			logDomain_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLogDomain => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Type Type
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return type_;
			}
			return TypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasType => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.StabilityStats StabilityStats
	{
		get
		{
			return stabilityStats_;
		}
		set
		{
			stabilityStats_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneChange()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneChange(ToneChange other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gainBias_ = ((other.gainBias_ != null) ? other.gainBias_.Clone() : null);
		affine_ = ((other.affine_ != null) ? other.affine_.Clone() : null);
		mixtureGainBias_ = ((other.mixtureGainBias_ != null) ? other.mixtureGainBias_.Clone() : null);
		mixtureAffine_ = ((other.mixtureAffine_ != null) ? other.mixtureAffine_.Clone() : null);
		mixtureDomainSigma_ = other.mixtureDomainSigma_;
		fracClipped_ = other.fracClipped_;
		lowPercentile_ = other.lowPercentile_;
		lowMidPercentile_ = other.lowMidPercentile_;
		midPercentile_ = other.midPercentile_;
		highMidPercentile_ = other.highMidPercentile_;
		highPercentile_ = other.highPercentile_;
		logDomain_ = other.logDomain_;
		type_ = other.type_;
		stabilityStats_ = ((other.stabilityStats_ != null) ? other.stabilityStats_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneChange Clone()
	{
		return new ToneChange(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixtureDomainSigma()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFracClipped()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLowPercentile()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLowMidPercentile()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMidPercentile()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighMidPercentile()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighPercentile()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLogDomain()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ToneChange);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ToneChange other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(GainBias, other.GainBias))
		{
			return false;
		}
		if (!object.Equals(Affine, other.Affine))
		{
			return false;
		}
		if (!object.Equals(MixtureGainBias, other.MixtureGainBias))
		{
			return false;
		}
		if (!object.Equals(MixtureAffine, other.MixtureAffine))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MixtureDomainSigma, other.MixtureDomainSigma))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracClipped, other.FracClipped))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LowPercentile, other.LowPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LowMidPercentile, other.LowMidPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MidPercentile, other.MidPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HighMidPercentile, other.HighMidPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HighPercentile, other.HighPercentile))
		{
			return false;
		}
		if (LogDomain != other.LogDomain)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!object.Equals(StabilityStats, other.StabilityStats))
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
		if (gainBias_ != null)
		{
			num ^= GainBias.GetHashCode();
		}
		if (affine_ != null)
		{
			num ^= Affine.GetHashCode();
		}
		if (mixtureGainBias_ != null)
		{
			num ^= MixtureGainBias.GetHashCode();
		}
		if (mixtureAffine_ != null)
		{
			num ^= MixtureAffine.GetHashCode();
		}
		if (HasMixtureDomainSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MixtureDomainSigma);
		}
		if (HasFracClipped)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracClipped);
		}
		if (HasLowPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LowPercentile);
		}
		if (HasLowMidPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LowMidPercentile);
		}
		if (HasMidPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MidPercentile);
		}
		if (HasHighMidPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HighMidPercentile);
		}
		if (HasHighPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HighPercentile);
		}
		if (HasLogDomain)
		{
			num ^= LogDomain.GetHashCode();
		}
		if (HasType)
		{
			num ^= Type.GetHashCode();
		}
		if (stabilityStats_ != null)
		{
			num ^= StabilityStats.GetHashCode();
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
		if (gainBias_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)GainBias);
		}
		if (affine_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Affine);
		}
		if (mixtureGainBias_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MixtureGainBias);
		}
		if (mixtureAffine_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MixtureAffine);
		}
		if (HasMixtureDomainSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(MixtureDomainSigma);
		}
		if (HasFracClipped)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(FracClipped);
		}
		if (HasLowPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(LowPercentile);
		}
		if (HasLowMidPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(LowMidPercentile);
		}
		if (HasMidPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)85);
			((WriteContext)(ref output)).WriteFloat(MidPercentile);
		}
		if (HasHighMidPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)93);
			((WriteContext)(ref output)).WriteFloat(HighMidPercentile);
		}
		if (HasHighPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)101);
			((WriteContext)(ref output)).WriteFloat(HighPercentile);
		}
		if (HasLogDomain)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)104);
			((WriteContext)(ref output)).WriteBool(LogDomain);
		}
		if (HasType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)112);
			((WriteContext)(ref output)).WriteEnum((int)Type);
		}
		if (stabilityStats_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)122);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)StabilityStats);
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
		if (gainBias_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GainBias);
		}
		if (affine_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Affine);
		}
		if (mixtureGainBias_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MixtureGainBias);
		}
		if (mixtureAffine_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MixtureAffine);
		}
		if (HasMixtureDomainSigma)
		{
			num += 5;
		}
		if (HasFracClipped)
		{
			num += 5;
		}
		if (HasLowPercentile)
		{
			num += 5;
		}
		if (HasLowMidPercentile)
		{
			num += 5;
		}
		if (HasMidPercentile)
		{
			num += 5;
		}
		if (HasHighMidPercentile)
		{
			num += 5;
		}
		if (HasHighPercentile)
		{
			num += 5;
		}
		if (HasLogDomain)
		{
			num += 2;
		}
		if (HasType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (stabilityStats_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StabilityStats);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ToneChange other)
	{
		if (other == null)
		{
			return;
		}
		if (other.gainBias_ != null)
		{
			if (gainBias_ == null)
			{
				GainBias = new GainBiasModel();
			}
			GainBias.MergeFrom(other.GainBias);
		}
		if (other.affine_ != null)
		{
			if (affine_ == null)
			{
				Affine = new AffineToneModel();
			}
			Affine.MergeFrom(other.Affine);
		}
		if (other.mixtureGainBias_ != null)
		{
			if (mixtureGainBias_ == null)
			{
				MixtureGainBias = new MixtureGainBiasModel();
			}
			MixtureGainBias.MergeFrom(other.MixtureGainBias);
		}
		if (other.mixtureAffine_ != null)
		{
			if (mixtureAffine_ == null)
			{
				MixtureAffine = new MixtureAffineToneModel();
			}
			MixtureAffine.MergeFrom(other.MixtureAffine);
		}
		if (other.HasMixtureDomainSigma)
		{
			MixtureDomainSigma = other.MixtureDomainSigma;
		}
		if (other.HasFracClipped)
		{
			FracClipped = other.FracClipped;
		}
		if (other.HasLowPercentile)
		{
			LowPercentile = other.LowPercentile;
		}
		if (other.HasLowMidPercentile)
		{
			LowMidPercentile = other.LowMidPercentile;
		}
		if (other.HasMidPercentile)
		{
			MidPercentile = other.MidPercentile;
		}
		if (other.HasHighMidPercentile)
		{
			HighMidPercentile = other.HighMidPercentile;
		}
		if (other.HasHighPercentile)
		{
			HighPercentile = other.HighPercentile;
		}
		if (other.HasLogDomain)
		{
			LogDomain = other.LogDomain;
		}
		if (other.HasType)
		{
			Type = other.Type;
		}
		if (other.stabilityStats_ != null)
		{
			if (stabilityStats_ == null)
			{
				StabilityStats = new Types.StabilityStats();
			}
			StabilityStats.MergeFrom(other.StabilityStats);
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
				if (gainBias_ == null)
				{
					GainBias = new GainBiasModel();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)GainBias);
				break;
			case 18u:
				if (affine_ == null)
				{
					Affine = new AffineToneModel();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Affine);
				break;
			case 26u:
				if (mixtureGainBias_ == null)
				{
					MixtureGainBias = new MixtureGainBiasModel();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MixtureGainBias);
				break;
			case 34u:
				if (mixtureAffine_ == null)
				{
					MixtureAffine = new MixtureAffineToneModel();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MixtureAffine);
				break;
			case 45u:
				MixtureDomainSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				FracClipped = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 69u:
				LowPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 77u:
				LowMidPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 85u:
				MidPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 93u:
				HighMidPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 101u:
				HighPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 104u:
				LogDomain = ((ParseContext)(ref input)).ReadBool();
				break;
			case 112u:
				Type = (Types.Type)((ParseContext)(ref input)).ReadEnum();
				break;
			case 122u:
				if (stabilityStats_ == null)
				{
					StabilityStats = new Types.StabilityStats();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)StabilityStats);
				break;
			}
		}
	}
}
