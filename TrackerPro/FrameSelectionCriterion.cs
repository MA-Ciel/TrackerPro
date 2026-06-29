using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FrameSelectionCriterion : IMessage<FrameSelectionCriterion>, IMessage, IEquatable<FrameSelectionCriterion>, IDeepCloneable<FrameSelectionCriterion>, IBufferMessage
{
	private static readonly MessageParser<FrameSelectionCriterion> _parser = new MessageParser<FrameSelectionCriterion>((Func<FrameSelectionCriterion>)(() => new FrameSelectionCriterion()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int SamplingRateFieldNumber = 1;

	private static readonly int SamplingRateDefaultValue = 0;

	private int samplingRate_;

	public const int BandwidthFramesFieldNumber = 2;

	private static readonly float BandwidthFramesDefaultValue = 50f;

	private float bandwidthFrames_;

	public const int SearchRadiusFramesFieldNumber = 3;

	private static readonly int SearchRadiusFramesDefaultValue = 1;

	private int searchRadiusFrames_;

	public const int SolutionEvaluatorFieldNumber = 4;

	private FrameSelectionSolutionEvaluatorType solutionEvaluator_;

	public const int MaxOutputFramesFieldNumber = 5;

	private static readonly int MaxOutputFramesDefaultValue = 0;

	private int maxOutputFrames_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FrameSelectionCriterion> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FrameSelectionReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SamplingRate
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return samplingRate_;
			}
			return SamplingRateDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			samplingRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSamplingRate => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BandwidthFrames
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return bandwidthFrames_;
			}
			return BandwidthFramesDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			bandwidthFrames_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBandwidthFrames => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SearchRadiusFrames
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return searchRadiusFrames_;
			}
			return SearchRadiusFramesDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			searchRadiusFrames_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSearchRadiusFrames => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionSolutionEvaluatorType SolutionEvaluator
	{
		get
		{
			return solutionEvaluator_;
		}
		set
		{
			solutionEvaluator_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxOutputFrames
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return maxOutputFrames_;
			}
			return MaxOutputFramesDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			maxOutputFrames_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxOutputFrames => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionCriterion()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionCriterion(FrameSelectionCriterion other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		samplingRate_ = other.samplingRate_;
		bandwidthFrames_ = other.bandwidthFrames_;
		searchRadiusFrames_ = other.searchRadiusFrames_;
		solutionEvaluator_ = ((other.solutionEvaluator_ != null) ? other.solutionEvaluator_.Clone() : null);
		maxOutputFrames_ = other.maxOutputFrames_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrameSelectionCriterion Clone()
	{
		return new FrameSelectionCriterion(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSamplingRate()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBandwidthFrames()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSearchRadiusFrames()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxOutputFrames()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FrameSelectionCriterion);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FrameSelectionCriterion other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SamplingRate != other.SamplingRate)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BandwidthFrames, other.BandwidthFrames))
		{
			return false;
		}
		if (SearchRadiusFrames != other.SearchRadiusFrames)
		{
			return false;
		}
		if (!object.Equals(SolutionEvaluator, other.SolutionEvaluator))
		{
			return false;
		}
		if (MaxOutputFrames != other.MaxOutputFrames)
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
		if (HasSamplingRate)
		{
			num ^= SamplingRate.GetHashCode();
		}
		if (HasBandwidthFrames)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BandwidthFrames);
		}
		if (HasSearchRadiusFrames)
		{
			num ^= SearchRadiusFrames.GetHashCode();
		}
		if (solutionEvaluator_ != null)
		{
			num ^= SolutionEvaluator.GetHashCode();
		}
		if (HasMaxOutputFrames)
		{
			num ^= MaxOutputFrames.GetHashCode();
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
		if (HasSamplingRate)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(SamplingRate);
		}
		if (HasBandwidthFrames)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(BandwidthFrames);
		}
		if (HasSearchRadiusFrames)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(SearchRadiusFrames);
		}
		if (solutionEvaluator_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)SolutionEvaluator);
		}
		if (HasMaxOutputFrames)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(MaxOutputFrames);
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
		if (HasSamplingRate)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SamplingRate);
		}
		if (HasBandwidthFrames)
		{
			num += 5;
		}
		if (HasSearchRadiusFrames)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SearchRadiusFrames);
		}
		if (solutionEvaluator_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SolutionEvaluator);
		}
		if (HasMaxOutputFrames)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxOutputFrames);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FrameSelectionCriterion other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasSamplingRate)
		{
			SamplingRate = other.SamplingRate;
		}
		if (other.HasBandwidthFrames)
		{
			BandwidthFrames = other.BandwidthFrames;
		}
		if (other.HasSearchRadiusFrames)
		{
			SearchRadiusFrames = other.SearchRadiusFrames;
		}
		if (other.solutionEvaluator_ != null)
		{
			if (solutionEvaluator_ == null)
			{
				SolutionEvaluator = new FrameSelectionSolutionEvaluatorType();
			}
			SolutionEvaluator.MergeFrom(other.SolutionEvaluator);
		}
		if (other.HasMaxOutputFrames)
		{
			MaxOutputFrames = other.MaxOutputFrames;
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
			case 8u:
				SamplingRate = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 21u:
				BandwidthFrames = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 24u:
				SearchRadiusFrames = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 34u:
				if (solutionEvaluator_ == null)
				{
					SolutionEvaluator = new FrameSelectionSolutionEvaluatorType();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)SolutionEvaluator);
				break;
			case 40u:
				MaxOutputFrames = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
