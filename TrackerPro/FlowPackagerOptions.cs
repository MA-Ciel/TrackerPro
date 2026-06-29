using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FlowPackagerOptions : IMessage<FlowPackagerOptions>, IMessage, IEquatable<FlowPackagerOptions>, IDeepCloneable<FlowPackagerOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum HighProfileEncoding
		{
			[OriginalName("ADVANCE_FLAG")]
			AdvanceFlag = 128,
			[OriginalName("DOUBLE_INDEX_ENCODE")]
			DoubleIndexEncode = 64,
			[OriginalName("INDEX_MASK")]
			IndexMask = 63
		}
	}

	private static readonly MessageParser<FlowPackagerOptions> _parser = new MessageParser<FlowPackagerOptions>((Func<FlowPackagerOptions>)(() => new FlowPackagerOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int DomainWidthFieldNumber = 1;

	private static readonly int DomainWidthDefaultValue = 256;

	private int domainWidth_;

	public const int DomainHeightFieldNumber = 2;

	private static readonly int DomainHeightDefaultValue = 192;

	private int domainHeight_;

	public const int BinaryTrackingDataSupportFieldNumber = 6;

	private static readonly bool BinaryTrackingDataSupportDefaultValue = true;

	private bool binaryTrackingDataSupport_;

	public const int UseHighProfileFieldNumber = 3;

	private static readonly bool UseHighProfileDefaultValue = false;

	private bool useHighProfile_;

	public const int HighFidelity16BitEncodeFieldNumber = 4;

	private static readonly bool HighFidelity16BitEncodeDefaultValue = true;

	private bool highFidelity16BitEncode_;

	public const int HighProfileReuseThresholdFieldNumber = 5;

	private static readonly float HighProfileReuseThresholdDefaultValue = 0.5f;

	private float highProfileReuseThreshold_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FlowPackagerOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowPackagerReflection.Descriptor.MessageTypes[7];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DomainWidth
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return domainWidth_;
			}
			return DomainWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			domainWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDomainWidth => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DomainHeight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return domainHeight_;
			}
			return DomainHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			domainHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDomainHeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BinaryTrackingDataSupport
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return binaryTrackingDataSupport_;
			}
			return BinaryTrackingDataSupportDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			binaryTrackingDataSupport_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBinaryTrackingDataSupport => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseHighProfile
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return useHighProfile_;
			}
			return UseHighProfileDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			useHighProfile_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseHighProfile => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HighFidelity16BitEncode
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return highFidelity16BitEncode_;
			}
			return HighFidelity16BitEncodeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			highFidelity16BitEncode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighFidelity16BitEncode => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HighProfileReuseThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return highProfileReuseThreshold_;
			}
			return HighProfileReuseThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			highProfileReuseThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighProfileReuseThreshold => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowPackagerOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowPackagerOptions(FlowPackagerOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		domainWidth_ = other.domainWidth_;
		domainHeight_ = other.domainHeight_;
		binaryTrackingDataSupport_ = other.binaryTrackingDataSupport_;
		useHighProfile_ = other.useHighProfile_;
		highFidelity16BitEncode_ = other.highFidelity16BitEncode_;
		highProfileReuseThreshold_ = other.highProfileReuseThreshold_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowPackagerOptions Clone()
	{
		return new FlowPackagerOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDomainWidth()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDomainHeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBinaryTrackingDataSupport()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseHighProfile()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighFidelity16BitEncode()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighProfileReuseThreshold()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowPackagerOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowPackagerOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DomainWidth != other.DomainWidth)
		{
			return false;
		}
		if (DomainHeight != other.DomainHeight)
		{
			return false;
		}
		if (BinaryTrackingDataSupport != other.BinaryTrackingDataSupport)
		{
			return false;
		}
		if (UseHighProfile != other.UseHighProfile)
		{
			return false;
		}
		if (HighFidelity16BitEncode != other.HighFidelity16BitEncode)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HighProfileReuseThreshold, other.HighProfileReuseThreshold))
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
		if (HasDomainWidth)
		{
			num ^= DomainWidth.GetHashCode();
		}
		if (HasDomainHeight)
		{
			num ^= DomainHeight.GetHashCode();
		}
		if (HasBinaryTrackingDataSupport)
		{
			num ^= BinaryTrackingDataSupport.GetHashCode();
		}
		if (HasUseHighProfile)
		{
			num ^= UseHighProfile.GetHashCode();
		}
		if (HasHighFidelity16BitEncode)
		{
			num ^= HighFidelity16BitEncode.GetHashCode();
		}
		if (HasHighProfileReuseThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HighProfileReuseThreshold);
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
		if (HasDomainWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(DomainWidth);
		}
		if (HasDomainHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(DomainHeight);
		}
		if (HasUseHighProfile)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(UseHighProfile);
		}
		if (HasHighFidelity16BitEncode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(HighFidelity16BitEncode);
		}
		if (HasHighProfileReuseThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(HighProfileReuseThreshold);
		}
		if (HasBinaryTrackingDataSupport)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteBool(BinaryTrackingDataSupport);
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
		if (HasDomainWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DomainWidth);
		}
		if (HasDomainHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DomainHeight);
		}
		if (HasBinaryTrackingDataSupport)
		{
			num += 2;
		}
		if (HasUseHighProfile)
		{
			num += 2;
		}
		if (HasHighFidelity16BitEncode)
		{
			num += 2;
		}
		if (HasHighProfileReuseThreshold)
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
	public void MergeFrom(FlowPackagerOptions other)
	{
		if (other != null)
		{
			if (other.HasDomainWidth)
			{
				DomainWidth = other.DomainWidth;
			}
			if (other.HasDomainHeight)
			{
				DomainHeight = other.DomainHeight;
			}
			if (other.HasBinaryTrackingDataSupport)
			{
				BinaryTrackingDataSupport = other.BinaryTrackingDataSupport;
			}
			if (other.HasUseHighProfile)
			{
				UseHighProfile = other.UseHighProfile;
			}
			if (other.HasHighFidelity16BitEncode)
			{
				HighFidelity16BitEncode = other.HighFidelity16BitEncode;
			}
			if (other.HasHighProfileReuseThreshold)
			{
				HighProfileReuseThreshold = other.HighProfileReuseThreshold;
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
				DomainWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				DomainHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				UseHighProfile = ((ParseContext)(ref input)).ReadBool();
				break;
			case 32u:
				HighFidelity16BitEncode = ((ParseContext)(ref input)).ReadBool();
				break;
			case 45u:
				HighProfileReuseThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 48u:
				BinaryTrackingDataSupport = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
