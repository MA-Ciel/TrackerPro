using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RegionFlowComputationOptions : IExtendableMessage<RegionFlowComputationOptions>, IMessage<RegionFlowComputationOptions>, IMessage, IEquatable<RegionFlowComputationOptions>, IDeepCloneable<RegionFlowComputationOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum IrlsInitialization
		{
			[OriginalName("INIT_UNIFORM")]
			InitUniform = 1,
			[OriginalName("INIT_CONSISTENCY")]
			InitConsistency
		}

		public enum DownsampleMode
		{
			[OriginalName("DOWNSAMPLE_NONE")]
			DownsampleNone = 1,
			[OriginalName("DOWNSAMPLE_TO_MAX_SIZE")]
			DownsampleToMaxSize,
			[OriginalName("DOWNSAMPLE_BY_FACTOR")]
			DownsampleByFactor,
			[OriginalName("DOWNSAMPLE_BY_SCHEDULE")]
			DownsampleBySchedule,
			[OriginalName("DOWNSAMPLE_TO_MIN_SIZE")]
			DownsampleToMinSize,
			[OriginalName("DOWNSAMPLE_TO_INPUT_SIZE")]
			DownsampleToInputSize
		}

		public enum GainCorrectMode
		{
			[OriginalName("GAIN_CORRECT_DEFAULT_USER")]
			GainCorrectDefaultUser = 1,
			[OriginalName("GAIN_CORRECT_VIDEO")]
			GainCorrectVideo,
			[OriginalName("GAIN_CORRECT_HDR")]
			GainCorrectHdr,
			[OriginalName("GAIN_CORRECT_PHOTO_BURST")]
			GainCorrectPhotoBurst
		}

		public enum ImageFormat
		{
			[OriginalName("FORMAT_GRAYSCALE")]
			FormatGrayscale = 1,
			[OriginalName("FORMAT_RGB")]
			FormatRgb,
			[OriginalName("FORMAT_RGBA")]
			FormatRgba,
			[OriginalName("FORMAT_BGR")]
			FormatBgr,
			[OriginalName("FORMAT_BGRA")]
			FormatBgra
		}

		public enum DescriptorExtractorType
		{
			[OriginalName("ORB")]
			Orb
		}

		public sealed class DownSampleSchedule : IMessage<DownSampleSchedule>, IMessage, IEquatable<DownSampleSchedule>, IDeepCloneable<DownSampleSchedule>, IBufferMessage
		{
			private static readonly MessageParser<DownSampleSchedule> _parser = new MessageParser<DownSampleSchedule>((Func<DownSampleSchedule>)(() => new DownSampleSchedule()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int DownsampleFactor360PFieldNumber = 1;

			private static readonly float DownsampleFactor360PDefaultValue = 1f;

			private float downsampleFactor360P_;

			public const int DownsampleFactor480PFieldNumber = 2;

			private static readonly float DownsampleFactor480PDefaultValue = 1f;

			private float downsampleFactor480P_;

			public const int DownsampleFactor720PFieldNumber = 3;

			private static readonly float DownsampleFactor720PDefaultValue = 2f;

			private float downsampleFactor720P_;

			public const int DownsampleFactor1080PFieldNumber = 4;

			private static readonly float DownsampleFactor1080PDefaultValue = 2f;

			private float downsampleFactor1080P_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DownSampleSchedule> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RegionFlowComputationOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float DownsampleFactor360P
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return downsampleFactor360P_;
					}
					return DownsampleFactor360PDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					downsampleFactor360P_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDownsampleFactor360P => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float DownsampleFactor480P
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return downsampleFactor480P_;
					}
					return DownsampleFactor480PDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					downsampleFactor480P_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDownsampleFactor480P => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float DownsampleFactor720P
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return downsampleFactor720P_;
					}
					return DownsampleFactor720PDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					downsampleFactor720P_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDownsampleFactor720P => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float DownsampleFactor1080P
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return downsampleFactor1080P_;
					}
					return DownsampleFactor1080PDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					downsampleFactor1080P_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDownsampleFactor1080P => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DownSampleSchedule()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DownSampleSchedule(DownSampleSchedule other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				downsampleFactor360P_ = other.downsampleFactor360P_;
				downsampleFactor480P_ = other.downsampleFactor480P_;
				downsampleFactor720P_ = other.downsampleFactor720P_;
				downsampleFactor1080P_ = other.downsampleFactor1080P_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DownSampleSchedule Clone()
			{
				return new DownSampleSchedule(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDownsampleFactor360P()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDownsampleFactor480P()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDownsampleFactor720P()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDownsampleFactor1080P()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as DownSampleSchedule);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DownSampleSchedule other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DownsampleFactor360P, other.DownsampleFactor360P))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DownsampleFactor480P, other.DownsampleFactor480P))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DownsampleFactor720P, other.DownsampleFactor720P))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DownsampleFactor1080P, other.DownsampleFactor1080P))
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
				if (HasDownsampleFactor360P)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DownsampleFactor360P);
				}
				if (HasDownsampleFactor480P)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DownsampleFactor480P);
				}
				if (HasDownsampleFactor720P)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DownsampleFactor720P);
				}
				if (HasDownsampleFactor1080P)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DownsampleFactor1080P);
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
				if (HasDownsampleFactor360P)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(DownsampleFactor360P);
				}
				if (HasDownsampleFactor480P)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(DownsampleFactor480P);
				}
				if (HasDownsampleFactor720P)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(DownsampleFactor720P);
				}
				if (HasDownsampleFactor1080P)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(DownsampleFactor1080P);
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
				if (HasDownsampleFactor360P)
				{
					num += 5;
				}
				if (HasDownsampleFactor480P)
				{
					num += 5;
				}
				if (HasDownsampleFactor720P)
				{
					num += 5;
				}
				if (HasDownsampleFactor1080P)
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
			public void MergeFrom(DownSampleSchedule other)
			{
				if (other != null)
				{
					if (other.HasDownsampleFactor360P)
					{
						DownsampleFactor360P = other.DownsampleFactor360P;
					}
					if (other.HasDownsampleFactor480P)
					{
						DownsampleFactor480P = other.DownsampleFactor480P;
					}
					if (other.HasDownsampleFactor720P)
					{
						DownsampleFactor720P = other.DownsampleFactor720P;
					}
					if (other.HasDownsampleFactor1080P)
					{
						DownsampleFactor1080P = other.DownsampleFactor1080P;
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
						DownsampleFactor360P = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						DownsampleFactor480P = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						DownsampleFactor720P = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						DownsampleFactor1080P = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class BlurScoreOptions : IMessage<BlurScoreOptions>, IMessage, IEquatable<BlurScoreOptions>, IDeepCloneable<BlurScoreOptions>, IBufferMessage
		{
			private static readonly MessageParser<BlurScoreOptions> _parser = new MessageParser<BlurScoreOptions>((Func<BlurScoreOptions>)(() => new BlurScoreOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int BoxFilterDiamFieldNumber = 1;

			private static readonly int BoxFilterDiamDefaultValue = 3;

			private int boxFilterDiam_;

			public const int RelativeCornernessThresholdFieldNumber = 2;

			private static readonly float RelativeCornernessThresholdDefaultValue = 0.03f;

			private float relativeCornernessThreshold_;

			public const int AbsoluteCornernessThresholdFieldNumber = 3;

			private static readonly float AbsoluteCornernessThresholdDefaultValue = 0.0001f;

			private float absoluteCornernessThreshold_;

			public const int MedianPercentileFieldNumber = 5;

			private static readonly float MedianPercentileDefaultValue = 0.85f;

			private float medianPercentile_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BlurScoreOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RegionFlowComputationOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int BoxFilterDiam
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return boxFilterDiam_;
					}
					return BoxFilterDiamDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					boxFilterDiam_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBoxFilterDiam => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float RelativeCornernessThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return relativeCornernessThreshold_;
					}
					return RelativeCornernessThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					relativeCornernessThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRelativeCornernessThreshold => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float AbsoluteCornernessThreshold
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return absoluteCornernessThreshold_;
					}
					return AbsoluteCornernessThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					absoluteCornernessThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasAbsoluteCornernessThreshold => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float MedianPercentile
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return medianPercentile_;
					}
					return MedianPercentileDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					medianPercentile_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMedianPercentile => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BlurScoreOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BlurScoreOptions(BlurScoreOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				boxFilterDiam_ = other.boxFilterDiam_;
				relativeCornernessThreshold_ = other.relativeCornernessThreshold_;
				absoluteCornernessThreshold_ = other.absoluteCornernessThreshold_;
				medianPercentile_ = other.medianPercentile_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BlurScoreOptions Clone()
			{
				return new BlurScoreOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBoxFilterDiam()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRelativeCornernessThreshold()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearAbsoluteCornernessThreshold()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMedianPercentile()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as BlurScoreOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BlurScoreOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (BoxFilterDiam != other.BoxFilterDiam)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RelativeCornernessThreshold, other.RelativeCornernessThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AbsoluteCornernessThreshold, other.AbsoluteCornernessThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MedianPercentile, other.MedianPercentile))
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
				if (HasBoxFilterDiam)
				{
					num ^= BoxFilterDiam.GetHashCode();
				}
				if (HasRelativeCornernessThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RelativeCornernessThreshold);
				}
				if (HasAbsoluteCornernessThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AbsoluteCornernessThreshold);
				}
				if (HasMedianPercentile)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MedianPercentile);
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
				if (HasBoxFilterDiam)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(BoxFilterDiam);
				}
				if (HasRelativeCornernessThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(RelativeCornernessThreshold);
				}
				if (HasAbsoluteCornernessThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(AbsoluteCornernessThreshold);
				}
				if (HasMedianPercentile)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(MedianPercentile);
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
				if (HasBoxFilterDiam)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BoxFilterDiam);
				}
				if (HasRelativeCornernessThreshold)
				{
					num += 5;
				}
				if (HasAbsoluteCornernessThreshold)
				{
					num += 5;
				}
				if (HasMedianPercentile)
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
			public void MergeFrom(BlurScoreOptions other)
			{
				if (other != null)
				{
					if (other.HasBoxFilterDiam)
					{
						BoxFilterDiam = other.BoxFilterDiam;
					}
					if (other.HasRelativeCornernessThreshold)
					{
						RelativeCornernessThreshold = other.RelativeCornernessThreshold;
					}
					if (other.HasAbsoluteCornernessThreshold)
					{
						AbsoluteCornernessThreshold = other.AbsoluteCornernessThreshold;
					}
					if (other.HasMedianPercentile)
					{
						MedianPercentile = other.MedianPercentile;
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
						BoxFilterDiam = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 21u:
						RelativeCornernessThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						AbsoluteCornernessThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 45u:
						MedianPercentile = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class VisualConsistencyOptions : IMessage<VisualConsistencyOptions>, IMessage, IEquatable<VisualConsistencyOptions>, IDeepCloneable<VisualConsistencyOptions>, IBufferMessage
		{
			private static readonly MessageParser<VisualConsistencyOptions> _parser = new MessageParser<VisualConsistencyOptions>((Func<VisualConsistencyOptions>)(() => new VisualConsistencyOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ComputeConsistencyFieldNumber = 1;

			private static readonly bool ComputeConsistencyDefaultValue = true;

			private bool computeConsistency_;

			public const int TinyImageDimensionFieldNumber = 2;

			private static readonly int TinyImageDimensionDefaultValue = 20;

			private int tinyImageDimension_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<VisualConsistencyOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RegionFlowComputationOptions.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool ComputeConsistency
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return computeConsistency_;
					}
					return ComputeConsistencyDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					computeConsistency_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasComputeConsistency => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int TinyImageDimension
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return tinyImageDimension_;
					}
					return TinyImageDimensionDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					tinyImageDimension_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTinyImageDimension => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisualConsistencyOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisualConsistencyOptions(VisualConsistencyOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				computeConsistency_ = other.computeConsistency_;
				tinyImageDimension_ = other.tinyImageDimension_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisualConsistencyOptions Clone()
			{
				return new VisualConsistencyOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearComputeConsistency()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTinyImageDimension()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as VisualConsistencyOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(VisualConsistencyOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (ComputeConsistency != other.ComputeConsistency)
				{
					return false;
				}
				if (TinyImageDimension != other.TinyImageDimension)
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
				if (HasComputeConsistency)
				{
					num ^= ComputeConsistency.GetHashCode();
				}
				if (HasTinyImageDimension)
				{
					num ^= TinyImageDimension.GetHashCode();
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
				if (HasComputeConsistency)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteBool(ComputeConsistency);
				}
				if (HasTinyImageDimension)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(TinyImageDimension);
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
				if (HasComputeConsistency)
				{
					num += 2;
				}
				if (HasTinyImageDimension)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(TinyImageDimension);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(VisualConsistencyOptions other)
			{
				if (other != null)
				{
					if (other.HasComputeConsistency)
					{
						ComputeConsistency = other.ComputeConsistency;
					}
					if (other.HasTinyImageDimension)
					{
						TinyImageDimension = other.TinyImageDimension;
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
						ComputeConsistency = ((ParseContext)(ref input)).ReadBool();
						break;
					case 16u:
						TinyImageDimension = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<RegionFlowComputationOptions> _parser = new MessageParser<RegionFlowComputationOptions>((Func<RegionFlowComputationOptions>)(() => new RegionFlowComputationOptions()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<RegionFlowComputationOptions> _extensions;

	private int _hasBits0;

	private int _hasBits1;

	public const int TrackingOptionsFieldNumber = 1;

	private TrackingOptions trackingOptions_;

	public const int MinFeatureInliersFieldNumber = 2;

	private static readonly int MinFeatureInliersDefaultValue = 3;

	private int minFeatureInliers_;

	public const int RelativeMinFeatureInliersFieldNumber = 46;

	private static readonly float RelativeMinFeatureInliersDefaultValue = 0.2f;

	private float relativeMinFeatureInliers_;

	public const int PreBlurSigmaFieldNumber = 33;

	private static readonly float PreBlurSigmaDefaultValue = 0.8f;

	private float preBlurSigma_;

	public const int RansacRoundsPerRegionFieldNumber = 3;

	private static readonly int RansacRoundsPerRegionDefaultValue = 15;

	private int ransacRoundsPerRegion_;

	public const int AbsoluteInlierErrorThresholdFieldNumber = 4;

	private static readonly float AbsoluteInlierErrorThresholdDefaultValue = 2f;

	private float absoluteInlierErrorThreshold_;

	public const int FracInlierErrorThresholdFieldNumber = 52;

	private static readonly float FracInlierErrorThresholdDefaultValue = 0f;

	private float fracInlierErrorThreshold_;

	public const int RelativeInlierErrorThresholdFieldNumber = 44;

	private static readonly float RelativeInlierErrorThresholdDefaultValue = 0.1f;

	private float relativeInlierErrorThreshold_;

	public const int TopInlierSetsFieldNumber = 45;

	private static readonly int TopInlierSetsDefaultValue = 2;

	private int topInlierSets_;

	public const int NoEstimationModeFieldNumber = 40;

	private static readonly bool NoEstimationModeDefaultValue = false;

	private bool noEstimationMode_;

	public const int FastEstimationBlockSizeFieldNumber = 6;

	private static readonly float FastEstimationBlockSizeDefaultValue = 0.25f;

	private float fastEstimationBlockSize_;

	public const int FastEstimationMinBlockSizeFieldNumber = 25;

	private static readonly int FastEstimationMinBlockSizeDefaultValue = 100;

	private int fastEstimationMinBlockSize_;

	public const int FastEstimationOverlapGridsFieldNumber = 22;

	private static readonly int FastEstimationOverlapGridsDefaultValue = 3;

	private int fastEstimationOverlapGrids_;

	public const int MaxMagnitudeThresholdRatioFieldNumber = 23;

	private static readonly float MaxMagnitudeThresholdRatioDefaultValue = 0.2f;

	private float maxMagnitudeThresholdRatio_;

	public const int MedianMagnitudeBoundsFieldNumber = 51;

	private static readonly float MedianMagnitudeBoundsDefaultValue = 0f;

	private float medianMagnitudeBounds_;

	public const int IrlsInitializationFieldNumber = 49;

	private static readonly Types.IrlsInitialization IrlsInitializationDefaultValue = Types.IrlsInitialization.InitConsistency;

	private Types.IrlsInitialization irlsInitialization_;

	public const int DownsampleModeFieldNumber = 11;

	private static readonly Types.DownsampleMode DownsampleModeDefaultValue = Types.DownsampleMode.DownsampleNone;

	private Types.DownsampleMode downsampleMode_;

	public const int DownsamplingSizeFieldNumber = 12;

	private static readonly int DownsamplingSizeDefaultValue = 256;

	private int downsamplingSize_;

	public const int DownsampleFactorFieldNumber = 18;

	private static readonly float DownsampleFactorDefaultValue = 2f;

	private float downsampleFactor_;

	public const int RoundDownsampleFactorFieldNumber = 62;

	private static readonly bool RoundDownsampleFactorDefaultValue = false;

	private bool roundDownsampleFactor_;

	public const int DownsampleScheduleFieldNumber = 19;

	private Types.DownSampleSchedule downsampleSchedule_;

	public const int MinFeatureRequirementFieldNumber = 13;

	private static readonly int MinFeatureRequirementDefaultValue = 20;

	private int minFeatureRequirement_;

	public const int MinFeatureCoverFieldNumber = 14;

	private static readonly float MinFeatureCoverDefaultValue = 0.15f;

	private float minFeatureCover_;

	public const int MinFeatureCoverGridFieldNumber = 20;

	private static readonly int MinFeatureCoverGridDefaultValue = 8;

	private int minFeatureCoverGrid_;

	public const int ComputeBlurScoreFieldNumber = 17;

	private static readonly bool ComputeBlurScoreDefaultValue = false;

	private bool computeBlurScore_;

	public const int BlurScoreOptionsFieldNumber = 31;

	private Types.BlurScoreOptions blurScoreOptions_;

	public const int VisualConsistencyOptionsFieldNumber = 55;

	private Types.VisualConsistencyOptions visualConsistencyOptions_;

	public const int PatchDescriptorRadiusFieldNumber = 21;

	private static readonly int PatchDescriptorRadiusDefaultValue = 3;

	private int patchDescriptorRadius_;

	public const int DistanceFromBorderFieldNumber = 50;

	private static readonly int DistanceFromBorderDefaultValue = 3;

	private int distanceFromBorder_;

	public const int CornerResponseScaleFieldNumber = 26;

	private static readonly float CornerResponseScaleDefaultValue = 1500f;

	private float cornerResponseScale_;

	public const int VerifyFeaturesFieldNumber = 27;

	private static readonly bool VerifyFeaturesDefaultValue = false;

	private bool verifyFeatures_;

	public const int VerificationDistanceFieldNumber = 28;

	private static readonly float VerificationDistanceDefaultValue = 0.5f;

	private float verificationDistance_;

	public const int VerifyLongFeaturesFieldNumber = 53;

	private static readonly bool VerifyLongFeaturesDefaultValue = true;

	private bool verifyLongFeatures_;

	public const int LongFeatureVerificationThresholdFieldNumber = 54;

	private static readonly float LongFeatureVerificationThresholdDefaultValue = 0.04f;

	private float longFeatureVerificationThreshold_;

	public const int MaxLongFeatureAccelerationFieldNumber = 56;

	private static readonly float MaxLongFeatureAccelerationDefaultValue = 5f;

	private float maxLongFeatureAcceleration_;

	public const int VerifyLongFeatureAccelerationFieldNumber = 63;

	private static readonly bool VerifyLongFeatureAccelerationDefaultValue = false;

	private bool verifyLongFeatureAcceleration_;

	public const int VerifyLongFeatureTriggerRatioFieldNumber = 64;

	private static readonly float VerifyLongFeatureTriggerRatioDefaultValue = 0f;

	private float verifyLongFeatureTriggerRatio_;

	public const int HistogramEqualizationFieldNumber = 57;

	private static readonly bool HistogramEqualizationDefaultValue = false;

	private bool histogramEqualization_;

	public const int UseSyntheticZeroMotionTracksAllFramesFieldNumber = 34;

	private static readonly bool UseSyntheticZeroMotionTracksAllFramesDefaultValue = false;

	private bool useSyntheticZeroMotionTracksAllFrames_;

	public const int UseSyntheticZeroMotionTracksFirstFrameFieldNumber = 35;

	private static readonly bool UseSyntheticZeroMotionTracksFirstFrameDefaultValue = false;

	private bool useSyntheticZeroMotionTracksFirstFrame_;

	public const int GainCorrectionFieldNumber = 36;

	private static readonly bool GainCorrectionDefaultValue = false;

	private bool gainCorrection_;

	public const int FastGainCorrectionFieldNumber = 61;

	private static readonly bool FastGainCorrectionDefaultValue = false;

	private bool fastGainCorrection_;

	public const int GainCorrectionMultipleHypothesesFieldNumber = 47;

	private static readonly bool GainCorrectionMultipleHypothesesDefaultValue = true;

	private bool gainCorrectionMultipleHypotheses_;

	public const int GainCorrectionInlierImprovementFracFieldNumber = 48;

	private static readonly float GainCorrectionInlierImprovementFracDefaultValue = 0.1f;

	private float gainCorrectionInlierImprovementFrac_;

	public const int GainCorrectionBrightReferenceFieldNumber = 59;

	private static readonly bool GainCorrectionBrightReferenceDefaultValue = false;

	private bool gainCorrectionBrightReference_;

	public const int GainCorrectionTriggeringRatioFieldNumber = 60;

	private static readonly float GainCorrectionTriggeringRatioDefaultValue = 0f;

	private float gainCorrectionTriggeringRatio_;

	public const int FracGainFeatureSizeFieldNumber = 37;

	private static readonly float FracGainFeatureSizeDefaultValue = 0.3f;

	private float fracGainFeatureSize_;

	public const int FracGainStepFieldNumber = 38;

	private static readonly float FracGainStepDefaultValue = 0.1f;

	private float fracGainStep_;

	public const int GainCorrectModeFieldNumber = 41;

	private static readonly Types.GainCorrectMode GainCorrectModeDefaultValue = Types.GainCorrectMode.GainCorrectDefaultUser;

	private Types.GainCorrectMode gainCorrectMode_;

	public const int GainBiasBoundsFieldNumber = 39;

	private ToneEstimationOptions.Types.GainBiasBounds gainBiasBounds_;

	public const int ImageFormatFieldNumber = 58;

	private static readonly Types.ImageFormat ImageFormatDefaultValue = Types.ImageFormat.FormatRgb;

	private Types.ImageFormat imageFormat_;

	public const int DescriptorExtractorTypeFieldNumber = 65;

	private static readonly Types.DescriptorExtractorType DescriptorExtractorTypeDefaultValue = Types.DescriptorExtractorType.Orb;

	private Types.DescriptorExtractorType descriptorExtractorType_;

	public const int ComputeDerivativeInPyramidFieldNumber = 66;

	private static readonly bool ComputeDerivativeInPyramidDefaultValue = true;

	private bool computeDerivativeInPyramid_;

	private ExtensionSet<RegionFlowComputationOptions> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RegionFlowComputationOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RegionFlowComputationReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingOptions TrackingOptions
	{
		get
		{
			return trackingOptions_;
		}
		set
		{
			trackingOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinFeatureInliers
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return minFeatureInliers_;
			}
			return MinFeatureInliersDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			minFeatureInliers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinFeatureInliers => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RelativeMinFeatureInliers
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000000u) != 0)
			{
				return relativeMinFeatureInliers_;
			}
			return RelativeMinFeatureInliersDefaultValue;
		}
		set
		{
			_hasBits0 |= 268435456;
			relativeMinFeatureInliers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRelativeMinFeatureInliers => (_hasBits0 & 0x10000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float PreBlurSigma
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000u) != 0)
			{
				return preBlurSigma_;
			}
			return PreBlurSigmaDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			preBlurSigma_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPreBlurSigma => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RansacRoundsPerRegion
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return ransacRoundsPerRegion_;
			}
			return RansacRoundsPerRegionDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			ransacRoundsPerRegion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRansacRoundsPerRegion => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AbsoluteInlierErrorThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return absoluteInlierErrorThreshold_;
			}
			return AbsoluteInlierErrorThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			absoluteInlierErrorThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAbsoluteInlierErrorThreshold => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FracInlierErrorThreshold
	{
		get
		{
			if (((uint)_hasBits1 & 4u) != 0)
			{
				return fracInlierErrorThreshold_;
			}
			return FracInlierErrorThresholdDefaultValue;
		}
		set
		{
			_hasBits1 |= 4;
			fracInlierErrorThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFracInlierErrorThreshold => (_hasBits1 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RelativeInlierErrorThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000000u) != 0)
			{
				return relativeInlierErrorThreshold_;
			}
			return RelativeInlierErrorThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 67108864;
			relativeInlierErrorThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRelativeInlierErrorThreshold => (_hasBits0 & 0x4000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TopInlierSets
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000000u) != 0)
			{
				return topInlierSets_;
			}
			return TopInlierSetsDefaultValue;
		}
		set
		{
			_hasBits0 |= 134217728;
			topInlierSets_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTopInlierSets => (_hasBits0 & 0x8000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NoEstimationMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000000u) != 0)
			{
				return noEstimationMode_;
			}
			return NoEstimationModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16777216;
			noEstimationMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNoEstimationMode => (_hasBits0 & 0x1000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FastEstimationBlockSize
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return fastEstimationBlockSize_;
			}
			return FastEstimationBlockSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			fastEstimationBlockSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFastEstimationBlockSize => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FastEstimationMinBlockSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return fastEstimationMinBlockSize_;
			}
			return FastEstimationMinBlockSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			fastEstimationMinBlockSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFastEstimationMinBlockSize => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FastEstimationOverlapGrids
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return fastEstimationOverlapGrids_;
			}
			return FastEstimationOverlapGridsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			fastEstimationOverlapGrids_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFastEstimationOverlapGrids => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxMagnitudeThresholdRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return maxMagnitudeThresholdRatio_;
			}
			return MaxMagnitudeThresholdRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			maxMagnitudeThresholdRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxMagnitudeThresholdRatio => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MedianMagnitudeBounds
	{
		get
		{
			if (((uint)_hasBits1 & 2u) != 0)
			{
				return medianMagnitudeBounds_;
			}
			return MedianMagnitudeBoundsDefaultValue;
		}
		set
		{
			_hasBits1 |= 2;
			medianMagnitudeBounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMedianMagnitudeBounds => (_hasBits1 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.IrlsInitialization IrlsInitialization
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000000u) != 0)
			{
				return irlsInitialization_;
			}
			return IrlsInitializationDefaultValue;
		}
		set
		{
			_hasBits0 |= int.MinValue;
			irlsInitialization_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIrlsInitialization => (_hasBits0 & int.MinValue) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.DownsampleMode DownsampleMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return downsampleMode_;
			}
			return DownsampleModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			downsampleMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDownsampleMode => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DownsamplingSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return downsamplingSize_;
			}
			return DownsamplingSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			downsamplingSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDownsamplingSize => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DownsampleFactor
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return downsampleFactor_;
			}
			return DownsampleFactorDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			downsampleFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDownsampleFactor => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RoundDownsampleFactor
	{
		get
		{
			if (((uint)_hasBits1 & 0x800u) != 0)
			{
				return roundDownsampleFactor_;
			}
			return RoundDownsampleFactorDefaultValue;
		}
		set
		{
			_hasBits1 |= 2048;
			roundDownsampleFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRoundDownsampleFactor => (_hasBits1 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.DownSampleSchedule DownsampleSchedule
	{
		get
		{
			return downsampleSchedule_;
		}
		set
		{
			downsampleSchedule_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinFeatureRequirement
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return minFeatureRequirement_;
			}
			return MinFeatureRequirementDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			minFeatureRequirement_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinFeatureRequirement => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinFeatureCover
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return minFeatureCover_;
			}
			return MinFeatureCoverDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			minFeatureCover_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinFeatureCover => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinFeatureCoverGrid
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return minFeatureCoverGrid_;
			}
			return MinFeatureCoverGridDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			minFeatureCoverGrid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinFeatureCoverGrid => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ComputeBlurScore
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return computeBlurScore_;
			}
			return ComputeBlurScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			computeBlurScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasComputeBlurScore => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BlurScoreOptions BlurScoreOptions
	{
		get
		{
			return blurScoreOptions_;
		}
		set
		{
			blurScoreOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.VisualConsistencyOptions VisualConsistencyOptions
	{
		get
		{
			return visualConsistencyOptions_;
		}
		set
		{
			visualConsistencyOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PatchDescriptorRadius
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return patchDescriptorRadius_;
			}
			return PatchDescriptorRadiusDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			patchDescriptorRadius_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPatchDescriptorRadius => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DistanceFromBorder
	{
		get
		{
			if (((uint)_hasBits1 & (true ? 1u : 0u)) != 0)
			{
				return distanceFromBorder_;
			}
			return DistanceFromBorderDefaultValue;
		}
		set
		{
			_hasBits1 |= 1;
			distanceFromBorder_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDistanceFromBorder => (_hasBits1 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float CornerResponseScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return cornerResponseScale_;
			}
			return CornerResponseScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			cornerResponseScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCornerResponseScale => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool VerifyFeatures
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000u) != 0)
			{
				return verifyFeatures_;
			}
			return VerifyFeaturesDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			verifyFeatures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerifyFeatures => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VerificationDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000u) != 0)
			{
				return verificationDistance_;
			}
			return VerificationDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			verificationDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerificationDistance => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool VerifyLongFeatures
	{
		get
		{
			if (((uint)_hasBits1 & 8u) != 0)
			{
				return verifyLongFeatures_;
			}
			return VerifyLongFeaturesDefaultValue;
		}
		set
		{
			_hasBits1 |= 8;
			verifyLongFeatures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerifyLongFeatures => (_hasBits1 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LongFeatureVerificationThreshold
	{
		get
		{
			if (((uint)_hasBits1 & 0x10u) != 0)
			{
				return longFeatureVerificationThreshold_;
			}
			return LongFeatureVerificationThresholdDefaultValue;
		}
		set
		{
			_hasBits1 |= 16;
			longFeatureVerificationThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLongFeatureVerificationThreshold => (_hasBits1 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxLongFeatureAcceleration
	{
		get
		{
			if (((uint)_hasBits1 & 0x20u) != 0)
			{
				return maxLongFeatureAcceleration_;
			}
			return MaxLongFeatureAccelerationDefaultValue;
		}
		set
		{
			_hasBits1 |= 32;
			maxLongFeatureAcceleration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxLongFeatureAcceleration => (_hasBits1 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool VerifyLongFeatureAcceleration
	{
		get
		{
			if (((uint)_hasBits1 & 0x1000u) != 0)
			{
				return verifyLongFeatureAcceleration_;
			}
			return VerifyLongFeatureAccelerationDefaultValue;
		}
		set
		{
			_hasBits1 |= 4096;
			verifyLongFeatureAcceleration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerifyLongFeatureAcceleration => (_hasBits1 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VerifyLongFeatureTriggerRatio
	{
		get
		{
			if (((uint)_hasBits1 & 0x2000u) != 0)
			{
				return verifyLongFeatureTriggerRatio_;
			}
			return VerifyLongFeatureTriggerRatioDefaultValue;
		}
		set
		{
			_hasBits1 |= 8192;
			verifyLongFeatureTriggerRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVerifyLongFeatureTriggerRatio => (_hasBits1 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HistogramEqualization
	{
		get
		{
			if (((uint)_hasBits1 & 0x40u) != 0)
			{
				return histogramEqualization_;
			}
			return HistogramEqualizationDefaultValue;
		}
		set
		{
			_hasBits1 |= 64;
			histogramEqualization_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHistogramEqualization => (_hasBits1 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseSyntheticZeroMotionTracksAllFrames
	{
		get
		{
			if (((uint)_hasBits0 & 0x80000u) != 0)
			{
				return useSyntheticZeroMotionTracksAllFrames_;
			}
			return UseSyntheticZeroMotionTracksAllFramesDefaultValue;
		}
		set
		{
			_hasBits0 |= 524288;
			useSyntheticZeroMotionTracksAllFrames_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseSyntheticZeroMotionTracksAllFrames => (_hasBits0 & 0x80000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UseSyntheticZeroMotionTracksFirstFrame
	{
		get
		{
			if (((uint)_hasBits0 & 0x100000u) != 0)
			{
				return useSyntheticZeroMotionTracksFirstFrame_;
			}
			return UseSyntheticZeroMotionTracksFirstFrameDefaultValue;
		}
		set
		{
			_hasBits0 |= 1048576;
			useSyntheticZeroMotionTracksFirstFrame_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUseSyntheticZeroMotionTracksFirstFrame => (_hasBits0 & 0x100000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GainCorrection
	{
		get
		{
			if (((uint)_hasBits0 & 0x200000u) != 0)
			{
				return gainCorrection_;
			}
			return GainCorrectionDefaultValue;
		}
		set
		{
			_hasBits0 |= 2097152;
			gainCorrection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainCorrection => (_hasBits0 & 0x200000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FastGainCorrection
	{
		get
		{
			if (((uint)_hasBits1 & 0x400u) != 0)
			{
				return fastGainCorrection_;
			}
			return FastGainCorrectionDefaultValue;
		}
		set
		{
			_hasBits1 |= 1024;
			fastGainCorrection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFastGainCorrection => (_hasBits1 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GainCorrectionMultipleHypotheses
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000000u) != 0)
			{
				return gainCorrectionMultipleHypotheses_;
			}
			return GainCorrectionMultipleHypothesesDefaultValue;
		}
		set
		{
			_hasBits0 |= 536870912;
			gainCorrectionMultipleHypotheses_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainCorrectionMultipleHypotheses => (_hasBits0 & 0x20000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float GainCorrectionInlierImprovementFrac
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000000u) != 0)
			{
				return gainCorrectionInlierImprovementFrac_;
			}
			return GainCorrectionInlierImprovementFracDefaultValue;
		}
		set
		{
			_hasBits0 |= 1073741824;
			gainCorrectionInlierImprovementFrac_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainCorrectionInlierImprovementFrac => (_hasBits0 & 0x40000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GainCorrectionBrightReference
	{
		get
		{
			if (((uint)_hasBits1 & 0x100u) != 0)
			{
				return gainCorrectionBrightReference_;
			}
			return GainCorrectionBrightReferenceDefaultValue;
		}
		set
		{
			_hasBits1 |= 256;
			gainCorrectionBrightReference_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainCorrectionBrightReference => (_hasBits1 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float GainCorrectionTriggeringRatio
	{
		get
		{
			if (((uint)_hasBits1 & 0x200u) != 0)
			{
				return gainCorrectionTriggeringRatio_;
			}
			return GainCorrectionTriggeringRatioDefaultValue;
		}
		set
		{
			_hasBits1 |= 512;
			gainCorrectionTriggeringRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainCorrectionTriggeringRatio => (_hasBits1 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FracGainFeatureSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x400000u) != 0)
			{
				return fracGainFeatureSize_;
			}
			return FracGainFeatureSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 4194304;
			fracGainFeatureSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFracGainFeatureSize => (_hasBits0 & 0x400000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FracGainStep
	{
		get
		{
			if (((uint)_hasBits0 & 0x800000u) != 0)
			{
				return fracGainStep_;
			}
			return FracGainStepDefaultValue;
		}
		set
		{
			_hasBits0 |= 8388608;
			fracGainStep_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFracGainStep => (_hasBits0 & 0x800000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.GainCorrectMode GainCorrectMode
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000000u) != 0)
			{
				return gainCorrectMode_;
			}
			return GainCorrectModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 33554432;
			gainCorrectMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGainCorrectMode => (_hasBits0 & 0x2000000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ToneEstimationOptions.Types.GainBiasBounds GainBiasBounds
	{
		get
		{
			return gainBiasBounds_;
		}
		set
		{
			gainBiasBounds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ImageFormat ImageFormat
	{
		get
		{
			if (((uint)_hasBits1 & 0x80u) != 0)
			{
				return imageFormat_;
			}
			return ImageFormatDefaultValue;
		}
		set
		{
			_hasBits1 |= 128;
			imageFormat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasImageFormat => (_hasBits1 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.DescriptorExtractorType DescriptorExtractorType
	{
		get
		{
			if (((uint)_hasBits1 & 0x4000u) != 0)
			{
				return descriptorExtractorType_;
			}
			return DescriptorExtractorTypeDefaultValue;
		}
		set
		{
			_hasBits1 |= 16384;
			descriptorExtractorType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDescriptorExtractorType => (_hasBits1 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ComputeDerivativeInPyramid
	{
		get
		{
			if (((uint)_hasBits1 & 0x8000u) != 0)
			{
				return computeDerivativeInPyramid_;
			}
			return ComputeDerivativeInPyramidDefaultValue;
		}
		set
		{
			_hasBits1 |= 32768;
			computeDerivativeInPyramid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasComputeDerivativeInPyramid => (_hasBits1 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowComputationOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowComputationOptions(RegionFlowComputationOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		_hasBits1 = other._hasBits1;
		trackingOptions_ = ((other.trackingOptions_ != null) ? other.trackingOptions_.Clone() : null);
		minFeatureInliers_ = other.minFeatureInliers_;
		relativeMinFeatureInliers_ = other.relativeMinFeatureInliers_;
		preBlurSigma_ = other.preBlurSigma_;
		ransacRoundsPerRegion_ = other.ransacRoundsPerRegion_;
		absoluteInlierErrorThreshold_ = other.absoluteInlierErrorThreshold_;
		fracInlierErrorThreshold_ = other.fracInlierErrorThreshold_;
		relativeInlierErrorThreshold_ = other.relativeInlierErrorThreshold_;
		topInlierSets_ = other.topInlierSets_;
		noEstimationMode_ = other.noEstimationMode_;
		fastEstimationBlockSize_ = other.fastEstimationBlockSize_;
		fastEstimationMinBlockSize_ = other.fastEstimationMinBlockSize_;
		fastEstimationOverlapGrids_ = other.fastEstimationOverlapGrids_;
		maxMagnitudeThresholdRatio_ = other.maxMagnitudeThresholdRatio_;
		medianMagnitudeBounds_ = other.medianMagnitudeBounds_;
		irlsInitialization_ = other.irlsInitialization_;
		downsampleMode_ = other.downsampleMode_;
		downsamplingSize_ = other.downsamplingSize_;
		downsampleFactor_ = other.downsampleFactor_;
		roundDownsampleFactor_ = other.roundDownsampleFactor_;
		downsampleSchedule_ = ((other.downsampleSchedule_ != null) ? other.downsampleSchedule_.Clone() : null);
		minFeatureRequirement_ = other.minFeatureRequirement_;
		minFeatureCover_ = other.minFeatureCover_;
		minFeatureCoverGrid_ = other.minFeatureCoverGrid_;
		computeBlurScore_ = other.computeBlurScore_;
		blurScoreOptions_ = ((other.blurScoreOptions_ != null) ? other.blurScoreOptions_.Clone() : null);
		visualConsistencyOptions_ = ((other.visualConsistencyOptions_ != null) ? other.visualConsistencyOptions_.Clone() : null);
		patchDescriptorRadius_ = other.patchDescriptorRadius_;
		distanceFromBorder_ = other.distanceFromBorder_;
		cornerResponseScale_ = other.cornerResponseScale_;
		verifyFeatures_ = other.verifyFeatures_;
		verificationDistance_ = other.verificationDistance_;
		verifyLongFeatures_ = other.verifyLongFeatures_;
		longFeatureVerificationThreshold_ = other.longFeatureVerificationThreshold_;
		maxLongFeatureAcceleration_ = other.maxLongFeatureAcceleration_;
		verifyLongFeatureAcceleration_ = other.verifyLongFeatureAcceleration_;
		verifyLongFeatureTriggerRatio_ = other.verifyLongFeatureTriggerRatio_;
		histogramEqualization_ = other.histogramEqualization_;
		useSyntheticZeroMotionTracksAllFrames_ = other.useSyntheticZeroMotionTracksAllFrames_;
		useSyntheticZeroMotionTracksFirstFrame_ = other.useSyntheticZeroMotionTracksFirstFrame_;
		gainCorrection_ = other.gainCorrection_;
		fastGainCorrection_ = other.fastGainCorrection_;
		gainCorrectionMultipleHypotheses_ = other.gainCorrectionMultipleHypotheses_;
		gainCorrectionInlierImprovementFrac_ = other.gainCorrectionInlierImprovementFrac_;
		gainCorrectionBrightReference_ = other.gainCorrectionBrightReference_;
		gainCorrectionTriggeringRatio_ = other.gainCorrectionTriggeringRatio_;
		fracGainFeatureSize_ = other.fracGainFeatureSize_;
		fracGainStep_ = other.fracGainStep_;
		gainCorrectMode_ = other.gainCorrectMode_;
		gainBiasBounds_ = ((other.gainBiasBounds_ != null) ? other.gainBiasBounds_.Clone() : null);
		imageFormat_ = other.imageFormat_;
		descriptorExtractorType_ = other.descriptorExtractorType_;
		computeDerivativeInPyramid_ = other.computeDerivativeInPyramid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<RegionFlowComputationOptions>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowComputationOptions Clone()
	{
		return new RegionFlowComputationOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinFeatureInliers()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRelativeMinFeatureInliers()
	{
		_hasBits0 &= -268435457;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPreBlurSigma()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRansacRoundsPerRegion()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAbsoluteInlierErrorThreshold()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFracInlierErrorThreshold()
	{
		_hasBits1 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRelativeInlierErrorThreshold()
	{
		_hasBits0 &= -67108865;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTopInlierSets()
	{
		_hasBits0 &= -134217729;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNoEstimationMode()
	{
		_hasBits0 &= -16777217;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFastEstimationBlockSize()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFastEstimationMinBlockSize()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFastEstimationOverlapGrids()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxMagnitudeThresholdRatio()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMedianMagnitudeBounds()
	{
		_hasBits1 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIrlsInitialization()
	{
		_hasBits0 &= int.MaxValue;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDownsampleMode()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDownsamplingSize()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDownsampleFactor()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRoundDownsampleFactor()
	{
		_hasBits1 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinFeatureRequirement()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinFeatureCover()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinFeatureCoverGrid()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearComputeBlurScore()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPatchDescriptorRadius()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDistanceFromBorder()
	{
		_hasBits1 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCornerResponseScale()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerifyFeatures()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerificationDistance()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerifyLongFeatures()
	{
		_hasBits1 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLongFeatureVerificationThreshold()
	{
		_hasBits1 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxLongFeatureAcceleration()
	{
		_hasBits1 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerifyLongFeatureAcceleration()
	{
		_hasBits1 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVerifyLongFeatureTriggerRatio()
	{
		_hasBits1 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHistogramEqualization()
	{
		_hasBits1 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseSyntheticZeroMotionTracksAllFrames()
	{
		_hasBits0 &= -524289;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUseSyntheticZeroMotionTracksFirstFrame()
	{
		_hasBits0 &= -1048577;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainCorrection()
	{
		_hasBits0 &= -2097153;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFastGainCorrection()
	{
		_hasBits1 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainCorrectionMultipleHypotheses()
	{
		_hasBits0 &= -536870913;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainCorrectionInlierImprovementFrac()
	{
		_hasBits0 &= -1073741825;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainCorrectionBrightReference()
	{
		_hasBits1 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainCorrectionTriggeringRatio()
	{
		_hasBits1 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFracGainFeatureSize()
	{
		_hasBits0 &= -4194305;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFracGainStep()
	{
		_hasBits0 &= -8388609;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGainCorrectMode()
	{
		_hasBits0 &= -33554433;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearImageFormat()
	{
		_hasBits1 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDescriptorExtractorType()
	{
		_hasBits1 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearComputeDerivativeInPyramid()
	{
		_hasBits1 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RegionFlowComputationOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RegionFlowComputationOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TrackingOptions, other.TrackingOptions))
		{
			return false;
		}
		if (MinFeatureInliers != other.MinFeatureInliers)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RelativeMinFeatureInliers, other.RelativeMinFeatureInliers))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PreBlurSigma, other.PreBlurSigma))
		{
			return false;
		}
		if (RansacRoundsPerRegion != other.RansacRoundsPerRegion)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AbsoluteInlierErrorThreshold, other.AbsoluteInlierErrorThreshold))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracInlierErrorThreshold, other.FracInlierErrorThreshold))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RelativeInlierErrorThreshold, other.RelativeInlierErrorThreshold))
		{
			return false;
		}
		if (TopInlierSets != other.TopInlierSets)
		{
			return false;
		}
		if (NoEstimationMode != other.NoEstimationMode)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FastEstimationBlockSize, other.FastEstimationBlockSize))
		{
			return false;
		}
		if (FastEstimationMinBlockSize != other.FastEstimationMinBlockSize)
		{
			return false;
		}
		if (FastEstimationOverlapGrids != other.FastEstimationOverlapGrids)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxMagnitudeThresholdRatio, other.MaxMagnitudeThresholdRatio))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MedianMagnitudeBounds, other.MedianMagnitudeBounds))
		{
			return false;
		}
		if (IrlsInitialization != other.IrlsInitialization)
		{
			return false;
		}
		if (DownsampleMode != other.DownsampleMode)
		{
			return false;
		}
		if (DownsamplingSize != other.DownsamplingSize)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DownsampleFactor, other.DownsampleFactor))
		{
			return false;
		}
		if (RoundDownsampleFactor != other.RoundDownsampleFactor)
		{
			return false;
		}
		if (!object.Equals(DownsampleSchedule, other.DownsampleSchedule))
		{
			return false;
		}
		if (MinFeatureRequirement != other.MinFeatureRequirement)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinFeatureCover, other.MinFeatureCover))
		{
			return false;
		}
		if (MinFeatureCoverGrid != other.MinFeatureCoverGrid)
		{
			return false;
		}
		if (ComputeBlurScore != other.ComputeBlurScore)
		{
			return false;
		}
		if (!object.Equals(BlurScoreOptions, other.BlurScoreOptions))
		{
			return false;
		}
		if (!object.Equals(VisualConsistencyOptions, other.VisualConsistencyOptions))
		{
			return false;
		}
		if (PatchDescriptorRadius != other.PatchDescriptorRadius)
		{
			return false;
		}
		if (DistanceFromBorder != other.DistanceFromBorder)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CornerResponseScale, other.CornerResponseScale))
		{
			return false;
		}
		if (VerifyFeatures != other.VerifyFeatures)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VerificationDistance, other.VerificationDistance))
		{
			return false;
		}
		if (VerifyLongFeatures != other.VerifyLongFeatures)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LongFeatureVerificationThreshold, other.LongFeatureVerificationThreshold))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxLongFeatureAcceleration, other.MaxLongFeatureAcceleration))
		{
			return false;
		}
		if (VerifyLongFeatureAcceleration != other.VerifyLongFeatureAcceleration)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VerifyLongFeatureTriggerRatio, other.VerifyLongFeatureTriggerRatio))
		{
			return false;
		}
		if (HistogramEqualization != other.HistogramEqualization)
		{
			return false;
		}
		if (UseSyntheticZeroMotionTracksAllFrames != other.UseSyntheticZeroMotionTracksAllFrames)
		{
			return false;
		}
		if (UseSyntheticZeroMotionTracksFirstFrame != other.UseSyntheticZeroMotionTracksFirstFrame)
		{
			return false;
		}
		if (GainCorrection != other.GainCorrection)
		{
			return false;
		}
		if (FastGainCorrection != other.FastGainCorrection)
		{
			return false;
		}
		if (GainCorrectionMultipleHypotheses != other.GainCorrectionMultipleHypotheses)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(GainCorrectionInlierImprovementFrac, other.GainCorrectionInlierImprovementFrac))
		{
			return false;
		}
		if (GainCorrectionBrightReference != other.GainCorrectionBrightReference)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(GainCorrectionTriggeringRatio, other.GainCorrectionTriggeringRatio))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracGainFeatureSize, other.FracGainFeatureSize))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FracGainStep, other.FracGainStep))
		{
			return false;
		}
		if (GainCorrectMode != other.GainCorrectMode)
		{
			return false;
		}
		if (!object.Equals(GainBiasBounds, other.GainBiasBounds))
		{
			return false;
		}
		if (ImageFormat != other.ImageFormat)
		{
			return false;
		}
		if (DescriptorExtractorType != other.DescriptorExtractorType)
		{
			return false;
		}
		if (ComputeDerivativeInPyramid != other.ComputeDerivativeInPyramid)
		{
			return false;
		}
		if (!object.Equals(_extensions, other._extensions))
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
		if (trackingOptions_ != null)
		{
			num ^= TrackingOptions.GetHashCode();
		}
		if (HasMinFeatureInliers)
		{
			num ^= MinFeatureInliers.GetHashCode();
		}
		if (HasRelativeMinFeatureInliers)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RelativeMinFeatureInliers);
		}
		if (HasPreBlurSigma)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PreBlurSigma);
		}
		if (HasRansacRoundsPerRegion)
		{
			num ^= RansacRoundsPerRegion.GetHashCode();
		}
		if (HasAbsoluteInlierErrorThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AbsoluteInlierErrorThreshold);
		}
		if (HasFracInlierErrorThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracInlierErrorThreshold);
		}
		if (HasRelativeInlierErrorThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RelativeInlierErrorThreshold);
		}
		if (HasTopInlierSets)
		{
			num ^= TopInlierSets.GetHashCode();
		}
		if (HasNoEstimationMode)
		{
			num ^= NoEstimationMode.GetHashCode();
		}
		if (HasFastEstimationBlockSize)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FastEstimationBlockSize);
		}
		if (HasFastEstimationMinBlockSize)
		{
			num ^= FastEstimationMinBlockSize.GetHashCode();
		}
		if (HasFastEstimationOverlapGrids)
		{
			num ^= FastEstimationOverlapGrids.GetHashCode();
		}
		if (HasMaxMagnitudeThresholdRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxMagnitudeThresholdRatio);
		}
		if (HasMedianMagnitudeBounds)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MedianMagnitudeBounds);
		}
		if (HasIrlsInitialization)
		{
			num ^= IrlsInitialization.GetHashCode();
		}
		if (HasDownsampleMode)
		{
			num ^= DownsampleMode.GetHashCode();
		}
		if (HasDownsamplingSize)
		{
			num ^= DownsamplingSize.GetHashCode();
		}
		if (HasDownsampleFactor)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DownsampleFactor);
		}
		if (HasRoundDownsampleFactor)
		{
			num ^= RoundDownsampleFactor.GetHashCode();
		}
		if (downsampleSchedule_ != null)
		{
			num ^= DownsampleSchedule.GetHashCode();
		}
		if (HasMinFeatureRequirement)
		{
			num ^= MinFeatureRequirement.GetHashCode();
		}
		if (HasMinFeatureCover)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinFeatureCover);
		}
		if (HasMinFeatureCoverGrid)
		{
			num ^= MinFeatureCoverGrid.GetHashCode();
		}
		if (HasComputeBlurScore)
		{
			num ^= ComputeBlurScore.GetHashCode();
		}
		if (blurScoreOptions_ != null)
		{
			num ^= BlurScoreOptions.GetHashCode();
		}
		if (visualConsistencyOptions_ != null)
		{
			num ^= VisualConsistencyOptions.GetHashCode();
		}
		if (HasPatchDescriptorRadius)
		{
			num ^= PatchDescriptorRadius.GetHashCode();
		}
		if (HasDistanceFromBorder)
		{
			num ^= DistanceFromBorder.GetHashCode();
		}
		if (HasCornerResponseScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CornerResponseScale);
		}
		if (HasVerifyFeatures)
		{
			num ^= VerifyFeatures.GetHashCode();
		}
		if (HasVerificationDistance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VerificationDistance);
		}
		if (HasVerifyLongFeatures)
		{
			num ^= VerifyLongFeatures.GetHashCode();
		}
		if (HasLongFeatureVerificationThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LongFeatureVerificationThreshold);
		}
		if (HasMaxLongFeatureAcceleration)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxLongFeatureAcceleration);
		}
		if (HasVerifyLongFeatureAcceleration)
		{
			num ^= VerifyLongFeatureAcceleration.GetHashCode();
		}
		if (HasVerifyLongFeatureTriggerRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VerifyLongFeatureTriggerRatio);
		}
		if (HasHistogramEqualization)
		{
			num ^= HistogramEqualization.GetHashCode();
		}
		if (HasUseSyntheticZeroMotionTracksAllFrames)
		{
			num ^= UseSyntheticZeroMotionTracksAllFrames.GetHashCode();
		}
		if (HasUseSyntheticZeroMotionTracksFirstFrame)
		{
			num ^= UseSyntheticZeroMotionTracksFirstFrame.GetHashCode();
		}
		if (HasGainCorrection)
		{
			num ^= GainCorrection.GetHashCode();
		}
		if (HasFastGainCorrection)
		{
			num ^= FastGainCorrection.GetHashCode();
		}
		if (HasGainCorrectionMultipleHypotheses)
		{
			num ^= GainCorrectionMultipleHypotheses.GetHashCode();
		}
		if (HasGainCorrectionInlierImprovementFrac)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(GainCorrectionInlierImprovementFrac);
		}
		if (HasGainCorrectionBrightReference)
		{
			num ^= GainCorrectionBrightReference.GetHashCode();
		}
		if (HasGainCorrectionTriggeringRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(GainCorrectionTriggeringRatio);
		}
		if (HasFracGainFeatureSize)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracGainFeatureSize);
		}
		if (HasFracGainStep)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FracGainStep);
		}
		if (HasGainCorrectMode)
		{
			num ^= GainCorrectMode.GetHashCode();
		}
		if (gainBiasBounds_ != null)
		{
			num ^= GainBiasBounds.GetHashCode();
		}
		if (HasImageFormat)
		{
			num ^= ImageFormat.GetHashCode();
		}
		if (HasDescriptorExtractorType)
		{
			num ^= DescriptorExtractorType.GetHashCode();
		}
		if (HasComputeDerivativeInPyramid)
		{
			num ^= ComputeDerivativeInPyramid.GetHashCode();
		}
		if (_extensions != null)
		{
			num ^= ((object)_extensions).GetHashCode();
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
		if (trackingOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)TrackingOptions);
		}
		if (HasMinFeatureInliers)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(MinFeatureInliers);
		}
		if (HasRansacRoundsPerRegion)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(RansacRoundsPerRegion);
		}
		if (HasAbsoluteInlierErrorThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(AbsoluteInlierErrorThreshold);
		}
		if (HasFastEstimationBlockSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(FastEstimationBlockSize);
		}
		if (HasDownsampleMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteEnum((int)DownsampleMode);
		}
		if (HasDownsamplingSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteInt32(DownsamplingSize);
		}
		if (HasMinFeatureRequirement)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)104);
			((WriteContext)(ref output)).WriteInt32(MinFeatureRequirement);
		}
		if (HasMinFeatureCover)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)117);
			((WriteContext)(ref output)).WriteFloat(MinFeatureCover);
		}
		if (HasComputeBlurScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)1);
			((WriteContext)(ref output)).WriteBool(ComputeBlurScore);
		}
		if (HasDownsampleFactor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)149, (byte)1);
			((WriteContext)(ref output)).WriteFloat(DownsampleFactor);
		}
		if (downsampleSchedule_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)154, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)DownsampleSchedule);
		}
		if (HasMinFeatureCoverGrid)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)160, (byte)1);
			((WriteContext)(ref output)).WriteInt32(MinFeatureCoverGrid);
		}
		if (HasPatchDescriptorRadius)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)168, (byte)1);
			((WriteContext)(ref output)).WriteInt32(PatchDescriptorRadius);
		}
		if (HasFastEstimationOverlapGrids)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)176, (byte)1);
			((WriteContext)(ref output)).WriteInt32(FastEstimationOverlapGrids);
		}
		if (HasMaxMagnitudeThresholdRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)189, (byte)1);
			((WriteContext)(ref output)).WriteFloat(MaxMagnitudeThresholdRatio);
		}
		if (HasFastEstimationMinBlockSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)200, (byte)1);
			((WriteContext)(ref output)).WriteInt32(FastEstimationMinBlockSize);
		}
		if (HasCornerResponseScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)213, (byte)1);
			((WriteContext)(ref output)).WriteFloat(CornerResponseScale);
		}
		if (HasVerifyFeatures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)216, (byte)1);
			((WriteContext)(ref output)).WriteBool(VerifyFeatures);
		}
		if (HasVerificationDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)229, (byte)1);
			((WriteContext)(ref output)).WriteFloat(VerificationDistance);
		}
		if (blurScoreOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)250, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)BlurScoreOptions);
		}
		if (HasPreBlurSigma)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)141, (byte)2);
			((WriteContext)(ref output)).WriteFloat(PreBlurSigma);
		}
		if (HasUseSyntheticZeroMotionTracksAllFrames)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)144, (byte)2);
			((WriteContext)(ref output)).WriteBool(UseSyntheticZeroMotionTracksAllFrames);
		}
		if (HasUseSyntheticZeroMotionTracksFirstFrame)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)152, (byte)2);
			((WriteContext)(ref output)).WriteBool(UseSyntheticZeroMotionTracksFirstFrame);
		}
		if (HasGainCorrection)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)160, (byte)2);
			((WriteContext)(ref output)).WriteBool(GainCorrection);
		}
		if (HasFracGainFeatureSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)173, (byte)2);
			((WriteContext)(ref output)).WriteFloat(FracGainFeatureSize);
		}
		if (HasFracGainStep)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)181, (byte)2);
			((WriteContext)(ref output)).WriteFloat(FracGainStep);
		}
		if (gainBiasBounds_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)186, (byte)2);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)GainBiasBounds);
		}
		if (HasNoEstimationMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)192, (byte)2);
			((WriteContext)(ref output)).WriteBool(NoEstimationMode);
		}
		if (HasGainCorrectMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)200, (byte)2);
			((WriteContext)(ref output)).WriteEnum((int)GainCorrectMode);
		}
		if (HasRelativeInlierErrorThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)229, (byte)2);
			((WriteContext)(ref output)).WriteFloat(RelativeInlierErrorThreshold);
		}
		if (HasTopInlierSets)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)232, (byte)2);
			((WriteContext)(ref output)).WriteInt32(TopInlierSets);
		}
		if (HasRelativeMinFeatureInliers)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)245, (byte)2);
			((WriteContext)(ref output)).WriteFloat(RelativeMinFeatureInliers);
		}
		if (HasGainCorrectionMultipleHypotheses)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)248, (byte)2);
			((WriteContext)(ref output)).WriteBool(GainCorrectionMultipleHypotheses);
		}
		if (HasGainCorrectionInlierImprovementFrac)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)3);
			((WriteContext)(ref output)).WriteFloat(GainCorrectionInlierImprovementFrac);
		}
		if (HasIrlsInitialization)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)3);
			((WriteContext)(ref output)).WriteEnum((int)IrlsInitialization);
		}
		if (HasDistanceFromBorder)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)144, (byte)3);
			((WriteContext)(ref output)).WriteInt32(DistanceFromBorder);
		}
		if (HasMedianMagnitudeBounds)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)157, (byte)3);
			((WriteContext)(ref output)).WriteFloat(MedianMagnitudeBounds);
		}
		if (HasFracInlierErrorThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)165, (byte)3);
			((WriteContext)(ref output)).WriteFloat(FracInlierErrorThreshold);
		}
		if (HasVerifyLongFeatures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)168, (byte)3);
			((WriteContext)(ref output)).WriteBool(VerifyLongFeatures);
		}
		if (HasLongFeatureVerificationThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)181, (byte)3);
			((WriteContext)(ref output)).WriteFloat(LongFeatureVerificationThreshold);
		}
		if (visualConsistencyOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)186, (byte)3);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)VisualConsistencyOptions);
		}
		if (HasMaxLongFeatureAcceleration)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)197, (byte)3);
			((WriteContext)(ref output)).WriteFloat(MaxLongFeatureAcceleration);
		}
		if (HasHistogramEqualization)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)200, (byte)3);
			((WriteContext)(ref output)).WriteBool(HistogramEqualization);
		}
		if (HasImageFormat)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)208, (byte)3);
			((WriteContext)(ref output)).WriteEnum((int)ImageFormat);
		}
		if (HasGainCorrectionBrightReference)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)216, (byte)3);
			((WriteContext)(ref output)).WriteBool(GainCorrectionBrightReference);
		}
		if (HasGainCorrectionTriggeringRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)229, (byte)3);
			((WriteContext)(ref output)).WriteFloat(GainCorrectionTriggeringRatio);
		}
		if (HasFastGainCorrection)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)232, (byte)3);
			((WriteContext)(ref output)).WriteBool(FastGainCorrection);
		}
		if (HasRoundDownsampleFactor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)240, (byte)3);
			((WriteContext)(ref output)).WriteBool(RoundDownsampleFactor);
		}
		if (HasVerifyLongFeatureAcceleration)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)248, (byte)3);
			((WriteContext)(ref output)).WriteBool(VerifyLongFeatureAcceleration);
		}
		if (HasVerifyLongFeatureTriggerRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)4);
			((WriteContext)(ref output)).WriteFloat(VerifyLongFeatureTriggerRatio);
		}
		if (HasDescriptorExtractorType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)136, (byte)4);
			((WriteContext)(ref output)).WriteEnum((int)DescriptorExtractorType);
		}
		if (HasComputeDerivativeInPyramid)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)144, (byte)4);
			((WriteContext)(ref output)).WriteBool(ComputeDerivativeInPyramid);
		}
		if (_extensions != null)
		{
			_extensions.WriteTo(ref output);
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
		if (trackingOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrackingOptions);
		}
		if (HasMinFeatureInliers)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinFeatureInliers);
		}
		if (HasRelativeMinFeatureInliers)
		{
			num += 6;
		}
		if (HasPreBlurSigma)
		{
			num += 6;
		}
		if (HasRansacRoundsPerRegion)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RansacRoundsPerRegion);
		}
		if (HasAbsoluteInlierErrorThreshold)
		{
			num += 5;
		}
		if (HasFracInlierErrorThreshold)
		{
			num += 6;
		}
		if (HasRelativeInlierErrorThreshold)
		{
			num += 6;
		}
		if (HasTopInlierSets)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TopInlierSets);
		}
		if (HasNoEstimationMode)
		{
			num += 3;
		}
		if (HasFastEstimationBlockSize)
		{
			num += 5;
		}
		if (HasFastEstimationMinBlockSize)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FastEstimationMinBlockSize);
		}
		if (HasFastEstimationOverlapGrids)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FastEstimationOverlapGrids);
		}
		if (HasMaxMagnitudeThresholdRatio)
		{
			num += 6;
		}
		if (HasMedianMagnitudeBounds)
		{
			num += 6;
		}
		if (HasIrlsInitialization)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)IrlsInitialization);
		}
		if (HasDownsampleMode)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DownsampleMode);
		}
		if (HasDownsamplingSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DownsamplingSize);
		}
		if (HasDownsampleFactor)
		{
			num += 6;
		}
		if (HasRoundDownsampleFactor)
		{
			num += 3;
		}
		if (downsampleSchedule_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DownsampleSchedule);
		}
		if (HasMinFeatureRequirement)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinFeatureRequirement);
		}
		if (HasMinFeatureCover)
		{
			num += 5;
		}
		if (HasMinFeatureCoverGrid)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MinFeatureCoverGrid);
		}
		if (HasComputeBlurScore)
		{
			num += 3;
		}
		if (blurScoreOptions_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BlurScoreOptions);
		}
		if (visualConsistencyOptions_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VisualConsistencyOptions);
		}
		if (HasPatchDescriptorRadius)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PatchDescriptorRadius);
		}
		if (HasDistanceFromBorder)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DistanceFromBorder);
		}
		if (HasCornerResponseScale)
		{
			num += 6;
		}
		if (HasVerifyFeatures)
		{
			num += 3;
		}
		if (HasVerificationDistance)
		{
			num += 6;
		}
		if (HasVerifyLongFeatures)
		{
			num += 3;
		}
		if (HasLongFeatureVerificationThreshold)
		{
			num += 6;
		}
		if (HasMaxLongFeatureAcceleration)
		{
			num += 6;
		}
		if (HasVerifyLongFeatureAcceleration)
		{
			num += 3;
		}
		if (HasVerifyLongFeatureTriggerRatio)
		{
			num += 6;
		}
		if (HasHistogramEqualization)
		{
			num += 3;
		}
		if (HasUseSyntheticZeroMotionTracksAllFrames)
		{
			num += 3;
		}
		if (HasUseSyntheticZeroMotionTracksFirstFrame)
		{
			num += 3;
		}
		if (HasGainCorrection)
		{
			num += 3;
		}
		if (HasFastGainCorrection)
		{
			num += 3;
		}
		if (HasGainCorrectionMultipleHypotheses)
		{
			num += 3;
		}
		if (HasGainCorrectionInlierImprovementFrac)
		{
			num += 6;
		}
		if (HasGainCorrectionBrightReference)
		{
			num += 3;
		}
		if (HasGainCorrectionTriggeringRatio)
		{
			num += 6;
		}
		if (HasFracGainFeatureSize)
		{
			num += 6;
		}
		if (HasFracGainStep)
		{
			num += 6;
		}
		if (HasGainCorrectMode)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)GainCorrectMode);
		}
		if (gainBiasBounds_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GainBiasBounds);
		}
		if (HasImageFormat)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ImageFormat);
		}
		if (HasDescriptorExtractorType)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DescriptorExtractorType);
		}
		if (HasComputeDerivativeInPyramid)
		{
			num += 3;
		}
		if (_extensions != null)
		{
			num += _extensions.CalculateSize();
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RegionFlowComputationOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.trackingOptions_ != null)
		{
			if (trackingOptions_ == null)
			{
				TrackingOptions = new TrackingOptions();
			}
			TrackingOptions.MergeFrom(other.TrackingOptions);
		}
		if (other.HasMinFeatureInliers)
		{
			MinFeatureInliers = other.MinFeatureInliers;
		}
		if (other.HasRelativeMinFeatureInliers)
		{
			RelativeMinFeatureInliers = other.RelativeMinFeatureInliers;
		}
		if (other.HasPreBlurSigma)
		{
			PreBlurSigma = other.PreBlurSigma;
		}
		if (other.HasRansacRoundsPerRegion)
		{
			RansacRoundsPerRegion = other.RansacRoundsPerRegion;
		}
		if (other.HasAbsoluteInlierErrorThreshold)
		{
			AbsoluteInlierErrorThreshold = other.AbsoluteInlierErrorThreshold;
		}
		if (other.HasFracInlierErrorThreshold)
		{
			FracInlierErrorThreshold = other.FracInlierErrorThreshold;
		}
		if (other.HasRelativeInlierErrorThreshold)
		{
			RelativeInlierErrorThreshold = other.RelativeInlierErrorThreshold;
		}
		if (other.HasTopInlierSets)
		{
			TopInlierSets = other.TopInlierSets;
		}
		if (other.HasNoEstimationMode)
		{
			NoEstimationMode = other.NoEstimationMode;
		}
		if (other.HasFastEstimationBlockSize)
		{
			FastEstimationBlockSize = other.FastEstimationBlockSize;
		}
		if (other.HasFastEstimationMinBlockSize)
		{
			FastEstimationMinBlockSize = other.FastEstimationMinBlockSize;
		}
		if (other.HasFastEstimationOverlapGrids)
		{
			FastEstimationOverlapGrids = other.FastEstimationOverlapGrids;
		}
		if (other.HasMaxMagnitudeThresholdRatio)
		{
			MaxMagnitudeThresholdRatio = other.MaxMagnitudeThresholdRatio;
		}
		if (other.HasMedianMagnitudeBounds)
		{
			MedianMagnitudeBounds = other.MedianMagnitudeBounds;
		}
		if (other.HasIrlsInitialization)
		{
			IrlsInitialization = other.IrlsInitialization;
		}
		if (other.HasDownsampleMode)
		{
			DownsampleMode = other.DownsampleMode;
		}
		if (other.HasDownsamplingSize)
		{
			DownsamplingSize = other.DownsamplingSize;
		}
		if (other.HasDownsampleFactor)
		{
			DownsampleFactor = other.DownsampleFactor;
		}
		if (other.HasRoundDownsampleFactor)
		{
			RoundDownsampleFactor = other.RoundDownsampleFactor;
		}
		if (other.downsampleSchedule_ != null)
		{
			if (downsampleSchedule_ == null)
			{
				DownsampleSchedule = new Types.DownSampleSchedule();
			}
			DownsampleSchedule.MergeFrom(other.DownsampleSchedule);
		}
		if (other.HasMinFeatureRequirement)
		{
			MinFeatureRequirement = other.MinFeatureRequirement;
		}
		if (other.HasMinFeatureCover)
		{
			MinFeatureCover = other.MinFeatureCover;
		}
		if (other.HasMinFeatureCoverGrid)
		{
			MinFeatureCoverGrid = other.MinFeatureCoverGrid;
		}
		if (other.HasComputeBlurScore)
		{
			ComputeBlurScore = other.ComputeBlurScore;
		}
		if (other.blurScoreOptions_ != null)
		{
			if (blurScoreOptions_ == null)
			{
				BlurScoreOptions = new Types.BlurScoreOptions();
			}
			BlurScoreOptions.MergeFrom(other.BlurScoreOptions);
		}
		if (other.visualConsistencyOptions_ != null)
		{
			if (visualConsistencyOptions_ == null)
			{
				VisualConsistencyOptions = new Types.VisualConsistencyOptions();
			}
			VisualConsistencyOptions.MergeFrom(other.VisualConsistencyOptions);
		}
		if (other.HasPatchDescriptorRadius)
		{
			PatchDescriptorRadius = other.PatchDescriptorRadius;
		}
		if (other.HasDistanceFromBorder)
		{
			DistanceFromBorder = other.DistanceFromBorder;
		}
		if (other.HasCornerResponseScale)
		{
			CornerResponseScale = other.CornerResponseScale;
		}
		if (other.HasVerifyFeatures)
		{
			VerifyFeatures = other.VerifyFeatures;
		}
		if (other.HasVerificationDistance)
		{
			VerificationDistance = other.VerificationDistance;
		}
		if (other.HasVerifyLongFeatures)
		{
			VerifyLongFeatures = other.VerifyLongFeatures;
		}
		if (other.HasLongFeatureVerificationThreshold)
		{
			LongFeatureVerificationThreshold = other.LongFeatureVerificationThreshold;
		}
		if (other.HasMaxLongFeatureAcceleration)
		{
			MaxLongFeatureAcceleration = other.MaxLongFeatureAcceleration;
		}
		if (other.HasVerifyLongFeatureAcceleration)
		{
			VerifyLongFeatureAcceleration = other.VerifyLongFeatureAcceleration;
		}
		if (other.HasVerifyLongFeatureTriggerRatio)
		{
			VerifyLongFeatureTriggerRatio = other.VerifyLongFeatureTriggerRatio;
		}
		if (other.HasHistogramEqualization)
		{
			HistogramEqualization = other.HistogramEqualization;
		}
		if (other.HasUseSyntheticZeroMotionTracksAllFrames)
		{
			UseSyntheticZeroMotionTracksAllFrames = other.UseSyntheticZeroMotionTracksAllFrames;
		}
		if (other.HasUseSyntheticZeroMotionTracksFirstFrame)
		{
			UseSyntheticZeroMotionTracksFirstFrame = other.UseSyntheticZeroMotionTracksFirstFrame;
		}
		if (other.HasGainCorrection)
		{
			GainCorrection = other.GainCorrection;
		}
		if (other.HasFastGainCorrection)
		{
			FastGainCorrection = other.FastGainCorrection;
		}
		if (other.HasGainCorrectionMultipleHypotheses)
		{
			GainCorrectionMultipleHypotheses = other.GainCorrectionMultipleHypotheses;
		}
		if (other.HasGainCorrectionInlierImprovementFrac)
		{
			GainCorrectionInlierImprovementFrac = other.GainCorrectionInlierImprovementFrac;
		}
		if (other.HasGainCorrectionBrightReference)
		{
			GainCorrectionBrightReference = other.GainCorrectionBrightReference;
		}
		if (other.HasGainCorrectionTriggeringRatio)
		{
			GainCorrectionTriggeringRatio = other.GainCorrectionTriggeringRatio;
		}
		if (other.HasFracGainFeatureSize)
		{
			FracGainFeatureSize = other.FracGainFeatureSize;
		}
		if (other.HasFracGainStep)
		{
			FracGainStep = other.FracGainStep;
		}
		if (other.HasGainCorrectMode)
		{
			GainCorrectMode = other.GainCorrectMode;
		}
		if (other.gainBiasBounds_ != null)
		{
			if (gainBiasBounds_ == null)
			{
				GainBiasBounds = new ToneEstimationOptions.Types.GainBiasBounds();
			}
			GainBiasBounds.MergeFrom(other.GainBiasBounds);
		}
		if (other.HasImageFormat)
		{
			ImageFormat = other.ImageFormat;
		}
		if (other.HasDescriptorExtractorType)
		{
			DescriptorExtractorType = other.DescriptorExtractorType;
		}
		if (other.HasComputeDerivativeInPyramid)
		{
			ComputeDerivativeInPyramid = other.ComputeDerivativeInPyramid;
		}
		ExtensionSet.MergeFrom<RegionFlowComputationOptions>(ref _extensions, other._extensions);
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
				if (!ExtensionSet.TryMergeFieldFrom<RegionFlowComputationOptions>(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
				break;
			case 10u:
				if (trackingOptions_ == null)
				{
					TrackingOptions = new TrackingOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)TrackingOptions);
				break;
			case 16u:
				MinFeatureInliers = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				RansacRoundsPerRegion = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 37u:
				AbsoluteInlierErrorThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				FastEstimationBlockSize = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 88u:
				DownsampleMode = (Types.DownsampleMode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 96u:
				DownsamplingSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 104u:
				MinFeatureRequirement = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 117u:
				MinFeatureCover = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 136u:
				ComputeBlurScore = ((ParseContext)(ref input)).ReadBool();
				break;
			case 149u:
				DownsampleFactor = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 154u:
				if (downsampleSchedule_ == null)
				{
					DownsampleSchedule = new Types.DownSampleSchedule();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)DownsampleSchedule);
				break;
			case 160u:
				MinFeatureCoverGrid = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 168u:
				PatchDescriptorRadius = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 176u:
				FastEstimationOverlapGrids = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 189u:
				MaxMagnitudeThresholdRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 200u:
				FastEstimationMinBlockSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 213u:
				CornerResponseScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 216u:
				VerifyFeatures = ((ParseContext)(ref input)).ReadBool();
				break;
			case 229u:
				VerificationDistance = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 250u:
				if (blurScoreOptions_ == null)
				{
					BlurScoreOptions = new Types.BlurScoreOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)BlurScoreOptions);
				break;
			case 269u:
				PreBlurSigma = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 272u:
				UseSyntheticZeroMotionTracksAllFrames = ((ParseContext)(ref input)).ReadBool();
				break;
			case 280u:
				UseSyntheticZeroMotionTracksFirstFrame = ((ParseContext)(ref input)).ReadBool();
				break;
			case 288u:
				GainCorrection = ((ParseContext)(ref input)).ReadBool();
				break;
			case 301u:
				FracGainFeatureSize = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 309u:
				FracGainStep = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 314u:
				if (gainBiasBounds_ == null)
				{
					GainBiasBounds = new ToneEstimationOptions.Types.GainBiasBounds();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)GainBiasBounds);
				break;
			case 320u:
				NoEstimationMode = ((ParseContext)(ref input)).ReadBool();
				break;
			case 328u:
				GainCorrectMode = (Types.GainCorrectMode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 357u:
				RelativeInlierErrorThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 360u:
				TopInlierSets = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 373u:
				RelativeMinFeatureInliers = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 376u:
				GainCorrectionMultipleHypotheses = ((ParseContext)(ref input)).ReadBool();
				break;
			case 389u:
				GainCorrectionInlierImprovementFrac = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 392u:
				IrlsInitialization = (Types.IrlsInitialization)((ParseContext)(ref input)).ReadEnum();
				break;
			case 400u:
				DistanceFromBorder = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 413u:
				MedianMagnitudeBounds = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 421u:
				FracInlierErrorThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 424u:
				VerifyLongFeatures = ((ParseContext)(ref input)).ReadBool();
				break;
			case 437u:
				LongFeatureVerificationThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 442u:
				if (visualConsistencyOptions_ == null)
				{
					VisualConsistencyOptions = new Types.VisualConsistencyOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)VisualConsistencyOptions);
				break;
			case 453u:
				MaxLongFeatureAcceleration = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 456u:
				HistogramEqualization = ((ParseContext)(ref input)).ReadBool();
				break;
			case 464u:
				ImageFormat = (Types.ImageFormat)((ParseContext)(ref input)).ReadEnum();
				break;
			case 472u:
				GainCorrectionBrightReference = ((ParseContext)(ref input)).ReadBool();
				break;
			case 485u:
				GainCorrectionTriggeringRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 488u:
				FastGainCorrection = ((ParseContext)(ref input)).ReadBool();
				break;
			case 496u:
				RoundDownsampleFactor = ((ParseContext)(ref input)).ReadBool();
				break;
			case 504u:
				VerifyLongFeatureAcceleration = ((ParseContext)(ref input)).ReadBool();
				break;
			case 517u:
				VerifyLongFeatureTriggerRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 520u:
				DescriptorExtractorType = (Types.DescriptorExtractorType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 528u:
				ComputeDerivativeInPyramid = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<RegionFlowComputationOptions, TValue> extension)
	{
		return ExtensionSet.Get<RegionFlowComputationOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<RegionFlowComputationOptions, TValue> extension)
	{
		return ExtensionSet.Get<RegionFlowComputationOptions, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<RegionFlowComputationOptions, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<RegionFlowComputationOptions, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<RegionFlowComputationOptions, TValue> extension, TValue value)
	{
		ExtensionSet.Set<RegionFlowComputationOptions, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<RegionFlowComputationOptions, TValue> extension)
	{
		return ExtensionSet.Has<RegionFlowComputationOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<RegionFlowComputationOptions, TValue> extension)
	{
		ExtensionSet.Clear<RegionFlowComputationOptions, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<RegionFlowComputationOptions, TValue> extension)
	{
		ExtensionSet.Clear<RegionFlowComputationOptions, TValue>(ref _extensions, extension);
	}
}
