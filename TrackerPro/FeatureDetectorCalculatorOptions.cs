using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FeatureDetectorCalculatorOptions : IMessage<FeatureDetectorCalculatorOptions>, IMessage, IEquatable<FeatureDetectorCalculatorOptions>, IDeepCloneable<FeatureDetectorCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, FeatureDetectorCalculatorOptions> Ext = new Extension<CalculatorOptions, FeatureDetectorCalculatorOptions>(278741680, FieldCodec.ForMessage<FeatureDetectorCalculatorOptions>(2229933442u, Parser));
	}

	private static readonly MessageParser<FeatureDetectorCalculatorOptions> _parser = new MessageParser<FeatureDetectorCalculatorOptions>((Func<FeatureDetectorCalculatorOptions>)(() => new FeatureDetectorCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int OutputPatchFieldNumber = 1;

	private static readonly bool OutputPatchDefaultValue = false;

	private bool outputPatch_;

	public const int MaxFeaturesFieldNumber = 2;

	private static readonly int MaxFeaturesDefaultValue = 200;

	private int maxFeatures_;

	public const int PyramidLevelFieldNumber = 3;

	private static readonly int PyramidLevelDefaultValue = 4;

	private int pyramidLevel_;

	public const int ScaleFactorFieldNumber = 4;

	private static readonly float ScaleFactorDefaultValue = 1.2f;

	private float scaleFactor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FeatureDetectorCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FeatureDetectorCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool OutputPatch
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return outputPatch_;
			}
			return OutputPatchDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			outputPatch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputPatch => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxFeatures
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return maxFeatures_;
			}
			return MaxFeaturesDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			maxFeatures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxFeatures => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PyramidLevel
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return pyramidLevel_;
			}
			return PyramidLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			pyramidLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPyramidLevel => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScaleFactor
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return scaleFactor_;
			}
			return ScaleFactorDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			scaleFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScaleFactor => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureDetectorCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureDetectorCalculatorOptions(FeatureDetectorCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		outputPatch_ = other.outputPatch_;
		maxFeatures_ = other.maxFeatures_;
		pyramidLevel_ = other.pyramidLevel_;
		scaleFactor_ = other.scaleFactor_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FeatureDetectorCalculatorOptions Clone()
	{
		return new FeatureDetectorCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputPatch()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxFeatures()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPyramidLevel()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScaleFactor()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FeatureDetectorCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FeatureDetectorCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OutputPatch != other.OutputPatch)
		{
			return false;
		}
		if (MaxFeatures != other.MaxFeatures)
		{
			return false;
		}
		if (PyramidLevel != other.PyramidLevel)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScaleFactor, other.ScaleFactor))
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
		if (HasOutputPatch)
		{
			num ^= OutputPatch.GetHashCode();
		}
		if (HasMaxFeatures)
		{
			num ^= MaxFeatures.GetHashCode();
		}
		if (HasPyramidLevel)
		{
			num ^= PyramidLevel.GetHashCode();
		}
		if (HasScaleFactor)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScaleFactor);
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
		if (HasOutputPatch)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteBool(OutputPatch);
		}
		if (HasMaxFeatures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(MaxFeatures);
		}
		if (HasPyramidLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(PyramidLevel);
		}
		if (HasScaleFactor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(ScaleFactor);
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
		if (HasOutputPatch)
		{
			num += 2;
		}
		if (HasMaxFeatures)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFeatures);
		}
		if (HasPyramidLevel)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PyramidLevel);
		}
		if (HasScaleFactor)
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
	public void MergeFrom(FeatureDetectorCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasOutputPatch)
			{
				OutputPatch = other.OutputPatch;
			}
			if (other.HasMaxFeatures)
			{
				MaxFeatures = other.MaxFeatures;
			}
			if (other.HasPyramidLevel)
			{
				PyramidLevel = other.PyramidLevel;
			}
			if (other.HasScaleFactor)
			{
				ScaleFactor = other.ScaleFactor;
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
				OutputPatch = ((ParseContext)(ref input)).ReadBool();
				break;
			case 16u:
				MaxFeatures = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				PyramidLevel = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 37u:
				ScaleFactor = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
