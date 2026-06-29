using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RationalFactorResampleCalculatorOptions : IMessage<RationalFactorResampleCalculatorOptions>, IMessage, IEquatable<RationalFactorResampleCalculatorOptions>, IDeepCloneable<RationalFactorResampleCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class ResamplerRationalFactorOptions : IMessage<ResamplerRationalFactorOptions>, IMessage, IEquatable<ResamplerRationalFactorOptions>, IDeepCloneable<ResamplerRationalFactorOptions>, IBufferMessage
		{
			private static readonly MessageParser<ResamplerRationalFactorOptions> _parser = new MessageParser<ResamplerRationalFactorOptions>((Func<ResamplerRationalFactorOptions>)(() => new ResamplerRationalFactorOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int RadiusFieldNumber = 1;

			private static readonly double RadiusDefaultValue = 0.0;

			private double radius_;

			public const int CutoffFieldNumber = 2;

			private static readonly double CutoffDefaultValue = 0.0;

			private double cutoff_;

			public const int KaiserBetaFieldNumber = 3;

			private static readonly double KaiserBetaDefaultValue = 6.0;

			private double kaiserBeta_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ResamplerRationalFactorOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RationalFactorResampleCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Radius
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return radius_;
					}
					return RadiusDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					radius_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRadius => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Cutoff
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return cutoff_;
					}
					return CutoffDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					cutoff_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCutoff => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double KaiserBeta
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return kaiserBeta_;
					}
					return KaiserBetaDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					kaiserBeta_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasKaiserBeta => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ResamplerRationalFactorOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ResamplerRationalFactorOptions(ResamplerRationalFactorOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				radius_ = other.radius_;
				cutoff_ = other.cutoff_;
				kaiserBeta_ = other.kaiserBeta_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ResamplerRationalFactorOptions Clone()
			{
				return new ResamplerRationalFactorOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRadius()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCutoff()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearKaiserBeta()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as ResamplerRationalFactorOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ResamplerRationalFactorOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Radius, other.Radius))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Cutoff, other.Cutoff))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(KaiserBeta, other.KaiserBeta))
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
				if (HasRadius)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Radius);
				}
				if (HasCutoff)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Cutoff);
				}
				if (HasKaiserBeta)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(KaiserBeta);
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
				if (HasRadius)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)9);
					((WriteContext)(ref output)).WriteDouble(Radius);
				}
				if (HasCutoff)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)17);
					((WriteContext)(ref output)).WriteDouble(Cutoff);
				}
				if (HasKaiserBeta)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)25);
					((WriteContext)(ref output)).WriteDouble(KaiserBeta);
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
				if (HasRadius)
				{
					num += 9;
				}
				if (HasCutoff)
				{
					num += 9;
				}
				if (HasKaiserBeta)
				{
					num += 9;
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ResamplerRationalFactorOptions other)
			{
				if (other != null)
				{
					if (other.HasRadius)
					{
						Radius = other.Radius;
					}
					if (other.HasCutoff)
					{
						Cutoff = other.Cutoff;
					}
					if (other.HasKaiserBeta)
					{
						KaiserBeta = other.KaiserBeta;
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
					case 9u:
						Radius = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 17u:
						Cutoff = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 25u:
						KaiserBeta = ((ParseContext)(ref input)).ReadDouble();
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
		public static readonly Extension<CalculatorOptions, RationalFactorResampleCalculatorOptions> Ext = new Extension<CalculatorOptions, RationalFactorResampleCalculatorOptions>(259760074, FieldCodec.ForMessage<RationalFactorResampleCalculatorOptions>(2078080594u, Parser));
	}

	private static readonly MessageParser<RationalFactorResampleCalculatorOptions> _parser = new MessageParser<RationalFactorResampleCalculatorOptions>((Func<RationalFactorResampleCalculatorOptions>)(() => new RationalFactorResampleCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TargetSampleRateFieldNumber = 1;

	private static readonly double TargetSampleRateDefaultValue = 0.0;

	private double targetSampleRate_;

	public const int ResamplerRationalFactorOptionsFieldNumber = 2;

	private Types.ResamplerRationalFactorOptions resamplerRationalFactorOptions_;

	public const int CheckInconsistentTimestampsFieldNumber = 3;

	private static readonly bool CheckInconsistentTimestampsDefaultValue = true;

	private bool checkInconsistentTimestamps_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RationalFactorResampleCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RationalFactorResampleCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double TargetSampleRate
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return targetSampleRate_;
			}
			return TargetSampleRateDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			targetSampleRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTargetSampleRate => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ResamplerRationalFactorOptions ResamplerRationalFactorOptions
	{
		get
		{
			return resamplerRationalFactorOptions_;
		}
		set
		{
			resamplerRationalFactorOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CheckInconsistentTimestamps
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return checkInconsistentTimestamps_;
			}
			return CheckInconsistentTimestampsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			checkInconsistentTimestamps_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCheckInconsistentTimestamps => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RationalFactorResampleCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RationalFactorResampleCalculatorOptions(RationalFactorResampleCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		targetSampleRate_ = other.targetSampleRate_;
		resamplerRationalFactorOptions_ = ((other.resamplerRationalFactorOptions_ != null) ? other.resamplerRationalFactorOptions_.Clone() : null);
		checkInconsistentTimestamps_ = other.checkInconsistentTimestamps_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RationalFactorResampleCalculatorOptions Clone()
	{
		return new RationalFactorResampleCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTargetSampleRate()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCheckInconsistentTimestamps()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RationalFactorResampleCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RationalFactorResampleCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(TargetSampleRate, other.TargetSampleRate))
		{
			return false;
		}
		if (!object.Equals(ResamplerRationalFactorOptions, other.ResamplerRationalFactorOptions))
		{
			return false;
		}
		if (CheckInconsistentTimestamps != other.CheckInconsistentTimestamps)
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
		if (HasTargetSampleRate)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(TargetSampleRate);
		}
		if (resamplerRationalFactorOptions_ != null)
		{
			num ^= ResamplerRationalFactorOptions.GetHashCode();
		}
		if (HasCheckInconsistentTimestamps)
		{
			num ^= CheckInconsistentTimestamps.GetHashCode();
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
		if (HasTargetSampleRate)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)9);
			((WriteContext)(ref output)).WriteDouble(TargetSampleRate);
		}
		if (resamplerRationalFactorOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ResamplerRationalFactorOptions);
		}
		if (HasCheckInconsistentTimestamps)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(CheckInconsistentTimestamps);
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
		if (HasTargetSampleRate)
		{
			num += 9;
		}
		if (resamplerRationalFactorOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ResamplerRationalFactorOptions);
		}
		if (HasCheckInconsistentTimestamps)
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
	public void MergeFrom(RationalFactorResampleCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasTargetSampleRate)
		{
			TargetSampleRate = other.TargetSampleRate;
		}
		if (other.resamplerRationalFactorOptions_ != null)
		{
			if (resamplerRationalFactorOptions_ == null)
			{
				ResamplerRationalFactorOptions = new Types.ResamplerRationalFactorOptions();
			}
			ResamplerRationalFactorOptions.MergeFrom(other.ResamplerRationalFactorOptions);
		}
		if (other.HasCheckInconsistentTimestamps)
		{
			CheckInconsistentTimestamps = other.CheckInconsistentTimestamps;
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
				TargetSampleRate = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 18u:
				if (resamplerRationalFactorOptions_ == null)
				{
					ResamplerRationalFactorOptions = new Types.ResamplerRationalFactorOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ResamplerRationalFactorOptions);
				break;
			case 24u:
				CheckInconsistentTimestamps = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
