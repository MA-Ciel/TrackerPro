using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class VideoPreStreamCalculatorOptions : IMessage<VideoPreStreamCalculatorOptions>, IMessage, IEquatable<VideoPreStreamCalculatorOptions>, IDeepCloneable<VideoPreStreamCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class Fps : IMessage<Fps>, IMessage, IEquatable<Fps>, IDeepCloneable<Fps>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class Types
			{
				public sealed class Rational32 : IMessage<Rational32>, IMessage, IEquatable<Rational32>, IDeepCloneable<Rational32>, IBufferMessage
				{
					private static readonly MessageParser<Rational32> _parser = new MessageParser<Rational32>((Func<Rational32>)(() => new Rational32()));

					private UnknownFieldSet _unknownFields;

					private int _hasBits0;

					public const int NumeratorFieldNumber = 1;

					private static readonly int NumeratorDefaultValue = 0;

					private int numerator_;

					public const int DenominatorFieldNumber = 2;

					private static readonly int DenominatorDefaultValue = 0;

					private int denominator_;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<Rational32> Parser => _parser;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor Descriptor => Fps.Descriptor.NestedTypes[0];

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.Descriptor => Descriptor;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int Numerator
					{
						get
						{
							if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
							{
								return numerator_;
							}
							return NumeratorDefaultValue;
						}
						set
						{
							_hasBits0 |= 1;
							numerator_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasNumerator => (_hasBits0 & 1) != 0;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public int Denominator
					{
						get
						{
							if (((uint)_hasBits0 & 2u) != 0)
							{
								return denominator_;
							}
							return DenominatorDefaultValue;
						}
						set
						{
							_hasBits0 |= 2;
							denominator_ = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool HasDenominator => (_hasBits0 & 2) != 0;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Rational32()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Rational32(Rational32 other)
						: this()
					{
						_hasBits0 = other._hasBits0;
						numerator_ = other.numerator_;
						denominator_ = other.denominator_;
						_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public Rational32 Clone()
					{
						return new Rational32(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearNumerator()
					{
						_hasBits0 &= -2;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void ClearDenominator()
					{
						_hasBits0 &= -3;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object other)
					{
						return Equals(other as Rational32);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(Rational32 other)
					{
						if (other == null)
						{
							return false;
						}
						if (other == this)
						{
							return true;
						}
						if (Numerator != other.Numerator)
						{
							return false;
						}
						if (Denominator != other.Denominator)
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
						if (HasNumerator)
						{
							num ^= Numerator.GetHashCode();
						}
						if (HasDenominator)
						{
							num ^= Denominator.GetHashCode();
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
						if (HasNumerator)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)8);
							((WriteContext)(ref output)).WriteInt32(Numerator);
						}
						if (HasDenominator)
						{
							((WriteContext)(ref output)).WriteRawTag((byte)16);
							((WriteContext)(ref output)).WriteInt32(Denominator);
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
						if (HasNumerator)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(Numerator);
						}
						if (HasDenominator)
						{
							num += 1 + CodedOutputStream.ComputeInt32Size(Denominator);
						}
						if (_unknownFields != null)
						{
							num += _unknownFields.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(Rational32 other)
					{
						if (other != null)
						{
							if (other.HasNumerator)
							{
								Numerator = other.Numerator;
							}
							if (other.HasDenominator)
							{
								Denominator = other.Denominator;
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
								Numerator = ((ParseContext)(ref input)).ReadInt32();
								break;
							case 16u:
								Denominator = ((ParseContext)(ref input)).ReadInt32();
								break;
							}
						}
					}
				}
			}

			private static readonly MessageParser<Fps> _parser = new MessageParser<Fps>((Func<Fps>)(() => new Fps()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ValueFieldNumber = 1;

			private static readonly double ValueDefaultValue = 0.0;

			private double value_;

			public const int RatioFieldNumber = 2;

			private Types.Rational32 ratio_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Fps> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => VideoPreStreamCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Value
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return value_;
					}
					return ValueDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					value_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasValue => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Types.Rational32 Ratio
			{
				get
				{
					return ratio_;
				}
				set
				{
					ratio_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Fps()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Fps(Fps other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				value_ = other.value_;
				ratio_ = ((other.ratio_ != null) ? other.ratio_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Fps Clone()
			{
				return new Fps(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearValue()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Fps);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Fps other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Value, other.Value))
				{
					return false;
				}
				if (!object.Equals(Ratio, other.Ratio))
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
				if (HasValue)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Value);
				}
				if (ratio_ != null)
				{
					num ^= Ratio.GetHashCode();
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
				if (HasValue)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)9);
					((WriteContext)(ref output)).WriteDouble(Value);
				}
				if (ratio_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)18);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Ratio);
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
				if (HasValue)
				{
					num += 9;
				}
				if (ratio_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Ratio);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Fps other)
			{
				if (other == null)
				{
					return;
				}
				if (other.HasValue)
				{
					Value = other.Value;
				}
				if (other.ratio_ != null)
				{
					if (ratio_ == null)
					{
						Ratio = new Types.Rational32();
					}
					Ratio.MergeFrom(other.Ratio);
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
					case 9u:
						Value = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 18u:
						if (ratio_ == null)
						{
							Ratio = new Types.Rational32();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)Ratio);
						break;
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, VideoPreStreamCalculatorOptions> Ext = new Extension<CalculatorOptions, VideoPreStreamCalculatorOptions>(151386123, FieldCodec.ForMessage<VideoPreStreamCalculatorOptions>(1211088986u, Parser));
	}

	private static readonly MessageParser<VideoPreStreamCalculatorOptions> _parser = new MessageParser<VideoPreStreamCalculatorOptions>((Func<VideoPreStreamCalculatorOptions>)(() => new VideoPreStreamCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int FpsFieldNumber = 1;

	private Types.Fps fps_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<VideoPreStreamCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => VideoPreStreamCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Fps Fps
	{
		get
		{
			return fps_;
		}
		set
		{
			fps_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VideoPreStreamCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VideoPreStreamCalculatorOptions(VideoPreStreamCalculatorOptions other)
		: this()
	{
		fps_ = ((other.fps_ != null) ? other.fps_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VideoPreStreamCalculatorOptions Clone()
	{
		return new VideoPreStreamCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VideoPreStreamCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VideoPreStreamCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Fps, other.Fps))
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
		if (fps_ != null)
		{
			num ^= Fps.GetHashCode();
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
		if (fps_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Fps);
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
		if (fps_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Fps);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VideoPreStreamCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.fps_ != null)
		{
			if (fps_ == null)
			{
				Fps = new Types.Fps();
			}
			Fps.MergeFrom(other.Fps);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (fps_ == null)
			{
				Fps = new Types.Fps();
			}
			((ParseContext)(ref input)).ReadMessage((IMessage)(object)Fps);
		}
	}
}
