using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TensorsToClassificationCalculatorOptions : IMessage<TensorsToClassificationCalculatorOptions>, IMessage, IEquatable<TensorsToClassificationCalculatorOptions>, IDeepCloneable<TensorsToClassificationCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class LabelMap : IMessage<LabelMap>, IMessage, IEquatable<LabelMap>, IDeepCloneable<LabelMap>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class Types
			{
				public sealed class Entry : IMessage<Entry>, IMessage, IEquatable<Entry>, IDeepCloneable<Entry>, IBufferMessage
				{
					private static readonly MessageParser<Entry> _parser = new MessageParser<Entry>((Func<Entry>)(() => new Entry()));

					private UnknownFieldSet _unknownFields;

					private int _hasBits0;

					public const int IdFieldNumber = 1;

					private static readonly int IdDefaultValue = 0;

					private int id_;

					public const int LabelFieldNumber = 2;

					private static readonly string LabelDefaultValue = "";

					private string label_;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<Entry> Parser => _parser;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor Descriptor => LabelMap.Descriptor.NestedTypes[0];

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.Descriptor => Descriptor;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int Id
					{
						get
						{
							if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
							{
								return id_;
							}
							return IdDefaultValue;
						}
						set
						{
							_hasBits0 |= 1;
							id_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasId => (_hasBits0 & 1) != 0;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public string Label
					{
						get
						{
							return label_ ?? LabelDefaultValue;
						}
						set
						{
							label_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasLabel => label_ != null;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Entry()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Entry(Entry other)
						: this()
					{
						_hasBits0 = other._hasBits0;
						id_ = other.id_;
						label_ = other.label_;
						_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Entry Clone()
					{
						return new Entry(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearId()
					{
						_hasBits0 &= -2;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearLabel()
					{
						label_ = null;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object other)
					{
						return Equals(other as Entry);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(Entry other)
					{
						if (other == null)
						{
							return false;
						}
						if (other == this)
						{
							return true;
						}
						if (Id != other.Id)
						{
							return false;
						}
						if (Label != other.Label)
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
						if (HasId)
						{
							num ^= Id.GetHashCode();
						}
						if (HasLabel)
						{
							num ^= Label.GetHashCode();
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
						if (HasId)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)8);
							((WriteContext)(ref output)).WriteInt32(Id);
						}
						if (HasLabel)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)18);
							((WriteContext)(ref output)).WriteString(Label);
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
						if (HasId)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(Id);
						}
						if (HasLabel)
						{
							num += 1 + CodedOutputStream.ComputeStringSize(Label);
						}
						if (_unknownFields != null)
						{
							num += _unknownFields.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(Entry other)
					{
						if (other != null)
						{
							if (other.HasId)
							{
								Id = other.Id;
							}
							if (other.HasLabel)
							{
								Label = other.Label;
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
								Id = ((ParseContext)(ref input)).ReadInt32();
								break;
							case 18u:
								Label = ((ParseContext)(ref input)).ReadString();
								break;
							}
						}
					}
				}
			}

			private static readonly MessageParser<LabelMap> _parser = new MessageParser<LabelMap>((Func<LabelMap>)(() => new LabelMap()));

			private UnknownFieldSet _unknownFields;

			public const int EntriesFieldNumber = 1;

			private static readonly FieldCodec<Types.Entry> _repeated_entries_codec = FieldCodec.ForMessage<Types.Entry>(10u, Types.Entry.Parser);

			private readonly RepeatedField<Types.Entry> entries_ = new RepeatedField<Types.Entry>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LabelMap> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TensorsToClassificationCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<Types.Entry> Entries => entries_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LabelMap()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LabelMap(LabelMap other)
				: this()
			{
				entries_ = other.entries_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LabelMap Clone()
			{
				return new LabelMap(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as LabelMap);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LabelMap other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!entries_.Equals(other.entries_))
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
				num ^= ((object)entries_).GetHashCode();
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
				entries_.WriteTo(ref output, _repeated_entries_codec);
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
				num += entries_.CalculateSize(_repeated_entries_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LabelMap other)
			{
				if (other != null)
				{
					entries_.Add((IEnumerable<Types.Entry>)other.entries_);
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
						entries_.AddEntriesFrom(ref input, _repeated_entries_codec);
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TensorsToClassificationCalculatorOptions> Ext = new Extension<CalculatorOptions, TensorsToClassificationCalculatorOptions>(335742638, FieldCodec.ForMessage<TensorsToClassificationCalculatorOptions>(2685941106u, Parser));
	}

	private static readonly MessageParser<TensorsToClassificationCalculatorOptions> _parser = new MessageParser<TensorsToClassificationCalculatorOptions>((Func<TensorsToClassificationCalculatorOptions>)(() => new TensorsToClassificationCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MinScoreThresholdFieldNumber = 1;

	private static readonly float MinScoreThresholdDefaultValue = 0f;

	private float minScoreThreshold_;

	public const int TopKFieldNumber = 2;

	private static readonly int TopKDefaultValue = 0;

	private int topK_;

	public const int SortByDescendingScoreFieldNumber = 9;

	private static readonly bool SortByDescendingScoreDefaultValue = false;

	private bool sortByDescendingScore_;

	public const int LabelMapPathFieldNumber = 3;

	private static readonly string LabelMapPathDefaultValue = "";

	private string labelMapPath_;

	public const int LabelMapFieldNumber = 5;

	private Types.LabelMap labelMap_;

	public const int LabelItemsFieldNumber = 6;

	private static readonly Codec<long, LabelMapItem> _map_labelItems_codec = new Codec<long, LabelMapItem>(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage<LabelMapItem>(18u, LabelMapItem.Parser), 50u);

	private readonly MapField<long, LabelMapItem> labelItems_ = new MapField<long, LabelMapItem>();

	public const int BinaryClassificationFieldNumber = 4;

	private static readonly bool BinaryClassificationDefaultValue = false;

	private bool binaryClassification_;

	public const int IgnoreClassesFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ignoreClasses_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> ignoreClasses_ = new RepeatedField<int>();

	public const int AllowClassesFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_allowClasses_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> allowClasses_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TensorsToClassificationCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TensorsToClassificationCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinScoreThreshold
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return minScoreThreshold_;
			}
			return MinScoreThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			minScoreThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinScoreThreshold => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TopK
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return topK_;
			}
			return TopKDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			topK_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTopK => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SortByDescendingScore
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return sortByDescendingScore_;
			}
			return SortByDescendingScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			sortByDescendingScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSortByDescendingScore => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LabelMapPath
	{
		get
		{
			return labelMapPath_ ?? LabelMapPathDefaultValue;
		}
		set
		{
			labelMapPath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLabelMapPath => labelMapPath_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.LabelMap LabelMap
	{
		get
		{
			return labelMap_;
		}
		set
		{
			labelMap_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, LabelMapItem> LabelItems => labelItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BinaryClassification
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return binaryClassification_;
			}
			return BinaryClassificationDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			binaryClassification_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBinaryClassification => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> IgnoreClasses => ignoreClasses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AllowClasses => allowClasses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToClassificationCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToClassificationCalculatorOptions(TensorsToClassificationCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		minScoreThreshold_ = other.minScoreThreshold_;
		topK_ = other.topK_;
		sortByDescendingScore_ = other.sortByDescendingScore_;
		labelMapPath_ = other.labelMapPath_;
		labelMap_ = ((other.labelMap_ != null) ? other.labelMap_.Clone() : null);
		labelItems_ = other.labelItems_.Clone();
		binaryClassification_ = other.binaryClassification_;
		ignoreClasses_ = other.ignoreClasses_.Clone();
		allowClasses_ = other.allowClasses_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToClassificationCalculatorOptions Clone()
	{
		return new TensorsToClassificationCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinScoreThreshold()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTopK()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSortByDescendingScore()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabelMapPath()
	{
		labelMapPath_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBinaryClassification()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TensorsToClassificationCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TensorsToClassificationCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinScoreThreshold, other.MinScoreThreshold))
		{
			return false;
		}
		if (TopK != other.TopK)
		{
			return false;
		}
		if (SortByDescendingScore != other.SortByDescendingScore)
		{
			return false;
		}
		if (LabelMapPath != other.LabelMapPath)
		{
			return false;
		}
		if (!object.Equals(LabelMap, other.LabelMap))
		{
			return false;
		}
		if (!LabelItems.Equals(other.LabelItems))
		{
			return false;
		}
		if (BinaryClassification != other.BinaryClassification)
		{
			return false;
		}
		if (!ignoreClasses_.Equals(other.ignoreClasses_))
		{
			return false;
		}
		if (!allowClasses_.Equals(other.allowClasses_))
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
		if (HasMinScoreThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinScoreThreshold);
		}
		if (HasTopK)
		{
			num ^= TopK.GetHashCode();
		}
		if (HasSortByDescendingScore)
		{
			num ^= SortByDescendingScore.GetHashCode();
		}
		if (HasLabelMapPath)
		{
			num ^= LabelMapPath.GetHashCode();
		}
		if (labelMap_ != null)
		{
			num ^= LabelMap.GetHashCode();
		}
		num ^= ((object)LabelItems).GetHashCode();
		if (HasBinaryClassification)
		{
			num ^= BinaryClassification.GetHashCode();
		}
		num ^= ((object)ignoreClasses_).GetHashCode();
		num ^= ((object)allowClasses_).GetHashCode();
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
		if (HasMinScoreThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(MinScoreThreshold);
		}
		if (HasTopK)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(TopK);
		}
		if (HasLabelMapPath)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteString(LabelMapPath);
		}
		if (HasBinaryClassification)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(BinaryClassification);
		}
		if (labelMap_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)LabelMap);
		}
		labelItems_.WriteTo(ref output, _map_labelItems_codec);
		ignoreClasses_.WriteTo(ref output, _repeated_ignoreClasses_codec);
		allowClasses_.WriteTo(ref output, _repeated_allowClasses_codec);
		if (HasSortByDescendingScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteBool(SortByDescendingScore);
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
		if (HasMinScoreThreshold)
		{
			num += 5;
		}
		if (HasTopK)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopK);
		}
		if (HasSortByDescendingScore)
		{
			num += 2;
		}
		if (HasLabelMapPath)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LabelMapPath);
		}
		if (labelMap_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LabelMap);
		}
		num += labelItems_.CalculateSize(_map_labelItems_codec);
		if (HasBinaryClassification)
		{
			num += 2;
		}
		num += ignoreClasses_.CalculateSize(_repeated_ignoreClasses_codec);
		num += allowClasses_.CalculateSize(_repeated_allowClasses_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TensorsToClassificationCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasMinScoreThreshold)
		{
			MinScoreThreshold = other.MinScoreThreshold;
		}
		if (other.HasTopK)
		{
			TopK = other.TopK;
		}
		if (other.HasSortByDescendingScore)
		{
			SortByDescendingScore = other.SortByDescendingScore;
		}
		if (other.HasLabelMapPath)
		{
			LabelMapPath = other.LabelMapPath;
		}
		if (other.labelMap_ != null)
		{
			if (labelMap_ == null)
			{
				LabelMap = new Types.LabelMap();
			}
			LabelMap.MergeFrom(other.LabelMap);
		}
		labelItems_.Add((IDictionary<long, LabelMapItem>)other.labelItems_);
		if (other.HasBinaryClassification)
		{
			BinaryClassification = other.BinaryClassification;
		}
		ignoreClasses_.Add((IEnumerable<int>)other.ignoreClasses_);
		allowClasses_.Add((IEnumerable<int>)other.allowClasses_);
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
			case 13u:
				MinScoreThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 16u:
				TopK = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 26u:
				LabelMapPath = ((ParseContext)(ref input)).ReadString();
				break;
			case 32u:
				BinaryClassification = ((ParseContext)(ref input)).ReadBool();
				break;
			case 42u:
				if (labelMap_ == null)
				{
					LabelMap = new Types.LabelMap();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)LabelMap);
				break;
			case 50u:
				labelItems_.AddEntriesFrom(ref input, _map_labelItems_codec);
				break;
			case 56u:
			case 58u:
				ignoreClasses_.AddEntriesFrom(ref input, _repeated_ignoreClasses_codec);
				break;
			case 64u:
			case 66u:
				allowClasses_.AddEntriesFrom(ref input, _repeated_allowClasses_codec);
				break;
			case 72u:
				SortByDescendingScore = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
