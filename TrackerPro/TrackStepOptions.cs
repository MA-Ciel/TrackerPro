using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackStepOptions : IMessage<TrackStepOptions>, IMessage, IEquatable<TrackStepOptions>, IDeepCloneable<TrackStepOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum TrackingDegrees
		{
			[OriginalName("TRACKING_DEGREE_TRANSLATION")]
			TrackingDegreeTranslation,
			[OriginalName("TRACKING_DEGREE_CAMERA_SCALE")]
			TrackingDegreeCameraScale,
			[OriginalName("TRACKING_DEGREE_CAMERA_ROTATION")]
			TrackingDegreeCameraRotation,
			[OriginalName("TRACKING_DEGREE_CAMERA_ROTATION_SCALE")]
			TrackingDegreeCameraRotationScale,
			[OriginalName("TRACKING_DEGREE_CAMERA_PERSPECTIVE")]
			TrackingDegreeCameraPerspective,
			[OriginalName("TRACKING_DEGREE_OBJECT_SCALE")]
			TrackingDegreeObjectScale,
			[OriginalName("TRACKING_DEGREE_OBJECT_ROTATION")]
			TrackingDegreeObjectRotation,
			[OriginalName("TRACKING_DEGREE_OBJECT_ROTATION_SCALE")]
			TrackingDegreeObjectRotationScale,
			[OriginalName("TRACKING_DEGREE_OBJECT_PERSPECTIVE")]
			TrackingDegreeObjectPerspective
		}

		public sealed class IrlsInitialization : IMessage<IrlsInitialization>, IMessage, IEquatable<IrlsInitialization>, IDeepCloneable<IrlsInitialization>, IBufferMessage
		{
			private static readonly MessageParser<IrlsInitialization> _parser = new MessageParser<IrlsInitialization>((Func<IrlsInitialization>)(() => new IrlsInitialization()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ActivatedFieldNumber = 1;

			private static readonly bool ActivatedDefaultValue = false;

			private bool activated_;

			public const int RoundsFieldNumber = 2;

			private static readonly int RoundsDefaultValue = 50;

			private int rounds_;

			public const int CutoffFieldNumber = 3;

			private static readonly float CutoffDefaultValue = 0.005f;

			private float cutoff_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IrlsInitialization> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TrackStepOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Activated
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return activated_;
					}
					return ActivatedDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					activated_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasActivated => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Rounds
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return rounds_;
					}
					return RoundsDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					rounds_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRounds => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Cutoff
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return cutoff_;
					}
					return CutoffDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					cutoff_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCutoff => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsInitialization()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsInitialization(IrlsInitialization other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				activated_ = other.activated_;
				rounds_ = other.rounds_;
				cutoff_ = other.cutoff_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IrlsInitialization Clone()
			{
				return new IrlsInitialization(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearActivated()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRounds()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCutoff()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as IrlsInitialization);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IrlsInitialization other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Activated != other.Activated)
				{
					return false;
				}
				if (Rounds != other.Rounds)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Cutoff, other.Cutoff))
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
				if (HasActivated)
				{
					num ^= Activated.GetHashCode();
				}
				if (HasRounds)
				{
					num ^= Rounds.GetHashCode();
				}
				if (HasCutoff)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Cutoff);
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
				if (HasActivated)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteBool(Activated);
				}
				if (HasRounds)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(Rounds);
				}
				if (HasCutoff)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(Cutoff);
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
				if (HasActivated)
				{
					num += 2;
				}
				if (HasRounds)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Rounds);
				}
				if (HasCutoff)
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
			public void MergeFrom(IrlsInitialization other)
			{
				if (other != null)
				{
					if (other.HasActivated)
					{
						Activated = other.Activated;
					}
					if (other.HasRounds)
					{
						Rounds = other.Rounds;
					}
					if (other.HasCutoff)
					{
						Cutoff = other.Cutoff;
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
						Activated = ((ParseContext)(ref input)).ReadBool();
						break;
					case 16u:
						Rounds = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 29u:
						Cutoff = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class CancelTrackingWithOcclusionOptions : IMessage<CancelTrackingWithOcclusionOptions>, IMessage, IEquatable<CancelTrackingWithOcclusionOptions>, IDeepCloneable<CancelTrackingWithOcclusionOptions>, IBufferMessage
		{
			private static readonly MessageParser<CancelTrackingWithOcclusionOptions> _parser = new MessageParser<CancelTrackingWithOcclusionOptions>((Func<CancelTrackingWithOcclusionOptions>)(() => new CancelTrackingWithOcclusionOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ActivatedFieldNumber = 1;

			private static readonly bool ActivatedDefaultValue = false;

			private bool activated_;

			public const int MinMotionContinuityFieldNumber = 2;

			private static readonly float MinMotionContinuityDefaultValue = 0.4f;

			private float minMotionContinuity_;

			public const int MinInlierRatioFieldNumber = 3;

			private static readonly float MinInlierRatioDefaultValue = 0.1f;

			private float minInlierRatio_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CancelTrackingWithOcclusionOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TrackStepOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Activated
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return activated_;
					}
					return ActivatedDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					activated_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasActivated => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinMotionContinuity
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return minMotionContinuity_;
					}
					return MinMotionContinuityDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					minMotionContinuity_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinMotionContinuity => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MinInlierRatio
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return minInlierRatio_;
					}
					return MinInlierRatioDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					minInlierRatio_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinInlierRatio => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CancelTrackingWithOcclusionOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CancelTrackingWithOcclusionOptions(CancelTrackingWithOcclusionOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				activated_ = other.activated_;
				minMotionContinuity_ = other.minMotionContinuity_;
				minInlierRatio_ = other.minInlierRatio_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CancelTrackingWithOcclusionOptions Clone()
			{
				return new CancelTrackingWithOcclusionOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearActivated()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinMotionContinuity()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinInlierRatio()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as CancelTrackingWithOcclusionOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CancelTrackingWithOcclusionOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Activated != other.Activated)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinMotionContinuity, other.MinMotionContinuity))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinInlierRatio, other.MinInlierRatio))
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
				if (HasActivated)
				{
					num ^= Activated.GetHashCode();
				}
				if (HasMinMotionContinuity)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinMotionContinuity);
				}
				if (HasMinInlierRatio)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinInlierRatio);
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
				if (HasActivated)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteBool(Activated);
				}
				if (HasMinMotionContinuity)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(MinMotionContinuity);
				}
				if (HasMinInlierRatio)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(MinInlierRatio);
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
				if (HasActivated)
				{
					num += 2;
				}
				if (HasMinMotionContinuity)
				{
					num += 5;
				}
				if (HasMinInlierRatio)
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
			public void MergeFrom(CancelTrackingWithOcclusionOptions other)
			{
				if (other != null)
				{
					if (other.HasActivated)
					{
						Activated = other.Activated;
					}
					if (other.HasMinMotionContinuity)
					{
						MinMotionContinuity = other.MinMotionContinuity;
					}
					if (other.HasMinInlierRatio)
					{
						MinInlierRatio = other.MinInlierRatio;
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
						Activated = ((ParseContext)(ref input)).ReadBool();
						break;
					case 21u:
						MinMotionContinuity = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						MinInlierRatio = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class CameraIntrinsics : IMessage<CameraIntrinsics>, IMessage, IEquatable<CameraIntrinsics>, IDeepCloneable<CameraIntrinsics>, IBufferMessage
		{
			private static readonly MessageParser<CameraIntrinsics> _parser = new MessageParser<CameraIntrinsics>((Func<CameraIntrinsics>)(() => new CameraIntrinsics()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int FxFieldNumber = 1;

			private static readonly float FxDefaultValue = 0f;

			private float fx_;

			public const int FyFieldNumber = 2;

			private static readonly float FyDefaultValue = 0f;

			private float fy_;

			public const int CxFieldNumber = 3;

			private static readonly float CxDefaultValue = 0f;

			private float cx_;

			public const int CyFieldNumber = 4;

			private static readonly float CyDefaultValue = 0f;

			private float cy_;

			public const int K0FieldNumber = 5;

			private static readonly float K0DefaultValue = 0f;

			private float k0_;

			public const int K1FieldNumber = 6;

			private static readonly float K1DefaultValue = 0f;

			private float k1_;

			public const int K2FieldNumber = 7;

			private static readonly float K2DefaultValue = 0f;

			private float k2_;

			public const int WFieldNumber = 8;

			private static readonly int WDefaultValue = 0;

			private int w_;

			public const int HFieldNumber = 9;

			private static readonly int HDefaultValue = 0;

			private int h_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CameraIntrinsics> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TrackStepOptions.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Fx
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return fx_;
					}
					return FxDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					fx_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFx => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Fy
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return fy_;
					}
					return FyDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					fy_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFy => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Cx
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return cx_;
					}
					return CxDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					cx_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCx => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Cy
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return cy_;
					}
					return CyDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					cy_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCy => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float K0
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return k0_;
					}
					return K0DefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					k0_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasK0 => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float K1
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return k1_;
					}
					return K1DefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					k1_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasK1 => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float K2
			{
				get
				{
					if (((uint)_hasBits0 & 0x40u) != 0)
					{
						return k2_;
					}
					return K2DefaultValue;
				}
				set
				{
					_hasBits0 |= 64;
					k2_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasK2 => (_hasBits0 & 0x40) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int W
			{
				get
				{
					if (((uint)_hasBits0 & 0x80u) != 0)
					{
						return w_;
					}
					return WDefaultValue;
				}
				set
				{
					_hasBits0 |= 128;
					w_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasW => (_hasBits0 & 0x80) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int H
			{
				get
				{
					if (((uint)_hasBits0 & 0x100u) != 0)
					{
						return h_;
					}
					return HDefaultValue;
				}
				set
				{
					_hasBits0 |= 256;
					h_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasH => (_hasBits0 & 0x100) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CameraIntrinsics()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CameraIntrinsics(CameraIntrinsics other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				fx_ = other.fx_;
				fy_ = other.fy_;
				cx_ = other.cx_;
				cy_ = other.cy_;
				k0_ = other.k0_;
				k1_ = other.k1_;
				k2_ = other.k2_;
				w_ = other.w_;
				h_ = other.h_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CameraIntrinsics Clone()
			{
				return new CameraIntrinsics(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFx()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFy()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCx()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCy()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearK0()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearK1()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearK2()
			{
				_hasBits0 &= -65;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearW()
			{
				_hasBits0 &= -129;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearH()
			{
				_hasBits0 &= -257;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as CameraIntrinsics);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CameraIntrinsics other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Fx, other.Fx))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Fy, other.Fy))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Cx, other.Cx))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Cy, other.Cy))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(K0, other.K0))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(K1, other.K1))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(K2, other.K2))
				{
					return false;
				}
				if (W != other.W)
				{
					return false;
				}
				if (H != other.H)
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
				if (HasFx)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Fx);
				}
				if (HasFy)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Fy);
				}
				if (HasCx)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Cx);
				}
				if (HasCy)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Cy);
				}
				if (HasK0)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(K0);
				}
				if (HasK1)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(K1);
				}
				if (HasK2)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(K2);
				}
				if (HasW)
				{
					num ^= W.GetHashCode();
				}
				if (HasH)
				{
					num ^= H.GetHashCode();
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
				if (HasFx)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(Fx);
				}
				if (HasFy)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(Fy);
				}
				if (HasCx)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(Cx);
				}
				if (HasCy)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(Cy);
				}
				if (HasK0)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(K0);
				}
				if (HasK1)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)53);
					((WriteContext)(ref output)).WriteFloat(K1);
				}
				if (HasK2)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)61);
					((WriteContext)(ref output)).WriteFloat(K2);
				}
				if (HasW)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)64);
					((WriteContext)(ref output)).WriteInt32(W);
				}
				if (HasH)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)72);
					((WriteContext)(ref output)).WriteInt32(H);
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
				if (HasFx)
				{
					num += 5;
				}
				if (HasFy)
				{
					num += 5;
				}
				if (HasCx)
				{
					num += 5;
				}
				if (HasCy)
				{
					num += 5;
				}
				if (HasK0)
				{
					num += 5;
				}
				if (HasK1)
				{
					num += 5;
				}
				if (HasK2)
				{
					num += 5;
				}
				if (HasW)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(W);
				}
				if (HasH)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(H);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CameraIntrinsics other)
			{
				if (other != null)
				{
					if (other.HasFx)
					{
						Fx = other.Fx;
					}
					if (other.HasFy)
					{
						Fy = other.Fy;
					}
					if (other.HasCx)
					{
						Cx = other.Cx;
					}
					if (other.HasCy)
					{
						Cy = other.Cy;
					}
					if (other.HasK0)
					{
						K0 = other.K0;
					}
					if (other.HasK1)
					{
						K1 = other.K1;
					}
					if (other.HasK2)
					{
						K2 = other.K2;
					}
					if (other.HasW)
					{
						W = other.W;
					}
					if (other.HasH)
					{
						H = other.H;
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
						Fx = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						Fy = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						Cx = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						Cy = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						K0 = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 53u:
						K1 = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 61u:
						K2 = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 64u:
						W = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 72u:
						H = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<TrackStepOptions> _parser = new MessageParser<TrackStepOptions>((Func<TrackStepOptions>)(() => new TrackStepOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	private int _hasBits1;

	public const int TrackingDegreesFieldNumber = 28;

	private static readonly Types.TrackingDegrees TrackingDegreesDefaultValue = Types.TrackingDegrees.TrackingDegreeTranslation;

	private Types.TrackingDegrees trackingDegrees_;

	public const int TrackObjectAndCameraFieldNumber = 32;

	private static readonly bool TrackObjectAndCameraDefaultValue = false;

	private bool trackObjectAndCamera_;

	public const int IrlsIterationsFieldNumber = 1;

	private static readonly int IrlsIterationsDefaultValue = 5;

	private int irlsIterations_;

	public const int SpatialSigmaFieldNumber = 2;

	private static readonly float SpatialSigmaDefaultValue = 0.15f;

	private float spatialSigma_;

	public const int MinMotionSigmaFieldNumber = 3;

	private static readonly float MinMotionSigmaDefaultValue = 0.002f;

	private float minMotionSigma_;

	public const int RelativeMotionSigmaFieldNumber = 4;

	private static readonly float RelativeMotionSigmaDefaultValue = 0.3f;

	private float relativeMotionSigma_;

	public const int MotionDisparityLowLevelFieldNumber = 6;

	private static readonly float MotionDisparityLowLevelDefaultValue = 0.008f;

	private float motionDisparityLowLevel_;

	public const int MotionDisparityHighLevelFieldNumber = 7;

	private static readonly float MotionDisparityHighLevelDefaultValue = 0.016f;

	private float motionDisparityHighLevel_;

	public const int DisparityDecayFieldNumber = 8;

	private static readonly float DisparityDecayDefaultValue = 0.8f;

	private float disparityDecay_;

	public const int MotionPriorWeightFieldNumber = 9;

	private static readonly float MotionPriorWeightDefaultValue = 0.2f;

	private float motionPriorWeight_;

	public const int BackgroundDiscriminationLowLevelFieldNumber = 10;

	private static readonly float BackgroundDiscriminationLowLevelDefaultValue = 0.004f;

	private float backgroundDiscriminationLowLevel_;

	public const int BackgroundDiscriminationHighLevelFieldNumber = 11;

	private static readonly float BackgroundDiscriminationHighLevelDefaultValue = 0.008f;

	private float backgroundDiscriminationHighLevel_;

	public const int InlierCenterRelativeDistanceFieldNumber = 12;

	private static readonly float InlierCenterRelativeDistanceDefaultValue = 0.1f;

	private float inlierCenterRelativeDistance_;

	public const int InlierSpringForceFieldNumber = 13;

	private static readonly float InlierSpringForceDefaultValue = 0.3f;

	private float inlierSpringForce_;

	public const int KineticCenterRelativeDistanceFieldNumber = 14;

	private static readonly float KineticCenterRelativeDistanceDefaultValue = 0.4f;

	private float kineticCenterRelativeDistance_;

	public const int KineticSpringForceFieldNumber = 15;

	private static readonly float KineticSpringForceDefaultValue = 0.5f;

	private float kineticSpringForce_;

	public const int KineticSpringForceMinKineticEnergyFieldNumber = 21;

	private static readonly float KineticSpringForceMinKineticEnergyDefaultValue = 0.003f;

	private float kineticSpringForceMinKineticEnergy_;

	public const int VelocityUpdateWeightFieldNumber = 16;

	private static readonly float VelocityUpdateWeightDefaultValue = 0.7f;

	private float velocityUpdateWeight_;

	public const int MaxTrackFailuresFieldNumber = 17;

	private static readonly int MaxTrackFailuresDefaultValue = 10;

	private int maxTrackFailures_;

	public const int ExpansionSizeFieldNumber = 18;

	private static readonly float ExpansionSizeDefaultValue = 0.05f;

	private float expansionSize_;

	public const int InlierLowWeightFieldNumber = 19;

	private static readonly float InlierLowWeightDefaultValue = 250f;

	private float inlierLowWeight_;

	public const int InlierHighWeightFieldNumber = 20;

	private static readonly float InlierHighWeightDefaultValue = 500f;

	private float inlierHighWeight_;

	public const int KineticEnergyDecayFieldNumber = 22;

	private static readonly float KineticEnergyDecayDefaultValue = 0.98f;

	private float kineticEnergyDecay_;

	public const int PriorWeightIncreaseFieldNumber = 23;

	private static readonly float PriorWeightIncreaseDefaultValue = 0.2f;

	private float priorWeightIncrease_;

	public const int LowKineticEnergyFieldNumber = 24;

	private static readonly float LowKineticEnergyDefaultValue = 0.001f;

	private float lowKineticEnergy_;

	public const int HighKineticEnergyFieldNumber = 25;

	private static readonly float HighKineticEnergyDefaultValue = 0.004f;

	private float highKineticEnergy_;

	public const int ReturnInternalStateFieldNumber = 26;

	private static readonly bool ReturnInternalStateDefaultValue = false;

	private bool returnInternalState_;

	public const int UsePostEstimationWeightsForStateFieldNumber = 29;

	private static readonly bool UsePostEstimationWeightsForStateDefaultValue = true;

	private bool usePostEstimationWeightsForState_;

	public const int ComputeSpatialPriorFieldNumber = 27;

	private static readonly bool ComputeSpatialPriorDefaultValue = false;

	private bool computeSpatialPrior_;

	public const int IrlsInitializationFieldNumber = 30;

	private Types.IrlsInitialization irlsInitialization_;

	public const int StaticMotionTemporalRatioFieldNumber = 33;

	private static readonly float StaticMotionTemporalRatioDefaultValue = 0.003f;

	private float staticMotionTemporalRatio_;

	public const int CancelTrackingWithOcclusionOptionsFieldNumber = 34;

	private Types.CancelTrackingWithOcclusionOptions cancelTrackingWithOcclusionOptions_;

	public const int ObjectSimilarityMinContdInliersFieldNumber = 35;

	private static readonly int ObjectSimilarityMinContdInliersDefaultValue = 30;

	private int objectSimilarityMinContdInliers_;

	public const int BoxSimilarityMaxScaleFieldNumber = 36;

	private static readonly float BoxSimilarityMaxScaleDefaultValue = 1.05f;

	private float boxSimilarityMaxScale_;

	public const int BoxSimilarityMaxRotationFieldNumber = 37;

	private static readonly float BoxSimilarityMaxRotationDefaultValue = 0.2f;

	private float boxSimilarityMaxRotation_;

	public const int QuadHomographyMaxScaleFieldNumber = 38;

	private static readonly float QuadHomographyMaxScaleDefaultValue = 1.2f;

	private float quadHomographyMaxScale_;

	public const int QuadHomographyMaxRotationFieldNumber = 39;

	private static readonly float QuadHomographyMaxRotationDefaultValue = 0.3f;

	private float quadHomographyMaxRotation_;

	public const int CameraIntrinsicsFieldNumber = 40;

	private Types.CameraIntrinsics cameraIntrinsics_;

	public const int ForcedPnpTrackingFieldNumber = 41;

	private static readonly bool ForcedPnpTrackingDefaultValue = false;

	private bool forcedPnpTracking_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackStepOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TrackingReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.TrackingDegrees TrackingDegrees
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000000u) != 0)
			{
				return trackingDegrees_;
			}
			return TrackingDegreesDefaultValue;
		}
		set
		{
			_hasBits0 |= 67108864;
			trackingDegrees_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackingDegrees => (_hasBits0 & 0x4000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TrackObjectAndCamera
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000000u) != 0)
			{
				return trackObjectAndCamera_;
			}
			return TrackObjectAndCameraDefaultValue;
		}
		set
		{
			_hasBits0 |= 268435456;
			trackObjectAndCamera_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackObjectAndCamera => (_hasBits0 & 0x10000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IrlsIterations
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return irlsIterations_;
			}
			return IrlsIterationsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			irlsIterations_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsIterations => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float SpatialSigma
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return spatialSigma_;
			}
			return SpatialSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			spatialSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSpatialSigma => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinMotionSigma
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return minMotionSigma_;
			}
			return MinMotionSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			minMotionSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinMotionSigma => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RelativeMotionSigma
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return relativeMotionSigma_;
			}
			return RelativeMotionSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			relativeMotionSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRelativeMotionSigma => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MotionDisparityLowLevel
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return motionDisparityLowLevel_;
			}
			return MotionDisparityLowLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			motionDisparityLowLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMotionDisparityLowLevel => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MotionDisparityHighLevel
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return motionDisparityHighLevel_;
			}
			return MotionDisparityHighLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			motionDisparityHighLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMotionDisparityHighLevel => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DisparityDecay
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return disparityDecay_;
			}
			return DisparityDecayDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			disparityDecay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDisparityDecay => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MotionPriorWeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return motionPriorWeight_;
			}
			return MotionPriorWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			motionPriorWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMotionPriorWeight => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BackgroundDiscriminationLowLevel
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return backgroundDiscriminationLowLevel_;
			}
			return BackgroundDiscriminationLowLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			backgroundDiscriminationLowLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBackgroundDiscriminationLowLevel => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BackgroundDiscriminationHighLevel
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return backgroundDiscriminationHighLevel_;
			}
			return BackgroundDiscriminationHighLevelDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			backgroundDiscriminationHighLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBackgroundDiscriminationHighLevel => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierCenterRelativeDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return inlierCenterRelativeDistance_;
			}
			return InlierCenterRelativeDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			inlierCenterRelativeDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierCenterRelativeDistance => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierSpringForce
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return inlierSpringForce_;
			}
			return InlierSpringForceDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			inlierSpringForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierSpringForce => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float KineticCenterRelativeDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return kineticCenterRelativeDistance_;
			}
			return KineticCenterRelativeDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			kineticCenterRelativeDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKineticCenterRelativeDistance => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float KineticSpringForce
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return kineticSpringForce_;
			}
			return KineticSpringForceDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			kineticSpringForce_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKineticSpringForce => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float KineticSpringForceMinKineticEnergy
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000u) != 0)
			{
				return kineticSpringForceMinKineticEnergy_;
			}
			return KineticSpringForceMinKineticEnergyDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			kineticSpringForceMinKineticEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKineticSpringForceMinKineticEnergy => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VelocityUpdateWeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return velocityUpdateWeight_;
			}
			return VelocityUpdateWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			velocityUpdateWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVelocityUpdateWeight => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxTrackFailures
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return maxTrackFailures_;
			}
			return MaxTrackFailuresDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			maxTrackFailures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxTrackFailures => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ExpansionSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000u) != 0)
			{
				return expansionSize_;
			}
			return ExpansionSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			expansionSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExpansionSize => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierLowWeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000u) != 0)
			{
				return inlierLowWeight_;
			}
			return InlierLowWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			inlierLowWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierLowWeight => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierHighWeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000u) != 0)
			{
				return inlierHighWeight_;
			}
			return InlierHighWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			inlierHighWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierHighWeight => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float KineticEnergyDecay
	{
		get
		{
			if (((uint)_hasBits0 & 0x100000u) != 0)
			{
				return kineticEnergyDecay_;
			}
			return KineticEnergyDecayDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			kineticEnergyDecay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKineticEnergyDecay => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PriorWeightIncrease
	{
		get
		{
			if (((uint)_hasBits0 & 0x200000u) != 0)
			{
				return priorWeightIncrease_;
			}
			return PriorWeightIncreaseDefaultValue;
		}
		set
		{
			_hasBits0 |= 2097152;
			priorWeightIncrease_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPriorWeightIncrease => (_hasBits0 & 0x200000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LowKineticEnergy
	{
		get
		{
			if (((uint)_hasBits0 & 0x400000u) != 0)
			{
				return lowKineticEnergy_;
			}
			return LowKineticEnergyDefaultValue;
		}
		set
		{
			_hasBits0 |= 4194304;
			lowKineticEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLowKineticEnergy => (_hasBits0 & 0x400000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HighKineticEnergy
	{
		get
		{
			if (((uint)_hasBits0 & 0x800000u) != 0)
			{
				return highKineticEnergy_;
			}
			return HighKineticEnergyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8388608;
			highKineticEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHighKineticEnergy => (_hasBits0 & 0x800000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReturnInternalState
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000000u) != 0)
			{
				return returnInternalState_;
			}
			return ReturnInternalStateDefaultValue;
		}
		set
		{
			_hasBits0 |= 16777216;
			returnInternalState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReturnInternalState => (_hasBits0 & 0x1000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UsePostEstimationWeightsForState
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000000u) != 0)
			{
				return usePostEstimationWeightsForState_;
			}
			return UsePostEstimationWeightsForStateDefaultValue;
		}
		set
		{
			_hasBits0 |= 134217728;
			usePostEstimationWeightsForState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUsePostEstimationWeightsForState => (_hasBits0 & 0x8000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ComputeSpatialPrior
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000000u) != 0)
			{
				return computeSpatialPrior_;
			}
			return ComputeSpatialPriorDefaultValue;
		}
		set
		{
			_hasBits0 |= 33554432;
			computeSpatialPrior_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasComputeSpatialPrior => (_hasBits0 & 0x2000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.IrlsInitialization IrlsInitialization
	{
		get
		{
			return irlsInitialization_;
		}
		set
		{
			irlsInitialization_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StaticMotionTemporalRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000000u) != 0)
			{
				return staticMotionTemporalRatio_;
			}
			return StaticMotionTemporalRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 536870912;
			staticMotionTemporalRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStaticMotionTemporalRatio => (_hasBits0 & 0x20000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.CancelTrackingWithOcclusionOptions CancelTrackingWithOcclusionOptions
	{
		get
		{
			return cancelTrackingWithOcclusionOptions_;
		}
		set
		{
			cancelTrackingWithOcclusionOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ObjectSimilarityMinContdInliers
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000000u) != 0)
			{
				return objectSimilarityMinContdInliers_;
			}
			return ObjectSimilarityMinContdInliersDefaultValue;
		}
		set
		{
			_hasBits0 |= 1073741824;
			objectSimilarityMinContdInliers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasObjectSimilarityMinContdInliers => (_hasBits0 & 0x40000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BoxSimilarityMaxScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000000u) != 0)
			{
				return boxSimilarityMaxScale_;
			}
			return BoxSimilarityMaxScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= int.MinValue;
			boxSimilarityMaxScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoxSimilarityMaxScale => (_hasBits0 & int.MinValue) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BoxSimilarityMaxRotation
	{
		get
		{
			if (((uint)_hasBits1 & (true ? 1u : 0u)) != 0)
			{
				return boxSimilarityMaxRotation_;
			}
			return BoxSimilarityMaxRotationDefaultValue;
		}
		set
		{
			_hasBits1 |= 1;
			boxSimilarityMaxRotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoxSimilarityMaxRotation => (_hasBits1 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float QuadHomographyMaxScale
	{
		get
		{
			if (((uint)_hasBits1 & 2u) != 0)
			{
				return quadHomographyMaxScale_;
			}
			return QuadHomographyMaxScaleDefaultValue;
		}
		set
		{
			_hasBits1 |= 2;
			quadHomographyMaxScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuadHomographyMaxScale => (_hasBits1 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float QuadHomographyMaxRotation
	{
		get
		{
			if (((uint)_hasBits1 & 4u) != 0)
			{
				return quadHomographyMaxRotation_;
			}
			return QuadHomographyMaxRotationDefaultValue;
		}
		set
		{
			_hasBits1 |= 4;
			quadHomographyMaxRotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuadHomographyMaxRotation => (_hasBits1 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.CameraIntrinsics CameraIntrinsics
	{
		get
		{
			return cameraIntrinsics_;
		}
		set
		{
			cameraIntrinsics_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ForcedPnpTracking
	{
		get
		{
			if (((uint)_hasBits1 & 8u) != 0)
			{
				return forcedPnpTracking_;
			}
			return ForcedPnpTrackingDefaultValue;
		}
		set
		{
			_hasBits1 |= 8;
			forcedPnpTracking_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasForcedPnpTracking => (_hasBits1 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackStepOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackStepOptions(TrackStepOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		_hasBits1 = other._hasBits1;
		trackingDegrees_ = other.trackingDegrees_;
		trackObjectAndCamera_ = other.trackObjectAndCamera_;
		irlsIterations_ = other.irlsIterations_;
		spatialSigma_ = other.spatialSigma_;
		minMotionSigma_ = other.minMotionSigma_;
		relativeMotionSigma_ = other.relativeMotionSigma_;
		motionDisparityLowLevel_ = other.motionDisparityLowLevel_;
		motionDisparityHighLevel_ = other.motionDisparityHighLevel_;
		disparityDecay_ = other.disparityDecay_;
		motionPriorWeight_ = other.motionPriorWeight_;
		backgroundDiscriminationLowLevel_ = other.backgroundDiscriminationLowLevel_;
		backgroundDiscriminationHighLevel_ = other.backgroundDiscriminationHighLevel_;
		inlierCenterRelativeDistance_ = other.inlierCenterRelativeDistance_;
		inlierSpringForce_ = other.inlierSpringForce_;
		kineticCenterRelativeDistance_ = other.kineticCenterRelativeDistance_;
		kineticSpringForce_ = other.kineticSpringForce_;
		kineticSpringForceMinKineticEnergy_ = other.kineticSpringForceMinKineticEnergy_;
		velocityUpdateWeight_ = other.velocityUpdateWeight_;
		maxTrackFailures_ = other.maxTrackFailures_;
		expansionSize_ = other.expansionSize_;
		inlierLowWeight_ = other.inlierLowWeight_;
		inlierHighWeight_ = other.inlierHighWeight_;
		kineticEnergyDecay_ = other.kineticEnergyDecay_;
		priorWeightIncrease_ = other.priorWeightIncrease_;
		lowKineticEnergy_ = other.lowKineticEnergy_;
		highKineticEnergy_ = other.highKineticEnergy_;
		returnInternalState_ = other.returnInternalState_;
		usePostEstimationWeightsForState_ = other.usePostEstimationWeightsForState_;
		computeSpatialPrior_ = other.computeSpatialPrior_;
		irlsInitialization_ = ((other.irlsInitialization_ != null) ? other.irlsInitialization_.Clone() : null);
		staticMotionTemporalRatio_ = other.staticMotionTemporalRatio_;
		cancelTrackingWithOcclusionOptions_ = ((other.cancelTrackingWithOcclusionOptions_ != null) ? other.cancelTrackingWithOcclusionOptions_.Clone() : null);
		objectSimilarityMinContdInliers_ = other.objectSimilarityMinContdInliers_;
		boxSimilarityMaxScale_ = other.boxSimilarityMaxScale_;
		boxSimilarityMaxRotation_ = other.boxSimilarityMaxRotation_;
		quadHomographyMaxScale_ = other.quadHomographyMaxScale_;
		quadHomographyMaxRotation_ = other.quadHomographyMaxRotation_;
		cameraIntrinsics_ = ((other.cameraIntrinsics_ != null) ? other.cameraIntrinsics_.Clone() : null);
		forcedPnpTracking_ = other.forcedPnpTracking_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackStepOptions Clone()
	{
		return new TrackStepOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackingDegrees()
	{
		_hasBits0 &= -67108865;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackObjectAndCamera()
	{
		_hasBits0 &= -268435457;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsIterations()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSpatialSigma()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinMotionSigma()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRelativeMotionSigma()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMotionDisparityLowLevel()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMotionDisparityHighLevel()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDisparityDecay()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMotionPriorWeight()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBackgroundDiscriminationLowLevel()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBackgroundDiscriminationHighLevel()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierCenterRelativeDistance()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierSpringForce()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKineticCenterRelativeDistance()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKineticSpringForce()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKineticSpringForceMinKineticEnergy()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVelocityUpdateWeight()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxTrackFailures()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExpansionSize()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierLowWeight()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierHighWeight()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKineticEnergyDecay()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPriorWeightIncrease()
	{
		_hasBits0 &= -2097153;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLowKineticEnergy()
	{
		_hasBits0 &= -4194305;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHighKineticEnergy()
	{
		_hasBits0 &= -8388609;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReturnInternalState()
	{
		_hasBits0 &= -16777217;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUsePostEstimationWeightsForState()
	{
		_hasBits0 &= -134217729;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearComputeSpatialPrior()
	{
		_hasBits0 &= -33554433;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStaticMotionTemporalRatio()
	{
		_hasBits0 &= -536870913;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearObjectSimilarityMinContdInliers()
	{
		_hasBits0 &= -1073741825;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoxSimilarityMaxScale()
	{
		_hasBits0 &= int.MaxValue;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoxSimilarityMaxRotation()
	{
		_hasBits1 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuadHomographyMaxScale()
	{
		_hasBits1 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuadHomographyMaxRotation()
	{
		_hasBits1 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearForcedPnpTracking()
	{
		_hasBits1 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackStepOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackStepOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TrackingDegrees != other.TrackingDegrees)
		{
			return false;
		}
		if (TrackObjectAndCamera != other.TrackObjectAndCamera)
		{
			return false;
		}
		if (IrlsIterations != other.IrlsIterations)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(SpatialSigma, other.SpatialSigma))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinMotionSigma, other.MinMotionSigma))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RelativeMotionSigma, other.RelativeMotionSigma))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MotionDisparityLowLevel, other.MotionDisparityLowLevel))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MotionDisparityHighLevel, other.MotionDisparityHighLevel))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DisparityDecay, other.DisparityDecay))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MotionPriorWeight, other.MotionPriorWeight))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BackgroundDiscriminationLowLevel, other.BackgroundDiscriminationLowLevel))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BackgroundDiscriminationHighLevel, other.BackgroundDiscriminationHighLevel))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierCenterRelativeDistance, other.InlierCenterRelativeDistance))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierSpringForce, other.InlierSpringForce))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(KineticCenterRelativeDistance, other.KineticCenterRelativeDistance))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(KineticSpringForce, other.KineticSpringForce))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(KineticSpringForceMinKineticEnergy, other.KineticSpringForceMinKineticEnergy))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VelocityUpdateWeight, other.VelocityUpdateWeight))
		{
			return false;
		}
		if (MaxTrackFailures != other.MaxTrackFailures)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ExpansionSize, other.ExpansionSize))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierLowWeight, other.InlierLowWeight))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierHighWeight, other.InlierHighWeight))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(KineticEnergyDecay, other.KineticEnergyDecay))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PriorWeightIncrease, other.PriorWeightIncrease))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LowKineticEnergy, other.LowKineticEnergy))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HighKineticEnergy, other.HighKineticEnergy))
		{
			return false;
		}
		if (ReturnInternalState != other.ReturnInternalState)
		{
			return false;
		}
		if (UsePostEstimationWeightsForState != other.UsePostEstimationWeightsForState)
		{
			return false;
		}
		if (ComputeSpatialPrior != other.ComputeSpatialPrior)
		{
			return false;
		}
		if (!object.Equals(IrlsInitialization, other.IrlsInitialization))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StaticMotionTemporalRatio, other.StaticMotionTemporalRatio))
		{
			return false;
		}
		if (!object.Equals(CancelTrackingWithOcclusionOptions, other.CancelTrackingWithOcclusionOptions))
		{
			return false;
		}
		if (ObjectSimilarityMinContdInliers != other.ObjectSimilarityMinContdInliers)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BoxSimilarityMaxScale, other.BoxSimilarityMaxScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BoxSimilarityMaxRotation, other.BoxSimilarityMaxRotation))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(QuadHomographyMaxScale, other.QuadHomographyMaxScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(QuadHomographyMaxRotation, other.QuadHomographyMaxRotation))
		{
			return false;
		}
		if (!object.Equals(CameraIntrinsics, other.CameraIntrinsics))
		{
			return false;
		}
		if (ForcedPnpTracking != other.ForcedPnpTracking)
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
		if (HasTrackingDegrees)
		{
			num ^= TrackingDegrees.GetHashCode();
		}
		if (HasTrackObjectAndCamera)
		{
			num ^= TrackObjectAndCamera.GetHashCode();
		}
		if (HasIrlsIterations)
		{
			num ^= IrlsIterations.GetHashCode();
		}
		if (HasSpatialSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(SpatialSigma);
		}
		if (HasMinMotionSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinMotionSigma);
		}
		if (HasRelativeMotionSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RelativeMotionSigma);
		}
		if (HasMotionDisparityLowLevel)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MotionDisparityLowLevel);
		}
		if (HasMotionDisparityHighLevel)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MotionDisparityHighLevel);
		}
		if (HasDisparityDecay)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DisparityDecay);
		}
		if (HasMotionPriorWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MotionPriorWeight);
		}
		if (HasBackgroundDiscriminationLowLevel)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BackgroundDiscriminationLowLevel);
		}
		if (HasBackgroundDiscriminationHighLevel)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BackgroundDiscriminationHighLevel);
		}
		if (HasInlierCenterRelativeDistance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierCenterRelativeDistance);
		}
		if (HasInlierSpringForce)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierSpringForce);
		}
		if (HasKineticCenterRelativeDistance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(KineticCenterRelativeDistance);
		}
		if (HasKineticSpringForce)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(KineticSpringForce);
		}
		if (HasKineticSpringForceMinKineticEnergy)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(KineticSpringForceMinKineticEnergy);
		}
		if (HasVelocityUpdateWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VelocityUpdateWeight);
		}
		if (HasMaxTrackFailures)
		{
			num ^= MaxTrackFailures.GetHashCode();
		}
		if (HasExpansionSize)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ExpansionSize);
		}
		if (HasInlierLowWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierLowWeight);
		}
		if (HasInlierHighWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierHighWeight);
		}
		if (HasKineticEnergyDecay)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(KineticEnergyDecay);
		}
		if (HasPriorWeightIncrease)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PriorWeightIncrease);
		}
		if (HasLowKineticEnergy)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LowKineticEnergy);
		}
		if (HasHighKineticEnergy)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HighKineticEnergy);
		}
		if (HasReturnInternalState)
		{
			num ^= ReturnInternalState.GetHashCode();
		}
		if (HasUsePostEstimationWeightsForState)
		{
			num ^= UsePostEstimationWeightsForState.GetHashCode();
		}
		if (HasComputeSpatialPrior)
		{
			num ^= ComputeSpatialPrior.GetHashCode();
		}
		if (irlsInitialization_ != null)
		{
			num ^= IrlsInitialization.GetHashCode();
		}
		if (HasStaticMotionTemporalRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StaticMotionTemporalRatio);
		}
		if (cancelTrackingWithOcclusionOptions_ != null)
		{
			num ^= CancelTrackingWithOcclusionOptions.GetHashCode();
		}
		if (HasObjectSimilarityMinContdInliers)
		{
			num ^= ObjectSimilarityMinContdInliers.GetHashCode();
		}
		if (HasBoxSimilarityMaxScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BoxSimilarityMaxScale);
		}
		if (HasBoxSimilarityMaxRotation)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BoxSimilarityMaxRotation);
		}
		if (HasQuadHomographyMaxScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(QuadHomographyMaxScale);
		}
		if (HasQuadHomographyMaxRotation)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(QuadHomographyMaxRotation);
		}
		if (cameraIntrinsics_ != null)
		{
			num ^= CameraIntrinsics.GetHashCode();
		}
		if (HasForcedPnpTracking)
		{
			num ^= ForcedPnpTracking.GetHashCode();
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
		if (HasIrlsIterations)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(IrlsIterations);
		}
		if (HasSpatialSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(SpatialSigma);
		}
		if (HasMinMotionSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(MinMotionSigma);
		}
		if (HasRelativeMotionSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(RelativeMotionSigma);
		}
		if (HasMotionDisparityLowLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(MotionDisparityLowLevel);
		}
		if (HasMotionDisparityHighLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(MotionDisparityHighLevel);
		}
		if (HasDisparityDecay)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(DisparityDecay);
		}
		if (HasMotionPriorWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(MotionPriorWeight);
		}
		if (HasBackgroundDiscriminationLowLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)85);
			((WriteContext)(ref output)).WriteFloat(BackgroundDiscriminationLowLevel);
		}
		if (HasBackgroundDiscriminationHighLevel)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)93);
			((WriteContext)(ref output)).WriteFloat(BackgroundDiscriminationHighLevel);
		}
		if (HasInlierCenterRelativeDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)101);
			((WriteContext)(ref output)).WriteFloat(InlierCenterRelativeDistance);
		}
		if (HasInlierSpringForce)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)109);
			((WriteContext)(ref output)).WriteFloat(InlierSpringForce);
		}
		if (HasKineticCenterRelativeDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)117);
			((WriteContext)(ref output)).WriteFloat(KineticCenterRelativeDistance);
		}
		if (HasKineticSpringForce)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)125);
			((WriteContext)(ref output)).WriteFloat(KineticSpringForce);
		}
		if (HasVelocityUpdateWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)1);
			((WriteContext)(ref output)).WriteFloat(VelocityUpdateWeight);
		}
		if (HasMaxTrackFailures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)1);
			((WriteContext)(ref output)).WriteInt32(MaxTrackFailures);
		}
		if (HasExpansionSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)149, (byte)1);
			((WriteContext)(ref output)).WriteFloat(ExpansionSize);
		}
		if (HasInlierLowWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)157, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InlierLowWeight);
		}
		if (HasInlierHighWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)165, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InlierHighWeight);
		}
		if (HasKineticSpringForceMinKineticEnergy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)173, (byte)1);
			((WriteContext)(ref output)).WriteFloat(KineticSpringForceMinKineticEnergy);
		}
		if (HasKineticEnergyDecay)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)181, (byte)1);
			((WriteContext)(ref output)).WriteFloat(KineticEnergyDecay);
		}
		if (HasPriorWeightIncrease)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)189, (byte)1);
			((WriteContext)(ref output)).WriteFloat(PriorWeightIncrease);
		}
		if (HasLowKineticEnergy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)197, (byte)1);
			((WriteContext)(ref output)).WriteFloat(LowKineticEnergy);
		}
		if (HasHighKineticEnergy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)205, (byte)1);
			((WriteContext)(ref output)).WriteFloat(HighKineticEnergy);
		}
		if (HasReturnInternalState)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)208, (byte)1);
			((WriteContext)(ref output)).WriteBool(ReturnInternalState);
		}
		if (HasComputeSpatialPrior)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)216, (byte)1);
			((WriteContext)(ref output)).WriteBool(ComputeSpatialPrior);
		}
		if (HasTrackingDegrees)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)224, (byte)1);
			((WriteContext)(ref output)).WriteEnum((int)TrackingDegrees);
		}
		if (HasUsePostEstimationWeightsForState)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)232, (byte)1);
			((WriteContext)(ref output)).WriteBool(UsePostEstimationWeightsForState);
		}
		if (irlsInitialization_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)242, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)IrlsInitialization);
		}
		if (HasTrackObjectAndCamera)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)128, (byte)2);
			((WriteContext)(ref output)).WriteBool(TrackObjectAndCamera);
		}
		if (HasStaticMotionTemporalRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)141, (byte)2);
			((WriteContext)(ref output)).WriteFloat(StaticMotionTemporalRatio);
		}
		if (cancelTrackingWithOcclusionOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)146, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)CancelTrackingWithOcclusionOptions);
		}
		if (HasObjectSimilarityMinContdInliers)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)152, (byte)2);
			((WriteContext)(ref output)).WriteInt32(ObjectSimilarityMinContdInliers);
		}
		if (HasBoxSimilarityMaxScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)165, (byte)2);
			((WriteContext)(ref output)).WriteFloat(BoxSimilarityMaxScale);
		}
		if (HasBoxSimilarityMaxRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)173, (byte)2);
			((WriteContext)(ref output)).WriteFloat(BoxSimilarityMaxRotation);
		}
		if (HasQuadHomographyMaxScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)181, (byte)2);
			((WriteContext)(ref output)).WriteFloat(QuadHomographyMaxScale);
		}
		if (HasQuadHomographyMaxRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)189, (byte)2);
			((WriteContext)(ref output)).WriteFloat(QuadHomographyMaxRotation);
		}
		if (cameraIntrinsics_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)194, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)CameraIntrinsics);
		}
		if (HasForcedPnpTracking)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)200, (byte)2);
			((WriteContext)(ref output)).WriteBool(ForcedPnpTracking);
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
		if (HasTrackingDegrees)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)TrackingDegrees);
		}
		if (HasTrackObjectAndCamera)
		{
			num += 3;
		}
		if (HasIrlsIterations)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IrlsIterations);
		}
		if (HasSpatialSigma)
		{
			num += 5;
		}
		if (HasMinMotionSigma)
		{
			num += 5;
		}
		if (HasRelativeMotionSigma)
		{
			num += 5;
		}
		if (HasMotionDisparityLowLevel)
		{
			num += 5;
		}
		if (HasMotionDisparityHighLevel)
		{
			num += 5;
		}
		if (HasDisparityDecay)
		{
			num += 5;
		}
		if (HasMotionPriorWeight)
		{
			num += 5;
		}
		if (HasBackgroundDiscriminationLowLevel)
		{
			num += 5;
		}
		if (HasBackgroundDiscriminationHighLevel)
		{
			num += 5;
		}
		if (HasInlierCenterRelativeDistance)
		{
			num += 5;
		}
		if (HasInlierSpringForce)
		{
			num += 5;
		}
		if (HasKineticCenterRelativeDistance)
		{
			num += 5;
		}
		if (HasKineticSpringForce)
		{
			num += 5;
		}
		if (HasKineticSpringForceMinKineticEnergy)
		{
			num += 6;
		}
		if (HasVelocityUpdateWeight)
		{
			num += 6;
		}
		if (HasMaxTrackFailures)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxTrackFailures);
		}
		if (HasExpansionSize)
		{
			num += 6;
		}
		if (HasInlierLowWeight)
		{
			num += 6;
		}
		if (HasInlierHighWeight)
		{
			num += 6;
		}
		if (HasKineticEnergyDecay)
		{
			num += 6;
		}
		if (HasPriorWeightIncrease)
		{
			num += 6;
		}
		if (HasLowKineticEnergy)
		{
			num += 6;
		}
		if (HasHighKineticEnergy)
		{
			num += 6;
		}
		if (HasReturnInternalState)
		{
			num += 3;
		}
		if (HasUsePostEstimationWeightsForState)
		{
			num += 3;
		}
		if (HasComputeSpatialPrior)
		{
			num += 3;
		}
		if (irlsInitialization_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IrlsInitialization);
		}
		if (HasStaticMotionTemporalRatio)
		{
			num += 6;
		}
		if (cancelTrackingWithOcclusionOptions_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CancelTrackingWithOcclusionOptions);
		}
		if (HasObjectSimilarityMinContdInliers)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ObjectSimilarityMinContdInliers);
		}
		if (HasBoxSimilarityMaxScale)
		{
			num += 6;
		}
		if (HasBoxSimilarityMaxRotation)
		{
			num += 6;
		}
		if (HasQuadHomographyMaxScale)
		{
			num += 6;
		}
		if (HasQuadHomographyMaxRotation)
		{
			num += 6;
		}
		if (cameraIntrinsics_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CameraIntrinsics);
		}
		if (HasForcedPnpTracking)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackStepOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasTrackingDegrees)
		{
			TrackingDegrees = other.TrackingDegrees;
		}
		if (other.HasTrackObjectAndCamera)
		{
			TrackObjectAndCamera = other.TrackObjectAndCamera;
		}
		if (other.HasIrlsIterations)
		{
			IrlsIterations = other.IrlsIterations;
		}
		if (other.HasSpatialSigma)
		{
			SpatialSigma = other.SpatialSigma;
		}
		if (other.HasMinMotionSigma)
		{
			MinMotionSigma = other.MinMotionSigma;
		}
		if (other.HasRelativeMotionSigma)
		{
			RelativeMotionSigma = other.RelativeMotionSigma;
		}
		if (other.HasMotionDisparityLowLevel)
		{
			MotionDisparityLowLevel = other.MotionDisparityLowLevel;
		}
		if (other.HasMotionDisparityHighLevel)
		{
			MotionDisparityHighLevel = other.MotionDisparityHighLevel;
		}
		if (other.HasDisparityDecay)
		{
			DisparityDecay = other.DisparityDecay;
		}
		if (other.HasMotionPriorWeight)
		{
			MotionPriorWeight = other.MotionPriorWeight;
		}
		if (other.HasBackgroundDiscriminationLowLevel)
		{
			BackgroundDiscriminationLowLevel = other.BackgroundDiscriminationLowLevel;
		}
		if (other.HasBackgroundDiscriminationHighLevel)
		{
			BackgroundDiscriminationHighLevel = other.BackgroundDiscriminationHighLevel;
		}
		if (other.HasInlierCenterRelativeDistance)
		{
			InlierCenterRelativeDistance = other.InlierCenterRelativeDistance;
		}
		if (other.HasInlierSpringForce)
		{
			InlierSpringForce = other.InlierSpringForce;
		}
		if (other.HasKineticCenterRelativeDistance)
		{
			KineticCenterRelativeDistance = other.KineticCenterRelativeDistance;
		}
		if (other.HasKineticSpringForce)
		{
			KineticSpringForce = other.KineticSpringForce;
		}
		if (other.HasKineticSpringForceMinKineticEnergy)
		{
			KineticSpringForceMinKineticEnergy = other.KineticSpringForceMinKineticEnergy;
		}
		if (other.HasVelocityUpdateWeight)
		{
			VelocityUpdateWeight = other.VelocityUpdateWeight;
		}
		if (other.HasMaxTrackFailures)
		{
			MaxTrackFailures = other.MaxTrackFailures;
		}
		if (other.HasExpansionSize)
		{
			ExpansionSize = other.ExpansionSize;
		}
		if (other.HasInlierLowWeight)
		{
			InlierLowWeight = other.InlierLowWeight;
		}
		if (other.HasInlierHighWeight)
		{
			InlierHighWeight = other.InlierHighWeight;
		}
		if (other.HasKineticEnergyDecay)
		{
			KineticEnergyDecay = other.KineticEnergyDecay;
		}
		if (other.HasPriorWeightIncrease)
		{
			PriorWeightIncrease = other.PriorWeightIncrease;
		}
		if (other.HasLowKineticEnergy)
		{
			LowKineticEnergy = other.LowKineticEnergy;
		}
		if (other.HasHighKineticEnergy)
		{
			HighKineticEnergy = other.HighKineticEnergy;
		}
		if (other.HasReturnInternalState)
		{
			ReturnInternalState = other.ReturnInternalState;
		}
		if (other.HasUsePostEstimationWeightsForState)
		{
			UsePostEstimationWeightsForState = other.UsePostEstimationWeightsForState;
		}
		if (other.HasComputeSpatialPrior)
		{
			ComputeSpatialPrior = other.ComputeSpatialPrior;
		}
		if (other.irlsInitialization_ != null)
		{
			if (irlsInitialization_ == null)
			{
				IrlsInitialization = new Types.IrlsInitialization();
			}
			IrlsInitialization.MergeFrom(other.IrlsInitialization);
		}
		if (other.HasStaticMotionTemporalRatio)
		{
			StaticMotionTemporalRatio = other.StaticMotionTemporalRatio;
		}
		if (other.cancelTrackingWithOcclusionOptions_ != null)
		{
			if (cancelTrackingWithOcclusionOptions_ == null)
			{
				CancelTrackingWithOcclusionOptions = new Types.CancelTrackingWithOcclusionOptions();
			}
			CancelTrackingWithOcclusionOptions.MergeFrom(other.CancelTrackingWithOcclusionOptions);
		}
		if (other.HasObjectSimilarityMinContdInliers)
		{
			ObjectSimilarityMinContdInliers = other.ObjectSimilarityMinContdInliers;
		}
		if (other.HasBoxSimilarityMaxScale)
		{
			BoxSimilarityMaxScale = other.BoxSimilarityMaxScale;
		}
		if (other.HasBoxSimilarityMaxRotation)
		{
			BoxSimilarityMaxRotation = other.BoxSimilarityMaxRotation;
		}
		if (other.HasQuadHomographyMaxScale)
		{
			QuadHomographyMaxScale = other.QuadHomographyMaxScale;
		}
		if (other.HasQuadHomographyMaxRotation)
		{
			QuadHomographyMaxRotation = other.QuadHomographyMaxRotation;
		}
		if (other.cameraIntrinsics_ != null)
		{
			if (cameraIntrinsics_ == null)
			{
				CameraIntrinsics = new Types.CameraIntrinsics();
			}
			CameraIntrinsics.MergeFrom(other.CameraIntrinsics);
		}
		if (other.HasForcedPnpTracking)
		{
			ForcedPnpTracking = other.ForcedPnpTracking;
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
			case 8u:
				IrlsIterations = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 21u:
				SpatialSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				MinMotionSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				RelativeMotionSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				MotionDisparityLowLevel = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				MotionDisparityHighLevel = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 69u:
				DisparityDecay = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 77u:
				MotionPriorWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 85u:
				BackgroundDiscriminationLowLevel = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 93u:
				BackgroundDiscriminationHighLevel = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 101u:
				InlierCenterRelativeDistance = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 109u:
				InlierSpringForce = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 117u:
				KineticCenterRelativeDistance = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 125u:
				KineticSpringForce = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 133u:
				VelocityUpdateWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 136u:
				MaxTrackFailures = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 149u:
				ExpansionSize = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 157u:
				InlierLowWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 165u:
				InlierHighWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 173u:
				KineticSpringForceMinKineticEnergy = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 181u:
				KineticEnergyDecay = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 189u:
				PriorWeightIncrease = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 197u:
				LowKineticEnergy = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 205u:
				HighKineticEnergy = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 208u:
				ReturnInternalState = ((ParseContext)(ref input)).ReadBool();
				break;
			case 216u:
				ComputeSpatialPrior = ((ParseContext)(ref input)).ReadBool();
				break;
			case 224u:
				TrackingDegrees = (Types.TrackingDegrees)((ParseContext)(ref input)).ReadEnum();
				break;
			case 232u:
				UsePostEstimationWeightsForState = ((ParseContext)(ref input)).ReadBool();
				break;
			case 242u:
				if (irlsInitialization_ == null)
				{
					IrlsInitialization = new Types.IrlsInitialization();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)IrlsInitialization);
				break;
			case 256u:
				TrackObjectAndCamera = ((ParseContext)(ref input)).ReadBool();
				break;
			case 269u:
				StaticMotionTemporalRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 274u:
				if (cancelTrackingWithOcclusionOptions_ == null)
				{
					CancelTrackingWithOcclusionOptions = new Types.CancelTrackingWithOcclusionOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)CancelTrackingWithOcclusionOptions);
				break;
			case 280u:
				ObjectSimilarityMinContdInliers = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 293u:
				BoxSimilarityMaxScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 301u:
				BoxSimilarityMaxRotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 309u:
				QuadHomographyMaxScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 317u:
				QuadHomographyMaxRotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 322u:
				if (cameraIntrinsics_ == null)
				{
					CameraIntrinsics = new Types.CameraIntrinsics();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)CameraIntrinsics);
				break;
			case 328u:
				ForcedPnpTracking = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
