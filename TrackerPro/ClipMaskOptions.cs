using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class ClipMaskOptions : IMessage<ClipMaskOptions>, IMessage, IEquatable<ClipMaskOptions>, IDeepCloneable<ClipMaskOptions>, IBufferMessage
{
	private static readonly MessageParser<ClipMaskOptions> _parser = new MessageParser<ClipMaskOptions>((Func<ClipMaskOptions>)(() => new ClipMaskOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MinExposureFieldNumber = 1;

	private static readonly float MinExposureDefaultValue = 0.02f;

	private float minExposure_;

	public const int MaxExposureFieldNumber = 2;

	private static readonly float MaxExposureDefaultValue = 0.98f;

	private float maxExposure_;

	public const int MaxClippedChannelsFieldNumber = 4;

	private static readonly int MaxClippedChannelsDefaultValue = 1;

	private int maxClippedChannels_;

	public const int ClipMaskDiameterFieldNumber = 5;

	private static readonly int ClipMaskDiameterDefaultValue = 5;

	private int clipMaskDiameter_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ClipMaskOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => ToneEstimationReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinExposure
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return minExposure_;
			}
			return MinExposureDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			minExposure_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinExposure => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxExposure
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return maxExposure_;
			}
			return MaxExposureDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			maxExposure_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxExposure => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxClippedChannels
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return maxClippedChannels_;
			}
			return MaxClippedChannelsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			maxClippedChannels_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxClippedChannels => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ClipMaskDiameter
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return clipMaskDiameter_;
			}
			return ClipMaskDiameterDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			clipMaskDiameter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasClipMaskDiameter => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClipMaskOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClipMaskOptions(ClipMaskOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		minExposure_ = other.minExposure_;
		maxExposure_ = other.maxExposure_;
		maxClippedChannels_ = other.maxClippedChannels_;
		clipMaskDiameter_ = other.clipMaskDiameter_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClipMaskOptions Clone()
	{
		return new ClipMaskOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinExposure()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxExposure()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxClippedChannels()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearClipMaskDiameter()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ClipMaskOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ClipMaskOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinExposure, other.MinExposure))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxExposure, other.MaxExposure))
		{
			return false;
		}
		if (MaxClippedChannels != other.MaxClippedChannels)
		{
			return false;
		}
		if (ClipMaskDiameter != other.ClipMaskDiameter)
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
		if (HasMinExposure)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinExposure);
		}
		if (HasMaxExposure)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxExposure);
		}
		if (HasMaxClippedChannels)
		{
			num ^= MaxClippedChannels.GetHashCode();
		}
		if (HasClipMaskDiameter)
		{
			num ^= ClipMaskDiameter.GetHashCode();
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
		if (HasMinExposure)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(MinExposure);
		}
		if (HasMaxExposure)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(MaxExposure);
		}
		if (HasMaxClippedChannels)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(MaxClippedChannels);
		}
		if (HasClipMaskDiameter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(ClipMaskDiameter);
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
		if (HasMinExposure)
		{
			num += 5;
		}
		if (HasMaxExposure)
		{
			num += 5;
		}
		if (HasMaxClippedChannels)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxClippedChannels);
		}
		if (HasClipMaskDiameter)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClipMaskDiameter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ClipMaskOptions other)
	{
		if (other != null)
		{
			if (other.HasMinExposure)
			{
				MinExposure = other.MinExposure;
			}
			if (other.HasMaxExposure)
			{
				MaxExposure = other.MaxExposure;
			}
			if (other.HasMaxClippedChannels)
			{
				MaxClippedChannels = other.MaxClippedChannels;
			}
			if (other.HasClipMaskDiameter)
			{
				ClipMaskDiameter = other.ClipMaskDiameter;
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
				MinExposure = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				MaxExposure = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 32u:
				MaxClippedChannels = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 40u:
				ClipMaskDiameter = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
