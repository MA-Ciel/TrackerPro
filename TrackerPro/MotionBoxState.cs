using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MotionBoxState : IMessage<MotionBoxState>, IMessage, IEquatable<MotionBoxState>, IDeepCloneable<MotionBoxState>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum TrackStatus
		{
			[OriginalName("BOX_UNTRACKED")]
			BoxUntracked,
			[OriginalName("BOX_EMPTY")]
			BoxEmpty,
			[OriginalName("BOX_NO_FEATURES")]
			BoxNoFeatures,
			[OriginalName("BOX_TRACKED")]
			BoxTracked,
			[OriginalName("BOX_DUPLICATED")]
			BoxDuplicated,
			[OriginalName("BOX_TRACKED_OUT_OF_BOUND")]
			BoxTrackedOutOfBound
		}

		public sealed class Quad : IMessage<Quad>, IMessage, IEquatable<Quad>, IDeepCloneable<Quad>, IBufferMessage
		{
			private static readonly MessageParser<Quad> _parser = new MessageParser<Quad>((Func<Quad>)(() => new Quad()));

			private UnknownFieldSet _unknownFields;

			public const int VerticesFieldNumber = 1;

			private static readonly FieldCodec<float> _repeated_vertices_codec = FieldCodec.ForFloat(13u);

			private readonly RepeatedField<float> vertices_ = new RepeatedField<float>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Quad> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionBoxState.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<float> Vertices => vertices_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Quad()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Quad(Quad other)
				: this()
			{
				vertices_ = other.vertices_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Quad Clone()
			{
				return new Quad(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Quad);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Quad other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!vertices_.Equals(other.vertices_))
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
				num ^= ((object)vertices_).GetHashCode();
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
				vertices_.WriteTo(ref output, _repeated_vertices_codec);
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
				num += vertices_.CalculateSize(_repeated_vertices_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Quad other)
			{
				if (other != null)
				{
					vertices_.Add((IEnumerable<float>)other.vertices_);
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
					if (num != 10 && num != 13)
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
					}
					else
					{
						vertices_.AddEntriesFrom(ref input, _repeated_vertices_codec);
					}
				}
			}
		}
	}

	private static readonly MessageParser<MotionBoxState> _parser = new MessageParser<MotionBoxState>((Func<MotionBoxState>)(() => new MotionBoxState()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int PosXFieldNumber = 1;

	private static readonly float PosXDefaultValue = 0f;

	private float posX_;

	public const int PosYFieldNumber = 2;

	private static readonly float PosYDefaultValue = 0f;

	private float posY_;

	public const int WidthFieldNumber = 3;

	private static readonly float WidthDefaultValue = 0f;

	private float width_;

	public const int HeightFieldNumber = 4;

	private static readonly float HeightDefaultValue = 0f;

	private float height_;

	public const int ScaleFieldNumber = 5;

	private static readonly float ScaleDefaultValue = 1f;

	private float scale_;

	public const int RotationFieldNumber = 30;

	private static readonly float RotationDefaultValue = 0f;

	private float rotation_;

	public const int QuadFieldNumber = 34;

	private Types.Quad quad_;

	public const int AspectRatioFieldNumber = 35;

	private static readonly float AspectRatioDefaultValue = 0f;

	private float aspectRatio_;

	public const int RequestGroupingFieldNumber = 37;

	private static readonly bool RequestGroupingDefaultValue = false;

	private bool requestGrouping_;

	public const int PnpHomographyFieldNumber = 36;

	private Homography pnpHomography_;

	public const int DxFieldNumber = 7;

	private static readonly float DxDefaultValue = 0f;

	private float dx_;

	public const int DyFieldNumber = 8;

	private static readonly float DyDefaultValue = 0f;

	private float dy_;

	public const int KineticEnergyFieldNumber = 17;

	private static readonly float KineticEnergyDefaultValue = 0f;

	private float kineticEnergy_;

	public const int PriorWeightFieldNumber = 9;

	private static readonly float PriorWeightDefaultValue = 0f;

	private float priorWeight_;

	public const int TrackStatusFieldNumber = 10;

	private static readonly Types.TrackStatus TrackStatusDefaultValue = Types.TrackStatus.BoxUntracked;

	private Types.TrackStatus trackStatus_;

	public const int SpatialPriorGridSizeFieldNumber = 11;

	private static readonly int SpatialPriorGridSizeDefaultValue = 10;

	private int spatialPriorGridSize_;

	public const int SpatialPriorFieldNumber = 12;

	private static readonly FieldCodec<float> _repeated_spatialPrior_codec = FieldCodec.ForFloat(98u);

	private readonly RepeatedField<float> spatialPrior_ = new RepeatedField<float>();

	public const int SpatialConfidenceFieldNumber = 13;

	private static readonly FieldCodec<float> _repeated_spatialConfidence_codec = FieldCodec.ForFloat(106u);

	private readonly RepeatedField<float> spatialConfidence_ = new RepeatedField<float>();

	public const int PriorDiffFieldNumber = 14;

	private static readonly float PriorDiffDefaultValue = 0f;

	private float priorDiff_;

	public const int MotionDisparityFieldNumber = 15;

	private static readonly float MotionDisparityDefaultValue = 0f;

	private float motionDisparity_;

	public const int BackgroundDiscriminationFieldNumber = 16;

	private static readonly float BackgroundDiscriminationDefaultValue = 0f;

	private float backgroundDiscrimination_;

	public const int InlierCenterXFieldNumber = 18;

	private static readonly float InlierCenterXDefaultValue = 0f;

	private float inlierCenterX_;

	public const int InlierCenterYFieldNumber = 19;

	private static readonly float InlierCenterYDefaultValue = 0f;

	private float inlierCenterY_;

	public const int InlierSumFieldNumber = 24;

	private static readonly float InlierSumDefaultValue = 0f;

	private float inlierSum_;

	public const int InlierRatioFieldNumber = 25;

	private static readonly float InlierRatioDefaultValue = 0f;

	private float inlierRatio_;

	public const int InlierWidthFieldNumber = 22;

	private static readonly float InlierWidthDefaultValue = 0f;

	private float inlierWidth_;

	public const int InlierHeightFieldNumber = 23;

	private static readonly float InlierHeightDefaultValue = 0f;

	private float inlierHeight_;

	public const int InlierIdsFieldNumber = 26;

	private static readonly FieldCodec<uint> _repeated_inlierIds_codec = FieldCodec.ForUInt32(210u);

	private readonly RepeatedField<uint> inlierIds_ = new RepeatedField<uint>();

	public const int InlierIdMatchPosFieldNumber = 31;

	private static readonly FieldCodec<uint> _repeated_inlierIdMatchPos_codec = FieldCodec.ForUInt32(250u);

	private readonly RepeatedField<uint> inlierIdMatchPos_ = new RepeatedField<uint>();

	public const int InlierLengthFieldNumber = 27;

	private static readonly FieldCodec<uint> _repeated_inlierLength_codec = FieldCodec.ForUInt32(218u);

	private readonly RepeatedField<uint> inlierLength_ = new RepeatedField<uint>();

	public const int OutlierIdsFieldNumber = 28;

	private static readonly FieldCodec<uint> _repeated_outlierIds_codec = FieldCodec.ForUInt32(226u);

	private readonly RepeatedField<uint> outlierIds_ = new RepeatedField<uint>();

	public const int OutlierIdMatchPosFieldNumber = 32;

	private static readonly FieldCodec<uint> _repeated_outlierIdMatchPos_codec = FieldCodec.ForUInt32(258u);

	private readonly RepeatedField<uint> outlierIdMatchPos_ = new RepeatedField<uint>();

	public const int TrackingConfidenceFieldNumber = 33;

	private static readonly float TrackingConfidenceDefaultValue = 0f;

	private float trackingConfidence_;

	public const int InternalFieldNumber = 29;

	private MotionBoxInternalState internal_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotionBoxState> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TrackingReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PosX
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return posX_;
			}
			return PosXDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			posX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPosX => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PosY
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return posY_;
			}
			return PosYDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			posY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPosY => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Width
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return width_;
			}
			return WidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			width_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWidth => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Height
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return height_;
			}
			return HeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			height_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeight => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Scale
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return scale_;
			}
			return ScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			scale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScale => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Rotation
	{
		get
		{
			if (((uint)_hasBits0 & 0x100000u) != 0)
			{
				return rotation_;
			}
			return RotationDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			rotation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRotation => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Quad Quad
	{
		get
		{
			return quad_;
		}
		set
		{
			quad_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AspectRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x400000u) != 0)
			{
				return aspectRatio_;
			}
			return AspectRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 4194304;
			aspectRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAspectRatio => (_hasBits0 & 0x400000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RequestGrouping
	{
		get
		{
			if (((uint)_hasBits0 & 0x800000u) != 0)
			{
				return requestGrouping_;
			}
			return RequestGroupingDefaultValue;
		}
		set
		{
			_hasBits0 |= 8388608;
			requestGrouping_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRequestGrouping => (_hasBits0 & 0x800000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Homography PnpHomography
	{
		get
		{
			return pnpHomography_;
		}
		set
		{
			pnpHomography_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dx
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return dx_;
			}
			return DxDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			dx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDx => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Dy
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return dy_;
			}
			return DyDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			dy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDy => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float KineticEnergy
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return kineticEnergy_;
			}
			return KineticEnergyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			kineticEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKineticEnergy => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PriorWeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return priorWeight_;
			}
			return PriorWeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			priorWeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPriorWeight => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.TrackStatus TrackStatus
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return trackStatus_;
			}
			return TrackStatusDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			trackStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackStatus => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpatialPriorGridSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return spatialPriorGridSize_;
			}
			return SpatialPriorGridSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			spatialPriorGridSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSpatialPriorGridSize => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> SpatialPrior => spatialPrior_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> SpatialConfidence => spatialConfidence_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PriorDiff
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return priorDiff_;
			}
			return PriorDiffDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			priorDiff_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPriorDiff => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MotionDisparity
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return motionDisparity_;
			}
			return MotionDisparityDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			motionDisparity_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMotionDisparity => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BackgroundDiscrimination
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return backgroundDiscrimination_;
			}
			return BackgroundDiscriminationDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			backgroundDiscrimination_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBackgroundDiscrimination => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierCenterX
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return inlierCenterX_;
			}
			return InlierCenterXDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			inlierCenterX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierCenterX => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierCenterY
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return inlierCenterY_;
			}
			return InlierCenterYDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			inlierCenterY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierCenterY => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierSum
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000u) != 0)
			{
				return inlierSum_;
			}
			return InlierSumDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			inlierSum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierSum => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000u) != 0)
			{
				return inlierRatio_;
			}
			return InlierRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			inlierRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierRatio => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierWidth
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000u) != 0)
			{
				return inlierWidth_;
			}
			return InlierWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			inlierWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierWidth => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float InlierHeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000u) != 0)
			{
				return inlierHeight_;
			}
			return InlierHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			inlierHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInlierHeight => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> InlierIds => inlierIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> InlierIdMatchPos => inlierIdMatchPos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> InlierLength => inlierLength_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OutlierIds => outlierIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OutlierIdMatchPos => outlierIdMatchPos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TrackingConfidence
	{
		get
		{
			if (((uint)_hasBits0 & 0x200000u) != 0)
			{
				return trackingConfidence_;
			}
			return TrackingConfidenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 2097152;
			trackingConfidence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackingConfidence => (_hasBits0 & 0x200000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionBoxInternalState Internal
	{
		get
		{
			return internal_;
		}
		set
		{
			internal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionBoxState()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionBoxState(MotionBoxState other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		posX_ = other.posX_;
		posY_ = other.posY_;
		width_ = other.width_;
		height_ = other.height_;
		scale_ = other.scale_;
		rotation_ = other.rotation_;
		quad_ = ((other.quad_ != null) ? other.quad_.Clone() : null);
		aspectRatio_ = other.aspectRatio_;
		requestGrouping_ = other.requestGrouping_;
		pnpHomography_ = ((other.pnpHomography_ != null) ? other.pnpHomography_.Clone() : null);
		dx_ = other.dx_;
		dy_ = other.dy_;
		kineticEnergy_ = other.kineticEnergy_;
		priorWeight_ = other.priorWeight_;
		trackStatus_ = other.trackStatus_;
		spatialPriorGridSize_ = other.spatialPriorGridSize_;
		spatialPrior_ = other.spatialPrior_.Clone();
		spatialConfidence_ = other.spatialConfidence_.Clone();
		priorDiff_ = other.priorDiff_;
		motionDisparity_ = other.motionDisparity_;
		backgroundDiscrimination_ = other.backgroundDiscrimination_;
		inlierCenterX_ = other.inlierCenterX_;
		inlierCenterY_ = other.inlierCenterY_;
		inlierSum_ = other.inlierSum_;
		inlierRatio_ = other.inlierRatio_;
		inlierWidth_ = other.inlierWidth_;
		inlierHeight_ = other.inlierHeight_;
		inlierIds_ = other.inlierIds_.Clone();
		inlierIdMatchPos_ = other.inlierIdMatchPos_.Clone();
		inlierLength_ = other.inlierLength_.Clone();
		outlierIds_ = other.outlierIds_.Clone();
		outlierIdMatchPos_ = other.outlierIdMatchPos_.Clone();
		trackingConfidence_ = other.trackingConfidence_;
		internal_ = ((other.internal_ != null) ? other.internal_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionBoxState Clone()
	{
		return new MotionBoxState(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPosX()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPosY()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWidth()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeight()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScale()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRotation()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAspectRatio()
	{
		_hasBits0 &= -4194305;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRequestGrouping()
	{
		_hasBits0 &= -8388609;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDx()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDy()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKineticEnergy()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPriorWeight()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackStatus()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSpatialPriorGridSize()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPriorDiff()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMotionDisparity()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBackgroundDiscrimination()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierCenterX()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierCenterY()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierSum()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierRatio()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierWidth()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInlierHeight()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackingConfidence()
	{
		_hasBits0 &= -2097153;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotionBoxState);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotionBoxState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosX, other.PosX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PosY, other.PosY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Width, other.Width))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Height, other.Height))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Scale, other.Scale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (!object.Equals(Quad, other.Quad))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AspectRatio, other.AspectRatio))
		{
			return false;
		}
		if (RequestGrouping != other.RequestGrouping)
		{
			return false;
		}
		if (!object.Equals(PnpHomography, other.PnpHomography))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dx, other.Dx))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Dy, other.Dy))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(KineticEnergy, other.KineticEnergy))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PriorWeight, other.PriorWeight))
		{
			return false;
		}
		if (TrackStatus != other.TrackStatus)
		{
			return false;
		}
		if (SpatialPriorGridSize != other.SpatialPriorGridSize)
		{
			return false;
		}
		if (!spatialPrior_.Equals(other.spatialPrior_))
		{
			return false;
		}
		if (!spatialConfidence_.Equals(other.spatialConfidence_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PriorDiff, other.PriorDiff))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MotionDisparity, other.MotionDisparity))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BackgroundDiscrimination, other.BackgroundDiscrimination))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierCenterX, other.InlierCenterX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierCenterY, other.InlierCenterY))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierSum, other.InlierSum))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierRatio, other.InlierRatio))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierWidth, other.InlierWidth))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(InlierHeight, other.InlierHeight))
		{
			return false;
		}
		if (!inlierIds_.Equals(other.inlierIds_))
		{
			return false;
		}
		if (!inlierIdMatchPos_.Equals(other.inlierIdMatchPos_))
		{
			return false;
		}
		if (!inlierLength_.Equals(other.inlierLength_))
		{
			return false;
		}
		if (!outlierIds_.Equals(other.outlierIds_))
		{
			return false;
		}
		if (!outlierIdMatchPos_.Equals(other.outlierIdMatchPos_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TrackingConfidence, other.TrackingConfidence))
		{
			return false;
		}
		if (!object.Equals(Internal, other.Internal))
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
		if (HasPosX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosX);
		}
		if (HasPosY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PosY);
		}
		if (HasWidth)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Width);
		}
		if (HasHeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Height);
		}
		if (HasScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Scale);
		}
		if (HasRotation)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Rotation);
		}
		if (quad_ != null)
		{
			num ^= Quad.GetHashCode();
		}
		if (HasAspectRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AspectRatio);
		}
		if (HasRequestGrouping)
		{
			num ^= RequestGrouping.GetHashCode();
		}
		if (pnpHomography_ != null)
		{
			num ^= PnpHomography.GetHashCode();
		}
		if (HasDx)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dx);
		}
		if (HasDy)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Dy);
		}
		if (HasKineticEnergy)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(KineticEnergy);
		}
		if (HasPriorWeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PriorWeight);
		}
		if (HasTrackStatus)
		{
			num ^= TrackStatus.GetHashCode();
		}
		if (HasSpatialPriorGridSize)
		{
			num ^= SpatialPriorGridSize.GetHashCode();
		}
		num ^= ((object)spatialPrior_).GetHashCode();
		num ^= ((object)spatialConfidence_).GetHashCode();
		if (HasPriorDiff)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PriorDiff);
		}
		if (HasMotionDisparity)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MotionDisparity);
		}
		if (HasBackgroundDiscrimination)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BackgroundDiscrimination);
		}
		if (HasInlierCenterX)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierCenterX);
		}
		if (HasInlierCenterY)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierCenterY);
		}
		if (HasInlierSum)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierSum);
		}
		if (HasInlierRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierRatio);
		}
		if (HasInlierWidth)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierWidth);
		}
		if (HasInlierHeight)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(InlierHeight);
		}
		num ^= ((object)inlierIds_).GetHashCode();
		num ^= ((object)inlierIdMatchPos_).GetHashCode();
		num ^= ((object)inlierLength_).GetHashCode();
		num ^= ((object)outlierIds_).GetHashCode();
		num ^= ((object)outlierIdMatchPos_).GetHashCode();
		if (HasTrackingConfidence)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TrackingConfidence);
		}
		if (internal_ != null)
		{
			num ^= Internal.GetHashCode();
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
		if (HasPosX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)13);
			((WriteContext)(ref output)).WriteFloat(PosX);
		}
		if (HasPosY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(PosY);
		}
		if (HasWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFloat(Width);
		}
		if (HasHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(Height);
		}
		if (HasScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(Scale);
		}
		if (HasDx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(Dx);
		}
		if (HasDy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(Dy);
		}
		if (HasPriorWeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(PriorWeight);
		}
		if (HasTrackStatus)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteEnum((int)TrackStatus);
		}
		if (HasSpatialPriorGridSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt32(SpatialPriorGridSize);
		}
		spatialPrior_.WriteTo(ref output, _repeated_spatialPrior_codec);
		spatialConfidence_.WriteTo(ref output, _repeated_spatialConfidence_codec);
		if (HasPriorDiff)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)117);
			((WriteContext)(ref output)).WriteFloat(PriorDiff);
		}
		if (HasMotionDisparity)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)125);
			((WriteContext)(ref output)).WriteFloat(MotionDisparity);
		}
		if (HasBackgroundDiscrimination)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)1);
			((WriteContext)(ref output)).WriteFloat(BackgroundDiscrimination);
		}
		if (HasKineticEnergy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)141, (byte)1);
			((WriteContext)(ref output)).WriteFloat(KineticEnergy);
		}
		if (HasInlierCenterX)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)149, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InlierCenterX);
		}
		if (HasInlierCenterY)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)157, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InlierCenterY);
		}
		if (HasInlierWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)181, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InlierWidth);
		}
		if (HasInlierHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)189, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InlierHeight);
		}
		if (HasInlierSum)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)197, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InlierSum);
		}
		if (HasInlierRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)205, (byte)1);
			((WriteContext)(ref output)).WriteFloat(InlierRatio);
		}
		inlierIds_.WriteTo(ref output, _repeated_inlierIds_codec);
		inlierLength_.WriteTo(ref output, _repeated_inlierLength_codec);
		outlierIds_.WriteTo(ref output, _repeated_outlierIds_codec);
		if (internal_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)234, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Internal);
		}
		if (HasRotation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)245, (byte)1);
			((WriteContext)(ref output)).WriteFloat(Rotation);
		}
		inlierIdMatchPos_.WriteTo(ref output, _repeated_inlierIdMatchPos_codec);
		outlierIdMatchPos_.WriteTo(ref output, _repeated_outlierIdMatchPos_codec);
		if (HasTrackingConfidence)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)141, (byte)2);
			((WriteContext)(ref output)).WriteFloat(TrackingConfidence);
		}
		if (quad_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)146, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Quad);
		}
		if (HasAspectRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)157, (byte)2);
			((WriteContext)(ref output)).WriteFloat(AspectRatio);
		}
		if (pnpHomography_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)162, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)PnpHomography);
		}
		if (HasRequestGrouping)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)168, (byte)2);
			((WriteContext)(ref output)).WriteBool(RequestGrouping);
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
		if (HasPosX)
		{
			num += 5;
		}
		if (HasPosY)
		{
			num += 5;
		}
		if (HasWidth)
		{
			num += 5;
		}
		if (HasHeight)
		{
			num += 5;
		}
		if (HasScale)
		{
			num += 5;
		}
		if (HasRotation)
		{
			num += 6;
		}
		if (quad_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Quad);
		}
		if (HasAspectRatio)
		{
			num += 6;
		}
		if (HasRequestGrouping)
		{
			num += 3;
		}
		if (pnpHomography_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PnpHomography);
		}
		if (HasDx)
		{
			num += 5;
		}
		if (HasDy)
		{
			num += 5;
		}
		if (HasKineticEnergy)
		{
			num += 6;
		}
		if (HasPriorWeight)
		{
			num += 5;
		}
		if (HasTrackStatus)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TrackStatus);
		}
		if (HasSpatialPriorGridSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpatialPriorGridSize);
		}
		num += spatialPrior_.CalculateSize(_repeated_spatialPrior_codec);
		num += spatialConfidence_.CalculateSize(_repeated_spatialConfidence_codec);
		if (HasPriorDiff)
		{
			num += 5;
		}
		if (HasMotionDisparity)
		{
			num += 5;
		}
		if (HasBackgroundDiscrimination)
		{
			num += 6;
		}
		if (HasInlierCenterX)
		{
			num += 6;
		}
		if (HasInlierCenterY)
		{
			num += 6;
		}
		if (HasInlierSum)
		{
			num += 6;
		}
		if (HasInlierRatio)
		{
			num += 6;
		}
		if (HasInlierWidth)
		{
			num += 6;
		}
		if (HasInlierHeight)
		{
			num += 6;
		}
		num += inlierIds_.CalculateSize(_repeated_inlierIds_codec);
		num += inlierIdMatchPos_.CalculateSize(_repeated_inlierIdMatchPos_codec);
		num += inlierLength_.CalculateSize(_repeated_inlierLength_codec);
		num += outlierIds_.CalculateSize(_repeated_outlierIds_codec);
		num += outlierIdMatchPos_.CalculateSize(_repeated_outlierIdMatchPos_codec);
		if (HasTrackingConfidence)
		{
			num += 6;
		}
		if (internal_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Internal);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotionBoxState other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasPosX)
		{
			PosX = other.PosX;
		}
		if (other.HasPosY)
		{
			PosY = other.PosY;
		}
		if (other.HasWidth)
		{
			Width = other.Width;
		}
		if (other.HasHeight)
		{
			Height = other.Height;
		}
		if (other.HasScale)
		{
			Scale = other.Scale;
		}
		if (other.HasRotation)
		{
			Rotation = other.Rotation;
		}
		if (other.quad_ != null)
		{
			if (quad_ == null)
			{
				Quad = new Types.Quad();
			}
			Quad.MergeFrom(other.Quad);
		}
		if (other.HasAspectRatio)
		{
			AspectRatio = other.AspectRatio;
		}
		if (other.HasRequestGrouping)
		{
			RequestGrouping = other.RequestGrouping;
		}
		if (other.pnpHomography_ != null)
		{
			if (pnpHomography_ == null)
			{
				PnpHomography = new Homography();
			}
			PnpHomography.MergeFrom(other.PnpHomography);
		}
		if (other.HasDx)
		{
			Dx = other.Dx;
		}
		if (other.HasDy)
		{
			Dy = other.Dy;
		}
		if (other.HasKineticEnergy)
		{
			KineticEnergy = other.KineticEnergy;
		}
		if (other.HasPriorWeight)
		{
			PriorWeight = other.PriorWeight;
		}
		if (other.HasTrackStatus)
		{
			TrackStatus = other.TrackStatus;
		}
		if (other.HasSpatialPriorGridSize)
		{
			SpatialPriorGridSize = other.SpatialPriorGridSize;
		}
		spatialPrior_.Add((IEnumerable<float>)other.spatialPrior_);
		spatialConfidence_.Add((IEnumerable<float>)other.spatialConfidence_);
		if (other.HasPriorDiff)
		{
			PriorDiff = other.PriorDiff;
		}
		if (other.HasMotionDisparity)
		{
			MotionDisparity = other.MotionDisparity;
		}
		if (other.HasBackgroundDiscrimination)
		{
			BackgroundDiscrimination = other.BackgroundDiscrimination;
		}
		if (other.HasInlierCenterX)
		{
			InlierCenterX = other.InlierCenterX;
		}
		if (other.HasInlierCenterY)
		{
			InlierCenterY = other.InlierCenterY;
		}
		if (other.HasInlierSum)
		{
			InlierSum = other.InlierSum;
		}
		if (other.HasInlierRatio)
		{
			InlierRatio = other.InlierRatio;
		}
		if (other.HasInlierWidth)
		{
			InlierWidth = other.InlierWidth;
		}
		if (other.HasInlierHeight)
		{
			InlierHeight = other.InlierHeight;
		}
		inlierIds_.Add((IEnumerable<uint>)other.inlierIds_);
		inlierIdMatchPos_.Add((IEnumerable<uint>)other.inlierIdMatchPos_);
		inlierLength_.Add((IEnumerable<uint>)other.inlierLength_);
		outlierIds_.Add((IEnumerable<uint>)other.outlierIds_);
		outlierIdMatchPos_.Add((IEnumerable<uint>)other.outlierIdMatchPos_);
		if (other.HasTrackingConfidence)
		{
			TrackingConfidence = other.TrackingConfidence;
		}
		if (other.internal_ != null)
		{
			if (internal_ == null)
			{
				Internal = new MotionBoxInternalState();
			}
			Internal.MergeFrom(other.Internal);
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
			case 13u:
				PosX = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 21u:
				PosY = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 29u:
				Width = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 37u:
				Height = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				Scale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				Dx = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 69u:
				Dy = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 77u:
				PriorWeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 80u:
				TrackStatus = (Types.TrackStatus)((ParseContext)(ref input)).ReadEnum();
				break;
			case 88u:
				SpatialPriorGridSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 98u:
			case 101u:
				spatialPrior_.AddEntriesFrom(ref input, _repeated_spatialPrior_codec);
				break;
			case 106u:
			case 109u:
				spatialConfidence_.AddEntriesFrom(ref input, _repeated_spatialConfidence_codec);
				break;
			case 117u:
				PriorDiff = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 125u:
				MotionDisparity = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 133u:
				BackgroundDiscrimination = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 141u:
				KineticEnergy = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 149u:
				InlierCenterX = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 157u:
				InlierCenterY = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 181u:
				InlierWidth = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 189u:
				InlierHeight = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 197u:
				InlierSum = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 205u:
				InlierRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 208u:
			case 210u:
				inlierIds_.AddEntriesFrom(ref input, _repeated_inlierIds_codec);
				break;
			case 216u:
			case 218u:
				inlierLength_.AddEntriesFrom(ref input, _repeated_inlierLength_codec);
				break;
			case 224u:
			case 226u:
				outlierIds_.AddEntriesFrom(ref input, _repeated_outlierIds_codec);
				break;
			case 234u:
				if (internal_ == null)
				{
					Internal = new MotionBoxInternalState();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Internal);
				break;
			case 245u:
				Rotation = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 248u:
			case 250u:
				inlierIdMatchPos_.AddEntriesFrom(ref input, _repeated_inlierIdMatchPos_codec);
				break;
			case 256u:
			case 258u:
				outlierIdMatchPos_.AddEntriesFrom(ref input, _repeated_outlierIdMatchPos_codec);
				break;
			case 269u:
				TrackingConfidence = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 274u:
				if (quad_ == null)
				{
					Quad = new Types.Quad();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Quad);
				break;
			case 285u:
				AspectRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 290u:
				if (pnpHomography_ == null)
				{
					PnpHomography = new Homography();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)PnpHomography);
				break;
			case 296u:
				RequestGrouping = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
