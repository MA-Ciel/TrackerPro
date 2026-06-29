using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LandmarksSmoothingCalculatorOptions : IMessage<LandmarksSmoothingCalculatorOptions>, IMessage, IEquatable<LandmarksSmoothingCalculatorOptions>, IDeepCloneable<LandmarksSmoothingCalculatorOptions>, IBufferMessage
{
	public enum FilterOptionsOneofCase
	{
		None,
		NoFilter,
		VelocityFilter,
		OneEuroFilter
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
			public static MessageDescriptor Descriptor => LandmarksSmoothingCalculatorOptions.Descriptor.NestedTypes[0];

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

		public sealed class VelocityFilter : IMessage<VelocityFilter>, IMessage, IEquatable<VelocityFilter>, IDeepCloneable<VelocityFilter>, IBufferMessage
		{
			private static readonly MessageParser<VelocityFilter> _parser = new MessageParser<VelocityFilter>((Func<VelocityFilter>)(() => new VelocityFilter()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int WindowSizeFieldNumber = 1;

			private static readonly int WindowSizeDefaultValue = 5;

			private int windowSize_;

			public const int VelocityScaleFieldNumber = 2;

			private static readonly float VelocityScaleDefaultValue = 10f;

			private float velocityScale_;

			public const int MinAllowedObjectScaleFieldNumber = 3;

			private static readonly float MinAllowedObjectScaleDefaultValue = 1E-06f;

			private float minAllowedObjectScale_;

			public const int DisableValueScalingFieldNumber = 4;

			private static readonly bool DisableValueScalingDefaultValue = false;

			private bool disableValueScaling_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<VelocityFilter> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => LandmarksSmoothingCalculatorOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int WindowSize
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return windowSize_;
					}
					return WindowSizeDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					windowSize_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasWindowSize => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float VelocityScale
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return velocityScale_;
					}
					return VelocityScaleDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					velocityScale_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasVelocityScale => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinAllowedObjectScale
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return minAllowedObjectScale_;
					}
					return MinAllowedObjectScaleDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					minAllowedObjectScale_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinAllowedObjectScale => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool DisableValueScaling
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return disableValueScaling_;
					}
					return DisableValueScalingDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					disableValueScaling_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDisableValueScaling => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VelocityFilter()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VelocityFilter(VelocityFilter other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				windowSize_ = other.windowSize_;
				velocityScale_ = other.velocityScale_;
				minAllowedObjectScale_ = other.minAllowedObjectScale_;
				disableValueScaling_ = other.disableValueScaling_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VelocityFilter Clone()
			{
				return new VelocityFilter(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearWindowSize()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearVelocityScale()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinAllowedObjectScale()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDisableValueScaling()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as VelocityFilter);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(VelocityFilter other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (WindowSize != other.WindowSize)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VelocityScale, other.VelocityScale))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinAllowedObjectScale, other.MinAllowedObjectScale))
				{
					return false;
				}
				if (DisableValueScaling != other.DisableValueScaling)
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
				if (HasWindowSize)
				{
					num ^= WindowSize.GetHashCode();
				}
				if (HasVelocityScale)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VelocityScale);
				}
				if (HasMinAllowedObjectScale)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinAllowedObjectScale);
				}
				if (HasDisableValueScaling)
				{
					num ^= DisableValueScaling.GetHashCode();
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
				if (HasWindowSize)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(WindowSize);
				}
				if (HasVelocityScale)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(VelocityScale);
				}
				if (HasMinAllowedObjectScale)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(MinAllowedObjectScale);
				}
				if (HasDisableValueScaling)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteBool(DisableValueScaling);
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
				if (HasWindowSize)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(WindowSize);
				}
				if (HasVelocityScale)
				{
					num += 5;
				}
				if (HasMinAllowedObjectScale)
				{
					num += 5;
				}
				if (HasDisableValueScaling)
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
			public void MergeFrom(VelocityFilter other)
			{
				if (other != null)
				{
					if (other.HasWindowSize)
					{
						WindowSize = other.WindowSize;
					}
					if (other.HasVelocityScale)
					{
						VelocityScale = other.VelocityScale;
					}
					if (other.HasMinAllowedObjectScale)
					{
						MinAllowedObjectScale = other.MinAllowedObjectScale;
					}
					if (other.HasDisableValueScaling)
					{
						DisableValueScaling = other.DisableValueScaling;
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
						WindowSize = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 21u:
						VelocityScale = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						MinAllowedObjectScale = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 32u:
						DisableValueScaling = ((ParseContext)(ref input)).ReadBool();
						break;
					}
				}
			}
		}

		public sealed class OneEuroFilter : IMessage<OneEuroFilter>, IMessage, IEquatable<OneEuroFilter>, IDeepCloneable<OneEuroFilter>, IBufferMessage
		{
			private static readonly MessageParser<OneEuroFilter> _parser = new MessageParser<OneEuroFilter>((Func<OneEuroFilter>)(() => new OneEuroFilter()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int FrequencyFieldNumber = 1;

			private static readonly float FrequencyDefaultValue = 30f;

			private float frequency_;

			public const int MinCutoffFieldNumber = 2;

			private static readonly float MinCutoffDefaultValue = 1f;

			private float minCutoff_;

			public const int BetaFieldNumber = 3;

			private static readonly float BetaDefaultValue = 0f;

			private float beta_;

			public const int DerivateCutoffFieldNumber = 4;

			private static readonly float DerivateCutoffDefaultValue = 1f;

			private float derivateCutoff_;

			public const int MinAllowedObjectScaleFieldNumber = 5;

			private static readonly float MinAllowedObjectScaleDefaultValue = 1E-06f;

			private float minAllowedObjectScale_;

			public const int DisableValueScalingFieldNumber = 6;

			private static readonly bool DisableValueScalingDefaultValue = false;

			private bool disableValueScaling_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OneEuroFilter> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => LandmarksSmoothingCalculatorOptions.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Frequency
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return frequency_;
					}
					return FrequencyDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					frequency_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFrequency => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinCutoff
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return minCutoff_;
					}
					return MinCutoffDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					minCutoff_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinCutoff => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Beta
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return beta_;
					}
					return BetaDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					beta_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBeta => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float DerivateCutoff
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return derivateCutoff_;
					}
					return DerivateCutoffDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					derivateCutoff_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDerivateCutoff => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinAllowedObjectScale
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return minAllowedObjectScale_;
					}
					return MinAllowedObjectScaleDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					minAllowedObjectScale_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinAllowedObjectScale => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool DisableValueScaling
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return disableValueScaling_;
					}
					return DisableValueScalingDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					disableValueScaling_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDisableValueScaling => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OneEuroFilter()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OneEuroFilter(OneEuroFilter other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				frequency_ = other.frequency_;
				minCutoff_ = other.minCutoff_;
				beta_ = other.beta_;
				derivateCutoff_ = other.derivateCutoff_;
				minAllowedObjectScale_ = other.minAllowedObjectScale_;
				disableValueScaling_ = other.disableValueScaling_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OneEuroFilter Clone()
			{
				return new OneEuroFilter(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFrequency()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinCutoff()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBeta()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDerivateCutoff()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinAllowedObjectScale()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDisableValueScaling()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as OneEuroFilter);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(OneEuroFilter other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Frequency, other.Frequency))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinCutoff, other.MinCutoff))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Beta, other.Beta))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DerivateCutoff, other.DerivateCutoff))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinAllowedObjectScale, other.MinAllowedObjectScale))
				{
					return false;
				}
				if (DisableValueScaling != other.DisableValueScaling)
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
				if (HasFrequency)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Frequency);
				}
				if (HasMinCutoff)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinCutoff);
				}
				if (HasBeta)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Beta);
				}
				if (HasDerivateCutoff)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DerivateCutoff);
				}
				if (HasMinAllowedObjectScale)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinAllowedObjectScale);
				}
				if (HasDisableValueScaling)
				{
					num ^= DisableValueScaling.GetHashCode();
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
				if (HasFrequency)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(Frequency);
				}
				if (HasMinCutoff)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(MinCutoff);
				}
				if (HasBeta)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(Beta);
				}
				if (HasDerivateCutoff)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(DerivateCutoff);
				}
				if (HasMinAllowedObjectScale)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(MinAllowedObjectScale);
				}
				if (HasDisableValueScaling)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)48);
					((WriteContext)(ref output)).WriteBool(DisableValueScaling);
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
				if (HasFrequency)
				{
					num += 5;
				}
				if (HasMinCutoff)
				{
					num += 5;
				}
				if (HasBeta)
				{
					num += 5;
				}
				if (HasDerivateCutoff)
				{
					num += 5;
				}
				if (HasMinAllowedObjectScale)
				{
					num += 5;
				}
				if (HasDisableValueScaling)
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
			public void MergeFrom(OneEuroFilter other)
			{
				if (other != null)
				{
					if (other.HasFrequency)
					{
						Frequency = other.Frequency;
					}
					if (other.HasMinCutoff)
					{
						MinCutoff = other.MinCutoff;
					}
					if (other.HasBeta)
					{
						Beta = other.Beta;
					}
					if (other.HasDerivateCutoff)
					{
						DerivateCutoff = other.DerivateCutoff;
					}
					if (other.HasMinAllowedObjectScale)
					{
						MinAllowedObjectScale = other.MinAllowedObjectScale;
					}
					if (other.HasDisableValueScaling)
					{
						DisableValueScaling = other.DisableValueScaling;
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
						Frequency = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						MinCutoff = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						Beta = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						DerivateCutoff = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						MinAllowedObjectScale = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 48u:
						DisableValueScaling = ((ParseContext)(ref input)).ReadBool();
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
		public static readonly Extension<CalculatorOptions, LandmarksSmoothingCalculatorOptions> Ext = new Extension<CalculatorOptions, LandmarksSmoothingCalculatorOptions>(325671429, FieldCodec.ForMessage<LandmarksSmoothingCalculatorOptions>(2605371434u, Parser));
	}

	private static readonly MessageParser<LandmarksSmoothingCalculatorOptions> _parser = new MessageParser<LandmarksSmoothingCalculatorOptions>((Func<LandmarksSmoothingCalculatorOptions>)(() => new LandmarksSmoothingCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int NoFilterFieldNumber = 1;

	public const int VelocityFilterFieldNumber = 2;

	public const int OneEuroFilterFieldNumber = 3;

	private object filterOptions_;

	private FilterOptionsOneofCase filterOptionsCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LandmarksSmoothingCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LandmarksSmoothingCalculatorReflection.Descriptor.MessageTypes[0];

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
	public Types.VelocityFilter VelocityFilter
	{
		get
		{
			if (filterOptionsCase_ != FilterOptionsOneofCase.VelocityFilter)
			{
				return null;
			}
			return (Types.VelocityFilter)filterOptions_;
		}
		set
		{
			filterOptions_ = value;
			filterOptionsCase_ = ((value != null) ? FilterOptionsOneofCase.VelocityFilter : FilterOptionsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.OneEuroFilter OneEuroFilter
	{
		get
		{
			if (filterOptionsCase_ != FilterOptionsOneofCase.OneEuroFilter)
			{
				return null;
			}
			return (Types.OneEuroFilter)filterOptions_;
		}
		set
		{
			filterOptions_ = value;
			filterOptionsCase_ = ((value != null) ? FilterOptionsOneofCase.OneEuroFilter : FilterOptionsOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FilterOptionsOneofCase FilterOptionsCase => filterOptionsCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksSmoothingCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksSmoothingCalculatorOptions(LandmarksSmoothingCalculatorOptions other)
		: this()
	{
		switch (other.FilterOptionsCase)
		{
		case FilterOptionsOneofCase.NoFilter:
			NoFilter = other.NoFilter.Clone();
			break;
		case FilterOptionsOneofCase.VelocityFilter:
			VelocityFilter = other.VelocityFilter.Clone();
			break;
		case FilterOptionsOneofCase.OneEuroFilter:
			OneEuroFilter = other.OneEuroFilter.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LandmarksSmoothingCalculatorOptions Clone()
	{
		return new LandmarksSmoothingCalculatorOptions(this);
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
		return Equals(other as LandmarksSmoothingCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LandmarksSmoothingCalculatorOptions other)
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
		if (!object.Equals(VelocityFilter, other.VelocityFilter))
		{
			return false;
		}
		if (!object.Equals(OneEuroFilter, other.OneEuroFilter))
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
		if (filterOptionsCase_ == FilterOptionsOneofCase.VelocityFilter)
		{
			num ^= VelocityFilter.GetHashCode();
		}
		if (filterOptionsCase_ == FilterOptionsOneofCase.OneEuroFilter)
		{
			num ^= OneEuroFilter.GetHashCode();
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
		if (filterOptionsCase_ == FilterOptionsOneofCase.VelocityFilter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)VelocityFilter);
		}
		if (filterOptionsCase_ == FilterOptionsOneofCase.OneEuroFilter)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)OneEuroFilter);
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
		if (filterOptionsCase_ == FilterOptionsOneofCase.VelocityFilter)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VelocityFilter);
		}
		if (filterOptionsCase_ == FilterOptionsOneofCase.OneEuroFilter)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OneEuroFilter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LandmarksSmoothingCalculatorOptions other)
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
		case FilterOptionsOneofCase.VelocityFilter:
			if (VelocityFilter == null)
			{
				VelocityFilter = new Types.VelocityFilter();
			}
			VelocityFilter.MergeFrom(other.VelocityFilter);
			break;
		case FilterOptionsOneofCase.OneEuroFilter:
			if (OneEuroFilter == null)
			{
				OneEuroFilter = new Types.OneEuroFilter();
			}
			OneEuroFilter.MergeFrom(other.OneEuroFilter);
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
				Types.VelocityFilter velocityFilter = new Types.VelocityFilter();
				if (filterOptionsCase_ == FilterOptionsOneofCase.VelocityFilter)
				{
					velocityFilter.MergeFrom(VelocityFilter);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)velocityFilter);
				VelocityFilter = velocityFilter;
				break;
			}
			case 26u:
			{
				Types.OneEuroFilter oneEuroFilter = new Types.OneEuroFilter();
				if (filterOptionsCase_ == FilterOptionsOneofCase.OneEuroFilter)
				{
					oneEuroFilter.MergeFrom(OneEuroFilter);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)oneEuroFilter);
				OneEuroFilter = oneEuroFilter;
				break;
			}
			}
		}
	}
}
