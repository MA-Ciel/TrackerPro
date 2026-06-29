using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class Locus : IMessage<Locus>, IMessage, IEquatable<Locus>, IDeepCloneable<Locus>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum LocusType
		{
			[OriginalName("GLOBAL")]
			Global = 1,
			[OriginalName("BOUNDING_BOX")]
			BoundingBox,
			[OriginalName("REGION")]
			Region,
			[OriginalName("VIDEO_TUBE")]
			VideoTube
		}
	}

	private static readonly MessageParser<Locus> _parser = new MessageParser<Locus>((Func<Locus>)(() => new Locus()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LocusTypeFieldNumber = 1;

	private static readonly Types.LocusType LocusTypeDefaultValue = Types.LocusType.Global;

	private Types.LocusType locusType_;

	public const int LocusIdFieldNumber = 2;

	private static readonly ulong LocusIdDefaultValue = 0uL;

	private ulong locusId_;

	public const int LocusIdSeedFieldNumber = 6;

	private static readonly ulong LocusIdSeedDefaultValue = 0uL;

	private ulong locusIdSeed_;

	public const int ConcatenatableFieldNumber = 5;

	private static readonly bool ConcatenatableDefaultValue = true;

	private bool concatenatable_;

	public const int BoundingBoxFieldNumber = 3;

	private BoundingBox boundingBox_;

	public const int TimestampFieldNumber = 7;

	private static readonly int TimestampDefaultValue = -1;

	private int timestamp_;

	public const int RegionFieldNumber = 4;

	private Rasterization region_;

	public const int ComponentLocusFieldNumber = 8;

	private static readonly FieldCodec<Locus> _repeated_componentLocus_codec = FieldCodec.ForMessage<Locus>(66u, Parser);

	private readonly RepeatedField<Locus> componentLocus_ = new RepeatedField<Locus>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Locus> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LocusReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.LocusType LocusType
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return locusType_;
			}
			return LocusTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			locusType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLocusType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LocusId
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return locusId_;
			}
			return LocusIdDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			locusId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLocusId => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LocusIdSeed
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return locusIdSeed_;
			}
			return LocusIdSeedDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			locusIdSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLocusIdSeed => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Concatenatable
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return concatenatable_;
			}
			return ConcatenatableDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			concatenatable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasConcatenatable => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoundingBox BoundingBox
	{
		get
		{
			return boundingBox_;
		}
		set
		{
			boundingBox_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Timestamp
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return timestamp_;
			}
			return TimestampDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			timestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTimestamp => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rasterization Region
	{
		get
		{
			return region_;
		}
		set
		{
			region_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Locus> ComponentLocus => componentLocus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Locus()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Locus(Locus other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		locusType_ = other.locusType_;
		locusId_ = other.locusId_;
		locusIdSeed_ = other.locusIdSeed_;
		concatenatable_ = other.concatenatable_;
		boundingBox_ = ((other.boundingBox_ != null) ? other.boundingBox_.Clone() : null);
		timestamp_ = other.timestamp_;
		region_ = ((other.region_ != null) ? other.region_.Clone() : null);
		componentLocus_ = other.componentLocus_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Locus Clone()
	{
		return new Locus(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLocusType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLocusId()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLocusIdSeed()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearConcatenatable()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTimestamp()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Locus);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Locus other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LocusType != other.LocusType)
		{
			return false;
		}
		if (LocusId != other.LocusId)
		{
			return false;
		}
		if (LocusIdSeed != other.LocusIdSeed)
		{
			return false;
		}
		if (Concatenatable != other.Concatenatable)
		{
			return false;
		}
		if (!object.Equals(BoundingBox, other.BoundingBox))
		{
			return false;
		}
		if (Timestamp != other.Timestamp)
		{
			return false;
		}
		if (!object.Equals(Region, other.Region))
		{
			return false;
		}
		if (!componentLocus_.Equals(other.componentLocus_))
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
		if (HasLocusType)
		{
			num ^= LocusType.GetHashCode();
		}
		if (HasLocusId)
		{
			num ^= LocusId.GetHashCode();
		}
		if (HasLocusIdSeed)
		{
			num ^= LocusIdSeed.GetHashCode();
		}
		if (HasConcatenatable)
		{
			num ^= Concatenatable.GetHashCode();
		}
		if (boundingBox_ != null)
		{
			num ^= BoundingBox.GetHashCode();
		}
		if (HasTimestamp)
		{
			num ^= Timestamp.GetHashCode();
		}
		if (region_ != null)
		{
			num ^= Region.GetHashCode();
		}
		num ^= ((object)componentLocus_).GetHashCode();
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
		if (HasLocusType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)LocusType);
		}
		if (HasLocusId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)17);
			((WriteContext)(ref output)).WriteFixed64(LocusId);
		}
		if (boundingBox_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)BoundingBox);
		}
		if (region_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Region);
		}
		if (HasConcatenatable)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(Concatenatable);
		}
		if (HasLocusIdSeed)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)49);
			((WriteContext)(ref output)).WriteFixed64(LocusIdSeed);
		}
		if (HasTimestamp)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteInt32(Timestamp);
		}
		componentLocus_.WriteTo(ref output, _repeated_componentLocus_codec);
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
		if (HasLocusType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LocusType);
		}
		if (HasLocusId)
		{
			num += 9;
		}
		if (HasLocusIdSeed)
		{
			num += 9;
		}
		if (HasConcatenatable)
		{
			num += 2;
		}
		if (boundingBox_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoundingBox);
		}
		if (HasTimestamp)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Timestamp);
		}
		if (region_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Region);
		}
		num += componentLocus_.CalculateSize(_repeated_componentLocus_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Locus other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasLocusType)
		{
			LocusType = other.LocusType;
		}
		if (other.HasLocusId)
		{
			LocusId = other.LocusId;
		}
		if (other.HasLocusIdSeed)
		{
			LocusIdSeed = other.LocusIdSeed;
		}
		if (other.HasConcatenatable)
		{
			Concatenatable = other.Concatenatable;
		}
		if (other.boundingBox_ != null)
		{
			if (boundingBox_ == null)
			{
				BoundingBox = new BoundingBox();
			}
			BoundingBox.MergeFrom(other.BoundingBox);
		}
		if (other.HasTimestamp)
		{
			Timestamp = other.Timestamp;
		}
		if (other.region_ != null)
		{
			if (region_ == null)
			{
				Region = new Rasterization();
			}
			Region.MergeFrom(other.Region);
		}
		componentLocus_.Add((IEnumerable<Locus>)other.componentLocus_);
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
				LocusType = (Types.LocusType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 17u:
				LocusId = ((ParseContext)(ref input)).ReadFixed64();
				break;
			case 26u:
				if (boundingBox_ == null)
				{
					BoundingBox = new BoundingBox();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)BoundingBox);
				break;
			case 34u:
				if (region_ == null)
				{
					Region = new Rasterization();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Region);
				break;
			case 40u:
				Concatenatable = ((ParseContext)(ref input)).ReadBool();
				break;
			case 49u:
				LocusIdSeed = ((ParseContext)(ref input)).ReadFixed64();
				break;
			case 56u:
				Timestamp = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 66u:
				componentLocus_.AddEntriesFrom(ref input, _repeated_componentLocus_codec);
				break;
			}
		}
	}
}
