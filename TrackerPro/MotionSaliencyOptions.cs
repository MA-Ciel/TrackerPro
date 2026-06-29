using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MotionSaliencyOptions : IMessage<MotionSaliencyOptions>, IMessage, IEquatable<MotionSaliencyOptions>, IDeepCloneable<MotionSaliencyOptions>, IBufferMessage
{
	private static readonly MessageParser<MotionSaliencyOptions> _parser = new MessageParser<MotionSaliencyOptions>((Func<MotionSaliencyOptions>)(() => new MotionSaliencyOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int BoundLeftFieldNumber = 1;

	private static readonly float BoundLeftDefaultValue = 0.3f;

	private float boundLeft_;

	public const int BoundBottomFieldNumber = 2;

	private static readonly float BoundBottomDefaultValue = 0.3f;

	private float boundBottom_;

	public const int BoundRightFieldNumber = 15;

	private static readonly float BoundRightDefaultValue = 0.3f;

	private float boundRight_;

	public const int BoundTopFieldNumber = 16;

	private static readonly float BoundTopDefaultValue = 0.3f;

	private float boundTop_;

	public const int SaliencyWeightFieldNumber = 3;

	private static readonly float SaliencyWeightDefaultValue = 20f;

	private float saliencyWeight_;

	public const int ScaleWeightByFlowMagnitudeFieldNumber = 8;

	private static readonly bool ScaleWeightByFlowMagnitudeDefaultValue = false;

	private bool scaleWeightByFlowMagnitude_;

	public const int MinFeaturesFieldNumber = 4;

	private static readonly int MinFeaturesDefaultValue = 5;

	private int minFeatures_;

	public const int UseOnlyForegroundRegionsFieldNumber = 9;

	private static readonly bool UseOnlyForegroundRegionsDefaultValue = false;

	private bool useOnlyForegroundRegions_;

	public const int MinIrlsModeWeightFieldNumber = 10;

	private static readonly float MinIrlsModeWeightDefaultValue = 10f;

	private float minIrlsModeWeight_;

	public const int NumTopIrlsModesFieldNumber = 11;

	private static readonly int NumTopIrlsModesDefaultValue = 3;

	private int numTopIrlsModes_;

	public const int ModeBandWidthFieldNumber = 12;

	private static readonly float ModeBandWidthDefaultValue = 0.1f;

	private float modeBandWidth_;

	public const int SelectionFrameRadiusFieldNumber = 5;

	private static readonly int SelectionFrameRadiusDefaultValue = 5;

	private int selectionFrameRadius_;

	public const int SelectionSupportDistanceFieldNumber = 6;

	private static readonly float SelectionSupportDistanceDefaultValue = 0.2f;

	private float selectionSupportDistance_;

	public const int SelectionMinimumSupportFieldNumber = 7;

	private static readonly int SelectionMinimumSupportDefaultValue = 4;

	private int selectionMinimumSupport_;

	public const int FilteringSigmaSpaceFieldNumber = 13;

	private static readonly float FilteringSigmaSpaceDefaultValue = 0.05f;

	private float filteringSigmaSpace_;

	public const int FilteringSigmaTimeFieldNumber = 14;

	private static readonly float FilteringSigmaTimeDefaultValue = 5f;

	private float filteringSigmaTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotionSaliencyOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionSaliencyReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BoundLeft
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return boundLeft_;
			}
			return BoundLeftDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			boundLeft_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoundLeft => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BoundBottom
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return boundBottom_;
			}
			return BoundBottomDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			boundBottom_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoundBottom => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BoundRight
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return boundRight_;
			}
			return BoundRightDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			boundRight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoundRight => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BoundTop
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return boundTop_;
			}
			return BoundTopDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			boundTop_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoundTop => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SaliencyWeight
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return saliencyWeight_;
			}
			return SaliencyWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			saliencyWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSaliencyWeight => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ScaleWeightByFlowMagnitude
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return scaleWeightByFlowMagnitude_;
			}
			return ScaleWeightByFlowMagnitudeDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			scaleWeightByFlowMagnitude_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScaleWeightByFlowMagnitude => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinFeatures
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return minFeatures_;
			}
			return MinFeaturesDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			minFeatures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinFeatures => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseOnlyForegroundRegions
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return useOnlyForegroundRegions_;
			}
			return UseOnlyForegroundRegionsDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			useOnlyForegroundRegions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseOnlyForegroundRegions => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinIrlsModeWeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return minIrlsModeWeight_;
			}
			return MinIrlsModeWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			minIrlsModeWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinIrlsModeWeight => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumTopIrlsModes
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return numTopIrlsModes_;
			}
			return NumTopIrlsModesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			numTopIrlsModes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumTopIrlsModes => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ModeBandWidth
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return modeBandWidth_;
			}
			return ModeBandWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			modeBandWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasModeBandWidth => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SelectionFrameRadius
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return selectionFrameRadius_;
			}
			return SelectionFrameRadiusDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			selectionFrameRadius_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSelectionFrameRadius => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SelectionSupportDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return selectionSupportDistance_;
			}
			return SelectionSupportDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			selectionSupportDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSelectionSupportDistance => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SelectionMinimumSupport
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return selectionMinimumSupport_;
			}
			return SelectionMinimumSupportDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			selectionMinimumSupport_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSelectionMinimumSupport => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FilteringSigmaSpace
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return filteringSigmaSpace_;
			}
			return FilteringSigmaSpaceDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			filteringSigmaSpace_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFilteringSigmaSpace => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FilteringSigmaTime
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return filteringSigmaTime_;
			}
			return FilteringSigmaTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			filteringSigmaTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFilteringSigmaTime => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionSaliencyOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionSaliencyOptions(MotionSaliencyOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		boundLeft_ = other.boundLeft_;
		boundBottom_ = other.boundBottom_;
		boundRight_ = other.boundRight_;
		boundTop_ = other.boundTop_;
		saliencyWeight_ = other.saliencyWeight_;
		scaleWeightByFlowMagnitude_ = other.scaleWeightByFlowMagnitude_;
		minFeatures_ = other.minFeatures_;
		useOnlyForegroundRegions_ = other.useOnlyForegroundRegions_;
		minIrlsModeWeight_ = other.minIrlsModeWeight_;
		numTopIrlsModes_ = other.numTopIrlsModes_;
		modeBandWidth_ = other.modeBandWidth_;
		selectionFrameRadius_ = other.selectionFrameRadius_;
		selectionSupportDistance_ = other.selectionSupportDistance_;
		selectionMinimumSupport_ = other.selectionMinimumSupport_;
		filteringSigmaSpace_ = other.filteringSigmaSpace_;
		filteringSigmaTime_ = other.filteringSigmaTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionSaliencyOptions Clone()
	{
		return new MotionSaliencyOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoundLeft()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoundBottom()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoundRight()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoundTop()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSaliencyWeight()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScaleWeightByFlowMagnitude()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinFeatures()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseOnlyForegroundRegions()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinIrlsModeWeight()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumTopIrlsModes()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearModeBandWidth()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSelectionFrameRadius()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSelectionSupportDistance()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSelectionMinimumSupport()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFilteringSigmaSpace()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFilteringSigmaTime()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotionSaliencyOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotionSaliencyOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BoundLeft, other.BoundLeft))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BoundBottom, other.BoundBottom))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BoundRight, other.BoundRight))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BoundTop, other.BoundTop))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SaliencyWeight, other.SaliencyWeight))
		{
			return false;
		}
		if (ScaleWeightByFlowMagnitude != other.ScaleWeightByFlowMagnitude)
		{
			return false;
		}
		if (MinFeatures != other.MinFeatures)
		{
			return false;
		}
		if (UseOnlyForegroundRegions != other.UseOnlyForegroundRegions)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinIrlsModeWeight, other.MinIrlsModeWeight))
		{
			return false;
		}
		if (NumTopIrlsModes != other.NumTopIrlsModes)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ModeBandWidth, other.ModeBandWidth))
		{
			return false;
		}
		if (SelectionFrameRadius != other.SelectionFrameRadius)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SelectionSupportDistance, other.SelectionSupportDistance))
		{
			return false;
		}
		if (SelectionMinimumSupport != other.SelectionMinimumSupport)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FilteringSigmaSpace, other.FilteringSigmaSpace))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FilteringSigmaTime, other.FilteringSigmaTime))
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
		if (HasBoundLeft)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BoundLeft);
		}
		if (HasBoundBottom)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BoundBottom);
		}
		if (HasBoundRight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BoundRight);
		}
		if (HasBoundTop)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BoundTop);
		}
		if (HasSaliencyWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SaliencyWeight);
		}
		if (HasScaleWeightByFlowMagnitude)
		{
			num ^= ScaleWeightByFlowMagnitude.GetHashCode();
		}
		if (HasMinFeatures)
		{
			num ^= MinFeatures.GetHashCode();
		}
		if (HasUseOnlyForegroundRegions)
		{
			num ^= UseOnlyForegroundRegions.GetHashCode();
		}
		if (HasMinIrlsModeWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinIrlsModeWeight);
		}
		if (HasNumTopIrlsModes)
		{
			num ^= NumTopIrlsModes.GetHashCode();
		}
		if (HasModeBandWidth)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ModeBandWidth);
		}
		if (HasSelectionFrameRadius)
		{
			num ^= SelectionFrameRadius.GetHashCode();
		}
		if (HasSelectionSupportDistance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SelectionSupportDistance);
		}
		if (HasSelectionMinimumSupport)
		{
			num ^= SelectionMinimumSupport.GetHashCode();
		}
		if (HasFilteringSigmaSpace)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FilteringSigmaSpace);
		}
		if (HasFilteringSigmaTime)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FilteringSigmaTime);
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
		if (HasBoundLeft)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(BoundLeft);
		}
		if (HasBoundBottom)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(BoundBottom);
		}
		if (HasSaliencyWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(SaliencyWeight);
		}
		if (HasMinFeatures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(MinFeatures);
		}
		if (HasSelectionFrameRadius)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(SelectionFrameRadius);
		}
		if (HasSelectionSupportDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(SelectionSupportDistance);
		}
		if (HasSelectionMinimumSupport)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteInt32(SelectionMinimumSupport);
		}
		if (HasScaleWeightByFlowMagnitude)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteBool(ScaleWeightByFlowMagnitude);
		}
		if (HasUseOnlyForegroundRegions)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteBool(UseOnlyForegroundRegions);
		}
		if (HasMinIrlsModeWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)85);
			((WriteContext)(ref output)).WriteFloat(MinIrlsModeWeight);
		}
		if (HasNumTopIrlsModes)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt32(NumTopIrlsModes);
		}
		if (HasModeBandWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)101);
			((WriteContext)(ref output)).WriteFloat(ModeBandWidth);
		}
		if (HasFilteringSigmaSpace)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)109);
			((WriteContext)(ref output)).WriteFloat(FilteringSigmaSpace);
		}
		if (HasFilteringSigmaTime)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)117);
			((WriteContext)(ref output)).WriteFloat(FilteringSigmaTime);
		}
		if (HasBoundRight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)125);
			((WriteContext)(ref output)).WriteFloat(BoundRight);
		}
		if (HasBoundTop)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)1);
			((WriteContext)(ref output)).WriteFloat(BoundTop);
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
		if (HasBoundLeft)
		{
			num += 5;
		}
		if (HasBoundBottom)
		{
			num += 5;
		}
		if (HasBoundRight)
		{
			num += 5;
		}
		if (HasBoundTop)
		{
			num += 6;
		}
		if (HasSaliencyWeight)
		{
			num += 5;
		}
		if (HasScaleWeightByFlowMagnitude)
		{
			num += 2;
		}
		if (HasMinFeatures)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinFeatures);
		}
		if (HasUseOnlyForegroundRegions)
		{
			num += 2;
		}
		if (HasMinIrlsModeWeight)
		{
			num += 5;
		}
		if (HasNumTopIrlsModes)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumTopIrlsModes);
		}
		if (HasModeBandWidth)
		{
			num += 5;
		}
		if (HasSelectionFrameRadius)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectionFrameRadius);
		}
		if (HasSelectionSupportDistance)
		{
			num += 5;
		}
		if (HasSelectionMinimumSupport)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectionMinimumSupport);
		}
		if (HasFilteringSigmaSpace)
		{
			num += 5;
		}
		if (HasFilteringSigmaTime)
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
	public void MergeFrom(MotionSaliencyOptions other)
	{
		if (other != null)
		{
			if (other.HasBoundLeft)
			{
				BoundLeft = other.BoundLeft;
			}
			if (other.HasBoundBottom)
			{
				BoundBottom = other.BoundBottom;
			}
			if (other.HasBoundRight)
			{
				BoundRight = other.BoundRight;
			}
			if (other.HasBoundTop)
			{
				BoundTop = other.BoundTop;
			}
			if (other.HasSaliencyWeight)
			{
				SaliencyWeight = other.SaliencyWeight;
			}
			if (other.HasScaleWeightByFlowMagnitude)
			{
				ScaleWeightByFlowMagnitude = other.ScaleWeightByFlowMagnitude;
			}
			if (other.HasMinFeatures)
			{
				MinFeatures = other.MinFeatures;
			}
			if (other.HasUseOnlyForegroundRegions)
			{
				UseOnlyForegroundRegions = other.UseOnlyForegroundRegions;
			}
			if (other.HasMinIrlsModeWeight)
			{
				MinIrlsModeWeight = other.MinIrlsModeWeight;
			}
			if (other.HasNumTopIrlsModes)
			{
				NumTopIrlsModes = other.NumTopIrlsModes;
			}
			if (other.HasModeBandWidth)
			{
				ModeBandWidth = other.ModeBandWidth;
			}
			if (other.HasSelectionFrameRadius)
			{
				SelectionFrameRadius = other.SelectionFrameRadius;
			}
			if (other.HasSelectionSupportDistance)
			{
				SelectionSupportDistance = other.SelectionSupportDistance;
			}
			if (other.HasSelectionMinimumSupport)
			{
				SelectionMinimumSupport = other.SelectionMinimumSupport;
			}
			if (other.HasFilteringSigmaSpace)
			{
				FilteringSigmaSpace = other.FilteringSigmaSpace;
			}
			if (other.HasFilteringSigmaTime)
			{
				FilteringSigmaTime = other.FilteringSigmaTime;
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
				BoundLeft = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				BoundBottom = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				SaliencyWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 32u:
				MinFeatures = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 40u:
				SelectionFrameRadius = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 53u:
				SelectionSupportDistance = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 56u:
				SelectionMinimumSupport = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 64u:
				ScaleWeightByFlowMagnitude = ((ParseContext)(ref input)).ReadBool();
				break;
			case 72u:
				UseOnlyForegroundRegions = ((ParseContext)(ref input)).ReadBool();
				break;
			case 85u:
				MinIrlsModeWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 88u:
				NumTopIrlsModes = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 101u:
				ModeBandWidth = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 109u:
				FilteringSigmaSpace = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 117u:
				FilteringSigmaTime = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 125u:
				BoundRight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 133u:
				BoundTop = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
