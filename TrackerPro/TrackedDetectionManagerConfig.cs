using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackedDetectionManagerConfig : IMessage<TrackedDetectionManagerConfig>, IMessage, IEquatable<TrackedDetectionManagerConfig>, IDeepCloneable<TrackedDetectionManagerConfig>, IBufferMessage
{
	private static readonly MessageParser<TrackedDetectionManagerConfig> _parser = new MessageParser<TrackedDetectionManagerConfig>((Func<TrackedDetectionManagerConfig>)(() => new TrackedDetectionManagerConfig()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IsSameDetectionMaxAreaRatioFieldNumber = 1;

	private static readonly float IsSameDetectionMaxAreaRatioDefaultValue = 3f;

	private float isSameDetectionMaxAreaRatio_;

	public const int IsSameDetectionMinOverlapRatioFieldNumber = 2;

	private static readonly float IsSameDetectionMinOverlapRatioDefaultValue = 0.5f;

	private float isSameDetectionMinOverlapRatio_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackedDetectionManagerConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TrackedDetectionManagerConfigReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float IsSameDetectionMaxAreaRatio
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return isSameDetectionMaxAreaRatio_;
			}
			return IsSameDetectionMaxAreaRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			isSameDetectionMaxAreaRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsSameDetectionMaxAreaRatio => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float IsSameDetectionMinOverlapRatio
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return isSameDetectionMinOverlapRatio_;
			}
			return IsSameDetectionMinOverlapRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			isSameDetectionMinOverlapRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsSameDetectionMinOverlapRatio => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackedDetectionManagerConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackedDetectionManagerConfig(TrackedDetectionManagerConfig other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		isSameDetectionMaxAreaRatio_ = other.isSameDetectionMaxAreaRatio_;
		isSameDetectionMinOverlapRatio_ = other.isSameDetectionMinOverlapRatio_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackedDetectionManagerConfig Clone()
	{
		return new TrackedDetectionManagerConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsSameDetectionMaxAreaRatio()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsSameDetectionMinOverlapRatio()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackedDetectionManagerConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackedDetectionManagerConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(IsSameDetectionMaxAreaRatio, other.IsSameDetectionMaxAreaRatio))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(IsSameDetectionMinOverlapRatio, other.IsSameDetectionMinOverlapRatio))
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
		if (HasIsSameDetectionMaxAreaRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(IsSameDetectionMaxAreaRatio);
		}
		if (HasIsSameDetectionMinOverlapRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(IsSameDetectionMinOverlapRatio);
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
		if (HasIsSameDetectionMaxAreaRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(IsSameDetectionMaxAreaRatio);
		}
		if (HasIsSameDetectionMinOverlapRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(IsSameDetectionMinOverlapRatio);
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
		if (HasIsSameDetectionMaxAreaRatio)
		{
			num += 5;
		}
		if (HasIsSameDetectionMinOverlapRatio)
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
	public void MergeFrom(TrackedDetectionManagerConfig other)
	{
		if (other != null)
		{
			if (other.HasIsSameDetectionMaxAreaRatio)
			{
				IsSameDetectionMaxAreaRatio = other.IsSameDetectionMaxAreaRatio;
			}
			if (other.HasIsSameDetectionMinOverlapRatio)
			{
				IsSameDetectionMinOverlapRatio = other.IsSameDetectionMinOverlapRatio;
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
				IsSameDetectionMaxAreaRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				IsSameDetectionMinOverlapRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
