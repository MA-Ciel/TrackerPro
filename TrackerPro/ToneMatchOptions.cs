using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ToneMatchOptions : IMessage<ToneMatchOptions>, IMessage, IEquatable<ToneMatchOptions>, IDeepCloneable<ToneMatchOptions>, IBufferMessage
{
	private static readonly MessageParser<ToneMatchOptions> _parser = new MessageParser<ToneMatchOptions>((Func<ToneMatchOptions>)(() => new ToneMatchOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MinMatchPercentileFieldNumber = 1;

	private static readonly float MinMatchPercentileDefaultValue = 0.01f;

	private float minMatchPercentile_;

	public const int MaxMatchPercentileFieldNumber = 2;

	private static readonly float MaxMatchPercentileDefaultValue = 0.99f;

	private float maxMatchPercentile_;

	public const int MatchPercentileStepsFieldNumber = 3;

	private static readonly int MatchPercentileStepsDefaultValue = 10;

	private int matchPercentileSteps_;

	public const int PatchRadiusFieldNumber = 4;

	private static readonly int PatchRadiusDefaultValue = 18;

	private int patchRadius_;

	public const int MaxFracClippedFieldNumber = 5;

	private static readonly float MaxFracClippedDefaultValue = 0.4f;

	private float maxFracClipped_;

	public const int LogDomainFieldNumber = 8;

	private static readonly bool LogDomainDefaultValue = false;

	private bool logDomain_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ToneMatchOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ToneEstimationReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinMatchPercentile
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return minMatchPercentile_;
			}
			return MinMatchPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			minMatchPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinMatchPercentile => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxMatchPercentile
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return maxMatchPercentile_;
			}
			return MaxMatchPercentileDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			maxMatchPercentile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxMatchPercentile => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MatchPercentileSteps
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return matchPercentileSteps_;
			}
			return MatchPercentileStepsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			matchPercentileSteps_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMatchPercentileSteps => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PatchRadius
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return patchRadius_;
			}
			return PatchRadiusDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			patchRadius_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPatchRadius => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxFracClipped
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return maxFracClipped_;
			}
			return MaxFracClippedDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			maxFracClipped_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxFracClipped => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LogDomain
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return logDomain_;
			}
			return LogDomainDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			logDomain_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLogDomain => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneMatchOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneMatchOptions(ToneMatchOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		minMatchPercentile_ = other.minMatchPercentile_;
		maxMatchPercentile_ = other.maxMatchPercentile_;
		matchPercentileSteps_ = other.matchPercentileSteps_;
		patchRadius_ = other.patchRadius_;
		maxFracClipped_ = other.maxFracClipped_;
		logDomain_ = other.logDomain_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneMatchOptions Clone()
	{
		return new ToneMatchOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinMatchPercentile()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxMatchPercentile()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMatchPercentileSteps()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPatchRadius()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxFracClipped()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLogDomain()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ToneMatchOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ToneMatchOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinMatchPercentile, other.MinMatchPercentile))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxMatchPercentile, other.MaxMatchPercentile))
		{
			return false;
		}
		if (MatchPercentileSteps != other.MatchPercentileSteps)
		{
			return false;
		}
		if (PatchRadius != other.PatchRadius)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxFracClipped, other.MaxFracClipped))
		{
			return false;
		}
		if (LogDomain != other.LogDomain)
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
		if (HasMinMatchPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinMatchPercentile);
		}
		if (HasMaxMatchPercentile)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxMatchPercentile);
		}
		if (HasMatchPercentileSteps)
		{
			num ^= MatchPercentileSteps.GetHashCode();
		}
		if (HasPatchRadius)
		{
			num ^= PatchRadius.GetHashCode();
		}
		if (HasMaxFracClipped)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxFracClipped);
		}
		if (HasLogDomain)
		{
			num ^= LogDomain.GetHashCode();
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
		if (HasMinMatchPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(MinMatchPercentile);
		}
		if (HasMaxMatchPercentile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(MaxMatchPercentile);
		}
		if (HasMatchPercentileSteps)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(MatchPercentileSteps);
		}
		if (HasPatchRadius)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(PatchRadius);
		}
		if (HasMaxFracClipped)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(MaxFracClipped);
		}
		if (HasLogDomain)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteBool(LogDomain);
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
		if (HasMinMatchPercentile)
		{
			num += 5;
		}
		if (HasMaxMatchPercentile)
		{
			num += 5;
		}
		if (HasMatchPercentileSteps)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchPercentileSteps);
		}
		if (HasPatchRadius)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PatchRadius);
		}
		if (HasMaxFracClipped)
		{
			num += 5;
		}
		if (HasLogDomain)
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
	public void MergeFrom(ToneMatchOptions other)
	{
		if (other != null)
		{
			if (other.HasMinMatchPercentile)
			{
				MinMatchPercentile = other.MinMatchPercentile;
			}
			if (other.HasMaxMatchPercentile)
			{
				MaxMatchPercentile = other.MaxMatchPercentile;
			}
			if (other.HasMatchPercentileSteps)
			{
				MatchPercentileSteps = other.MatchPercentileSteps;
			}
			if (other.HasPatchRadius)
			{
				PatchRadius = other.PatchRadius;
			}
			if (other.HasMaxFracClipped)
			{
				MaxFracClipped = other.MaxFracClipped;
			}
			if (other.HasLogDomain)
			{
				LogDomain = other.LogDomain;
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
				MinMatchPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				MaxMatchPercentile = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 24u:
				MatchPercentileSteps = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				PatchRadius = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 45u:
				MaxFracClipped = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 64u:
				LogDomain = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
