using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TfLiteTensorsToDetectionsCalculatorOptions : IMessage<TfLiteTensorsToDetectionsCalculatorOptions>, IMessage, IEquatable<TfLiteTensorsToDetectionsCalculatorOptions>, IDeepCloneable<TfLiteTensorsToDetectionsCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TfLiteTensorsToDetectionsCalculatorOptions> Ext = new Extension<CalculatorOptions, TfLiteTensorsToDetectionsCalculatorOptions>(246514968, FieldCodec.ForMessage<TfLiteTensorsToDetectionsCalculatorOptions>(1972119746u, Parser));
	}

	private static readonly MessageParser<TfLiteTensorsToDetectionsCalculatorOptions> _parser = new MessageParser<TfLiteTensorsToDetectionsCalculatorOptions>((Func<TfLiteTensorsToDetectionsCalculatorOptions>)(() => new TfLiteTensorsToDetectionsCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NumClassesFieldNumber = 1;

	private static readonly int NumClassesDefaultValue = 0;

	private int numClasses_;

	public const int NumBoxesFieldNumber = 2;

	private static readonly int NumBoxesDefaultValue = 0;

	private int numBoxes_;

	public const int NumCoordsFieldNumber = 3;

	private static readonly int NumCoordsDefaultValue = 0;

	private int numCoords_;

	public const int KeypointCoordOffsetFieldNumber = 9;

	private static readonly int KeypointCoordOffsetDefaultValue = 0;

	private int keypointCoordOffset_;

	public const int NumKeypointsFieldNumber = 10;

	private static readonly int NumKeypointsDefaultValue = 0;

	private int numKeypoints_;

	public const int NumValuesPerKeypointFieldNumber = 11;

	private static readonly int NumValuesPerKeypointDefaultValue = 2;

	private int numValuesPerKeypoint_;

	public const int BoxCoordOffsetFieldNumber = 12;

	private static readonly int BoxCoordOffsetDefaultValue = 0;

	private int boxCoordOffset_;

	public const int XScaleFieldNumber = 4;

	private static readonly float XScaleDefaultValue = 0f;

	private float xScale_;

	public const int YScaleFieldNumber = 5;

	private static readonly float YScaleDefaultValue = 0f;

	private float yScale_;

	public const int WScaleFieldNumber = 6;

	private static readonly float WScaleDefaultValue = 0f;

	private float wScale_;

	public const int HScaleFieldNumber = 7;

	private static readonly float HScaleDefaultValue = 0f;

	private float hScale_;

	public const int ApplyExponentialOnBoxSizeFieldNumber = 13;

	private static readonly bool ApplyExponentialOnBoxSizeDefaultValue = false;

	private bool applyExponentialOnBoxSize_;

	public const int ReverseOutputOrderFieldNumber = 14;

	private static readonly bool ReverseOutputOrderDefaultValue = false;

	private bool reverseOutputOrder_;

	public const int IgnoreClassesFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ignoreClasses_codec = FieldCodec.ForInt32(64u);

	private readonly RepeatedField<int> ignoreClasses_ = new RepeatedField<int>();

	public const int SigmoidScoreFieldNumber = 15;

	private static readonly bool SigmoidScoreDefaultValue = false;

	private bool sigmoidScore_;

	public const int ScoreClippingThreshFieldNumber = 16;

	private static readonly float ScoreClippingThreshDefaultValue = 0f;

	private float scoreClippingThresh_;

	public const int FlipVerticallyFieldNumber = 18;

	private static readonly bool FlipVerticallyDefaultValue = false;

	private bool flipVertically_;

	public const int MinScoreThreshFieldNumber = 19;

	private static readonly float MinScoreThreshDefaultValue = 0f;

	private float minScoreThresh_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TfLiteTensorsToDetectionsCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TfliteTensorsToDetectionsCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumClasses
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numClasses_;
			}
			return NumClassesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numClasses_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumClasses => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumBoxes
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return numBoxes_;
			}
			return NumBoxesDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			numBoxes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumBoxes => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumCoords
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return numCoords_;
			}
			return NumCoordsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			numCoords_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumCoords => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KeypointCoordOffset
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return keypointCoordOffset_;
			}
			return KeypointCoordOffsetDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			keypointCoordOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKeypointCoordOffset => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumKeypoints
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return numKeypoints_;
			}
			return NumKeypointsDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			numKeypoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumKeypoints => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumValuesPerKeypoint
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return numValuesPerKeypoint_;
			}
			return NumValuesPerKeypointDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			numValuesPerKeypoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumValuesPerKeypoint => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BoxCoordOffset
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return boxCoordOffset_;
			}
			return BoxCoordOffsetDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			boxCoordOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoxCoordOffset => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float XScale
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return xScale_;
			}
			return XScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			xScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasXScale => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float YScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return yScale_;
			}
			return YScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			yScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasYScale => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float WScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return wScale_;
			}
			return WScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			wScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWScale => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return hScale_;
			}
			return HScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			hScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHScale => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ApplyExponentialOnBoxSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return applyExponentialOnBoxSize_;
			}
			return ApplyExponentialOnBoxSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			applyExponentialOnBoxSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasApplyExponentialOnBoxSize => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReverseOutputOrder
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return reverseOutputOrder_;
			}
			return ReverseOutputOrderDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			reverseOutputOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReverseOutputOrder => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> IgnoreClasses => ignoreClasses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SigmoidScore
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return sigmoidScore_;
			}
			return SigmoidScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			sigmoidScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSigmoidScore => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScoreClippingThresh
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return scoreClippingThresh_;
			}
			return ScoreClippingThreshDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			scoreClippingThresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScoreClippingThresh => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipVertically
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return flipVertically_;
			}
			return FlipVerticallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			flipVertically_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipVertically => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinScoreThresh
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000u) != 0)
			{
				return minScoreThresh_;
			}
			return MinScoreThreshDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			minScoreThresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinScoreThresh => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToDetectionsCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToDetectionsCalculatorOptions(TfLiteTensorsToDetectionsCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		numClasses_ = other.numClasses_;
		numBoxes_ = other.numBoxes_;
		numCoords_ = other.numCoords_;
		keypointCoordOffset_ = other.keypointCoordOffset_;
		numKeypoints_ = other.numKeypoints_;
		numValuesPerKeypoint_ = other.numValuesPerKeypoint_;
		boxCoordOffset_ = other.boxCoordOffset_;
		xScale_ = other.xScale_;
		yScale_ = other.yScale_;
		wScale_ = other.wScale_;
		hScale_ = other.hScale_;
		applyExponentialOnBoxSize_ = other.applyExponentialOnBoxSize_;
		reverseOutputOrder_ = other.reverseOutputOrder_;
		ignoreClasses_ = other.ignoreClasses_.Clone();
		sigmoidScore_ = other.sigmoidScore_;
		scoreClippingThresh_ = other.scoreClippingThresh_;
		flipVertically_ = other.flipVertically_;
		minScoreThresh_ = other.minScoreThresh_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToDetectionsCalculatorOptions Clone()
	{
		return new TfLiteTensorsToDetectionsCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumClasses()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumBoxes()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumCoords()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKeypointCoordOffset()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumKeypoints()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumValuesPerKeypoint()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoxCoordOffset()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearXScale()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearYScale()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWScale()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHScale()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearApplyExponentialOnBoxSize()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReverseOutputOrder()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSigmoidScore()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScoreClippingThresh()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipVertically()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinScoreThresh()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TfLiteTensorsToDetectionsCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TfLiteTensorsToDetectionsCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NumClasses != other.NumClasses)
		{
			return false;
		}
		if (NumBoxes != other.NumBoxes)
		{
			return false;
		}
		if (NumCoords != other.NumCoords)
		{
			return false;
		}
		if (KeypointCoordOffset != other.KeypointCoordOffset)
		{
			return false;
		}
		if (NumKeypoints != other.NumKeypoints)
		{
			return false;
		}
		if (NumValuesPerKeypoint != other.NumValuesPerKeypoint)
		{
			return false;
		}
		if (BoxCoordOffset != other.BoxCoordOffset)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(XScale, other.XScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(YScale, other.YScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(WScale, other.WScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HScale, other.HScale))
		{
			return false;
		}
		if (ApplyExponentialOnBoxSize != other.ApplyExponentialOnBoxSize)
		{
			return false;
		}
		if (ReverseOutputOrder != other.ReverseOutputOrder)
		{
			return false;
		}
		if (!ignoreClasses_.Equals(other.ignoreClasses_))
		{
			return false;
		}
		if (SigmoidScore != other.SigmoidScore)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScoreClippingThresh, other.ScoreClippingThresh))
		{
			return false;
		}
		if (FlipVertically != other.FlipVertically)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinScoreThresh, other.MinScoreThresh))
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
		if (HasNumClasses)
		{
			num ^= NumClasses.GetHashCode();
		}
		if (HasNumBoxes)
		{
			num ^= NumBoxes.GetHashCode();
		}
		if (HasNumCoords)
		{
			num ^= NumCoords.GetHashCode();
		}
		if (HasKeypointCoordOffset)
		{
			num ^= KeypointCoordOffset.GetHashCode();
		}
		if (HasNumKeypoints)
		{
			num ^= NumKeypoints.GetHashCode();
		}
		if (HasNumValuesPerKeypoint)
		{
			num ^= NumValuesPerKeypoint.GetHashCode();
		}
		if (HasBoxCoordOffset)
		{
			num ^= BoxCoordOffset.GetHashCode();
		}
		if (HasXScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(XScale);
		}
		if (HasYScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(YScale);
		}
		if (HasWScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(WScale);
		}
		if (HasHScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HScale);
		}
		if (HasApplyExponentialOnBoxSize)
		{
			num ^= ApplyExponentialOnBoxSize.GetHashCode();
		}
		if (HasReverseOutputOrder)
		{
			num ^= ReverseOutputOrder.GetHashCode();
		}
		num ^= ((object)ignoreClasses_).GetHashCode();
		if (HasSigmoidScore)
		{
			num ^= SigmoidScore.GetHashCode();
		}
		if (HasScoreClippingThresh)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScoreClippingThresh);
		}
		if (HasFlipVertically)
		{
			num ^= FlipVertically.GetHashCode();
		}
		if (HasMinScoreThresh)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinScoreThresh);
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
		if (HasNumClasses)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(NumClasses);
		}
		if (HasNumBoxes)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(NumBoxes);
		}
		if (HasNumCoords)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(NumCoords);
		}
		if (HasXScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(XScale);
		}
		if (HasYScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(YScale);
		}
		if (HasWScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(WScale);
		}
		if (HasHScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(HScale);
		}
		ignoreClasses_.WriteTo(ref output, _repeated_ignoreClasses_codec);
		if (HasKeypointCoordOffset)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteInt32(KeypointCoordOffset);
		}
		if (HasNumKeypoints)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteInt32(NumKeypoints);
		}
		if (HasNumValuesPerKeypoint)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt32(NumValuesPerKeypoint);
		}
		if (HasBoxCoordOffset)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteInt32(BoxCoordOffset);
		}
		if (HasApplyExponentialOnBoxSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)104);
			((WriteContext)(ref output)).WriteBool(ApplyExponentialOnBoxSize);
		}
		if (HasReverseOutputOrder)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)112);
			((WriteContext)(ref output)).WriteBool(ReverseOutputOrder);
		}
		if (HasSigmoidScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)120);
			((WriteContext)(ref output)).WriteBool(SigmoidScore);
		}
		if (HasScoreClippingThresh)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)1);
			((WriteContext)(ref output)).WriteFloat(ScoreClippingThresh);
		}
		if (HasFlipVertically)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)144, (byte)1);
			((WriteContext)(ref output)).WriteBool(FlipVertically);
		}
		if (HasMinScoreThresh)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)157, (byte)1);
			((WriteContext)(ref output)).WriteFloat(MinScoreThresh);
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
		if (HasNumClasses)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumClasses);
		}
		if (HasNumBoxes)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumBoxes);
		}
		if (HasNumCoords)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumCoords);
		}
		if (HasKeypointCoordOffset)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeypointCoordOffset);
		}
		if (HasNumKeypoints)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumKeypoints);
		}
		if (HasNumValuesPerKeypoint)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumValuesPerKeypoint);
		}
		if (HasBoxCoordOffset)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoxCoordOffset);
		}
		if (HasXScale)
		{
			num += 5;
		}
		if (HasYScale)
		{
			num += 5;
		}
		if (HasWScale)
		{
			num += 5;
		}
		if (HasHScale)
		{
			num += 5;
		}
		if (HasApplyExponentialOnBoxSize)
		{
			num += 2;
		}
		if (HasReverseOutputOrder)
		{
			num += 2;
		}
		num += ignoreClasses_.CalculateSize(_repeated_ignoreClasses_codec);
		if (HasSigmoidScore)
		{
			num += 2;
		}
		if (HasScoreClippingThresh)
		{
			num += 6;
		}
		if (HasFlipVertically)
		{
			num += 3;
		}
		if (HasMinScoreThresh)
		{
			num += 6;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TfLiteTensorsToDetectionsCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasNumClasses)
			{
				NumClasses = other.NumClasses;
			}
			if (other.HasNumBoxes)
			{
				NumBoxes = other.NumBoxes;
			}
			if (other.HasNumCoords)
			{
				NumCoords = other.NumCoords;
			}
			if (other.HasKeypointCoordOffset)
			{
				KeypointCoordOffset = other.KeypointCoordOffset;
			}
			if (other.HasNumKeypoints)
			{
				NumKeypoints = other.NumKeypoints;
			}
			if (other.HasNumValuesPerKeypoint)
			{
				NumValuesPerKeypoint = other.NumValuesPerKeypoint;
			}
			if (other.HasBoxCoordOffset)
			{
				BoxCoordOffset = other.BoxCoordOffset;
			}
			if (other.HasXScale)
			{
				XScale = other.XScale;
			}
			if (other.HasYScale)
			{
				YScale = other.YScale;
			}
			if (other.HasWScale)
			{
				WScale = other.WScale;
			}
			if (other.HasHScale)
			{
				HScale = other.HScale;
			}
			if (other.HasApplyExponentialOnBoxSize)
			{
				ApplyExponentialOnBoxSize = other.ApplyExponentialOnBoxSize;
			}
			if (other.HasReverseOutputOrder)
			{
				ReverseOutputOrder = other.ReverseOutputOrder;
			}
			ignoreClasses_.Add((IEnumerable<int>)other.ignoreClasses_);
			if (other.HasSigmoidScore)
			{
				SigmoidScore = other.SigmoidScore;
			}
			if (other.HasScoreClippingThresh)
			{
				ScoreClippingThresh = other.ScoreClippingThresh;
			}
			if (other.HasFlipVertically)
			{
				FlipVertically = other.FlipVertically;
			}
			if (other.HasMinScoreThresh)
			{
				MinScoreThresh = other.MinScoreThresh;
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
				NumClasses = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				NumBoxes = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				NumCoords = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 37u:
				XScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				YScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				WScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				HScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 64u:
			case 66u:
				ignoreClasses_.AddEntriesFrom(ref input, _repeated_ignoreClasses_codec);
				break;
			case 72u:
				KeypointCoordOffset = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 80u:
				NumKeypoints = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 88u:
				NumValuesPerKeypoint = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 96u:
				BoxCoordOffset = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 104u:
				ApplyExponentialOnBoxSize = ((ParseContext)(ref input)).ReadBool();
				break;
			case 112u:
				ReverseOutputOrder = ((ParseContext)(ref input)).ReadBool();
				break;
			case 120u:
				SigmoidScore = ((ParseContext)(ref input)).ReadBool();
				break;
			case 133u:
				ScoreClippingThresh = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 144u:
				FlipVertically = ((ParseContext)(ref input)).ReadBool();
				break;
			case 157u:
				MinScoreThresh = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
