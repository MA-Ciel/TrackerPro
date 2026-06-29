using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class DetectionsToRectsCalculatorOptions : IMessage<DetectionsToRectsCalculatorOptions>, IMessage, IEquatable<DetectionsToRectsCalculatorOptions>, IDeepCloneable<DetectionsToRectsCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum ConversionMode
		{
			[OriginalName("DEFAULT")]
			Default,
			[OriginalName("USE_BOUNDING_BOX")]
			UseBoundingBox,
			[OriginalName("USE_KEYPOINTS")]
			UseKeypoints
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, DetectionsToRectsCalculatorOptions> Ext = new Extension<CalculatorOptions, DetectionsToRectsCalculatorOptions>(262691807, FieldCodec.ForMessage<DetectionsToRectsCalculatorOptions>(2101534458u, Parser));
	}

	private static readonly MessageParser<DetectionsToRectsCalculatorOptions> _parser = new MessageParser<DetectionsToRectsCalculatorOptions>((Func<DetectionsToRectsCalculatorOptions>)(() => new DetectionsToRectsCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int RotationVectorStartKeypointIndexFieldNumber = 1;

	private static readonly int RotationVectorStartKeypointIndexDefaultValue = 0;

	private int rotationVectorStartKeypointIndex_;

	public const int RotationVectorEndKeypointIndexFieldNumber = 2;

	private static readonly int RotationVectorEndKeypointIndexDefaultValue = 0;

	private int rotationVectorEndKeypointIndex_;

	public const int RotationVectorTargetAngleFieldNumber = 3;

	private static readonly float RotationVectorTargetAngleDefaultValue = 0f;

	private float rotationVectorTargetAngle_;

	public const int RotationVectorTargetAngleDegreesFieldNumber = 4;

	private static readonly float RotationVectorTargetAngleDegreesDefaultValue = 0f;

	private float rotationVectorTargetAngleDegrees_;

	public const int OutputZeroRectForEmptyDetectionsFieldNumber = 5;

	private static readonly bool OutputZeroRectForEmptyDetectionsDefaultValue = false;

	private bool outputZeroRectForEmptyDetections_;

	public const int ConversionModeFieldNumber = 6;

	private static readonly Types.ConversionMode ConversionModeDefaultValue = Types.ConversionMode.Default;

	private Types.ConversionMode conversionMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DetectionsToRectsCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DetectionsToRectsCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RotationVectorStartKeypointIndex
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return rotationVectorStartKeypointIndex_;
			}
			return RotationVectorStartKeypointIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			rotationVectorStartKeypointIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotationVectorStartKeypointIndex => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RotationVectorEndKeypointIndex
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return rotationVectorEndKeypointIndex_;
			}
			return RotationVectorEndKeypointIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			rotationVectorEndKeypointIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotationVectorEndKeypointIndex => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RotationVectorTargetAngle
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return rotationVectorTargetAngle_;
			}
			return RotationVectorTargetAngleDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			rotationVectorTargetAngle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotationVectorTargetAngle => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RotationVectorTargetAngleDegrees
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return rotationVectorTargetAngleDegrees_;
			}
			return RotationVectorTargetAngleDegreesDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			rotationVectorTargetAngleDegrees_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotationVectorTargetAngleDegrees => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OutputZeroRectForEmptyDetections
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return outputZeroRectForEmptyDetections_;
			}
			return OutputZeroRectForEmptyDetectionsDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			outputZeroRectForEmptyDetections_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputZeroRectForEmptyDetections => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ConversionMode ConversionMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return conversionMode_;
			}
			return ConversionModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			conversionMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasConversionMode => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionsToRectsCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionsToRectsCalculatorOptions(DetectionsToRectsCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		rotationVectorStartKeypointIndex_ = other.rotationVectorStartKeypointIndex_;
		rotationVectorEndKeypointIndex_ = other.rotationVectorEndKeypointIndex_;
		rotationVectorTargetAngle_ = other.rotationVectorTargetAngle_;
		rotationVectorTargetAngleDegrees_ = other.rotationVectorTargetAngleDegrees_;
		outputZeroRectForEmptyDetections_ = other.outputZeroRectForEmptyDetections_;
		conversionMode_ = other.conversionMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DetectionsToRectsCalculatorOptions Clone()
	{
		return new DetectionsToRectsCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotationVectorStartKeypointIndex()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotationVectorEndKeypointIndex()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotationVectorTargetAngle()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotationVectorTargetAngleDegrees()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputZeroRectForEmptyDetections()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearConversionMode()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DetectionsToRectsCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DetectionsToRectsCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RotationVectorStartKeypointIndex != other.RotationVectorStartKeypointIndex)
		{
			return false;
		}
		if (RotationVectorEndKeypointIndex != other.RotationVectorEndKeypointIndex)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotationVectorTargetAngle, other.RotationVectorTargetAngle))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotationVectorTargetAngleDegrees, other.RotationVectorTargetAngleDegrees))
		{
			return false;
		}
		if (OutputZeroRectForEmptyDetections != other.OutputZeroRectForEmptyDetections)
		{
			return false;
		}
		if (ConversionMode != other.ConversionMode)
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
		if (HasRotationVectorStartKeypointIndex)
		{
			num ^= RotationVectorStartKeypointIndex.GetHashCode();
		}
		if (HasRotationVectorEndKeypointIndex)
		{
			num ^= RotationVectorEndKeypointIndex.GetHashCode();
		}
		if (HasRotationVectorTargetAngle)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RotationVectorTargetAngle);
		}
		if (HasRotationVectorTargetAngleDegrees)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RotationVectorTargetAngleDegrees);
		}
		if (HasOutputZeroRectForEmptyDetections)
		{
			num ^= OutputZeroRectForEmptyDetections.GetHashCode();
		}
		if (HasConversionMode)
		{
			num ^= ConversionMode.GetHashCode();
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
		if (HasRotationVectorStartKeypointIndex)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(RotationVectorStartKeypointIndex);
		}
		if (HasRotationVectorEndKeypointIndex)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(RotationVectorEndKeypointIndex);
		}
		if (HasRotationVectorTargetAngle)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(RotationVectorTargetAngle);
		}
		if (HasRotationVectorTargetAngleDegrees)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(RotationVectorTargetAngleDegrees);
		}
		if (HasOutputZeroRectForEmptyDetections)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(OutputZeroRectForEmptyDetections);
		}
		if (HasConversionMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteEnum((int)ConversionMode);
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
		if (HasRotationVectorStartKeypointIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RotationVectorStartKeypointIndex);
		}
		if (HasRotationVectorEndKeypointIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RotationVectorEndKeypointIndex);
		}
		if (HasRotationVectorTargetAngle)
		{
			num += 5;
		}
		if (HasRotationVectorTargetAngleDegrees)
		{
			num += 5;
		}
		if (HasOutputZeroRectForEmptyDetections)
		{
			num += 2;
		}
		if (HasConversionMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ConversionMode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DetectionsToRectsCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasRotationVectorStartKeypointIndex)
			{
				RotationVectorStartKeypointIndex = other.RotationVectorStartKeypointIndex;
			}
			if (other.HasRotationVectorEndKeypointIndex)
			{
				RotationVectorEndKeypointIndex = other.RotationVectorEndKeypointIndex;
			}
			if (other.HasRotationVectorTargetAngle)
			{
				RotationVectorTargetAngle = other.RotationVectorTargetAngle;
			}
			if (other.HasRotationVectorTargetAngleDegrees)
			{
				RotationVectorTargetAngleDegrees = other.RotationVectorTargetAngleDegrees;
			}
			if (other.HasOutputZeroRectForEmptyDetections)
			{
				OutputZeroRectForEmptyDetections = other.OutputZeroRectForEmptyDetections;
			}
			if (other.HasConversionMode)
			{
				ConversionMode = other.ConversionMode;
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
				RotationVectorStartKeypointIndex = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				RotationVectorEndKeypointIndex = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 29u:
				RotationVectorTargetAngle = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				RotationVectorTargetAngleDegrees = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 40u:
				OutputZeroRectForEmptyDetections = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				ConversionMode = (Types.ConversionMode)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
