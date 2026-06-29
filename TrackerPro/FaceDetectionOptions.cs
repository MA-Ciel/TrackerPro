using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FaceDetectionOptions : IMessage<FaceDetectionOptions>, IMessage, IEquatable<FaceDetectionOptions>, IDeepCloneable<FaceDetectionOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, FaceDetectionOptions> Ext = new Extension<CalculatorOptions, FaceDetectionOptions>(374290926, FieldCodec.ForMessage<FaceDetectionOptions>(2994327410u, Parser));
	}

	private static readonly MessageParser<FaceDetectionOptions> _parser = new MessageParser<FaceDetectionOptions>((Func<FaceDetectionOptions>)(() => new FaceDetectionOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ModelPathFieldNumber = 1;

	private static readonly string ModelPathDefaultValue = "";

	private string modelPath_;

	public const int GpuOriginFieldNumber = 11;

	private static readonly GpuOrigin.Types.Mode GpuOriginDefaultValue = TrackerPro.GpuOrigin.Types.Mode.Default;

	private GpuOrigin.Types.Mode gpuOrigin_;

	public const int TensorWidthFieldNumber = 21;

	private static readonly int TensorWidthDefaultValue = 0;

	private int tensorWidth_;

	public const int TensorHeightFieldNumber = 22;

	private static readonly int TensorHeightDefaultValue = 0;

	private int tensorHeight_;

	public const int NumLayersFieldNumber = 23;

	private static readonly int NumLayersDefaultValue = 0;

	private int numLayers_;

	public const int StridesFieldNumber = 24;

	private static readonly FieldCodec<int> _repeated_strides_codec = FieldCodec.ForInt32(192u);

	private readonly RepeatedField<int> strides_ = new RepeatedField<int>();

	public const int InterpolatedScaleAspectRatioFieldNumber = 25;

	private static readonly float InterpolatedScaleAspectRatioDefaultValue = 1f;

	private float interpolatedScaleAspectRatio_;

	public const int NumBoxesFieldNumber = 31;

	private static readonly int NumBoxesDefaultValue = 0;

	private int numBoxes_;

	public const int XScaleFieldNumber = 32;

	private static readonly float XScaleDefaultValue = 0f;

	private float xScale_;

	public const int YScaleFieldNumber = 33;

	private static readonly float YScaleDefaultValue = 0f;

	private float yScale_;

	public const int WScaleFieldNumber = 34;

	private static readonly float WScaleDefaultValue = 0f;

	private float wScale_;

	public const int HScaleFieldNumber = 35;

	private static readonly float HScaleDefaultValue = 0f;

	private float hScale_;

	public const int MinScoreThreshFieldNumber = 36;

	private static readonly float MinScoreThreshDefaultValue = 0f;

	private float minScoreThresh_;

	public const int DelegateFieldNumber = 6;

	private InferenceCalculatorOptions.Types.Delegate delegate_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FaceDetectionOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FaceDetectionReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ModelPath
	{
		get
		{
			return modelPath_ ?? ModelPathDefaultValue;
		}
		set
		{
			modelPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasModelPath => modelPath_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuOrigin.Types.Mode GpuOrigin
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return gpuOrigin_;
			}
			return GpuOriginDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gpuOrigin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGpuOrigin => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TensorWidth
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return tensorWidth_;
			}
			return TensorWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			tensorWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTensorWidth => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TensorHeight
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return tensorHeight_;
			}
			return TensorHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			tensorHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTensorHeight => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumLayers
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return numLayers_;
			}
			return NumLayersDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			numLayers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumLayers => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Strides => strides_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InterpolatedScaleAspectRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return interpolatedScaleAspectRatio_;
			}
			return InterpolatedScaleAspectRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			interpolatedScaleAspectRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInterpolatedScaleAspectRatio => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumBoxes
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return numBoxes_;
			}
			return NumBoxesDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			numBoxes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumBoxes => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float XScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return xScale_;
			}
			return XScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			xScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasXScale => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float YScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return yScale_;
			}
			return YScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			yScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasYScale => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float WScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return wScale_;
			}
			return WScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			wScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWScale => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return hScale_;
			}
			return HScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			hScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHScale => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinScoreThresh
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return minScoreThresh_;
			}
			return MinScoreThreshDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			minScoreThresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinScoreThresh => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InferenceCalculatorOptions.Types.Delegate Delegate
	{
		get
		{
			return delegate_;
		}
		set
		{
			delegate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceDetectionOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceDetectionOptions(FaceDetectionOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		modelPath_ = other.modelPath_;
		gpuOrigin_ = other.gpuOrigin_;
		tensorWidth_ = other.tensorWidth_;
		tensorHeight_ = other.tensorHeight_;
		numLayers_ = other.numLayers_;
		strides_ = other.strides_.Clone();
		interpolatedScaleAspectRatio_ = other.interpolatedScaleAspectRatio_;
		numBoxes_ = other.numBoxes_;
		xScale_ = other.xScale_;
		yScale_ = other.yScale_;
		wScale_ = other.wScale_;
		hScale_ = other.hScale_;
		minScoreThresh_ = other.minScoreThresh_;
		delegate_ = ((other.delegate_ != null) ? other.delegate_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FaceDetectionOptions Clone()
	{
		return new FaceDetectionOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearModelPath()
	{
		modelPath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGpuOrigin()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTensorWidth()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTensorHeight()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumLayers()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInterpolatedScaleAspectRatio()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumBoxes()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearXScale()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearYScale()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWScale()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHScale()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinScoreThresh()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FaceDetectionOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FaceDetectionOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelPath != other.ModelPath)
		{
			return false;
		}
		if (GpuOrigin != other.GpuOrigin)
		{
			return false;
		}
		if (TensorWidth != other.TensorWidth)
		{
			return false;
		}
		if (TensorHeight != other.TensorHeight)
		{
			return false;
		}
		if (NumLayers != other.NumLayers)
		{
			return false;
		}
		if (!strides_.Equals(other.strides_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InterpolatedScaleAspectRatio, other.InterpolatedScaleAspectRatio))
		{
			return false;
		}
		if (NumBoxes != other.NumBoxes)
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
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinScoreThresh, other.MinScoreThresh))
		{
			return false;
		}
		if (!object.Equals(Delegate, other.Delegate))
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
		if (HasModelPath)
		{
			num ^= ModelPath.GetHashCode();
		}
		if (HasGpuOrigin)
		{
			num ^= GpuOrigin.GetHashCode();
		}
		if (HasTensorWidth)
		{
			num ^= TensorWidth.GetHashCode();
		}
		if (HasTensorHeight)
		{
			num ^= TensorHeight.GetHashCode();
		}
		if (HasNumLayers)
		{
			num ^= NumLayers.GetHashCode();
		}
		num ^= ((object)strides_).GetHashCode();
		if (HasInterpolatedScaleAspectRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InterpolatedScaleAspectRatio);
		}
		if (HasNumBoxes)
		{
			num ^= NumBoxes.GetHashCode();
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
		if (HasMinScoreThresh)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinScoreThresh);
		}
		if (delegate_ != null)
		{
			num ^= Delegate.GetHashCode();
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
		if (HasModelPath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(ModelPath);
		}
		if (delegate_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)50);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Delegate);
		}
		if (HasGpuOrigin)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteEnum((int)GpuOrigin);
		}
		if (HasTensorWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)168, (byte)1);
			((WriteContext)(ref output)).WriteInt32(TensorWidth);
		}
		if (HasTensorHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)176, (byte)1);
			((WriteContext)(ref output)).WriteInt32(TensorHeight);
		}
		if (HasNumLayers)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)184, (byte)1);
			((WriteContext)(ref output)).WriteInt32(NumLayers);
		}
		strides_.WriteTo(ref output, _repeated_strides_codec);
		if (HasInterpolatedScaleAspectRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)205, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InterpolatedScaleAspectRatio);
		}
		if (HasNumBoxes)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)248, (byte)1);
			((WriteContext)(ref output)).WriteInt32(NumBoxes);
		}
		if (HasXScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)2);
			((WriteContext)(ref output)).WriteFloat(XScale);
		}
		if (HasYScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)141, (byte)2);
			((WriteContext)(ref output)).WriteFloat(YScale);
		}
		if (HasWScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)149, (byte)2);
			((WriteContext)(ref output)).WriteFloat(WScale);
		}
		if (HasHScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)157, (byte)2);
			((WriteContext)(ref output)).WriteFloat(HScale);
		}
		if (HasMinScoreThresh)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)165, (byte)2);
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
		if (HasModelPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ModelPath);
		}
		if (HasGpuOrigin)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GpuOrigin);
		}
		if (HasTensorWidth)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TensorWidth);
		}
		if (HasTensorHeight)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TensorHeight);
		}
		if (HasNumLayers)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NumLayers);
		}
		num += strides_.CalculateSize(_repeated_strides_codec);
		if (HasInterpolatedScaleAspectRatio)
		{
			num += 6;
		}
		if (HasNumBoxes)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NumBoxes);
		}
		if (HasXScale)
		{
			num += 6;
		}
		if (HasYScale)
		{
			num += 6;
		}
		if (HasWScale)
		{
			num += 6;
		}
		if (HasHScale)
		{
			num += 6;
		}
		if (HasMinScoreThresh)
		{
			num += 6;
		}
		if (delegate_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Delegate);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FaceDetectionOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasModelPath)
		{
			ModelPath = other.ModelPath;
		}
		if (other.HasGpuOrigin)
		{
			GpuOrigin = other.GpuOrigin;
		}
		if (other.HasTensorWidth)
		{
			TensorWidth = other.TensorWidth;
		}
		if (other.HasTensorHeight)
		{
			TensorHeight = other.TensorHeight;
		}
		if (other.HasNumLayers)
		{
			NumLayers = other.NumLayers;
		}
		strides_.Add((IEnumerable<int>)other.strides_);
		if (other.HasInterpolatedScaleAspectRatio)
		{
			InterpolatedScaleAspectRatio = other.InterpolatedScaleAspectRatio;
		}
		if (other.HasNumBoxes)
		{
			NumBoxes = other.NumBoxes;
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
		if (other.HasMinScoreThresh)
		{
			MinScoreThresh = other.MinScoreThresh;
		}
		if (other.delegate_ != null)
		{
			if (delegate_ == null)
			{
				Delegate = new InferenceCalculatorOptions.Types.Delegate();
			}
			Delegate.MergeFrom(other.Delegate);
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
				ModelPath = ((ParseContext)(ref input)).ReadString();
				break;
			case 50u:
				if (delegate_ == null)
				{
					Delegate = new InferenceCalculatorOptions.Types.Delegate();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Delegate);
				break;
			case 88u:
				GpuOrigin = (GpuOrigin.Types.Mode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 168u:
				TensorWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 176u:
				TensorHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 184u:
				NumLayers = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 192u:
			case 194u:
				strides_.AddEntriesFrom(ref input, _repeated_strides_codec);
				break;
			case 205u:
				InterpolatedScaleAspectRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 248u:
				NumBoxes = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 261u:
				XScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 269u:
				YScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 277u:
				WScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 285u:
				HScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 293u:
				MinScoreThresh = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
