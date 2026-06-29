using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RoiTrackingCalculatorOptions : IMessage<RoiTrackingCalculatorOptions>, IMessage, IEquatable<RoiTrackingCalculatorOptions>, IDeepCloneable<RoiTrackingCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class IouRequirements : IMessage<IouRequirements>, IMessage, IEquatable<IouRequirements>, IDeepCloneable<IouRequirements>, IBufferMessage
		{
			private static readonly MessageParser<IouRequirements> _parser = new MessageParser<IouRequirements>((Func<IouRequirements>)(() => new IouRequirements()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int MinIouFieldNumber = 1;

			private static readonly float MinIouDefaultValue = 0.5f;

			private float minIou_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IouRequirements> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RoiTrackingCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinIou
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return minIou_;
					}
					return MinIouDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					minIou_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinIou => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IouRequirements()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IouRequirements(IouRequirements other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				minIou_ = other.minIou_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IouRequirements Clone()
			{
				return new IouRequirements(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinIou()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as IouRequirements);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IouRequirements other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinIou, other.MinIou))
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
				if (HasMinIou)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinIou);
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
				if (HasMinIou)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(MinIou);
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
				if (HasMinIou)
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
			public void MergeFrom(IouRequirements other)
			{
				if (other != null)
				{
					if (other.HasMinIou)
					{
						MinIou = other.MinIou;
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
						MinIou = ((ParseContext)(ref input)).ReadFloat();
					}
				}
			}
		}

		public sealed class RectRequirements : IMessage<RectRequirements>, IMessage, IEquatable<RectRequirements>, IDeepCloneable<RectRequirements>, IBufferMessage
		{
			private static readonly MessageParser<RectRequirements> _parser = new MessageParser<RectRequirements>((Func<RectRequirements>)(() => new RectRequirements()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int RotationDegreesFieldNumber = 1;

			private static readonly float RotationDegreesDefaultValue = 10f;

			private float rotationDegrees_;

			public const int TranslationFieldNumber = 2;

			private static readonly float TranslationDefaultValue = 0.1f;

			private float translation_;

			public const int ScaleFieldNumber = 3;

			private static readonly float ScaleDefaultValue = 0.1f;

			private float scale_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<RectRequirements> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RoiTrackingCalculatorOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float RotationDegrees
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return rotationDegrees_;
					}
					return RotationDegreesDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					rotationDegrees_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRotationDegrees => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Translation
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return translation_;
					}
					return TranslationDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					translation_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTranslation => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Scale
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return scale_;
					}
					return ScaleDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					scale_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasScale => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RectRequirements()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RectRequirements(RectRequirements other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				rotationDegrees_ = other.rotationDegrees_;
				translation_ = other.translation_;
				scale_ = other.scale_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RectRequirements Clone()
			{
				return new RectRequirements(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRotationDegrees()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTranslation()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearScale()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as RectRequirements);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(RectRequirements other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RotationDegrees, other.RotationDegrees))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Translation, other.Translation))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Scale, other.Scale))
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
				if (HasRotationDegrees)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RotationDegrees);
				}
				if (HasTranslation)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Translation);
				}
				if (HasScale)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Scale);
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
				if (HasRotationDegrees)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(RotationDegrees);
				}
				if (HasTranslation)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(Translation);
				}
				if (HasScale)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(Scale);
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
				if (HasRotationDegrees)
				{
					num += 5;
				}
				if (HasTranslation)
				{
					num += 5;
				}
				if (HasScale)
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
			public void MergeFrom(RectRequirements other)
			{
				if (other != null)
				{
					if (other.HasRotationDegrees)
					{
						RotationDegrees = other.RotationDegrees;
					}
					if (other.HasTranslation)
					{
						Translation = other.Translation;
					}
					if (other.HasScale)
					{
						Scale = other.Scale;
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
						RotationDegrees = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						Translation = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						Scale = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class LandmarksRequirements : IMessage<LandmarksRequirements>, IMessage, IEquatable<LandmarksRequirements>, IDeepCloneable<LandmarksRequirements>, IBufferMessage
		{
			private static readonly MessageParser<LandmarksRequirements> _parser = new MessageParser<LandmarksRequirements>((Func<LandmarksRequirements>)(() => new LandmarksRequirements()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int RecropRectMarginFieldNumber = 1;

			private static readonly float RecropRectMarginDefaultValue = 0f;

			private float recropRectMargin_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LandmarksRequirements> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RoiTrackingCalculatorOptions.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float RecropRectMargin
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return recropRectMargin_;
					}
					return RecropRectMarginDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					recropRectMargin_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRecropRectMargin => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LandmarksRequirements()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LandmarksRequirements(LandmarksRequirements other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				recropRectMargin_ = other.recropRectMargin_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LandmarksRequirements Clone()
			{
				return new LandmarksRequirements(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRecropRectMargin()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as LandmarksRequirements);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LandmarksRequirements other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RecropRectMargin, other.RecropRectMargin))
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
				if (HasRecropRectMargin)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RecropRectMargin);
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
				if (HasRecropRectMargin)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(RecropRectMargin);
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
				if (HasRecropRectMargin)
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
			public void MergeFrom(LandmarksRequirements other)
			{
				if (other != null)
				{
					if (other.HasRecropRectMargin)
					{
						RecropRectMargin = other.RecropRectMargin;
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
						RecropRectMargin = ((ParseContext)(ref input)).ReadFloat();
					}
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, RoiTrackingCalculatorOptions> Ext = new Extension<CalculatorOptions, RoiTrackingCalculatorOptions>(329994630, FieldCodec.ForMessage<RoiTrackingCalculatorOptions>(2639957042u, Parser));
	}

	private static readonly MessageParser<RoiTrackingCalculatorOptions> _parser = new MessageParser<RoiTrackingCalculatorOptions>((Func<RoiTrackingCalculatorOptions>)(() => new RoiTrackingCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	public const int IouRequirementsFieldNumber = 1;

	private Types.IouRequirements iouRequirements_;

	public const int RectRequirementsFieldNumber = 2;

	private Types.RectRequirements rectRequirements_;

	public const int LandmarksRequirementsFieldNumber = 3;

	private Types.LandmarksRequirements landmarksRequirements_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoiTrackingCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RoiTrackingCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.IouRequirements IouRequirements
	{
		get
		{
			return iouRequirements_;
		}
		set
		{
			iouRequirements_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.RectRequirements RectRequirements
	{
		get
		{
			return rectRequirements_;
		}
		set
		{
			rectRequirements_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.LandmarksRequirements LandmarksRequirements
	{
		get
		{
			return landmarksRequirements_;
		}
		set
		{
			landmarksRequirements_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoiTrackingCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoiTrackingCalculatorOptions(RoiTrackingCalculatorOptions other)
		: this()
	{
		iouRequirements_ = ((other.iouRequirements_ != null) ? other.iouRequirements_.Clone() : null);
		rectRequirements_ = ((other.rectRequirements_ != null) ? other.rectRequirements_.Clone() : null);
		landmarksRequirements_ = ((other.landmarksRequirements_ != null) ? other.landmarksRequirements_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoiTrackingCalculatorOptions Clone()
	{
		return new RoiTrackingCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoiTrackingCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoiTrackingCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(IouRequirements, other.IouRequirements))
		{
			return false;
		}
		if (!object.Equals(RectRequirements, other.RectRequirements))
		{
			return false;
		}
		if (!object.Equals(LandmarksRequirements, other.LandmarksRequirements))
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
		if (iouRequirements_ != null)
		{
			num ^= IouRequirements.GetHashCode();
		}
		if (rectRequirements_ != null)
		{
			num ^= RectRequirements.GetHashCode();
		}
		if (landmarksRequirements_ != null)
		{
			num ^= LandmarksRequirements.GetHashCode();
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
		if (iouRequirements_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)IouRequirements);
		}
		if (rectRequirements_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)RectRequirements);
		}
		if (landmarksRequirements_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)LandmarksRequirements);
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
		if (iouRequirements_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IouRequirements);
		}
		if (rectRequirements_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RectRequirements);
		}
		if (landmarksRequirements_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LandmarksRequirements);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoiTrackingCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.iouRequirements_ != null)
		{
			if (iouRequirements_ == null)
			{
				IouRequirements = new Types.IouRequirements();
			}
			IouRequirements.MergeFrom(other.IouRequirements);
		}
		if (other.rectRequirements_ != null)
		{
			if (rectRequirements_ == null)
			{
				RectRequirements = new Types.RectRequirements();
			}
			RectRequirements.MergeFrom(other.RectRequirements);
		}
		if (other.landmarksRequirements_ != null)
		{
			if (landmarksRequirements_ == null)
			{
				LandmarksRequirements = new Types.LandmarksRequirements();
			}
			LandmarksRequirements.MergeFrom(other.LandmarksRequirements);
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
				if (iouRequirements_ == null)
				{
					IouRequirements = new Types.IouRequirements();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)IouRequirements);
				break;
			case 18u:
				if (rectRequirements_ == null)
				{
					RectRequirements = new Types.RectRequirements();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)RectRequirements);
				break;
			case 26u:
				if (landmarksRequirements_ == null)
				{
					LandmarksRequirements = new Types.LandmarksRequirements();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)LandmarksRequirements);
				break;
			}
		}
	}
}
