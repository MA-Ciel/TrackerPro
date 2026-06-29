using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ScaleImageCalculatorOptions : IMessage<ScaleImageCalculatorOptions>, IMessage, IEquatable<ScaleImageCalculatorOptions>, IDeepCloneable<ScaleImageCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum ScaleAlgorithm
		{
			[OriginalName("DEFAULT")]
			Default,
			[OriginalName("LINEAR")]
			Linear,
			[OriginalName("CUBIC")]
			Cubic,
			[OriginalName("AREA")]
			Area,
			[OriginalName("LANCZOS")]
			Lanczos,
			[OriginalName("DEFAULT_WITHOUT_UPSCALE")]
			DefaultWithoutUpscale
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, ScaleImageCalculatorOptions> Ext = new Extension<CalculatorOptions, ScaleImageCalculatorOptions>(66237115, FieldCodec.ForMessage<ScaleImageCalculatorOptions>(529896922u, Parser));
	}

	private static readonly MessageParser<ScaleImageCalculatorOptions> _parser = new MessageParser<ScaleImageCalculatorOptions>((Func<ScaleImageCalculatorOptions>)(() => new ScaleImageCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TargetWidthFieldNumber = 1;

	private static readonly int TargetWidthDefaultValue = 0;

	private int targetWidth_;

	public const int TargetHeightFieldNumber = 2;

	private static readonly int TargetHeightDefaultValue = 0;

	private int targetHeight_;

	public const int TargetMaxAreaFieldNumber = 15;

	private static readonly int TargetMaxAreaDefaultValue = 0;

	private int targetMaxArea_;

	public const int PreserveAspectRatioFieldNumber = 3;

	private static readonly bool PreserveAspectRatioDefaultValue = true;

	private bool preserveAspectRatio_;

	public const int MinAspectRatioFieldNumber = 4;

	private static readonly string MinAspectRatioDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("OS8xNg=="), 0, 4);

	private string minAspectRatio_;

	public const int MaxAspectRatioFieldNumber = 5;

	private static readonly string MaxAspectRatioDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("MTYvOQ=="), 0, 4);

	private string maxAspectRatio_;

	public const int OutputFormatFieldNumber = 6;

	private static readonly ImageFormat.Types.Format OutputFormatDefaultValue = ImageFormat.Types.Format.Unknown;

	private ImageFormat.Types.Format outputFormat_;

	public const int AlgorithmFieldNumber = 7;

	private static readonly Types.ScaleAlgorithm AlgorithmDefaultValue = Types.ScaleAlgorithm.Default;

	private Types.ScaleAlgorithm algorithm_;

	public const int AlignmentBoundaryFieldNumber = 8;

	private static readonly int AlignmentBoundaryDefaultValue = 16;

	private int alignmentBoundary_;

	public const int SetAlignmentPaddingFieldNumber = 9;

	private static readonly bool SetAlignmentPaddingDefaultValue = true;

	private bool setAlignmentPadding_;

	public const int OBSOLETESkipLinearRgbConversionFieldNumber = 10;

	private static readonly bool OBSOLETESkipLinearRgbConversionDefaultValue = false;

	private bool oBSOLETESkipLinearRgbConversion_;

	public const int PostSharpeningCoefficientFieldNumber = 11;

	private static readonly float PostSharpeningCoefficientDefaultValue = 0f;

	private float postSharpeningCoefficient_;

	public const int InputFormatFieldNumber = 12;

	private static readonly ImageFormat.Types.Format InputFormatDefaultValue = ImageFormat.Types.Format.Unknown;

	private ImageFormat.Types.Format inputFormat_;

	public const int ScaleToMultipleOfFieldNumber = 13;

	private static readonly int ScaleToMultipleOfDefaultValue = 2;

	private int scaleToMultipleOf_;

	public const int UseBt709FieldNumber = 14;

	private static readonly bool UseBt709DefaultValue = false;

	private bool useBt709_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ScaleImageCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ScaleImageCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return targetWidth_;
			}
			return TargetWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			targetWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTargetWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return targetHeight_;
			}
			return TargetHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			targetHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTargetHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetMaxArea
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return targetMaxArea_;
			}
			return TargetMaxAreaDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			targetMaxArea_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTargetMaxArea => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PreserveAspectRatio
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return preserveAspectRatio_;
			}
			return PreserveAspectRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			preserveAspectRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPreserveAspectRatio => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MinAspectRatio
	{
		get
		{
			return minAspectRatio_ ?? MinAspectRatioDefaultValue;
		}
		set
		{
			minAspectRatio_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinAspectRatio => minAspectRatio_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MaxAspectRatio
	{
		get
		{
			return maxAspectRatio_ ?? MaxAspectRatioDefaultValue;
		}
		set
		{
			maxAspectRatio_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxAspectRatio => maxAspectRatio_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageFormat.Types.Format OutputFormat
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return outputFormat_;
			}
			return OutputFormatDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			outputFormat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputFormat => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ScaleAlgorithm Algorithm
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return algorithm_;
			}
			return AlgorithmDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			algorithm_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAlgorithm => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AlignmentBoundary
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return alignmentBoundary_;
			}
			return AlignmentBoundaryDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			alignmentBoundary_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAlignmentBoundary => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SetAlignmentPadding
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return setAlignmentPadding_;
			}
			return SetAlignmentPaddingDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			setAlignmentPadding_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSetAlignmentPadding => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OBSOLETESkipLinearRgbConversion
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return oBSOLETESkipLinearRgbConversion_;
			}
			return OBSOLETESkipLinearRgbConversionDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			oBSOLETESkipLinearRgbConversion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOBSOLETESkipLinearRgbConversion => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PostSharpeningCoefficient
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return postSharpeningCoefficient_;
			}
			return PostSharpeningCoefficientDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			postSharpeningCoefficient_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPostSharpeningCoefficient => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ImageFormat.Types.Format InputFormat
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return inputFormat_;
			}
			return InputFormatDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			inputFormat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInputFormat => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ScaleToMultipleOf
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return scaleToMultipleOf_;
			}
			return ScaleToMultipleOfDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			scaleToMultipleOf_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScaleToMultipleOf => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseBt709
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return useBt709_;
			}
			return UseBt709DefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			useBt709_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseBt709 => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScaleImageCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScaleImageCalculatorOptions(ScaleImageCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		targetWidth_ = other.targetWidth_;
		targetHeight_ = other.targetHeight_;
		targetMaxArea_ = other.targetMaxArea_;
		preserveAspectRatio_ = other.preserveAspectRatio_;
		minAspectRatio_ = other.minAspectRatio_;
		maxAspectRatio_ = other.maxAspectRatio_;
		outputFormat_ = other.outputFormat_;
		algorithm_ = other.algorithm_;
		alignmentBoundary_ = other.alignmentBoundary_;
		setAlignmentPadding_ = other.setAlignmentPadding_;
		oBSOLETESkipLinearRgbConversion_ = other.oBSOLETESkipLinearRgbConversion_;
		postSharpeningCoefficient_ = other.postSharpeningCoefficient_;
		inputFormat_ = other.inputFormat_;
		scaleToMultipleOf_ = other.scaleToMultipleOf_;
		useBt709_ = other.useBt709_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScaleImageCalculatorOptions Clone()
	{
		return new ScaleImageCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTargetWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTargetHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTargetMaxArea()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPreserveAspectRatio()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinAspectRatio()
	{
		minAspectRatio_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxAspectRatio()
	{
		maxAspectRatio_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputFormat()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAlgorithm()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAlignmentBoundary()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSetAlignmentPadding()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOBSOLETESkipLinearRgbConversion()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPostSharpeningCoefficient()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInputFormat()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScaleToMultipleOf()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseBt709()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ScaleImageCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ScaleImageCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetWidth != other.TargetWidth)
		{
			return false;
		}
		if (TargetHeight != other.TargetHeight)
		{
			return false;
		}
		if (TargetMaxArea != other.TargetMaxArea)
		{
			return false;
		}
		if (PreserveAspectRatio != other.PreserveAspectRatio)
		{
			return false;
		}
		if (MinAspectRatio != other.MinAspectRatio)
		{
			return false;
		}
		if (MaxAspectRatio != other.MaxAspectRatio)
		{
			return false;
		}
		if (OutputFormat != other.OutputFormat)
		{
			return false;
		}
		if (Algorithm != other.Algorithm)
		{
			return false;
		}
		if (AlignmentBoundary != other.AlignmentBoundary)
		{
			return false;
		}
		if (SetAlignmentPadding != other.SetAlignmentPadding)
		{
			return false;
		}
		if (OBSOLETESkipLinearRgbConversion != other.OBSOLETESkipLinearRgbConversion)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PostSharpeningCoefficient, other.PostSharpeningCoefficient))
		{
			return false;
		}
		if (InputFormat != other.InputFormat)
		{
			return false;
		}
		if (ScaleToMultipleOf != other.ScaleToMultipleOf)
		{
			return false;
		}
		if (UseBt709 != other.UseBt709)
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
		if (HasTargetWidth)
		{
			num ^= TargetWidth.GetHashCode();
		}
		if (HasTargetHeight)
		{
			num ^= TargetHeight.GetHashCode();
		}
		if (HasTargetMaxArea)
		{
			num ^= TargetMaxArea.GetHashCode();
		}
		if (HasPreserveAspectRatio)
		{
			num ^= PreserveAspectRatio.GetHashCode();
		}
		if (HasMinAspectRatio)
		{
			num ^= MinAspectRatio.GetHashCode();
		}
		if (HasMaxAspectRatio)
		{
			num ^= MaxAspectRatio.GetHashCode();
		}
		if (HasOutputFormat)
		{
			num ^= OutputFormat.GetHashCode();
		}
		if (HasAlgorithm)
		{
			num ^= Algorithm.GetHashCode();
		}
		if (HasAlignmentBoundary)
		{
			num ^= AlignmentBoundary.GetHashCode();
		}
		if (HasSetAlignmentPadding)
		{
			num ^= SetAlignmentPadding.GetHashCode();
		}
		if (HasOBSOLETESkipLinearRgbConversion)
		{
			num ^= OBSOLETESkipLinearRgbConversion.GetHashCode();
		}
		if (HasPostSharpeningCoefficient)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PostSharpeningCoefficient);
		}
		if (HasInputFormat)
		{
			num ^= InputFormat.GetHashCode();
		}
		if (HasScaleToMultipleOf)
		{
			num ^= ScaleToMultipleOf.GetHashCode();
		}
		if (HasUseBt709)
		{
			num ^= UseBt709.GetHashCode();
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
		if (HasTargetWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(TargetWidth);
		}
		if (HasTargetHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(TargetHeight);
		}
		if (HasPreserveAspectRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(PreserveAspectRatio);
		}
		if (HasMinAspectRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteString(MinAspectRatio);
		}
		if (HasMaxAspectRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteString(MaxAspectRatio);
		}
		if (HasOutputFormat)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteEnum((int)OutputFormat);
		}
		if (HasAlgorithm)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteEnum((int)Algorithm);
		}
		if (HasAlignmentBoundary)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteInt32(AlignmentBoundary);
		}
		if (HasSetAlignmentPadding)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteBool(SetAlignmentPadding);
		}
		if (HasOBSOLETESkipLinearRgbConversion)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteBool(OBSOLETESkipLinearRgbConversion);
		}
		if (HasPostSharpeningCoefficient)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)93);
			((WriteContext)(ref output)).WriteFloat(PostSharpeningCoefficient);
		}
		if (HasInputFormat)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteEnum((int)InputFormat);
		}
		if (HasScaleToMultipleOf)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)104);
			((WriteContext)(ref output)).WriteInt32(ScaleToMultipleOf);
		}
		if (HasUseBt709)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)112);
			((WriteContext)(ref output)).WriteBool(UseBt709);
		}
		if (HasTargetMaxArea)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)120);
			((WriteContext)(ref output)).WriteInt32(TargetMaxArea);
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
		if (HasTargetWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetWidth);
		}
		if (HasTargetHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetHeight);
		}
		if (HasTargetMaxArea)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetMaxArea);
		}
		if (HasPreserveAspectRatio)
		{
			num += 2;
		}
		if (HasMinAspectRatio)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MinAspectRatio);
		}
		if (HasMaxAspectRatio)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MaxAspectRatio);
		}
		if (HasOutputFormat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OutputFormat);
		}
		if (HasAlgorithm)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Algorithm);
		}
		if (HasAlignmentBoundary)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AlignmentBoundary);
		}
		if (HasSetAlignmentPadding)
		{
			num += 2;
		}
		if (HasOBSOLETESkipLinearRgbConversion)
		{
			num += 2;
		}
		if (HasPostSharpeningCoefficient)
		{
			num += 5;
		}
		if (HasInputFormat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InputFormat);
		}
		if (HasScaleToMultipleOf)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScaleToMultipleOf);
		}
		if (HasUseBt709)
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
	public void MergeFrom(ScaleImageCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasTargetWidth)
			{
				TargetWidth = other.TargetWidth;
			}
			if (other.HasTargetHeight)
			{
				TargetHeight = other.TargetHeight;
			}
			if (other.HasTargetMaxArea)
			{
				TargetMaxArea = other.TargetMaxArea;
			}
			if (other.HasPreserveAspectRatio)
			{
				PreserveAspectRatio = other.PreserveAspectRatio;
			}
			if (other.HasMinAspectRatio)
			{
				MinAspectRatio = other.MinAspectRatio;
			}
			if (other.HasMaxAspectRatio)
			{
				MaxAspectRatio = other.MaxAspectRatio;
			}
			if (other.HasOutputFormat)
			{
				OutputFormat = other.OutputFormat;
			}
			if (other.HasAlgorithm)
			{
				Algorithm = other.Algorithm;
			}
			if (other.HasAlignmentBoundary)
			{
				AlignmentBoundary = other.AlignmentBoundary;
			}
			if (other.HasSetAlignmentPadding)
			{
				SetAlignmentPadding = other.SetAlignmentPadding;
			}
			if (other.HasOBSOLETESkipLinearRgbConversion)
			{
				OBSOLETESkipLinearRgbConversion = other.OBSOLETESkipLinearRgbConversion;
			}
			if (other.HasPostSharpeningCoefficient)
			{
				PostSharpeningCoefficient = other.PostSharpeningCoefficient;
			}
			if (other.HasInputFormat)
			{
				InputFormat = other.InputFormat;
			}
			if (other.HasScaleToMultipleOf)
			{
				ScaleToMultipleOf = other.ScaleToMultipleOf;
			}
			if (other.HasUseBt709)
			{
				UseBt709 = other.UseBt709;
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
				TargetWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				TargetHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				PreserveAspectRatio = ((ParseContext)(ref input)).ReadBool();
				break;
			case 34u:
				MinAspectRatio = ((ParseContext)(ref input)).ReadString();
				break;
			case 42u:
				MaxAspectRatio = ((ParseContext)(ref input)).ReadString();
				break;
			case 48u:
				OutputFormat = (ImageFormat.Types.Format)((ParseContext)(ref input)).ReadEnum();
				break;
			case 56u:
				Algorithm = (Types.ScaleAlgorithm)((ParseContext)(ref input)).ReadEnum();
				break;
			case 64u:
				AlignmentBoundary = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 72u:
				SetAlignmentPadding = ((ParseContext)(ref input)).ReadBool();
				break;
			case 80u:
				OBSOLETESkipLinearRgbConversion = ((ParseContext)(ref input)).ReadBool();
				break;
			case 93u:
				PostSharpeningCoefficient = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 96u:
				InputFormat = (ImageFormat.Types.Format)((ParseContext)(ref input)).ReadEnum();
				break;
			case 104u:
				ScaleToMultipleOf = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 112u:
				UseBt709 = ((ParseContext)(ref input)).ReadBool();
				break;
			case 120u:
				TargetMaxArea = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
