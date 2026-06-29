using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class NonMaxSuppressionCalculatorOptions : IMessage<NonMaxSuppressionCalculatorOptions>, IMessage, IEquatable<NonMaxSuppressionCalculatorOptions>, IDeepCloneable<NonMaxSuppressionCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum OverlapType
		{
			[OriginalName("UNSPECIFIED_OVERLAP_TYPE")]
			UnspecifiedOverlapType,
			[OriginalName("JACCARD")]
			Jaccard,
			[OriginalName("MODIFIED_JACCARD")]
			ModifiedJaccard,
			[OriginalName("INTERSECTION_OVER_UNION")]
			IntersectionOverUnion
		}

		public enum NmsAlgorithm
		{
			[OriginalName("DEFAULT")]
			Default,
			[OriginalName("WEIGHTED")]
			Weighted
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, NonMaxSuppressionCalculatorOptions> Ext = new Extension<CalculatorOptions, NonMaxSuppressionCalculatorOptions>(55383100, FieldCodec.ForMessage<NonMaxSuppressionCalculatorOptions>(443064802u, Parser));
	}

	private static readonly MessageParser<NonMaxSuppressionCalculatorOptions> _parser = new MessageParser<NonMaxSuppressionCalculatorOptions>((Func<NonMaxSuppressionCalculatorOptions>)(() => new NonMaxSuppressionCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NumDetectionStreamsFieldNumber = 1;

	private static readonly int NumDetectionStreamsDefaultValue = 1;

	private int numDetectionStreams_;

	public const int MaxNumDetectionsFieldNumber = 2;

	private static readonly int MaxNumDetectionsDefaultValue = -1;

	private int maxNumDetections_;

	public const int MinScoreThresholdFieldNumber = 6;

	private static readonly float MinScoreThresholdDefaultValue = -1f;

	private float minScoreThreshold_;

	public const int MinSuppressionThresholdFieldNumber = 3;

	private static readonly float MinSuppressionThresholdDefaultValue = 1f;

	private float minSuppressionThreshold_;

	public const int OverlapTypeFieldNumber = 4;

	private static readonly Types.OverlapType OverlapTypeDefaultValue = Types.OverlapType.Jaccard;

	private Types.OverlapType overlapType_;

	public const int ReturnEmptyDetectionsFieldNumber = 5;

	private static readonly bool ReturnEmptyDetectionsDefaultValue = false;

	private bool returnEmptyDetections_;

	public const int AlgorithmFieldNumber = 7;

	private static readonly Types.NmsAlgorithm AlgorithmDefaultValue = Types.NmsAlgorithm.Default;

	private Types.NmsAlgorithm algorithm_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NonMaxSuppressionCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => NonMaxSuppressionCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumDetectionStreams
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numDetectionStreams_;
			}
			return NumDetectionStreamsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numDetectionStreams_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumDetectionStreams => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxNumDetections
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return maxNumDetections_;
			}
			return MaxNumDetectionsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			maxNumDetections_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxNumDetections => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinScoreThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return minScoreThreshold_;
			}
			return MinScoreThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			minScoreThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinScoreThreshold => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinSuppressionThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return minSuppressionThreshold_;
			}
			return MinSuppressionThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			minSuppressionThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinSuppressionThreshold => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.OverlapType OverlapType
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return overlapType_;
			}
			return OverlapTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			overlapType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOverlapType => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReturnEmptyDetections
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return returnEmptyDetections_;
			}
			return ReturnEmptyDetectionsDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			returnEmptyDetections_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReturnEmptyDetections => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.NmsAlgorithm Algorithm
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return algorithm_;
			}
			return AlgorithmDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			algorithm_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAlgorithm => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NonMaxSuppressionCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NonMaxSuppressionCalculatorOptions(NonMaxSuppressionCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		numDetectionStreams_ = other.numDetectionStreams_;
		maxNumDetections_ = other.maxNumDetections_;
		minScoreThreshold_ = other.minScoreThreshold_;
		minSuppressionThreshold_ = other.minSuppressionThreshold_;
		overlapType_ = other.overlapType_;
		returnEmptyDetections_ = other.returnEmptyDetections_;
		algorithm_ = other.algorithm_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NonMaxSuppressionCalculatorOptions Clone()
	{
		return new NonMaxSuppressionCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumDetectionStreams()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxNumDetections()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinScoreThreshold()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinSuppressionThreshold()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOverlapType()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReturnEmptyDetections()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAlgorithm()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NonMaxSuppressionCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NonMaxSuppressionCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NumDetectionStreams != other.NumDetectionStreams)
		{
			return false;
		}
		if (MaxNumDetections != other.MaxNumDetections)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinScoreThreshold, other.MinScoreThreshold))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinSuppressionThreshold, other.MinSuppressionThreshold))
		{
			return false;
		}
		if (OverlapType != other.OverlapType)
		{
			return false;
		}
		if (ReturnEmptyDetections != other.ReturnEmptyDetections)
		{
			return false;
		}
		if (Algorithm != other.Algorithm)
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
		if (HasNumDetectionStreams)
		{
			num ^= NumDetectionStreams.GetHashCode();
		}
		if (HasMaxNumDetections)
		{
			num ^= MaxNumDetections.GetHashCode();
		}
		if (HasMinScoreThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinScoreThreshold);
		}
		if (HasMinSuppressionThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinSuppressionThreshold);
		}
		if (HasOverlapType)
		{
			num ^= OverlapType.GetHashCode();
		}
		if (HasReturnEmptyDetections)
		{
			num ^= ReturnEmptyDetections.GetHashCode();
		}
		if (HasAlgorithm)
		{
			num ^= Algorithm.GetHashCode();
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
		if (HasNumDetectionStreams)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(NumDetectionStreams);
		}
		if (HasMaxNumDetections)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(MaxNumDetections);
		}
		if (HasMinSuppressionThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(MinSuppressionThreshold);
		}
		if (HasOverlapType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteEnum((int)OverlapType);
		}
		if (HasReturnEmptyDetections)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(ReturnEmptyDetections);
		}
		if (HasMinScoreThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(MinScoreThreshold);
		}
		if (HasAlgorithm)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteEnum((int)Algorithm);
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
		if (HasNumDetectionStreams)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumDetectionStreams);
		}
		if (HasMaxNumDetections)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxNumDetections);
		}
		if (HasMinScoreThreshold)
		{
			num += 5;
		}
		if (HasMinSuppressionThreshold)
		{
			num += 5;
		}
		if (HasOverlapType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OverlapType);
		}
		if (HasReturnEmptyDetections)
		{
			num += 2;
		}
		if (HasAlgorithm)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Algorithm);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NonMaxSuppressionCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasNumDetectionStreams)
			{
				NumDetectionStreams = other.NumDetectionStreams;
			}
			if (other.HasMaxNumDetections)
			{
				MaxNumDetections = other.MaxNumDetections;
			}
			if (other.HasMinScoreThreshold)
			{
				MinScoreThreshold = other.MinScoreThreshold;
			}
			if (other.HasMinSuppressionThreshold)
			{
				MinSuppressionThreshold = other.MinSuppressionThreshold;
			}
			if (other.HasOverlapType)
			{
				OverlapType = other.OverlapType;
			}
			if (other.HasReturnEmptyDetections)
			{
				ReturnEmptyDetections = other.ReturnEmptyDetections;
			}
			if (other.HasAlgorithm)
			{
				Algorithm = other.Algorithm;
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
				NumDetectionStreams = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				MaxNumDetections = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 29u:
				MinSuppressionThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 32u:
				OverlapType = (Types.OverlapType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 40u:
				ReturnEmptyDetections = ((ParseContext)(ref input)).ReadBool();
				break;
			case 53u:
				MinScoreThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 56u:
				Algorithm = (Types.NmsAlgorithm)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
