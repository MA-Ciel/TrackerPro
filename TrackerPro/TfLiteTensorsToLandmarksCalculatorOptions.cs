using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TfLiteTensorsToLandmarksCalculatorOptions : IMessage<TfLiteTensorsToLandmarksCalculatorOptions>, IMessage, IEquatable<TfLiteTensorsToLandmarksCalculatorOptions>, IDeepCloneable<TfLiteTensorsToLandmarksCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Activation
		{
			[OriginalName("NONE")]
			None,
			[OriginalName("SIGMOID")]
			Sigmoid
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TfLiteTensorsToLandmarksCalculatorOptions> Ext = new Extension<CalculatorOptions, TfLiteTensorsToLandmarksCalculatorOptions>(257405002, FieldCodec.ForMessage<TfLiteTensorsToLandmarksCalculatorOptions>(2059240018u, Parser));
	}

	private static readonly MessageParser<TfLiteTensorsToLandmarksCalculatorOptions> _parser = new MessageParser<TfLiteTensorsToLandmarksCalculatorOptions>((Func<TfLiteTensorsToLandmarksCalculatorOptions>)(() => new TfLiteTensorsToLandmarksCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NumLandmarksFieldNumber = 1;

	private static readonly int NumLandmarksDefaultValue = 0;

	private int numLandmarks_;

	public const int InputImageWidthFieldNumber = 2;

	private static readonly int InputImageWidthDefaultValue = 0;

	private int inputImageWidth_;

	public const int InputImageHeightFieldNumber = 3;

	private static readonly int InputImageHeightDefaultValue = 0;

	private int inputImageHeight_;

	public const int FlipVerticallyFieldNumber = 4;

	private static readonly bool FlipVerticallyDefaultValue = false;

	private bool flipVertically_;

	public const int FlipHorizontallyFieldNumber = 6;

	private static readonly bool FlipHorizontallyDefaultValue = false;

	private bool flipHorizontally_;

	public const int NormalizeZFieldNumber = 5;

	private static readonly float NormalizeZDefaultValue = 1f;

	private float normalizeZ_;

	public const int VisibilityActivationFieldNumber = 7;

	private static readonly Types.Activation VisibilityActivationDefaultValue = Types.Activation.None;

	private Types.Activation visibilityActivation_;

	public const int PresenceActivationFieldNumber = 8;

	private static readonly Types.Activation PresenceActivationDefaultValue = Types.Activation.None;

	private Types.Activation presenceActivation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TfLiteTensorsToLandmarksCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TfliteTensorsToLandmarksCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumLandmarks
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numLandmarks_;
			}
			return NumLandmarksDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numLandmarks_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumLandmarks => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InputImageWidth
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return inputImageWidth_;
			}
			return InputImageWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			inputImageWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInputImageWidth => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InputImageHeight
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return inputImageHeight_;
			}
			return InputImageHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			inputImageHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInputImageHeight => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipVertically
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return flipVertically_;
			}
			return FlipVerticallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			flipVertically_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipVertically => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipHorizontally
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return flipHorizontally_;
			}
			return FlipHorizontallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			flipHorizontally_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipHorizontally => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float NormalizeZ
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return normalizeZ_;
			}
			return NormalizeZDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			normalizeZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNormalizeZ => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Activation VisibilityActivation
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return visibilityActivation_;
			}
			return VisibilityActivationDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			visibilityActivation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVisibilityActivation => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Activation PresenceActivation
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return presenceActivation_;
			}
			return PresenceActivationDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			presenceActivation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPresenceActivation => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToLandmarksCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToLandmarksCalculatorOptions(TfLiteTensorsToLandmarksCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		numLandmarks_ = other.numLandmarks_;
		inputImageWidth_ = other.inputImageWidth_;
		inputImageHeight_ = other.inputImageHeight_;
		flipVertically_ = other.flipVertically_;
		flipHorizontally_ = other.flipHorizontally_;
		normalizeZ_ = other.normalizeZ_;
		visibilityActivation_ = other.visibilityActivation_;
		presenceActivation_ = other.presenceActivation_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TfLiteTensorsToLandmarksCalculatorOptions Clone()
	{
		return new TfLiteTensorsToLandmarksCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumLandmarks()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInputImageWidth()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInputImageHeight()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipVertically()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipHorizontally()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNormalizeZ()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVisibilityActivation()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPresenceActivation()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TfLiteTensorsToLandmarksCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TfLiteTensorsToLandmarksCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NumLandmarks != other.NumLandmarks)
		{
			return false;
		}
		if (InputImageWidth != other.InputImageWidth)
		{
			return false;
		}
		if (InputImageHeight != other.InputImageHeight)
		{
			return false;
		}
		if (FlipVertically != other.FlipVertically)
		{
			return false;
		}
		if (FlipHorizontally != other.FlipHorizontally)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(NormalizeZ, other.NormalizeZ))
		{
			return false;
		}
		if (VisibilityActivation != other.VisibilityActivation)
		{
			return false;
		}
		if (PresenceActivation != other.PresenceActivation)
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
		if (HasNumLandmarks)
		{
			num ^= NumLandmarks.GetHashCode();
		}
		if (HasInputImageWidth)
		{
			num ^= InputImageWidth.GetHashCode();
		}
		if (HasInputImageHeight)
		{
			num ^= InputImageHeight.GetHashCode();
		}
		if (HasFlipVertically)
		{
			num ^= FlipVertically.GetHashCode();
		}
		if (HasFlipHorizontally)
		{
			num ^= FlipHorizontally.GetHashCode();
		}
		if (HasNormalizeZ)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(NormalizeZ);
		}
		if (HasVisibilityActivation)
		{
			num ^= VisibilityActivation.GetHashCode();
		}
		if (HasPresenceActivation)
		{
			num ^= PresenceActivation.GetHashCode();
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
		if (HasNumLandmarks)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(NumLandmarks);
		}
		if (HasInputImageWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(InputImageWidth);
		}
		if (HasInputImageHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(InputImageHeight);
		}
		if (HasFlipVertically)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(FlipVertically);
		}
		if (HasNormalizeZ)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(NormalizeZ);
		}
		if (HasFlipHorizontally)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(FlipHorizontally);
		}
		if (HasVisibilityActivation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteEnum((int)VisibilityActivation);
		}
		if (HasPresenceActivation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteEnum((int)PresenceActivation);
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
		if (HasNumLandmarks)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumLandmarks);
		}
		if (HasInputImageWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InputImageWidth);
		}
		if (HasInputImageHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InputImageHeight);
		}
		if (HasFlipVertically)
		{
			num += 2;
		}
		if (HasFlipHorizontally)
		{
			num += 2;
		}
		if (HasNormalizeZ)
		{
			num += 5;
		}
		if (HasVisibilityActivation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)VisibilityActivation);
		}
		if (HasPresenceActivation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PresenceActivation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TfLiteTensorsToLandmarksCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasNumLandmarks)
			{
				NumLandmarks = other.NumLandmarks;
			}
			if (other.HasInputImageWidth)
			{
				InputImageWidth = other.InputImageWidth;
			}
			if (other.HasInputImageHeight)
			{
				InputImageHeight = other.InputImageHeight;
			}
			if (other.HasFlipVertically)
			{
				FlipVertically = other.FlipVertically;
			}
			if (other.HasFlipHorizontally)
			{
				FlipHorizontally = other.FlipHorizontally;
			}
			if (other.HasNormalizeZ)
			{
				NormalizeZ = other.NormalizeZ;
			}
			if (other.HasVisibilityActivation)
			{
				VisibilityActivation = other.VisibilityActivation;
			}
			if (other.HasPresenceActivation)
			{
				PresenceActivation = other.PresenceActivation;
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
				NumLandmarks = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				InputImageWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				InputImageHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				FlipVertically = ((ParseContext)(ref input)).ReadBool();
				break;
			case 45u:
				NormalizeZ = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 48u:
				FlipHorizontally = ((ParseContext)(ref input)).ReadBool();
				break;
			case 56u:
				VisibilityActivation = (Types.Activation)((ParseContext)(ref input)).ReadEnum();
				break;
			case 64u:
				PresenceActivation = (Types.Activation)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
