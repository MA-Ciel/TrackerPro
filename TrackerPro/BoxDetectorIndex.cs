using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class BoxDetectorIndex : IMessage<BoxDetectorIndex>, IMessage, IEquatable<BoxDetectorIndex>, IDeepCloneable<BoxDetectorIndex>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class BoxEntry : IMessage<BoxEntry>, IMessage, IEquatable<BoxEntry>, IDeepCloneable<BoxEntry>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class Types
			{
				public sealed class FrameEntry : IMessage<FrameEntry>, IMessage, IEquatable<FrameEntry>, IDeepCloneable<FrameEntry>, IBufferMessage
				{
					private static readonly MessageParser<FrameEntry> _parser = new MessageParser<FrameEntry>((Func<FrameEntry>)(() => new FrameEntry()));

					private UnknownFieldSet _unknownFields;

					public const int BoxFieldNumber = 1;

					private TimedBoxProto box_;

					public const int KeypointsFieldNumber = 2;

					private static readonly FieldCodec<float> _repeated_keypoints_codec = FieldCodec.ForFloat(21u);

					private readonly RepeatedField<float> keypoints_ = new RepeatedField<float>();

					public const int DescriptorsFieldNumber = 3;

					private static readonly FieldCodec<BinaryFeatureDescriptor> _repeated_descriptors_codec = FieldCodec.ForMessage<BinaryFeatureDescriptor>(26u, BinaryFeatureDescriptor.Parser);

					private readonly RepeatedField<BinaryFeatureDescriptor> descriptors_ = new RepeatedField<BinaryFeatureDescriptor>();

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<FrameEntry> Parser => _parser;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor Descriptor => BoxEntry.Descriptor.NestedTypes[0];

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.Descriptor => Descriptor;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public TimedBoxProto Box
					{
						get
						{
							return box_;
						}
						set
						{
							box_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<float> Keypoints => keypoints_;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public RepeatedField<BinaryFeatureDescriptor> Descriptors => descriptors_;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FrameEntry()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FrameEntry(FrameEntry other)
						: this()
					{
						box_ = ((other.box_ != null) ? other.box_.Clone() : null);
						keypoints_ = other.keypoints_.Clone();
						descriptors_ = other.descriptors_.Clone();
						_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FrameEntry Clone()
					{
						return new FrameEntry(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object other)
					{
						return Equals(other as FrameEntry);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(FrameEntry other)
					{
						if (other == null)
						{
							return false;
						}
						if (other == this)
						{
							return true;
						}
						if (!object.Equals(Box, other.Box))
						{
							return false;
						}
						if (!keypoints_.Equals(other.keypoints_))
						{
							return false;
						}
						if (!descriptors_.Equals(other.descriptors_))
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
						if (box_ != null)
						{
							num ^= Box.GetHashCode();
						}
						num ^= ((object)keypoints_).GetHashCode();
						num ^= ((object)descriptors_).GetHashCode();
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
						if (box_ != null)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)10);
							((WriteContext)(ref output)).WriteMessage((IMessage)(object)Box);
						}
						keypoints_.WriteTo(ref output, _repeated_keypoints_codec);
						descriptors_.WriteTo(ref output, _repeated_descriptors_codec);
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
						if (box_ != null)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Box);
						}
						num += keypoints_.CalculateSize(_repeated_keypoints_codec);
						num += descriptors_.CalculateSize(_repeated_descriptors_codec);
						if (_unknownFields != null)
						{
							num += _unknownFields.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(FrameEntry other)
					{
						if (other == null)
						{
							return;
						}
						if (other.box_ != null)
						{
							if (box_ == null)
							{
								Box = new TimedBoxProto();
							}
							Box.MergeFrom(other.Box);
						}
						keypoints_.Add((IEnumerable<float>)other.keypoints_);
						descriptors_.Add((IEnumerable<BinaryFeatureDescriptor>)other.descriptors_);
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
								if (box_ == null)
								{
									Box = new TimedBoxProto();
								}
								((ParseContext)(ref input)).ReadMessage((IMessage)(object)Box);
								break;
							case 18u:
							case 21u:
								keypoints_.AddEntriesFrom(ref input, _repeated_keypoints_codec);
								break;
							case 26u:
								descriptors_.AddEntriesFrom(ref input, _repeated_descriptors_codec);
								break;
							}
						}
					}
				}
			}

			private static readonly MessageParser<BoxEntry> _parser = new MessageParser<BoxEntry>((Func<BoxEntry>)(() => new BoxEntry()));

			private UnknownFieldSet _unknownFields;

			public const int FrameEntryFieldNumber = 1;

			private static readonly FieldCodec<Types.FrameEntry> _repeated_frameEntry_codec = FieldCodec.ForMessage<Types.FrameEntry>(10u, Types.FrameEntry.Parser);

			private readonly RepeatedField<Types.FrameEntry> frameEntry_ = new RepeatedField<Types.FrameEntry>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BoxEntry> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => BoxDetectorIndex.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<Types.FrameEntry> FrameEntry => frameEntry_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BoxEntry()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BoxEntry(BoxEntry other)
				: this()
			{
				frameEntry_ = other.frameEntry_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BoxEntry Clone()
			{
				return new BoxEntry(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as BoxEntry);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BoxEntry other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!frameEntry_.Equals(other.frameEntry_))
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
				num ^= ((object)frameEntry_).GetHashCode();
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
				frameEntry_.WriteTo(ref output, _repeated_frameEntry_codec);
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
				num += frameEntry_.CalculateSize(_repeated_frameEntry_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BoxEntry other)
			{
				if (other != null)
				{
					frameEntry_.Add((IEnumerable<Types.FrameEntry>)other.frameEntry_);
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
					if (num != 10)
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
					}
					else
					{
						frameEntry_.AddEntriesFrom(ref input, _repeated_frameEntry_codec);
					}
				}
			}
		}
	}

	private static readonly MessageParser<BoxDetectorIndex> _parser = new MessageParser<BoxDetectorIndex>((Func<BoxDetectorIndex>)(() => new BoxDetectorIndex()));

	private UnknownFieldSet _unknownFields;

	public const int BoxEntryFieldNumber = 1;

	private static readonly FieldCodec<Types.BoxEntry> _repeated_boxEntry_codec = FieldCodec.ForMessage<Types.BoxEntry>(10u, Types.BoxEntry.Parser);

	private readonly RepeatedField<Types.BoxEntry> boxEntry_ = new RepeatedField<Types.BoxEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BoxDetectorIndex> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BoxDetectorReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.BoxEntry> BoxEntry => boxEntry_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorIndex()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorIndex(BoxDetectorIndex other)
		: this()
	{
		boxEntry_ = other.boxEntry_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorIndex Clone()
	{
		return new BoxDetectorIndex(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoxDetectorIndex);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoxDetectorIndex other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!boxEntry_.Equals(other.boxEntry_))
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
		num ^= ((object)boxEntry_).GetHashCode();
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
		boxEntry_.WriteTo(ref output, _repeated_boxEntry_codec);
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
		num += boxEntry_.CalculateSize(_repeated_boxEntry_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoxDetectorIndex other)
	{
		if (other != null)
		{
			boxEntry_.Add((IEnumerable<Types.BoxEntry>)other.boxEntry_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				boxEntry_.AddEntriesFrom(ref input, _repeated_boxEntry_codec);
			}
		}
	}
}
