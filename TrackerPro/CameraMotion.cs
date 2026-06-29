using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class CameraMotion : IExtendableMessage<CameraMotion>, IMessage<CameraMotion>, IMessage, IEquatable<CameraMotion>, IDeepCloneable<CameraMotion>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Type
		{
			[OriginalName("VALID")]
			Valid,
			[OriginalName("UNSTABLE_HOMOG")]
			UnstableHomog,
			[OriginalName("UNSTABLE_SIM")]
			UnstableSim,
			[OriginalName("UNSTABLE")]
			Unstable,
			[OriginalName("INVALID")]
			Invalid
		}

		public enum Flags
		{
			[OriginalName("FLAG_SHOT_BOUNDARY")]
			HotBoundary = 1,
			[OriginalName("FLAG_BLURRY_FRAME")]
			FlagBlurryFrame = 2,
			[OriginalName("FLAG_MAJOR_OVERLAY")]
			FlagMajorOverlay = 4,
			[OriginalName("FLAG_SHARP_FRAME")]
			HarpFrame = 8,
			[OriginalName("FLAG_SINGULAR_ESTIMATION")]
			IngularEstimation = 0x10,
			[OriginalName("FLAG_SHOT_FADE")]
			HotFade = 0x20,
			[OriginalName("FLAG_DUPLICATED")]
			FlagDuplicated = 0x40,
			[OriginalName("FLAG_CENTER_FRAME")]
			FlagCenterFrame = 0x80
		}
	}

	private static readonly MessageParser<CameraMotion> _parser = new MessageParser<CameraMotion>((Func<CameraMotion>)(() => new CameraMotion()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<CameraMotion> _extensions;

	private int _hasBits0;

	public const int TranslationFieldNumber = 1;

	private TranslationModel translation_;

	public const int SimilarityFieldNumber = 2;

	private SimilarityModel similarity_;

	public const int LinearSimilarityFieldNumber = 3;

	private LinearSimilarityModel linearSimilarity_;

	public const int AffineFieldNumber = 4;

	private AffineModel affine_;

	public const int HomographyFieldNumber = 5;

	private Homography homography_;

	public const int MixtureHomographyFieldNumber = 8;

	private MixtureHomography mixtureHomography_;

	public const int FrameWidthFieldNumber = 31;

	private static readonly float FrameWidthDefaultValue = 0f;

	private float frameWidth_;

	public const int FrameHeightFieldNumber = 32;

	private static readonly float FrameHeightDefaultValue = 0f;

	private float frameHeight_;

	public const int MixtureHomographySpectrumFieldNumber = 23;

	private static readonly FieldCodec<MixtureHomography> _repeated_mixtureHomographySpectrum_codec = FieldCodec.ForMessage<MixtureHomography>(186u, MixtureHomography.Parser);

	private readonly RepeatedField<MixtureHomography> mixtureHomographySpectrum_ = new RepeatedField<MixtureHomography>();

	public const int MixtureRowSigmaFieldNumber = 10;

	private static readonly float MixtureRowSigmaDefaultValue = 0f;

	private float mixtureRowSigma_;

	public const int AverageMagnitudeFieldNumber = 24;

	private static readonly float AverageMagnitudeDefaultValue = 0f;

	private float averageMagnitude_;

	public const int TranslationVarianceFieldNumber = 25;

	private static readonly float TranslationVarianceDefaultValue = 0f;

	private float translationVariance_;

	public const int SimilarityInlierRatioFieldNumber = 29;

	private static readonly float SimilarityInlierRatioDefaultValue = 0f;

	private float similarityInlierRatio_;

	public const int SimilarityStrictInlierRatioFieldNumber = 30;

	private static readonly float SimilarityStrictInlierRatioDefaultValue = 0f;

	private float similarityStrictInlierRatio_;

	public const int AverageHomographyErrorFieldNumber = 11;

	private static readonly float AverageHomographyErrorDefaultValue = 0f;

	private float averageHomographyError_;

	public const int HomographyInlierCoverageFieldNumber = 12;

	private static readonly float HomographyInlierCoverageDefaultValue = 0f;

	private float homographyInlierCoverage_;

	public const int HomographyStrictInlierCoverageFieldNumber = 22;

	private static readonly float HomographyStrictInlierCoverageDefaultValue = 0f;

	private float homographyStrictInlierCoverage_;

	public const int MixtureInlierCoverageFieldNumber = 13;

	private static readonly FieldCodec<float> _repeated_mixtureInlierCoverage_codec = FieldCodec.ForFloat(109u);

	private readonly RepeatedField<float> mixtureInlierCoverage_ = new RepeatedField<float>();

	public const int RollingShutterGuessFieldNumber = 14;

	private static readonly float RollingShutterGuessDefaultValue = 0f;

	private float rollingShutterGuess_;

	public const int RollingShutterMotionIndexFieldNumber = 16;

	private static readonly int RollingShutterMotionIndexDefaultValue = -1;

	private int rollingShutterMotionIndex_;

	public const int OverlayIndicesFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_overlayIndices_codec = FieldCodec.ForInt32(136u);

	private readonly RepeatedField<int> overlayIndices_ = new RepeatedField<int>();

	public const int OverlayDomainFieldNumber = 18;

	private static readonly int OverlayDomainDefaultValue = 10;

	private int overlayDomain_;

	public const int TypeFieldNumber = 6;

	private static readonly Types.Type TypeDefaultValue = Types.Type.Valid;

	private Types.Type type_;

	public const int OverriddenTypeFieldNumber = 15;

	private static readonly Types.Type OverriddenTypeDefaultValue = Types.Type.Valid;

	private Types.Type overriddenType_;

	public const int FlagsFieldNumber = 19;

	private static readonly int FlagsDefaultValue = 0;

	private int flags_;

	public const int BlurScoreFieldNumber = 20;

	private static readonly float BlurScoreDefaultValue = 0f;

	private float blurScore_;

	public const int BlurinessFieldNumber = 21;

	private static readonly float BlurinessDefaultValue = 0f;

	private float bluriness_;

	public const int FracLongFeaturesRejectedFieldNumber = 26;

	private static readonly float FracLongFeaturesRejectedDefaultValue = 0f;

	private float fracLongFeaturesRejected_;

	public const int TimestampUsecFieldNumber = 27;

	private static readonly long TimestampUsecDefaultValue = 0L;

	private long timestampUsec_;

	public const int MatchFrameFieldNumber = 28;

	private static readonly int MatchFrameDefaultValue = 0;

	private int matchFrame_;

	private ExtensionSet<CameraMotion> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CameraMotion> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => CameraMotionReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TranslationModel Translation
	{
		get
		{
			return translation_;
		}
		set
		{
			translation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SimilarityModel Similarity
	{
		get
		{
			return similarity_;
		}
		set
		{
			similarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinearSimilarityModel LinearSimilarity
	{
		get
		{
			return linearSimilarity_;
		}
		set
		{
			linearSimilarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AffineModel Affine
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
	public Homography Homography
	{
		get
		{
			return homography_;
		}
		set
		{
			homography_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixtureHomography MixtureHomography
	{
		get
		{
			return mixtureHomography_;
		}
		set
		{
			mixtureHomography_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FrameWidth
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000u) != 0)
			{
				return frameWidth_;
			}
			return FrameWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			frameWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameWidth => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FrameHeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x100000u) != 0)
			{
				return frameHeight_;
			}
			return FrameHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			frameHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameHeight => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MixtureHomography> MixtureHomographySpectrum => mixtureHomographySpectrum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MixtureRowSigma
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return mixtureRowSigma_;
			}
			return MixtureRowSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			mixtureRowSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMixtureRowSigma => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AverageMagnitude
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return averageMagnitude_;
			}
			return AverageMagnitudeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			averageMagnitude_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAverageMagnitude => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TranslationVariance
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return translationVariance_;
			}
			return TranslationVarianceDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			translationVariance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTranslationVariance => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SimilarityInlierRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000u) != 0)
			{
				return similarityInlierRatio_;
			}
			return SimilarityInlierRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			similarityInlierRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSimilarityInlierRatio => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SimilarityStrictInlierRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000u) != 0)
			{
				return similarityStrictInlierRatio_;
			}
			return SimilarityStrictInlierRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			similarityStrictInlierRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSimilarityStrictInlierRatio => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AverageHomographyError
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return averageHomographyError_;
			}
			return AverageHomographyErrorDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			averageHomographyError_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAverageHomographyError => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HomographyInlierCoverage
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return homographyInlierCoverage_;
			}
			return HomographyInlierCoverageDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			homographyInlierCoverage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHomographyInlierCoverage => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HomographyStrictInlierCoverage
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return homographyStrictInlierCoverage_;
			}
			return HomographyStrictInlierCoverageDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			homographyStrictInlierCoverage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHomographyStrictInlierCoverage => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> MixtureInlierCoverage => mixtureInlierCoverage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RollingShutterGuess
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return rollingShutterGuess_;
			}
			return RollingShutterGuessDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			rollingShutterGuess_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRollingShutterGuess => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RollingShutterMotionIndex
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return rollingShutterMotionIndex_;
			}
			return RollingShutterMotionIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			rollingShutterMotionIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRollingShutterMotionIndex => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> OverlayIndices => overlayIndices_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OverlayDomain
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return overlayDomain_;
			}
			return OverlayDomainDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			overlayDomain_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOverlayDomain => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Type Type
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return type_;
			}
			return TypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Type OverriddenType
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return overriddenType_;
			}
			return OverriddenTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			overriddenType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOverriddenType => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Flags
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return flags_;
			}
			return FlagsDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			flags_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlags => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BlurScore
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return blurScore_;
			}
			return BlurScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			blurScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBlurScore => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Bluriness
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return bluriness_;
			}
			return BlurinessDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			bluriness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBluriness => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FracLongFeaturesRejected
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return fracLongFeaturesRejected_;
			}
			return FracLongFeaturesRejectedDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			fracLongFeaturesRejected_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFracLongFeaturesRejected => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TimestampUsec
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return timestampUsec_;
			}
			return TimestampUsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			timestampUsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimestampUsec => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MatchFrame
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000u) != 0)
			{
				return matchFrame_;
			}
			return MatchFrameDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			matchFrame_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMatchFrame => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraMotion()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraMotion(CameraMotion other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		translation_ = ((other.translation_ != null) ? other.translation_.Clone() : null);
		similarity_ = ((other.similarity_ != null) ? other.similarity_.Clone() : null);
		linearSimilarity_ = ((other.linearSimilarity_ != null) ? other.linearSimilarity_.Clone() : null);
		affine_ = ((other.affine_ != null) ? other.affine_.Clone() : null);
		homography_ = ((other.homography_ != null) ? other.homography_.Clone() : null);
		mixtureHomography_ = ((other.mixtureHomography_ != null) ? other.mixtureHomography_.Clone() : null);
		frameWidth_ = other.frameWidth_;
		frameHeight_ = other.frameHeight_;
		mixtureHomographySpectrum_ = other.mixtureHomographySpectrum_.Clone();
		mixtureRowSigma_ = other.mixtureRowSigma_;
		averageMagnitude_ = other.averageMagnitude_;
		translationVariance_ = other.translationVariance_;
		similarityInlierRatio_ = other.similarityInlierRatio_;
		similarityStrictInlierRatio_ = other.similarityStrictInlierRatio_;
		averageHomographyError_ = other.averageHomographyError_;
		homographyInlierCoverage_ = other.homographyInlierCoverage_;
		homographyStrictInlierCoverage_ = other.homographyStrictInlierCoverage_;
		mixtureInlierCoverage_ = other.mixtureInlierCoverage_.Clone();
		rollingShutterGuess_ = other.rollingShutterGuess_;
		rollingShutterMotionIndex_ = other.rollingShutterMotionIndex_;
		overlayIndices_ = other.overlayIndices_.Clone();
		overlayDomain_ = other.overlayDomain_;
		type_ = other.type_;
		overriddenType_ = other.overriddenType_;
		flags_ = other.flags_;
		blurScore_ = other.blurScore_;
		bluriness_ = other.bluriness_;
		fracLongFeaturesRejected_ = other.fracLongFeaturesRejected_;
		timestampUsec_ = other.timestampUsec_;
		matchFrame_ = other.matchFrame_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<CameraMotion>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CameraMotion Clone()
	{
		return new CameraMotion(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameWidth()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameHeight()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMixtureRowSigma()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAverageMagnitude()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTranslationVariance()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSimilarityInlierRatio()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSimilarityStrictInlierRatio()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAverageHomographyError()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHomographyInlierCoverage()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHomographyStrictInlierCoverage()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRollingShutterGuess()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRollingShutterMotionIndex()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOverlayDomain()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOverriddenType()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlags()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBlurScore()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBluriness()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFracLongFeaturesRejected()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimestampUsec()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMatchFrame()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CameraMotion);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CameraMotion other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Translation, other.Translation))
		{
			return false;
		}
		if (!object.Equals(Similarity, other.Similarity))
		{
			return false;
		}
		if (!object.Equals(LinearSimilarity, other.LinearSimilarity))
		{
			return false;
		}
		if (!object.Equals(Affine, other.Affine))
		{
			return false;
		}
		if (!object.Equals(Homography, other.Homography))
		{
			return false;
		}
		if (!object.Equals(MixtureHomography, other.MixtureHomography))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FrameWidth, other.FrameWidth))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FrameHeight, other.FrameHeight))
		{
			return false;
		}
		if (!mixtureHomographySpectrum_.Equals(other.mixtureHomographySpectrum_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MixtureRowSigma, other.MixtureRowSigma))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AverageMagnitude, other.AverageMagnitude))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TranslationVariance, other.TranslationVariance))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SimilarityInlierRatio, other.SimilarityInlierRatio))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SimilarityStrictInlierRatio, other.SimilarityStrictInlierRatio))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AverageHomographyError, other.AverageHomographyError))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HomographyInlierCoverage, other.HomographyInlierCoverage))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HomographyStrictInlierCoverage, other.HomographyStrictInlierCoverage))
		{
			return false;
		}
		if (!mixtureInlierCoverage_.Equals(other.mixtureInlierCoverage_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RollingShutterGuess, other.RollingShutterGuess))
		{
			return false;
		}
		if (RollingShutterMotionIndex != other.RollingShutterMotionIndex)
		{
			return false;
		}
		if (!overlayIndices_.Equals(other.overlayIndices_))
		{
			return false;
		}
		if (OverlayDomain != other.OverlayDomain)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (OverriddenType != other.OverriddenType)
		{
			return false;
		}
		if (Flags != other.Flags)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BlurScore, other.BlurScore))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Bluriness, other.Bluriness))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracLongFeaturesRejected, other.FracLongFeaturesRejected))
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
		if (translation_ != null)
		{
			num ^= Translation.GetHashCode();
		}
		if (similarity_ != null)
		{
			num ^= Similarity.GetHashCode();
		}
		if (linearSimilarity_ != null)
		{
			num ^= LinearSimilarity.GetHashCode();
		}
		if (affine_ != null)
		{
			num ^= Affine.GetHashCode();
		}
		if (homography_ != null)
		{
			num ^= Homography.GetHashCode();
		}
		if (mixtureHomography_ != null)
		{
			num ^= MixtureHomography.GetHashCode();
		}
		if (HasFrameWidth)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FrameWidth);
		}
		if (HasFrameHeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FrameHeight);
		}
		num ^= ((object)mixtureHomographySpectrum_).GetHashCode();
		if (HasMixtureRowSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MixtureRowSigma);
		}
		if (HasAverageMagnitude)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AverageMagnitude);
		}
		if (HasTranslationVariance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TranslationVariance);
		}
		if (HasSimilarityInlierRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SimilarityInlierRatio);
		}
		if (HasSimilarityStrictInlierRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SimilarityStrictInlierRatio);
		}
		if (HasAverageHomographyError)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AverageHomographyError);
		}
		if (HasHomographyInlierCoverage)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HomographyInlierCoverage);
		}
		if (HasHomographyStrictInlierCoverage)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HomographyStrictInlierCoverage);
		}
		num ^= ((object)mixtureInlierCoverage_).GetHashCode();
		if (HasRollingShutterGuess)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RollingShutterGuess);
		}
		if (HasRollingShutterMotionIndex)
		{
			num ^= RollingShutterMotionIndex.GetHashCode();
		}
		num ^= ((object)overlayIndices_).GetHashCode();
		if (HasOverlayDomain)
		{
			num ^= OverlayDomain.GetHashCode();
		}
		if (HasType)
		{
			num ^= Type.GetHashCode();
		}
		if (HasOverriddenType)
		{
			num ^= OverriddenType.GetHashCode();
		}
		if (HasFlags)
		{
			num ^= Flags.GetHashCode();
		}
		if (HasBlurScore)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BlurScore);
		}
		if (HasBluriness)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Bluriness);
		}
		if (HasFracLongFeaturesRejected)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracLongFeaturesRejected);
		}
		if (HasTimestampUsec)
		{
			num ^= TimestampUsec.GetHashCode();
		}
		if (HasMatchFrame)
		{
			num ^= MatchFrame.GetHashCode();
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
		if (translation_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Translation);
		}
		if (similarity_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Similarity);
		}
		if (linearSimilarity_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)LinearSimilarity);
		}
		if (affine_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Affine);
		}
		if (homography_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Homography);
		}
		if (HasType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteEnum((int)Type);
		}
		if (mixtureHomography_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)66);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MixtureHomography);
		}
		if (HasMixtureRowSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)85);
			((WriteContext)(ref output)).WriteFloat(MixtureRowSigma);
		}
		if (HasAverageHomographyError)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)93);
			((WriteContext)(ref output)).WriteFloat(AverageHomographyError);
		}
		if (HasHomographyInlierCoverage)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)101);
			((WriteContext)(ref output)).WriteFloat(HomographyInlierCoverage);
		}
		mixtureInlierCoverage_.WriteTo(ref output, _repeated_mixtureInlierCoverage_codec);
		if (HasRollingShutterGuess)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)117);
			((WriteContext)(ref output)).WriteFloat(RollingShutterGuess);
		}
		if (HasOverriddenType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)120);
			((WriteContext)(ref output)).WriteEnum((int)OverriddenType);
		}
		if (HasRollingShutterMotionIndex)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)1);
			((WriteContext)(ref output)).WriteInt32(RollingShutterMotionIndex);
		}
		overlayIndices_.WriteTo(ref output, _repeated_overlayIndices_codec);
		if (HasOverlayDomain)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)144, (byte)1);
			((WriteContext)(ref output)).WriteInt32(OverlayDomain);
		}
		if (HasFlags)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)152, (byte)1);
			((WriteContext)(ref output)).WriteInt32(Flags);
		}
		if (HasBlurScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)165, (byte)1);
			((WriteContext)(ref output)).WriteFloat(BlurScore);
		}
		if (HasBluriness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)173, (byte)1);
			((WriteContext)(ref output)).WriteFloat(Bluriness);
		}
		if (HasHomographyStrictInlierCoverage)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)181, (byte)1);
			((WriteContext)(ref output)).WriteFloat(HomographyStrictInlierCoverage);
		}
		mixtureHomographySpectrum_.WriteTo(ref output, _repeated_mixtureHomographySpectrum_codec);
		if (HasAverageMagnitude)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)197, (byte)1);
			((WriteContext)(ref output)).WriteFloat(AverageMagnitude);
		}
		if (HasTranslationVariance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)205, (byte)1);
			((WriteContext)(ref output)).WriteFloat(TranslationVariance);
		}
		if (HasFracLongFeaturesRejected)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)213, (byte)1);
			((WriteContext)(ref output)).WriteFloat(FracLongFeaturesRejected);
		}
		if (HasTimestampUsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)216, (byte)1);
			((WriteContext)(ref output)).WriteInt64(TimestampUsec);
		}
		if (HasMatchFrame)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)224, (byte)1);
			((WriteContext)(ref output)).WriteInt32(MatchFrame);
		}
		if (HasSimilarityInlierRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)237, (byte)1);
			((WriteContext)(ref output)).WriteFloat(SimilarityInlierRatio);
		}
		if (HasSimilarityStrictInlierRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)245, (byte)1);
			((WriteContext)(ref output)).WriteFloat(SimilarityStrictInlierRatio);
		}
		if (HasFrameWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)253, (byte)1);
			((WriteContext)(ref output)).WriteFloat(FrameWidth);
		}
		if (HasFrameHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)2);
			((WriteContext)(ref output)).WriteFloat(FrameHeight);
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
		if (translation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Translation);
		}
		if (similarity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Similarity);
		}
		if (linearSimilarity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LinearSimilarity);
		}
		if (affine_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Affine);
		}
		if (homography_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Homography);
		}
		if (mixtureHomography_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MixtureHomography);
		}
		if (HasFrameWidth)
		{
			num += 6;
		}
		if (HasFrameHeight)
		{
			num += 6;
		}
		num += mixtureHomographySpectrum_.CalculateSize(_repeated_mixtureHomographySpectrum_codec);
		if (HasMixtureRowSigma)
		{
			num += 5;
		}
		if (HasAverageMagnitude)
		{
			num += 6;
		}
		if (HasTranslationVariance)
		{
			num += 6;
		}
		if (HasSimilarityInlierRatio)
		{
			num += 6;
		}
		if (HasSimilarityStrictInlierRatio)
		{
			num += 6;
		}
		if (HasAverageHomographyError)
		{
			num += 5;
		}
		if (HasHomographyInlierCoverage)
		{
			num += 5;
		}
		if (HasHomographyStrictInlierCoverage)
		{
			num += 6;
		}
		num += mixtureInlierCoverage_.CalculateSize(_repeated_mixtureInlierCoverage_codec);
		if (HasRollingShutterGuess)
		{
			num += 5;
		}
		if (HasRollingShutterMotionIndex)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RollingShutterMotionIndex);
		}
		num += overlayIndices_.CalculateSize(_repeated_overlayIndices_codec);
		if (HasOverlayDomain)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OverlayDomain);
		}
		if (HasType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (HasOverriddenType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OverriddenType);
		}
		if (HasFlags)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Flags);
		}
		if (HasBlurScore)
		{
			num += 6;
		}
		if (HasBluriness)
		{
			num += 6;
		}
		if (HasFracLongFeaturesRejected)
		{
			num += 6;
		}
		if (HasTimestampUsec)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(TimestampUsec);
		}
		if (HasMatchFrame)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MatchFrame);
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
	public void MergeFrom(CameraMotion other)
	{
		if (other == null)
		{
			return;
		}
		if (other.translation_ != null)
		{
			if (translation_ == null)
			{
				Translation = new TranslationModel();
			}
			Translation.MergeFrom(other.Translation);
		}
		if (other.similarity_ != null)
		{
			if (similarity_ == null)
			{
				Similarity = new SimilarityModel();
			}
			Similarity.MergeFrom(other.Similarity);
		}
		if (other.linearSimilarity_ != null)
		{
			if (linearSimilarity_ == null)
			{
				LinearSimilarity = new LinearSimilarityModel();
			}
			LinearSimilarity.MergeFrom(other.LinearSimilarity);
		}
		if (other.affine_ != null)
		{
			if (affine_ == null)
			{
				Affine = new AffineModel();
			}
			Affine.MergeFrom(other.Affine);
		}
		if (other.homography_ != null)
		{
			if (homography_ == null)
			{
				Homography = new Homography();
			}
			Homography.MergeFrom(other.Homography);
		}
		if (other.mixtureHomography_ != null)
		{
			if (mixtureHomography_ == null)
			{
				MixtureHomography = new MixtureHomography();
			}
			MixtureHomography.MergeFrom(other.MixtureHomography);
		}
		if (other.HasFrameWidth)
		{
			FrameWidth = other.FrameWidth;
		}
		if (other.HasFrameHeight)
		{
			FrameHeight = other.FrameHeight;
		}
		mixtureHomographySpectrum_.Add((IEnumerable<MixtureHomography>)other.mixtureHomographySpectrum_);
		if (other.HasMixtureRowSigma)
		{
			MixtureRowSigma = other.MixtureRowSigma;
		}
		if (other.HasAverageMagnitude)
		{
			AverageMagnitude = other.AverageMagnitude;
		}
		if (other.HasTranslationVariance)
		{
			TranslationVariance = other.TranslationVariance;
		}
		if (other.HasSimilarityInlierRatio)
		{
			SimilarityInlierRatio = other.SimilarityInlierRatio;
		}
		if (other.HasSimilarityStrictInlierRatio)
		{
			SimilarityStrictInlierRatio = other.SimilarityStrictInlierRatio;
		}
		if (other.HasAverageHomographyError)
		{
			AverageHomographyError = other.AverageHomographyError;
		}
		if (other.HasHomographyInlierCoverage)
		{
			HomographyInlierCoverage = other.HomographyInlierCoverage;
		}
		if (other.HasHomographyStrictInlierCoverage)
		{
			HomographyStrictInlierCoverage = other.HomographyStrictInlierCoverage;
		}
		mixtureInlierCoverage_.Add((IEnumerable<float>)other.mixtureInlierCoverage_);
		if (other.HasRollingShutterGuess)
		{
			RollingShutterGuess = other.RollingShutterGuess;
		}
		if (other.HasRollingShutterMotionIndex)
		{
			RollingShutterMotionIndex = other.RollingShutterMotionIndex;
		}
		overlayIndices_.Add((IEnumerable<int>)other.overlayIndices_);
		if (other.HasOverlayDomain)
		{
			OverlayDomain = other.OverlayDomain;
		}
		if (other.HasType)
		{
			Type = other.Type;
		}
		if (other.HasOverriddenType)
		{
			OverriddenType = other.OverriddenType;
		}
		if (other.HasFlags)
		{
			Flags = other.Flags;
		}
		if (other.HasBlurScore)
		{
			BlurScore = other.BlurScore;
		}
		if (other.HasBluriness)
		{
			Bluriness = other.Bluriness;
		}
		if (other.HasFracLongFeaturesRejected)
		{
			FracLongFeaturesRejected = other.FracLongFeaturesRejected;
		}
		if (other.HasTimestampUsec)
		{
			TimestampUsec = other.TimestampUsec;
		}
		if (other.HasMatchFrame)
		{
			MatchFrame = other.MatchFrame;
		}
		ExtensionSet.MergeFrom<CameraMotion>(ref _extensions, other._extensions);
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
				if (!ExtensionSet.TryMergeFieldFrom<CameraMotion>(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
				break;
			case 10u:
				if (translation_ == null)
				{
					Translation = new TranslationModel();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Translation);
				break;
			case 18u:
				if (similarity_ == null)
				{
					Similarity = new SimilarityModel();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Similarity);
				break;
			case 26u:
				if (linearSimilarity_ == null)
				{
					LinearSimilarity = new LinearSimilarityModel();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)LinearSimilarity);
				break;
			case 34u:
				if (affine_ == null)
				{
					Affine = new AffineModel();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Affine);
				break;
			case 42u:
				if (homography_ == null)
				{
					Homography = new Homography();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Homography);
				break;
			case 48u:
				Type = (Types.Type)((ParseContext)(ref input)).ReadEnum();
				break;
			case 66u:
				if (mixtureHomography_ == null)
				{
					MixtureHomography = new MixtureHomography();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MixtureHomography);
				break;
			case 85u:
				MixtureRowSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 93u:
				AverageHomographyError = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 101u:
				HomographyInlierCoverage = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 106u:
			case 109u:
				mixtureInlierCoverage_.AddEntriesFrom(ref input, _repeated_mixtureInlierCoverage_codec);
				break;
			case 117u:
				RollingShutterGuess = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 120u:
				OverriddenType = (Types.Type)((ParseContext)(ref input)).ReadEnum();
				break;
			case 128u:
				RollingShutterMotionIndex = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 136u:
			case 138u:
				overlayIndices_.AddEntriesFrom(ref input, _repeated_overlayIndices_codec);
				break;
			case 144u:
				OverlayDomain = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 152u:
				Flags = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 165u:
				BlurScore = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 173u:
				Bluriness = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 181u:
				HomographyStrictInlierCoverage = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 186u:
				mixtureHomographySpectrum_.AddEntriesFrom(ref input, _repeated_mixtureHomographySpectrum_codec);
				break;
			case 197u:
				AverageMagnitude = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 205u:
				TranslationVariance = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 213u:
				FracLongFeaturesRejected = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 216u:
				TimestampUsec = ((ParseContext)(ref input)).ReadInt64();
				break;
			case 224u:
				MatchFrame = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 237u:
				SimilarityInlierRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 245u:
				SimilarityStrictInlierRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 253u:
				FrameWidth = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 261u:
				FrameHeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<CameraMotion, TValue> extension)
	{
		return ExtensionSet.Get<CameraMotion, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<CameraMotion, TValue> extension)
	{
		return ExtensionSet.Get<CameraMotion, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<CameraMotion, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<CameraMotion, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<CameraMotion, TValue> extension, TValue value)
	{
		ExtensionSet.Set<CameraMotion, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<CameraMotion, TValue> extension)
	{
		return ExtensionSet.Has<CameraMotion, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<CameraMotion, TValue> extension)
	{
		ExtensionSet.Clear<CameraMotion, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<CameraMotion, TValue> extension)
	{
		ExtensionSet.Clear<CameraMotion, TValue>(ref _extensions, extension);
	}
}
