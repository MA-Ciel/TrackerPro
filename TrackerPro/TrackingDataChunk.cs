using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackingDataChunk : IMessage<TrackingDataChunk>, IMessage, IEquatable<TrackingDataChunk>, IDeepCloneable<TrackingDataChunk>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class Item : IMessage<Item>, IMessage, IEquatable<Item>, IDeepCloneable<Item>, IBufferMessage
		{
			private static readonly MessageParser<Item> _parser = new MessageParser<Item>((Func<Item>)(() => new Item()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int TrackingDataFieldNumber = 1;

			private TrackingData trackingData_;

			public const int FrameIdxFieldNumber = 2;

			private static readonly int FrameIdxDefaultValue = 0;

			private int frameIdx_;

			public const int TimestampUsecFieldNumber = 3;

			private static readonly long TimestampUsecDefaultValue = 0L;

			private long timestampUsec_;

			public const int PrevTimestampUsecFieldNumber = 4;

			private static readonly long PrevTimestampUsecDefaultValue = 0L;

			private long prevTimestampUsec_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Item> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TrackingDataChunk.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TrackingData TrackingData
			{
				get
				{
					return trackingData_;
				}
				set
				{
					trackingData_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int FrameIdx
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return frameIdx_;
					}
					return FrameIdxDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					frameIdx_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFrameIdx => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long TimestampUsec
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return timestampUsec_;
					}
					return TimestampUsecDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					timestampUsec_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTimestampUsec => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long PrevTimestampUsec
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return prevTimestampUsec_;
					}
					return PrevTimestampUsecDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					prevTimestampUsec_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasPrevTimestampUsec => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Item()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Item(Item other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				trackingData_ = ((other.trackingData_ != null) ? other.trackingData_.Clone() : null);
				frameIdx_ = other.frameIdx_;
				timestampUsec_ = other.timestampUsec_;
				prevTimestampUsec_ = other.prevTimestampUsec_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Item Clone()
			{
				return new Item(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFrameIdx()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTimestampUsec()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearPrevTimestampUsec()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Item);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Item other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!object.Equals(TrackingData, other.TrackingData))
				{
					return false;
				}
				if (FrameIdx != other.FrameIdx)
				{
					return false;
				}
				if (TimestampUsec != other.TimestampUsec)
				{
					return false;
				}
				if (PrevTimestampUsec != other.PrevTimestampUsec)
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
				if (trackingData_ != null)
				{
					num ^= TrackingData.GetHashCode();
				}
				if (HasFrameIdx)
				{
					num ^= FrameIdx.GetHashCode();
				}
				if (HasTimestampUsec)
				{
					num ^= TimestampUsec.GetHashCode();
				}
				if (HasPrevTimestampUsec)
				{
					num ^= PrevTimestampUsec.GetHashCode();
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
				if (trackingData_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)10);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)TrackingData);
				}
				if (HasFrameIdx)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(FrameIdx);
				}
				if (HasTimestampUsec)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt64(TimestampUsec);
				}
				if (HasPrevTimestampUsec)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteInt64(PrevTimestampUsec);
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
				if (trackingData_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrackingData);
				}
				if (HasFrameIdx)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FrameIdx);
				}
				if (HasTimestampUsec)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(TimestampUsec);
				}
				if (HasPrevTimestampUsec)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(PrevTimestampUsec);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Item other)
			{
				if (other == null)
				{
					return;
				}
				if (other.trackingData_ != null)
				{
					if (trackingData_ == null)
					{
						TrackingData = new TrackingData();
					}
					TrackingData.MergeFrom(other.TrackingData);
				}
				if (other.HasFrameIdx)
				{
					FrameIdx = other.FrameIdx;
				}
				if (other.HasTimestampUsec)
				{
					TimestampUsec = other.TimestampUsec;
				}
				if (other.HasPrevTimestampUsec)
				{
					PrevTimestampUsec = other.PrevTimestampUsec;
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
					case 10u:
						if (trackingData_ == null)
						{
							TrackingData = new TrackingData();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)TrackingData);
						break;
					case 16u:
						FrameIdx = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						TimestampUsec = ((ParseContext)(ref input)).ReadInt64();
						break;
					case 32u:
						PrevTimestampUsec = ((ParseContext)(ref input)).ReadInt64();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<TrackingDataChunk> _parser = new MessageParser<TrackingDataChunk>((Func<TrackingDataChunk>)(() => new TrackingDataChunk()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ItemFieldNumber = 1;

	private static readonly FieldCodec<Types.Item> _repeated_item_codec = FieldCodec.ForMessage<Types.Item>(10u, Types.Item.Parser);

	private readonly RepeatedField<Types.Item> item_ = new RepeatedField<Types.Item>();

	public const int LastChunkFieldNumber = 2;

	private static readonly bool LastChunkDefaultValue = false;

	private bool lastChunk_;

	public const int FirstChunkFieldNumber = 3;

	private static readonly bool FirstChunkDefaultValue = false;

	private bool firstChunk_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackingDataChunk> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowPackagerReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.Item> Item => item_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LastChunk
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return lastChunk_;
			}
			return LastChunkDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			lastChunk_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLastChunk => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FirstChunk
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return firstChunk_;
			}
			return FirstChunkDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			firstChunk_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFirstChunk => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingDataChunk()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingDataChunk(TrackingDataChunk other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		item_ = other.item_.Clone();
		lastChunk_ = other.lastChunk_;
		firstChunk_ = other.firstChunk_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingDataChunk Clone()
	{
		return new TrackingDataChunk(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLastChunk()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFirstChunk()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackingDataChunk);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackingDataChunk other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!item_.Equals(other.item_))
		{
			return false;
		}
		if (LastChunk != other.LastChunk)
		{
			return false;
		}
		if (FirstChunk != other.FirstChunk)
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
		num ^= ((object)item_).GetHashCode();
		if (HasLastChunk)
		{
			num ^= LastChunk.GetHashCode();
		}
		if (HasFirstChunk)
		{
			num ^= FirstChunk.GetHashCode();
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
		item_.WriteTo(ref output, _repeated_item_codec);
		if (HasLastChunk)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteBool(LastChunk);
		}
		if (HasFirstChunk)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(FirstChunk);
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
		num += item_.CalculateSize(_repeated_item_codec);
		if (HasLastChunk)
		{
			num += 2;
		}
		if (HasFirstChunk)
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
	public void MergeFrom(TrackingDataChunk other)
	{
		if (other != null)
		{
			item_.Add((IEnumerable<Types.Item>)other.item_);
			if (other.HasLastChunk)
			{
				LastChunk = other.LastChunk;
			}
			if (other.HasFirstChunk)
			{
				FirstChunk = other.FirstChunk;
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
			case 10u:
				item_.AddEntriesFrom(ref input, _repeated_item_codec);
				break;
			case 16u:
				LastChunk = ((ParseContext)(ref input)).ReadBool();
				break;
			case 24u:
				FirstChunk = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
