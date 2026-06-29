using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MotionAnalysisOptions : IMessage<MotionAnalysisOptions>, IMessage, IEquatable<MotionAnalysisOptions>, IDeepCloneable<MotionAnalysisOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum AnalysisPolicy
		{
			[OriginalName("ANALYSIS_POLICY_LEGACY")]
			Legacy,
			[OriginalName("ANALYSIS_POLICY_VIDEO")]
			Video,
			[OriginalName("ANALYSIS_POLICY_VIDEO_MOBILE")]
			VideoMobile,
			[OriginalName("ANALYSIS_POLICY_CAMERA_MOBILE")]
			CameraMobile,
			[OriginalName("ANALYSIS_POLICY_HYPERLAPSE")]
			Hyperlapse
		}

		public sealed class VisualizationOptions : IMessage<VisualizationOptions>, IMessage, IEquatable<VisualizationOptions>, IDeepCloneable<VisualizationOptions>, IBufferMessage
		{
			private static readonly MessageParser<VisualizationOptions> _parser = new MessageParser<VisualizationOptions>((Func<VisualizationOptions>)(() => new VisualizationOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int VisualizeRegionFlowFeaturesFieldNumber = 1;

			private static readonly bool VisualizeRegionFlowFeaturesDefaultValue = true;

			private bool visualizeRegionFlowFeatures_;

			public const int VisualizeSalientPointsFieldNumber = 2;

			private static readonly bool VisualizeSalientPointsDefaultValue = false;

			private bool visualizeSalientPoints_;

			public const int LineThicknessFieldNumber = 5;

			private static readonly int LineThicknessDefaultValue = 4;

			private int lineThickness_;

			public const int ForegroundJetColoringFieldNumber = 3;

			private static readonly bool ForegroundJetColoringDefaultValue = false;

			private bool foregroundJetColoring_;

			public const int VisualizeBlurAnalysisRegionFieldNumber = 4;

			private static readonly bool VisualizeBlurAnalysisRegionDefaultValue = false;

			private bool visualizeBlurAnalysisRegion_;

			public const int VisualizeStatsFieldNumber = 6;

			private static readonly bool VisualizeStatsDefaultValue = true;

			private bool visualizeStats_;

			public const int MinLongFeatureTrackFieldNumber = 7;

			private static readonly int MinLongFeatureTrackDefaultValue = 0;

			private int minLongFeatureTrack_;

			public const int MaxLongFeaturePointsFieldNumber = 8;

			private static readonly int MaxLongFeaturePointsDefaultValue = 0;

			private int maxLongFeaturePoints_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<VisualizationOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionAnalysisOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool VisualizeRegionFlowFeatures
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return visualizeRegionFlowFeatures_;
					}
					return VisualizeRegionFlowFeaturesDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					visualizeRegionFlowFeatures_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasVisualizeRegionFlowFeatures => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool VisualizeSalientPoints
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return visualizeSalientPoints_;
					}
					return VisualizeSalientPointsDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					visualizeSalientPoints_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasVisualizeSalientPoints => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int LineThickness
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return lineThickness_;
					}
					return LineThicknessDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					lineThickness_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLineThickness => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool ForegroundJetColoring
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return foregroundJetColoring_;
					}
					return ForegroundJetColoringDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					foregroundJetColoring_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasForegroundJetColoring => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool VisualizeBlurAnalysisRegion
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return visualizeBlurAnalysisRegion_;
					}
					return VisualizeBlurAnalysisRegionDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					visualizeBlurAnalysisRegion_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasVisualizeBlurAnalysisRegion => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool VisualizeStats
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return visualizeStats_;
					}
					return VisualizeStatsDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					visualizeStats_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasVisualizeStats => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MinLongFeatureTrack
			{
				get
				{
					if (((uint)_hasBits0 & 0x40u) != 0)
					{
						return minLongFeatureTrack_;
					}
					return MinLongFeatureTrackDefaultValue;
				}
				set
				{
					_hasBits0 |= 64;
					minLongFeatureTrack_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMinLongFeatureTrack => (_hasBits0 & 0x40) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MaxLongFeaturePoints
			{
				get
				{
					if (((uint)_hasBits0 & 0x80u) != 0)
					{
						return maxLongFeaturePoints_;
					}
					return MaxLongFeaturePointsDefaultValue;
				}
				set
				{
					_hasBits0 |= 128;
					maxLongFeaturePoints_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxLongFeaturePoints => (_hasBits0 & 0x80) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisualizationOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisualizationOptions(VisualizationOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				visualizeRegionFlowFeatures_ = other.visualizeRegionFlowFeatures_;
				visualizeSalientPoints_ = other.visualizeSalientPoints_;
				lineThickness_ = other.lineThickness_;
				foregroundJetColoring_ = other.foregroundJetColoring_;
				visualizeBlurAnalysisRegion_ = other.visualizeBlurAnalysisRegion_;
				visualizeStats_ = other.visualizeStats_;
				minLongFeatureTrack_ = other.minLongFeatureTrack_;
				maxLongFeaturePoints_ = other.maxLongFeaturePoints_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public VisualizationOptions Clone()
			{
				return new VisualizationOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearVisualizeRegionFlowFeatures()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearVisualizeSalientPoints()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLineThickness()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearForegroundJetColoring()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearVisualizeBlurAnalysisRegion()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearVisualizeStats()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMinLongFeatureTrack()
			{
				_hasBits0 &= -65;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxLongFeaturePoints()
			{
				_hasBits0 &= -129;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as VisualizationOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(VisualizationOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (VisualizeRegionFlowFeatures != other.VisualizeRegionFlowFeatures)
				{
					return false;
				}
				if (VisualizeSalientPoints != other.VisualizeSalientPoints)
				{
					return false;
				}
				if (LineThickness != other.LineThickness)
				{
					return false;
				}
				if (ForegroundJetColoring != other.ForegroundJetColoring)
				{
					return false;
				}
				if (VisualizeBlurAnalysisRegion != other.VisualizeBlurAnalysisRegion)
				{
					return false;
				}
				if (VisualizeStats != other.VisualizeStats)
				{
					return false;
				}
				if (MinLongFeatureTrack != other.MinLongFeatureTrack)
				{
					return false;
				}
				if (MaxLongFeaturePoints != other.MaxLongFeaturePoints)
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
				if (HasVisualizeRegionFlowFeatures)
				{
					num ^= VisualizeRegionFlowFeatures.GetHashCode();
				}
				if (HasVisualizeSalientPoints)
				{
					num ^= VisualizeSalientPoints.GetHashCode();
				}
				if (HasLineThickness)
				{
					num ^= LineThickness.GetHashCode();
				}
				if (HasForegroundJetColoring)
				{
					num ^= ForegroundJetColoring.GetHashCode();
				}
				if (HasVisualizeBlurAnalysisRegion)
				{
					num ^= VisualizeBlurAnalysisRegion.GetHashCode();
				}
				if (HasVisualizeStats)
				{
					num ^= VisualizeStats.GetHashCode();
				}
				if (HasMinLongFeatureTrack)
				{
					num ^= MinLongFeatureTrack.GetHashCode();
				}
				if (HasMaxLongFeaturePoints)
				{
					num ^= MaxLongFeaturePoints.GetHashCode();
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
				if (HasVisualizeRegionFlowFeatures)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteBool(VisualizeRegionFlowFeatures);
				}
				if (HasVisualizeSalientPoints)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteBool(VisualizeSalientPoints);
				}
				if (HasForegroundJetColoring)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteBool(ForegroundJetColoring);
				}
				if (HasVisualizeBlurAnalysisRegion)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteBool(VisualizeBlurAnalysisRegion);
				}
				if (HasLineThickness)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteInt32(LineThickness);
				}
				if (HasVisualizeStats)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)48);
					((WriteContext)(ref output)).WriteBool(VisualizeStats);
				}
				if (HasMinLongFeatureTrack)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)56);
					((WriteContext)(ref output)).WriteInt32(MinLongFeatureTrack);
				}
				if (HasMaxLongFeaturePoints)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)64);
					((WriteContext)(ref output)).WriteInt32(MaxLongFeaturePoints);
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
				if (HasVisualizeRegionFlowFeatures)
				{
					num += 2;
				}
				if (HasVisualizeSalientPoints)
				{
					num += 2;
				}
				if (HasLineThickness)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(LineThickness);
				}
				if (HasForegroundJetColoring)
				{
					num += 2;
				}
				if (HasVisualizeBlurAnalysisRegion)
				{
					num += 2;
				}
				if (HasVisualizeStats)
				{
					num += 2;
				}
				if (HasMinLongFeatureTrack)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MinLongFeatureTrack);
				}
				if (HasMaxLongFeaturePoints)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MaxLongFeaturePoints);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(VisualizationOptions other)
			{
				if (other != null)
				{
					if (other.HasVisualizeRegionFlowFeatures)
					{
						VisualizeRegionFlowFeatures = other.VisualizeRegionFlowFeatures;
					}
					if (other.HasVisualizeSalientPoints)
					{
						VisualizeSalientPoints = other.VisualizeSalientPoints;
					}
					if (other.HasLineThickness)
					{
						LineThickness = other.LineThickness;
					}
					if (other.HasForegroundJetColoring)
					{
						ForegroundJetColoring = other.ForegroundJetColoring;
					}
					if (other.HasVisualizeBlurAnalysisRegion)
					{
						VisualizeBlurAnalysisRegion = other.VisualizeBlurAnalysisRegion;
					}
					if (other.HasVisualizeStats)
					{
						VisualizeStats = other.VisualizeStats;
					}
					if (other.HasMinLongFeatureTrack)
					{
						MinLongFeatureTrack = other.MinLongFeatureTrack;
					}
					if (other.HasMaxLongFeaturePoints)
					{
						MaxLongFeaturePoints = other.MaxLongFeaturePoints;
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
						VisualizeRegionFlowFeatures = ((ParseContext)(ref input)).ReadBool();
						break;
					case 16u:
						VisualizeSalientPoints = ((ParseContext)(ref input)).ReadBool();
						break;
					case 24u:
						ForegroundJetColoring = ((ParseContext)(ref input)).ReadBool();
						break;
					case 32u:
						VisualizeBlurAnalysisRegion = ((ParseContext)(ref input)).ReadBool();
						break;
					case 40u:
						LineThickness = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 48u:
						VisualizeStats = ((ParseContext)(ref input)).ReadBool();
						break;
					case 56u:
						MinLongFeatureTrack = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 64u:
						MaxLongFeaturePoints = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}

		public sealed class ForegroundOptions : IMessage<ForegroundOptions>, IMessage, IEquatable<ForegroundOptions>, IDeepCloneable<ForegroundOptions>, IBufferMessage
		{
			private static readonly MessageParser<ForegroundOptions> _parser = new MessageParser<ForegroundOptions>((Func<ForegroundOptions>)(() => new ForegroundOptions()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int ForegroundThresholdFieldNumber = 1;

			private static readonly float ForegroundThresholdDefaultValue = 0.5f;

			private float foregroundThreshold_;

			public const int ForegroundGammaFieldNumber = 2;

			private static readonly float ForegroundGammaDefaultValue = 1f;

			private float foregroundGamma_;

			public const int ThresholdCoverageScalingFieldNumber = 3;

			private static readonly bool ThresholdCoverageScalingDefaultValue = true;

			private bool thresholdCoverageScaling_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ForegroundOptions> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => MotionAnalysisOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float ForegroundThreshold
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return foregroundThreshold_;
					}
					return ForegroundThresholdDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					foregroundThreshold_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasForegroundThreshold => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float ForegroundGamma
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return foregroundGamma_;
					}
					return ForegroundGammaDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					foregroundGamma_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasForegroundGamma => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool ThresholdCoverageScaling
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return thresholdCoverageScaling_;
					}
					return ThresholdCoverageScalingDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					thresholdCoverageScaling_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasThresholdCoverageScaling => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ForegroundOptions()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ForegroundOptions(ForegroundOptions other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				foregroundThreshold_ = other.foregroundThreshold_;
				foregroundGamma_ = other.foregroundGamma_;
				thresholdCoverageScaling_ = other.thresholdCoverageScaling_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ForegroundOptions Clone()
			{
				return new ForegroundOptions(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearForegroundThreshold()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearForegroundGamma()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearThresholdCoverageScaling()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as ForegroundOptions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ForegroundOptions other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ForegroundThreshold, other.ForegroundThreshold))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ForegroundGamma, other.ForegroundGamma))
				{
					return false;
				}
				if (ThresholdCoverageScaling != other.ThresholdCoverageScaling)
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
				if (HasForegroundThreshold)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ForegroundThreshold);
				}
				if (HasForegroundGamma)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ForegroundGamma);
				}
				if (HasThresholdCoverageScaling)
				{
					num ^= ThresholdCoverageScaling.GetHashCode();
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
				if (HasForegroundThreshold)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(ForegroundThreshold);
				}
				if (HasForegroundGamma)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(ForegroundGamma);
				}
				if (HasThresholdCoverageScaling)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteBool(ThresholdCoverageScaling);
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
				if (HasForegroundThreshold)
				{
					num += 5;
				}
				if (HasForegroundGamma)
				{
					num += 5;
				}
				if (HasThresholdCoverageScaling)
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
			public void MergeFrom(ForegroundOptions other)
			{
				if (other != null)
				{
					if (other.HasForegroundThreshold)
					{
						ForegroundThreshold = other.ForegroundThreshold;
					}
					if (other.HasForegroundGamma)
					{
						ForegroundGamma = other.ForegroundGamma;
					}
					if (other.HasThresholdCoverageScaling)
					{
						ThresholdCoverageScaling = other.ThresholdCoverageScaling;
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
						ForegroundThreshold = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						ForegroundGamma = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 24u:
						ThresholdCoverageScaling = ((ParseContext)(ref input)).ReadBool();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<MotionAnalysisOptions> _parser = new MessageParser<MotionAnalysisOptions>((Func<MotionAnalysisOptions>)(() => new MotionAnalysisOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AnalysisPolicyFieldNumber = 14;

	private static readonly Types.AnalysisPolicy AnalysisPolicyDefaultValue = Types.AnalysisPolicy.Legacy;

	private Types.AnalysisPolicy analysisPolicy_;

	public const int FlowOptionsFieldNumber = 1;

	private RegionFlowComputationOptions flowOptions_;

	public const int MotionOptionsFieldNumber = 2;

	private MotionEstimationOptions motionOptions_;

	public const int SaliencyOptionsFieldNumber = 3;

	private MotionSaliencyOptions saliencyOptions_;

	public const int EstimationClipSizeFieldNumber = 4;

	private static readonly int EstimationClipSizeDefaultValue = 16;

	private int estimationClipSize_;

	public const int SubtractCameraMotionFromFeaturesFieldNumber = 5;

	private static readonly bool SubtractCameraMotionFromFeaturesDefaultValue = false;

	private bool subtractCameraMotionFromFeatures_;

	public const int TrackIndexFieldNumber = 6;

	private static readonly int TrackIndexDefaultValue = 0;

	private int trackIndex_;

	public const int ComputeMotionSaliencyFieldNumber = 7;

	private static readonly bool ComputeMotionSaliencyDefaultValue = false;

	private bool computeMotionSaliency_;

	public const int SelectSaliencyInliersFieldNumber = 8;

	private static readonly bool SelectSaliencyInliersDefaultValue = true;

	private bool selectSaliencyInliers_;

	public const int FilterSaliencyFieldNumber = 9;

	private static readonly bool FilterSaliencyDefaultValue = true;

	private bool filterSaliency_;

	public const int PostIrlsSmoothingFieldNumber = 10;

	private static readonly bool PostIrlsSmoothingDefaultValue = false;

	private bool postIrlsSmoothing_;

	public const int RejectionTransformThresholdFieldNumber = 13;

	private static readonly float RejectionTransformThresholdDefaultValue = 20f;

	private float rejectionTransformThreshold_;

	public const int VisualizationOptionsFieldNumber = 11;

	private Types.VisualizationOptions visualizationOptions_;

	public const int ForegroundOptionsFieldNumber = 12;

	private Types.ForegroundOptions foregroundOptions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotionAnalysisOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionAnalysisReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.AnalysisPolicy AnalysisPolicy
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return analysisPolicy_;
			}
			return AnalysisPolicyDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			analysisPolicy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAnalysisPolicy => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowComputationOptions FlowOptions
	{
		get
		{
			return flowOptions_;
		}
		set
		{
			flowOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionEstimationOptions MotionOptions
	{
		get
		{
			return motionOptions_;
		}
		set
		{
			motionOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionSaliencyOptions SaliencyOptions
	{
		get
		{
			return saliencyOptions_;
		}
		set
		{
			saliencyOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EstimationClipSize
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return estimationClipSize_;
			}
			return EstimationClipSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			estimationClipSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEstimationClipSize => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SubtractCameraMotionFromFeatures
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return subtractCameraMotionFromFeatures_;
			}
			return SubtractCameraMotionFromFeaturesDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			subtractCameraMotionFromFeatures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSubtractCameraMotionFromFeatures => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrackIndex
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return trackIndex_;
			}
			return TrackIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			trackIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTrackIndex => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ComputeMotionSaliency
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return computeMotionSaliency_;
			}
			return ComputeMotionSaliencyDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			computeMotionSaliency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasComputeMotionSaliency => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SelectSaliencyInliers
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return selectSaliencyInliers_;
			}
			return SelectSaliencyInliersDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			selectSaliencyInliers_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSelectSaliencyInliers => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FilterSaliency
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return filterSaliency_;
			}
			return FilterSaliencyDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			filterSaliency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFilterSaliency => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PostIrlsSmoothing
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return postIrlsSmoothing_;
			}
			return PostIrlsSmoothingDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			postIrlsSmoothing_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPostIrlsSmoothing => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RejectionTransformThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return rejectionTransformThreshold_;
			}
			return RejectionTransformThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			rejectionTransformThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRejectionTransformThreshold => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.VisualizationOptions VisualizationOptions
	{
		get
		{
			return visualizationOptions_;
		}
		set
		{
			visualizationOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ForegroundOptions ForegroundOptions
	{
		get
		{
			return foregroundOptions_;
		}
		set
		{
			foregroundOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionAnalysisOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionAnalysisOptions(MotionAnalysisOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		analysisPolicy_ = other.analysisPolicy_;
		flowOptions_ = ((other.flowOptions_ != null) ? other.flowOptions_.Clone() : null);
		motionOptions_ = ((other.motionOptions_ != null) ? other.motionOptions_.Clone() : null);
		saliencyOptions_ = ((other.saliencyOptions_ != null) ? other.saliencyOptions_.Clone() : null);
		estimationClipSize_ = other.estimationClipSize_;
		subtractCameraMotionFromFeatures_ = other.subtractCameraMotionFromFeatures_;
		trackIndex_ = other.trackIndex_;
		computeMotionSaliency_ = other.computeMotionSaliency_;
		selectSaliencyInliers_ = other.selectSaliencyInliers_;
		filterSaliency_ = other.filterSaliency_;
		postIrlsSmoothing_ = other.postIrlsSmoothing_;
		rejectionTransformThreshold_ = other.rejectionTransformThreshold_;
		visualizationOptions_ = ((other.visualizationOptions_ != null) ? other.visualizationOptions_.Clone() : null);
		foregroundOptions_ = ((other.foregroundOptions_ != null) ? other.foregroundOptions_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionAnalysisOptions Clone()
	{
		return new MotionAnalysisOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAnalysisPolicy()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEstimationClipSize()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSubtractCameraMotionFromFeatures()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTrackIndex()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearComputeMotionSaliency()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSelectSaliencyInliers()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFilterSaliency()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPostIrlsSmoothing()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRejectionTransformThreshold()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotionAnalysisOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotionAnalysisOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AnalysisPolicy != other.AnalysisPolicy)
		{
			return false;
		}
		if (!object.Equals(FlowOptions, other.FlowOptions))
		{
			return false;
		}
		if (!object.Equals(MotionOptions, other.MotionOptions))
		{
			return false;
		}
		if (!object.Equals(SaliencyOptions, other.SaliencyOptions))
		{
			return false;
		}
		if (EstimationClipSize != other.EstimationClipSize)
		{
			return false;
		}
		if (SubtractCameraMotionFromFeatures != other.SubtractCameraMotionFromFeatures)
		{
			return false;
		}
		if (TrackIndex != other.TrackIndex)
		{
			return false;
		}
		if (ComputeMotionSaliency != other.ComputeMotionSaliency)
		{
			return false;
		}
		if (SelectSaliencyInliers != other.SelectSaliencyInliers)
		{
			return false;
		}
		if (FilterSaliency != other.FilterSaliency)
		{
			return false;
		}
		if (PostIrlsSmoothing != other.PostIrlsSmoothing)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RejectionTransformThreshold, other.RejectionTransformThreshold))
		{
			return false;
		}
		if (!object.Equals(VisualizationOptions, other.VisualizationOptions))
		{
			return false;
		}
		if (!object.Equals(ForegroundOptions, other.ForegroundOptions))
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
		if (HasAnalysisPolicy)
		{
			num ^= AnalysisPolicy.GetHashCode();
		}
		if (flowOptions_ != null)
		{
			num ^= FlowOptions.GetHashCode();
		}
		if (motionOptions_ != null)
		{
			num ^= MotionOptions.GetHashCode();
		}
		if (saliencyOptions_ != null)
		{
			num ^= SaliencyOptions.GetHashCode();
		}
		if (HasEstimationClipSize)
		{
			num ^= EstimationClipSize.GetHashCode();
		}
		if (HasSubtractCameraMotionFromFeatures)
		{
			num ^= SubtractCameraMotionFromFeatures.GetHashCode();
		}
		if (HasTrackIndex)
		{
			num ^= TrackIndex.GetHashCode();
		}
		if (HasComputeMotionSaliency)
		{
			num ^= ComputeMotionSaliency.GetHashCode();
		}
		if (HasSelectSaliencyInliers)
		{
			num ^= SelectSaliencyInliers.GetHashCode();
		}
		if (HasFilterSaliency)
		{
			num ^= FilterSaliency.GetHashCode();
		}
		if (HasPostIrlsSmoothing)
		{
			num ^= PostIrlsSmoothing.GetHashCode();
		}
		if (HasRejectionTransformThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RejectionTransformThreshold);
		}
		if (visualizationOptions_ != null)
		{
			num ^= VisualizationOptions.GetHashCode();
		}
		if (foregroundOptions_ != null)
		{
			num ^= ForegroundOptions.GetHashCode();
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
		if (flowOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)FlowOptions);
		}
		if (motionOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)MotionOptions);
		}
		if (saliencyOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)SaliencyOptions);
		}
		if (HasEstimationClipSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteInt32(EstimationClipSize);
		}
		if (HasSubtractCameraMotionFromFeatures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(SubtractCameraMotionFromFeatures);
		}
		if (HasTrackIndex)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteInt32(TrackIndex);
		}
		if (HasComputeMotionSaliency)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteBool(ComputeMotionSaliency);
		}
		if (HasSelectSaliencyInliers)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteBool(SelectSaliencyInliers);
		}
		if (HasFilterSaliency)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteBool(FilterSaliency);
		}
		if (HasPostIrlsSmoothing)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteBool(PostIrlsSmoothing);
		}
		if (visualizationOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)90);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)VisualizationOptions);
		}
		if (foregroundOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)98);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ForegroundOptions);
		}
		if (HasRejectionTransformThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)109);
			((WriteContext)(ref output)).WriteFloat(RejectionTransformThreshold);
		}
		if (HasAnalysisPolicy)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)112);
			((WriteContext)(ref output)).WriteEnum((int)AnalysisPolicy);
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
		if (HasAnalysisPolicy)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AnalysisPolicy);
		}
		if (flowOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlowOptions);
		}
		if (motionOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotionOptions);
		}
		if (saliencyOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SaliencyOptions);
		}
		if (HasEstimationClipSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EstimationClipSize);
		}
		if (HasSubtractCameraMotionFromFeatures)
		{
			num += 2;
		}
		if (HasTrackIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrackIndex);
		}
		if (HasComputeMotionSaliency)
		{
			num += 2;
		}
		if (HasSelectSaliencyInliers)
		{
			num += 2;
		}
		if (HasFilterSaliency)
		{
			num += 2;
		}
		if (HasPostIrlsSmoothing)
		{
			num += 2;
		}
		if (HasRejectionTransformThreshold)
		{
			num += 5;
		}
		if (visualizationOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VisualizationOptions);
		}
		if (foregroundOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ForegroundOptions);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotionAnalysisOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasAnalysisPolicy)
		{
			AnalysisPolicy = other.AnalysisPolicy;
		}
		if (other.flowOptions_ != null)
		{
			if (flowOptions_ == null)
			{
				FlowOptions = new RegionFlowComputationOptions();
			}
			FlowOptions.MergeFrom(other.FlowOptions);
		}
		if (other.motionOptions_ != null)
		{
			if (motionOptions_ == null)
			{
				MotionOptions = new MotionEstimationOptions();
			}
			MotionOptions.MergeFrom(other.MotionOptions);
		}
		if (other.saliencyOptions_ != null)
		{
			if (saliencyOptions_ == null)
			{
				SaliencyOptions = new MotionSaliencyOptions();
			}
			SaliencyOptions.MergeFrom(other.SaliencyOptions);
		}
		if (other.HasEstimationClipSize)
		{
			EstimationClipSize = other.EstimationClipSize;
		}
		if (other.HasSubtractCameraMotionFromFeatures)
		{
			SubtractCameraMotionFromFeatures = other.SubtractCameraMotionFromFeatures;
		}
		if (other.HasTrackIndex)
		{
			TrackIndex = other.TrackIndex;
		}
		if (other.HasComputeMotionSaliency)
		{
			ComputeMotionSaliency = other.ComputeMotionSaliency;
		}
		if (other.HasSelectSaliencyInliers)
		{
			SelectSaliencyInliers = other.SelectSaliencyInliers;
		}
		if (other.HasFilterSaliency)
		{
			FilterSaliency = other.FilterSaliency;
		}
		if (other.HasPostIrlsSmoothing)
		{
			PostIrlsSmoothing = other.PostIrlsSmoothing;
		}
		if (other.HasRejectionTransformThreshold)
		{
			RejectionTransformThreshold = other.RejectionTransformThreshold;
		}
		if (other.visualizationOptions_ != null)
		{
			if (visualizationOptions_ == null)
			{
				VisualizationOptions = new Types.VisualizationOptions();
			}
			VisualizationOptions.MergeFrom(other.VisualizationOptions);
		}
		if (other.foregroundOptions_ != null)
		{
			if (foregroundOptions_ == null)
			{
				ForegroundOptions = new Types.ForegroundOptions();
			}
			ForegroundOptions.MergeFrom(other.ForegroundOptions);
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
				if (flowOptions_ == null)
				{
					FlowOptions = new RegionFlowComputationOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)FlowOptions);
				break;
			case 18u:
				if (motionOptions_ == null)
				{
					MotionOptions = new MotionEstimationOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)MotionOptions);
				break;
			case 26u:
				if (saliencyOptions_ == null)
				{
					SaliencyOptions = new MotionSaliencyOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)SaliencyOptions);
				break;
			case 32u:
				EstimationClipSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 40u:
				SubtractCameraMotionFromFeatures = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				TrackIndex = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 56u:
				ComputeMotionSaliency = ((ParseContext)(ref input)).ReadBool();
				break;
			case 64u:
				SelectSaliencyInliers = ((ParseContext)(ref input)).ReadBool();
				break;
			case 72u:
				FilterSaliency = ((ParseContext)(ref input)).ReadBool();
				break;
			case 80u:
				PostIrlsSmoothing = ((ParseContext)(ref input)).ReadBool();
				break;
			case 90u:
				if (visualizationOptions_ == null)
				{
					VisualizationOptions = new Types.VisualizationOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)VisualizationOptions);
				break;
			case 98u:
				if (foregroundOptions_ == null)
				{
					ForegroundOptions = new Types.ForegroundOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ForegroundOptions);
				break;
			case 109u:
				RejectionTransformThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 112u:
				AnalysisPolicy = (Types.AnalysisPolicy)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
