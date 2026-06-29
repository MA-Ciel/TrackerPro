using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class VisibilitySmoothingCalculatorOptions : IMessage<VisibilitySmoothingCalculatorOptions>, IMessage, IEquatable<VisibilitySmoothingCalculatorOptions>, IDeepCloneable<VisibilitySmoothingCalculatorOptions>, IBufferMessage
{
	public enum FilterOptionsOneofCase
	{
		None,
		NoFilter,
		LowPassFilter
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class NoFilter : IMessage<NoFilter>, IMessage, IEquatable<NoFilter>, IDeepCloneable<NoFilter>, IBufferMessage
		{
			private static readonly MessageParser<NoFilter> _parser = new MessageParser<NoFilter>((Func<NoFilter>)(() => new NoFilter()));

			private UnknownFieldSet _unknownFields;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NoFilter> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => VisibilitySmoothingCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NoFilter()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NoFilter(NoFilter other)
				: this()
			{
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NoFilter Clone()
			{
				return new NoFilter(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as NoFilter);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NoFilter other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				return object.Equals(_unknownFields, other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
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
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NoFilter other)
			{
				if (other != null)
				{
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
				while (((ParseContext)(ref input)).ReadTag() != 0)
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
			}
		}

		public sealed class LowPassFilter : IMessage<LowPassFilter>, IMessage, IEquatable<LowPassFilter>, IDeepCloneable<LowPassFilter>, IBufferMessage
		{
			private static readonly MessageParser<LowPassFilter> _parser = new MessageParser<LowPassFilter>((Func<LowPassFilter>)(() => new LowPassFilter()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int AlphaFieldNumber = 1;

			private static readonly float AlphaDefaultValue = 0.1f;

			private float alpha_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LowPassFilter> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => VisibilitySmoothingCalculatorOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Alpha
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return alpha_;
					}
					return AlphaDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					alpha_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasAlpha => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LowPassFilter()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LowPassFilter(LowPassFilter other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				alpha_ = other.alpha_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LowPassFilter Clone()
			{
				return new LowPassFilter(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearAlpha()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as LowPassFilter);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LowPassFilter other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Alpha, other.Alpha))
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
				if (HasAlpha)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Alpha);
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
				if (HasAlpha)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(Alpha);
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
				if (HasAlpha)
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
			public void MergeFrom(LowPassFilter other)
			{
				if (other != null)
				{
					if (other.HasAlpha)
					{
						Alpha = other.Alpha;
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
					if (num != 13)
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
					}
					else
					{
						Alpha = ((ParseContext)(ref input)).ReadFloat();
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, VisibilitySmoothingCalculatorOptions> Ext = new Extension<CalculatorOptions, VisibilitySmoothingCalculatorOptions>(360207350, FieldCodec.ForMessage<VisibilitySmoothingCalculatorOptions>(2881658802u, Parser));
	}

	private static readonly MessageParser<VisibilitySmoothingCalculatorOptions> _parser = new MessageParser<VisibilitySmoothingCalculatorOptions>((Func<VisibilitySmoothingCalculatorOptions>)(() => new VisibilitySmoothingCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int NoFilterFieldNumber = 1;

	public const int LowPassFilterFieldNumber = 2;

	private object filterOptions_;

	private FilterOptionsOneofCase filterOptionsCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<VisibilitySmoothingCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => VisibilitySmoothingCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.NoFilter NoFilter
	{
		get
		{
			if (filterOptionsCase_ != FilterOptionsOneofCase.NoFilter)
			{
				return null;
			}
			return (Types.NoFilter)filterOptions_;
		}
		set
		{
			filterOptions_ = value;
			filterOptionsCase_ = ((value != null) ? FilterOptionsOneofCase.NoFilter : FilterOptionsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.LowPassFilter LowPassFilter
	{
		get
		{
			if (filterOptionsCase_ != FilterOptionsOneofCase.LowPassFilter)
			{
				return null;
			}
			return (Types.LowPassFilter)filterOptions_;
		}
		set
		{
			filterOptions_ = value;
			filterOptionsCase_ = ((value != null) ? FilterOptionsOneofCase.LowPassFilter : FilterOptionsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FilterOptionsOneofCase FilterOptionsCase => filterOptionsCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisibilitySmoothingCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisibilitySmoothingCalculatorOptions(VisibilitySmoothingCalculatorOptions other)
		: this()
	{
		switch (other.FilterOptionsCase)
		{
		case FilterOptionsOneofCase.NoFilter:
			NoFilter = other.NoFilter.Clone();
			break;
		case FilterOptionsOneofCase.LowPassFilter:
			LowPassFilter = other.LowPassFilter.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VisibilitySmoothingCalculatorOptions Clone()
	{
		return new VisibilitySmoothingCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFilterOptions()
	{
		filterOptionsCase_ = FilterOptionsOneofCase.None;
		filterOptions_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VisibilitySmoothingCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VisibilitySmoothingCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(NoFilter, other.NoFilter))
		{
			return false;
		}
		if (!object.Equals(LowPassFilter, other.LowPassFilter))
		{
			return false;
		}
		if (FilterOptionsCase != other.FilterOptionsCase)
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
		if (filterOptionsCase_ == FilterOptionsOneofCase.NoFilter)
		{
			num ^= NoFilter.GetHashCode();
		}
		if (filterOptionsCase_ == FilterOptionsOneofCase.LowPassFilter)
		{
			num ^= LowPassFilter.GetHashCode();
		}
		num ^= (int)filterOptionsCase_;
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
		if (filterOptionsCase_ == FilterOptionsOneofCase.NoFilter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)NoFilter);
		}
		if (filterOptionsCase_ == FilterOptionsOneofCase.LowPassFilter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)LowPassFilter);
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
		if (filterOptionsCase_ == FilterOptionsOneofCase.NoFilter)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NoFilter);
		}
		if (filterOptionsCase_ == FilterOptionsOneofCase.LowPassFilter)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LowPassFilter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VisibilitySmoothingCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.FilterOptionsCase)
		{
		case FilterOptionsOneofCase.NoFilter:
			if (NoFilter == null)
			{
				NoFilter = new Types.NoFilter();
			}
			NoFilter.MergeFrom(other.NoFilter);
			break;
		case FilterOptionsOneofCase.LowPassFilter:
			if (LowPassFilter == null)
			{
				LowPassFilter = new Types.LowPassFilter();
			}
			LowPassFilter.MergeFrom(other.LowPassFilter);
			break;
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
			{
				Types.NoFilter noFilter = new Types.NoFilter();
				if (filterOptionsCase_ == FilterOptionsOneofCase.NoFilter)
				{
					noFilter.MergeFrom(NoFilter);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)noFilter);
				NoFilter = noFilter;
				break;
			}
			case 18u:
			{
				Types.LowPassFilter lowPassFilter = new Types.LowPassFilter();
				if (filterOptionsCase_ == FilterOptionsOneofCase.LowPassFilter)
				{
					lowPassFilter.MergeFrom(LowPassFilter);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)lowPassFilter);
				LowPassFilter = lowPassFilter;
				break;
			}
			}
		}
	}
}
