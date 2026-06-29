using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MetaData : IMessage<MetaData>, IMessage, IEquatable<MetaData>, IDeepCloneable<MetaData>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class TrackOffset : IMessage<TrackOffset>, IMessage, IEquatable<TrackOffset>, IDeepCloneable<TrackOffset>, IBufferMessage
		{
			private static readonly MessageParser<TrackOffset> _parser = new MessageParser<TrackOffset>((Func<TrackOffset>)(() => new TrackOffset()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MsecFieldNumber = 1;

			private static readonly uint MsecDefaultValue = 0u;

			private uint msec_;

			public const int StreamOffsetFieldNumber = 2;

			private static readonly uint StreamOffsetDefaultValue = 0u;

			private uint streamOffset_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<TrackOffset> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MetaData.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint Msec
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return msec_;
					}
					return MsecDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					msec_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMsec => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint StreamOffset
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return streamOffset_;
					}
					return StreamOffsetDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					streamOffset_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasStreamOffset => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TrackOffset()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TrackOffset(TrackOffset other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				msec_ = other.msec_;
				streamOffset_ = other.streamOffset_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TrackOffset Clone()
			{
				return new TrackOffset(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMsec()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearStreamOffset()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as TrackOffset);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(TrackOffset other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Msec != other.Msec)
				{
					return false;
				}
				if (StreamOffset != other.StreamOffset)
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
				if (HasMsec)
				{
					num ^= Msec.GetHashCode();
				}
				if (HasStreamOffset)
				{
					num ^= StreamOffset.GetHashCode();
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
				if (HasMsec)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFixed32(Msec);
				}
				if (HasStreamOffset)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFixed32(StreamOffset);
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
				if (HasMsec)
				{
					num += 5;
				}
				if (HasStreamOffset)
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
			public void MergeFrom(TrackOffset other)
			{
				if (other != null)
				{
					if (other.HasMsec)
					{
						Msec = other.Msec;
					}
					if (other.HasStreamOffset)
					{
						StreamOffset = other.StreamOffset;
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
						Msec = ((ParseContext)(ref input)).ReadFixed32();
						break;
					case 21u:
						StreamOffset = ((ParseContext)(ref input)).ReadFixed32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<MetaData> _parser = new MessageParser<MetaData>((Func<MetaData>)(() => new MetaData()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NumFramesFieldNumber = 2;

	private static readonly uint NumFramesDefaultValue = 0u;

	private uint numFrames_;

	public const int TrackOffsetsFieldNumber = 3;

	private static readonly FieldCodec<Types.TrackOffset> _repeated_trackOffsets_codec = FieldCodec.ForMessage<Types.TrackOffset>(26u, Types.TrackOffset.Parser);

	private readonly RepeatedField<Types.TrackOffset> trackOffsets_ = new RepeatedField<Types.TrackOffset>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MetaData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowPackagerReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NumFrames
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numFrames_;
			}
			return NumFramesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numFrames_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumFrames => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.TrackOffset> TrackOffsets => trackOffsets_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MetaData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MetaData(MetaData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		numFrames_ = other.numFrames_;
		trackOffsets_ = other.trackOffsets_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MetaData Clone()
	{
		return new MetaData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumFrames()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MetaData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MetaData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NumFrames != other.NumFrames)
		{
			return false;
		}
		if (!trackOffsets_.Equals(other.trackOffsets_))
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
		if (HasNumFrames)
		{
			num ^= NumFrames.GetHashCode();
		}
		num ^= ((object)trackOffsets_).GetHashCode();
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
		if (HasNumFrames)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFixed32(NumFrames);
		}
		trackOffsets_.WriteTo(ref output, _repeated_trackOffsets_codec);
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
		if (HasNumFrames)
		{
			num += 5;
		}
		num += trackOffsets_.CalculateSize(_repeated_trackOffsets_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MetaData other)
	{
		if (other != null)
		{
			if (other.HasNumFrames)
			{
				NumFrames = other.NumFrames;
			}
			trackOffsets_.Add((IEnumerable<Types.TrackOffset>)other.trackOffsets_);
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
			case 21u:
				NumFrames = ((ParseContext)(ref input)).ReadFixed32();
				break;
			case 26u:
				trackOffsets_.AddEntriesFrom(ref input, _repeated_trackOffsets_codec);
				break;
			}
		}
	}
}
