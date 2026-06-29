using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro.FaceGeometry;

public sealed class WeightedLandmarkRef : IMessage<WeightedLandmarkRef>, IMessage, IEquatable<WeightedLandmarkRef>, IDeepCloneable<WeightedLandmarkRef>, IBufferMessage
{
	private static readonly MessageParser<WeightedLandmarkRef> _parser = new MessageParser<WeightedLandmarkRef>((Func<WeightedLandmarkRef>)(() => new WeightedLandmarkRef()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LandmarkIdFieldNumber = 1;

	private static readonly uint LandmarkIdDefaultValue = 0u;

	private uint landmarkId_;

	public const int WeightFieldNumber = 2;

	private static readonly float WeightDefaultValue = 0f;

	private float weight_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WeightedLandmarkRef> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => GeometryPipelineMetadataReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LandmarkId
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return landmarkId_;
			}
			return LandmarkIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			landmarkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLandmarkId => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Weight
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return weight_;
			}
			return WeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWeight => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeightedLandmarkRef()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeightedLandmarkRef(WeightedLandmarkRef other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		landmarkId_ = other.landmarkId_;
		weight_ = other.weight_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeightedLandmarkRef Clone()
	{
		return new WeightedLandmarkRef(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLandmarkId()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWeight()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeightedLandmarkRef);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeightedLandmarkRef other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LandmarkId != other.LandmarkId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Weight, other.Weight))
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
		if (HasLandmarkId)
		{
			num ^= LandmarkId.GetHashCode();
		}
		if (HasWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Weight);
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
		if (HasLandmarkId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteUInt32(LandmarkId);
		}
		if (HasWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(Weight);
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
		if (HasLandmarkId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LandmarkId);
		}
		if (HasWeight)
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
	public void MergeFrom(WeightedLandmarkRef other)
	{
		if (other != null)
		{
			if (other.HasLandmarkId)
			{
				LandmarkId = other.LandmarkId;
			}
			if (other.HasWeight)
			{
				Weight = other.Weight;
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
				LandmarkId = ((ParseContext)(ref input)).ReadUInt32();
				break;
			case 21u:
				Weight = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
