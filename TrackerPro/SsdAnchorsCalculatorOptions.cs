using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class SsdAnchorsCalculatorOptions : IMessage<SsdAnchorsCalculatorOptions>, IMessage, IEquatable<SsdAnchorsCalculatorOptions>, IDeepCloneable<SsdAnchorsCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, SsdAnchorsCalculatorOptions> Ext = new Extension<CalculatorOptions, SsdAnchorsCalculatorOptions>(247258239, FieldCodec.ForMessage<SsdAnchorsCalculatorOptions>(1978065914u, Parser));
	}

	private static readonly MessageParser<SsdAnchorsCalculatorOptions> _parser = new MessageParser<SsdAnchorsCalculatorOptions>((Func<SsdAnchorsCalculatorOptions>)(() => new SsdAnchorsCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int InputSizeWidthFieldNumber = 1;

	private static readonly int InputSizeWidthDefaultValue = 0;

	private int inputSizeWidth_;

	public const int InputSizeHeightFieldNumber = 2;

	private static readonly int InputSizeHeightDefaultValue = 0;

	private int inputSizeHeight_;

	public const int MinScaleFieldNumber = 3;

	private static readonly float MinScaleDefaultValue = 0f;

	private float minScale_;

	public const int MaxScaleFieldNumber = 4;

	private static readonly float MaxScaleDefaultValue = 0f;

	private float maxScale_;

	public const int AnchorOffsetXFieldNumber = 5;

	private static readonly float AnchorOffsetXDefaultValue = 0.5f;

	private float anchorOffsetX_;

	public const int AnchorOffsetYFieldNumber = 6;

	private static readonly float AnchorOffsetYDefaultValue = 0.5f;

	private float anchorOffsetY_;

	public const int NumLayersFieldNumber = 7;

	private static readonly int NumLayersDefaultValue = 0;

	private int numLayers_;

	public const int FeatureMapWidthFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_featureMapWidth_codec = FieldCodec.ForInt32(64u);

	private readonly RepeatedField<int> featureMapWidth_ = new RepeatedField<int>();

	public const int FeatureMapHeightFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_featureMapHeight_codec = FieldCodec.ForInt32(72u);

	private readonly RepeatedField<int> featureMapHeight_ = new RepeatedField<int>();

	public const int StridesFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_strides_codec = FieldCodec.ForInt32(80u);

	private readonly RepeatedField<int> strides_ = new RepeatedField<int>();

	public const int AspectRatiosFieldNumber = 11;

	private static readonly FieldCodec<float> _repeated_aspectRatios_codec = FieldCodec.ForFloat(93u);

	private readonly RepeatedField<float> aspectRatios_ = new RepeatedField<float>();

	public const int ReduceBoxesInLowestLayerFieldNumber = 12;

	private static readonly bool ReduceBoxesInLowestLayerDefaultValue = false;

	private bool reduceBoxesInLowestLayer_;

	public const int InterpolatedScaleAspectRatioFieldNumber = 13;

	private static readonly float InterpolatedScaleAspectRatioDefaultValue = 1f;

	private float interpolatedScaleAspectRatio_;

	public const int FixedAnchorSizeFieldNumber = 14;

	private static readonly bool FixedAnchorSizeDefaultValue = false;

	private bool fixedAnchorSize_;

	public const int MultiscaleAnchorGenerationFieldNumber = 15;

	private static readonly bool MultiscaleAnchorGenerationDefaultValue = false;

	private bool multiscaleAnchorGeneration_;

	public const int MinLevelFieldNumber = 16;

	private static readonly int MinLevelDefaultValue = 3;

	private int minLevel_;

	public const int MaxLevelFieldNumber = 17;

	private static readonly int MaxLevelDefaultValue = 7;

	private int maxLevel_;

	public const int AnchorScaleFieldNumber = 18;

	private static readonly float AnchorScaleDefaultValue = 4f;

	private float anchorScale_;

	public const int ScalesPerOctaveFieldNumber = 19;

	private static readonly int ScalesPerOctaveDefaultValue = 2;

	private int scalesPerOctave_;

	public const int NormalizeCoordinatesFieldNumber = 20;

	private static readonly bool NormalizeCoordinatesDefaultValue = true;

	private bool normalizeCoordinates_;

	public const int FixedAnchorsFieldNumber = 21;

	private static readonly FieldCodec<Anchor> _repeated_fixedAnchors_codec = FieldCodec.ForMessage<Anchor>(170u, Anchor.Parser);

	private readonly RepeatedField<Anchor> fixedAnchors_ = new RepeatedField<Anchor>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SsdAnchorsCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SsdAnchorsCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InputSizeWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return inputSizeWidth_;
			}
			return InputSizeWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			inputSizeWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInputSizeWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InputSizeHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return inputSizeHeight_;
			}
			return InputSizeHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			inputSizeHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInputSizeHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinScale
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return minScale_;
			}
			return MinScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			minScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinScale => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxScale
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return maxScale_;
			}
			return MaxScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			maxScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxScale => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AnchorOffsetX
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return anchorOffsetX_;
			}
			return AnchorOffsetXDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			anchorOffsetX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAnchorOffsetX => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AnchorOffsetY
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return anchorOffsetY_;
			}
			return AnchorOffsetYDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			anchorOffsetY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAnchorOffsetY => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumLayers
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return numLayers_;
			}
			return NumLayersDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			numLayers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumLayers => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FeatureMapWidth => featureMapWidth_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FeatureMapHeight => featureMapHeight_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Strides => strides_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> AspectRatios => aspectRatios_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReduceBoxesInLowestLayer
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return reduceBoxesInLowestLayer_;
			}
			return ReduceBoxesInLowestLayerDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			reduceBoxesInLowestLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReduceBoxesInLowestLayer => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InterpolatedScaleAspectRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return interpolatedScaleAspectRatio_;
			}
			return InterpolatedScaleAspectRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			interpolatedScaleAspectRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInterpolatedScaleAspectRatio => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FixedAnchorSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return fixedAnchorSize_;
			}
			return FixedAnchorSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			fixedAnchorSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFixedAnchorSize => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MultiscaleAnchorGeneration
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return multiscaleAnchorGeneration_;
			}
			return MultiscaleAnchorGenerationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			multiscaleAnchorGeneration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMultiscaleAnchorGeneration => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinLevel
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return minLevel_;
			}
			return MinLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			minLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinLevel => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLevel
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return maxLevel_;
			}
			return MaxLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			maxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxLevel => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AnchorScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return anchorScale_;
			}
			return AnchorScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			anchorScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAnchorScale => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ScalesPerOctave
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return scalesPerOctave_;
			}
			return ScalesPerOctaveDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			scalesPerOctave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScalesPerOctave => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NormalizeCoordinates
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return normalizeCoordinates_;
			}
			return NormalizeCoordinatesDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			normalizeCoordinates_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormalizeCoordinates => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Anchor> FixedAnchors => fixedAnchors_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SsdAnchorsCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SsdAnchorsCalculatorOptions(SsdAnchorsCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		inputSizeWidth_ = other.inputSizeWidth_;
		inputSizeHeight_ = other.inputSizeHeight_;
		minScale_ = other.minScale_;
		maxScale_ = other.maxScale_;
		anchorOffsetX_ = other.anchorOffsetX_;
		anchorOffsetY_ = other.anchorOffsetY_;
		numLayers_ = other.numLayers_;
		featureMapWidth_ = other.featureMapWidth_.Clone();
		featureMapHeight_ = other.featureMapHeight_.Clone();
		strides_ = other.strides_.Clone();
		aspectRatios_ = other.aspectRatios_.Clone();
		reduceBoxesInLowestLayer_ = other.reduceBoxesInLowestLayer_;
		interpolatedScaleAspectRatio_ = other.interpolatedScaleAspectRatio_;
		fixedAnchorSize_ = other.fixedAnchorSize_;
		multiscaleAnchorGeneration_ = other.multiscaleAnchorGeneration_;
		minLevel_ = other.minLevel_;
		maxLevel_ = other.maxLevel_;
		anchorScale_ = other.anchorScale_;
		scalesPerOctave_ = other.scalesPerOctave_;
		normalizeCoordinates_ = other.normalizeCoordinates_;
		fixedAnchors_ = other.fixedAnchors_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SsdAnchorsCalculatorOptions Clone()
	{
		return new SsdAnchorsCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInputSizeWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInputSizeHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinScale()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxScale()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAnchorOffsetX()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAnchorOffsetY()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumLayers()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReduceBoxesInLowestLayer()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInterpolatedScaleAspectRatio()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFixedAnchorSize()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMultiscaleAnchorGeneration()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinLevel()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxLevel()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAnchorScale()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScalesPerOctave()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormalizeCoordinates()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SsdAnchorsCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SsdAnchorsCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InputSizeWidth != other.InputSizeWidth)
		{
			return false;
		}
		if (InputSizeHeight != other.InputSizeHeight)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinScale, other.MinScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxScale, other.MaxScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AnchorOffsetX, other.AnchorOffsetX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AnchorOffsetY, other.AnchorOffsetY))
		{
			return false;
		}
		if (NumLayers != other.NumLayers)
		{
			return false;
		}
		if (!featureMapWidth_.Equals(other.featureMapWidth_))
		{
			return false;
		}
		if (!featureMapHeight_.Equals(other.featureMapHeight_))
		{
			return false;
		}
		if (!strides_.Equals(other.strides_))
		{
			return false;
		}
		if (!aspectRatios_.Equals(other.aspectRatios_))
		{
			return false;
		}
		if (ReduceBoxesInLowestLayer != other.ReduceBoxesInLowestLayer)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InterpolatedScaleAspectRatio, other.InterpolatedScaleAspectRatio))
		{
			return false;
		}
		if (FixedAnchorSize != other.FixedAnchorSize)
		{
			return false;
		}
		if (MultiscaleAnchorGeneration != other.MultiscaleAnchorGeneration)
		{
			return false;
		}
		if (MinLevel != other.MinLevel)
		{
			return false;
		}
		if (MaxLevel != other.MaxLevel)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AnchorScale, other.AnchorScale))
		{
			return false;
		}
		if (ScalesPerOctave != other.ScalesPerOctave)
		{
			return false;
		}
		if (NormalizeCoordinates != other.NormalizeCoordinates)
		{
			return false;
		}
		if (!fixedAnchors_.Equals(other.fixedAnchors_))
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
		if (HasInputSizeWidth)
		{
			num ^= InputSizeWidth.GetHashCode();
		}
		if (HasInputSizeHeight)
		{
			num ^= InputSizeHeight.GetHashCode();
		}
		if (HasMinScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinScale);
		}
		if (HasMaxScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxScale);
		}
		if (HasAnchorOffsetX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AnchorOffsetX);
		}
		if (HasAnchorOffsetY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AnchorOffsetY);
		}
		if (HasNumLayers)
		{
			num ^= NumLayers.GetHashCode();
		}
		num ^= ((object)featureMapWidth_).GetHashCode();
		num ^= ((object)featureMapHeight_).GetHashCode();
		num ^= ((object)strides_).GetHashCode();
		num ^= ((object)aspectRatios_).GetHashCode();
		if (HasReduceBoxesInLowestLayer)
		{
			num ^= ReduceBoxesInLowestLayer.GetHashCode();
		}
		if (HasInterpolatedScaleAspectRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InterpolatedScaleAspectRatio);
		}
		if (HasFixedAnchorSize)
		{
			num ^= FixedAnchorSize.GetHashCode();
		}
		if (HasMultiscaleAnchorGeneration)
		{
			num ^= MultiscaleAnchorGeneration.GetHashCode();
		}
		if (HasMinLevel)
		{
			num ^= MinLevel.GetHashCode();
		}
		if (HasMaxLevel)
		{
			num ^= MaxLevel.GetHashCode();
		}
		if (HasAnchorScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AnchorScale);
		}
		if (HasScalesPerOctave)
		{
			num ^= ScalesPerOctave.GetHashCode();
		}
		if (HasNormalizeCoordinates)
		{
			num ^= NormalizeCoordinates.GetHashCode();
		}
		num ^= ((object)fixedAnchors_).GetHashCode();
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
		if (HasInputSizeWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(InputSizeWidth);
		}
		if (HasInputSizeHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(InputSizeHeight);
		}
		if (HasMinScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(MinScale);
		}
		if (HasMaxScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(MaxScale);
		}
		if (HasAnchorOffsetX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(AnchorOffsetX);
		}
		if (HasAnchorOffsetY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(AnchorOffsetY);
		}
		if (HasNumLayers)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteInt32(NumLayers);
		}
		featureMapWidth_.WriteTo(ref output, _repeated_featureMapWidth_codec);
		featureMapHeight_.WriteTo(ref output, _repeated_featureMapHeight_codec);
		strides_.WriteTo(ref output, _repeated_strides_codec);
		aspectRatios_.WriteTo(ref output, _repeated_aspectRatios_codec);
		if (HasReduceBoxesInLowestLayer)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteBool(ReduceBoxesInLowestLayer);
		}
		if (HasInterpolatedScaleAspectRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)109);
			((WriteContext)(ref output)).WriteFloat(InterpolatedScaleAspectRatio);
		}
		if (HasFixedAnchorSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)112);
			((WriteContext)(ref output)).WriteBool(FixedAnchorSize);
		}
		if (HasMultiscaleAnchorGeneration)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)120);
			((WriteContext)(ref output)).WriteBool(MultiscaleAnchorGeneration);
		}
		if (HasMinLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)1);
			((WriteContext)(ref output)).WriteInt32(MinLevel);
		}
		if (HasMaxLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)1);
			((WriteContext)(ref output)).WriteInt32(MaxLevel);
		}
		if (HasAnchorScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)149, (byte)1);
			((WriteContext)(ref output)).WriteFloat(AnchorScale);
		}
		if (HasScalesPerOctave)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)152, (byte)1);
			((WriteContext)(ref output)).WriteInt32(ScalesPerOctave);
		}
		if (HasNormalizeCoordinates)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)160, (byte)1);
			((WriteContext)(ref output)).WriteBool(NormalizeCoordinates);
		}
		fixedAnchors_.WriteTo(ref output, _repeated_fixedAnchors_codec);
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
		if (HasInputSizeWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InputSizeWidth);
		}
		if (HasInputSizeHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InputSizeHeight);
		}
		if (HasMinScale)
		{
			num += 5;
		}
		if (HasMaxScale)
		{
			num += 5;
		}
		if (HasAnchorOffsetX)
		{
			num += 5;
		}
		if (HasAnchorOffsetY)
		{
			num += 5;
		}
		if (HasNumLayers)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumLayers);
		}
		num += featureMapWidth_.CalculateSize(_repeated_featureMapWidth_codec);
		num += featureMapHeight_.CalculateSize(_repeated_featureMapHeight_codec);
		num += strides_.CalculateSize(_repeated_strides_codec);
		num += aspectRatios_.CalculateSize(_repeated_aspectRatios_codec);
		if (HasReduceBoxesInLowestLayer)
		{
			num += 2;
		}
		if (HasInterpolatedScaleAspectRatio)
		{
			num += 5;
		}
		if (HasFixedAnchorSize)
		{
			num += 2;
		}
		if (HasMultiscaleAnchorGeneration)
		{
			num += 2;
		}
		if (HasMinLevel)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MinLevel);
		}
		if (HasMaxLevel)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxLevel);
		}
		if (HasAnchorScale)
		{
			num += 6;
		}
		if (HasScalesPerOctave)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScalesPerOctave);
		}
		if (HasNormalizeCoordinates)
		{
			num += 3;
		}
		num += fixedAnchors_.CalculateSize(_repeated_fixedAnchors_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SsdAnchorsCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasInputSizeWidth)
			{
				InputSizeWidth = other.InputSizeWidth;
			}
			if (other.HasInputSizeHeight)
			{
				InputSizeHeight = other.InputSizeHeight;
			}
			if (other.HasMinScale)
			{
				MinScale = other.MinScale;
			}
			if (other.HasMaxScale)
			{
				MaxScale = other.MaxScale;
			}
			if (other.HasAnchorOffsetX)
			{
				AnchorOffsetX = other.AnchorOffsetX;
			}
			if (other.HasAnchorOffsetY)
			{
				AnchorOffsetY = other.AnchorOffsetY;
			}
			if (other.HasNumLayers)
			{
				NumLayers = other.NumLayers;
			}
			featureMapWidth_.Add((IEnumerable<int>)other.featureMapWidth_);
			featureMapHeight_.Add((IEnumerable<int>)other.featureMapHeight_);
			strides_.Add((IEnumerable<int>)other.strides_);
			aspectRatios_.Add((IEnumerable<float>)other.aspectRatios_);
			if (other.HasReduceBoxesInLowestLayer)
			{
				ReduceBoxesInLowestLayer = other.ReduceBoxesInLowestLayer;
			}
			if (other.HasInterpolatedScaleAspectRatio)
			{
				InterpolatedScaleAspectRatio = other.InterpolatedScaleAspectRatio;
			}
			if (other.HasFixedAnchorSize)
			{
				FixedAnchorSize = other.FixedAnchorSize;
			}
			if (other.HasMultiscaleAnchorGeneration)
			{
				MultiscaleAnchorGeneration = other.MultiscaleAnchorGeneration;
			}
			if (other.HasMinLevel)
			{
				MinLevel = other.MinLevel;
			}
			if (other.HasMaxLevel)
			{
				MaxLevel = other.MaxLevel;
			}
			if (other.HasAnchorScale)
			{
				AnchorScale = other.AnchorScale;
			}
			if (other.HasScalesPerOctave)
			{
				ScalesPerOctave = other.ScalesPerOctave;
			}
			if (other.HasNormalizeCoordinates)
			{
				NormalizeCoordinates = other.NormalizeCoordinates;
			}
			fixedAnchors_.Add((IEnumerable<Anchor>)other.fixedAnchors_);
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
				InputSizeWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				InputSizeHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 29u:
				MinScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				MaxScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				AnchorOffsetX = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				AnchorOffsetY = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 56u:
				NumLayers = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 64u:
			case 66u:
				featureMapWidth_.AddEntriesFrom(ref input, _repeated_featureMapWidth_codec);
				break;
			case 72u:
			case 74u:
				featureMapHeight_.AddEntriesFrom(ref input, _repeated_featureMapHeight_codec);
				break;
			case 80u:
			case 82u:
				strides_.AddEntriesFrom(ref input, _repeated_strides_codec);
				break;
			case 90u:
			case 93u:
				aspectRatios_.AddEntriesFrom(ref input, _repeated_aspectRatios_codec);
				break;
			case 96u:
				ReduceBoxesInLowestLayer = ((ParseContext)(ref input)).ReadBool();
				break;
			case 109u:
				InterpolatedScaleAspectRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 112u:
				FixedAnchorSize = ((ParseContext)(ref input)).ReadBool();
				break;
			case 120u:
				MultiscaleAnchorGeneration = ((ParseContext)(ref input)).ReadBool();
				break;
			case 128u:
				MinLevel = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 136u:
				MaxLevel = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 149u:
				AnchorScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 152u:
				ScalesPerOctave = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 160u:
				NormalizeCoordinates = ((ParseContext)(ref input)).ReadBool();
				break;
			case 170u:
				fixedAnchors_.AddEntriesFrom(ref input, _repeated_fixedAnchors_codec);
				break;
			}
		}
	}
}
