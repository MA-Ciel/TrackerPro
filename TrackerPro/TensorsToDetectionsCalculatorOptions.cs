using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TensorsToDetectionsCalculatorOptions : IMessage<TensorsToDetectionsCalculatorOptions>, IMessage, IEquatable<TensorsToDetectionsCalculatorOptions>, IDeepCloneable<TensorsToDetectionsCalculatorOptions>, IBufferMessage
{
	public enum BoxIndicesOneofCase
	{
		None = 0,
		BoxBoundariesIndices = 23
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum BoxFormat
		{
			[OriginalName("UNSPECIFIED")]
			Unspecified,
			[OriginalName("YXHW")]
			Yxhw,
			[OriginalName("XYWH")]
			Xywh,
			[OriginalName("XYXY")]
			Xyxy
		}

		public sealed class TensorMapping : IMessage<TensorMapping>, IMessage, IEquatable<TensorMapping>, IDeepCloneable<TensorMapping>, IBufferMessage
		{
			private static readonly MessageParser<TensorMapping> _parser = new MessageParser<TensorMapping>((Func<TensorMapping>)(() => new TensorMapping()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int DetectionsTensorIndexFieldNumber = 1;

			private static readonly int DetectionsTensorIndexDefaultValue = 0;

			private int detectionsTensorIndex_;

			public const int ClassesTensorIndexFieldNumber = 2;

			private static readonly int ClassesTensorIndexDefaultValue = 0;

			private int classesTensorIndex_;

			public const int ScoresTensorIndexFieldNumber = 3;

			private static readonly int ScoresTensorIndexDefaultValue = 0;

			private int scoresTensorIndex_;

			public const int NumDetectionsTensorIndexFieldNumber = 4;

			private static readonly int NumDetectionsTensorIndexDefaultValue = 0;

			private int numDetectionsTensorIndex_;

			public const int AnchorsTensorIndexFieldNumber = 5;

			private static readonly int AnchorsTensorIndexDefaultValue = 0;

			private int anchorsTensorIndex_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<TensorMapping> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TensorsToDetectionsCalculatorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int DetectionsTensorIndex
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return detectionsTensorIndex_;
					}
					return DetectionsTensorIndexDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					detectionsTensorIndex_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDetectionsTensorIndex => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int ClassesTensorIndex
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return classesTensorIndex_;
					}
					return ClassesTensorIndexDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					classesTensorIndex_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasClassesTensorIndex => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int ScoresTensorIndex
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return scoresTensorIndex_;
					}
					return ScoresTensorIndexDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					scoresTensorIndex_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasScoresTensorIndex => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NumDetectionsTensorIndex
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return numDetectionsTensorIndex_;
					}
					return NumDetectionsTensorIndexDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					numDetectionsTensorIndex_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumDetectionsTensorIndex => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int AnchorsTensorIndex
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return anchorsTensorIndex_;
					}
					return AnchorsTensorIndexDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					anchorsTensorIndex_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasAnchorsTensorIndex => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TensorMapping()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TensorMapping(TensorMapping other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				detectionsTensorIndex_ = other.detectionsTensorIndex_;
				classesTensorIndex_ = other.classesTensorIndex_;
				scoresTensorIndex_ = other.scoresTensorIndex_;
				numDetectionsTensorIndex_ = other.numDetectionsTensorIndex_;
				anchorsTensorIndex_ = other.anchorsTensorIndex_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public TensorMapping Clone()
			{
				return new TensorMapping(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDetectionsTensorIndex()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearClassesTensorIndex()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearScoresTensorIndex()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumDetectionsTensorIndex()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearAnchorsTensorIndex()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as TensorMapping);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(TensorMapping other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (DetectionsTensorIndex != other.DetectionsTensorIndex)
				{
					return false;
				}
				if (ClassesTensorIndex != other.ClassesTensorIndex)
				{
					return false;
				}
				if (ScoresTensorIndex != other.ScoresTensorIndex)
				{
					return false;
				}
				if (NumDetectionsTensorIndex != other.NumDetectionsTensorIndex)
				{
					return false;
				}
				if (AnchorsTensorIndex != other.AnchorsTensorIndex)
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
				if (HasDetectionsTensorIndex)
				{
					num ^= DetectionsTensorIndex.GetHashCode();
				}
				if (HasClassesTensorIndex)
				{
					num ^= ClassesTensorIndex.GetHashCode();
				}
				if (HasScoresTensorIndex)
				{
					num ^= ScoresTensorIndex.GetHashCode();
				}
				if (HasNumDetectionsTensorIndex)
				{
					num ^= NumDetectionsTensorIndex.GetHashCode();
				}
				if (HasAnchorsTensorIndex)
				{
					num ^= AnchorsTensorIndex.GetHashCode();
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
				if (HasDetectionsTensorIndex)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(DetectionsTensorIndex);
				}
				if (HasClassesTensorIndex)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(ClassesTensorIndex);
				}
				if (HasScoresTensorIndex)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(ScoresTensorIndex);
				}
				if (HasNumDetectionsTensorIndex)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteInt32(NumDetectionsTensorIndex);
				}
				if (HasAnchorsTensorIndex)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteInt32(AnchorsTensorIndex);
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
				if (HasDetectionsTensorIndex)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(DetectionsTensorIndex);
				}
				if (HasClassesTensorIndex)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(ClassesTensorIndex);
				}
				if (HasScoresTensorIndex)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(ScoresTensorIndex);
				}
				if (HasNumDetectionsTensorIndex)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NumDetectionsTensorIndex);
				}
				if (HasAnchorsTensorIndex)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(AnchorsTensorIndex);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(TensorMapping other)
			{
				if (other != null)
				{
					if (other.HasDetectionsTensorIndex)
					{
						DetectionsTensorIndex = other.DetectionsTensorIndex;
					}
					if (other.HasClassesTensorIndex)
					{
						ClassesTensorIndex = other.ClassesTensorIndex;
					}
					if (other.HasScoresTensorIndex)
					{
						ScoresTensorIndex = other.ScoresTensorIndex;
					}
					if (other.HasNumDetectionsTensorIndex)
					{
						NumDetectionsTensorIndex = other.NumDetectionsTensorIndex;
					}
					if (other.HasAnchorsTensorIndex)
					{
						AnchorsTensorIndex = other.AnchorsTensorIndex;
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
						DetectionsTensorIndex = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						ClassesTensorIndex = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						ScoresTensorIndex = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 32u:
						NumDetectionsTensorIndex = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 40u:
						AnchorsTensorIndex = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}

		public sealed class BoxBoundariesIndices : IMessage<BoxBoundariesIndices>, IMessage, IEquatable<BoxBoundariesIndices>, IDeepCloneable<BoxBoundariesIndices>, IBufferMessage
		{
			private static readonly MessageParser<BoxBoundariesIndices> _parser = new MessageParser<BoxBoundariesIndices>((Func<BoxBoundariesIndices>)(() => new BoxBoundariesIndices()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int YminFieldNumber = 1;

			private static readonly int YminDefaultValue = 0;

			private int ymin_;

			public const int XminFieldNumber = 2;

			private static readonly int XminDefaultValue = 1;

			private int xmin_;

			public const int YmaxFieldNumber = 3;

			private static readonly int YmaxDefaultValue = 2;

			private int ymax_;

			public const int XmaxFieldNumber = 4;

			private static readonly int XmaxDefaultValue = 3;

			private int xmax_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BoxBoundariesIndices> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => TensorsToDetectionsCalculatorOptions.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Ymin
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return ymin_;
					}
					return YminDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					ymin_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYmin => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Xmin
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return xmin_;
					}
					return XminDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					xmin_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXmin => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Ymax
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return ymax_;
					}
					return YmaxDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					ymax_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYmax => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Xmax
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return xmax_;
					}
					return XmaxDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					xmax_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXmax => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BoxBoundariesIndices()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BoxBoundariesIndices(BoxBoundariesIndices other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				ymin_ = other.ymin_;
				xmin_ = other.xmin_;
				ymax_ = other.ymax_;
				xmax_ = other.xmax_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BoxBoundariesIndices Clone()
			{
				return new BoxBoundariesIndices(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYmin()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXmin()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYmax()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXmax()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as BoxBoundariesIndices);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BoxBoundariesIndices other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Ymin != other.Ymin)
				{
					return false;
				}
				if (Xmin != other.Xmin)
				{
					return false;
				}
				if (Ymax != other.Ymax)
				{
					return false;
				}
				if (Xmax != other.Xmax)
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
				if (HasYmin)
				{
					num ^= Ymin.GetHashCode();
				}
				if (HasXmin)
				{
					num ^= Xmin.GetHashCode();
				}
				if (HasYmax)
				{
					num ^= Ymax.GetHashCode();
				}
				if (HasXmax)
				{
					num ^= Xmax.GetHashCode();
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
				if (HasYmin)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(Ymin);
				}
				if (HasXmin)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(Xmin);
				}
				if (HasYmax)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(Ymax);
				}
				if (HasXmax)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteInt32(Xmax);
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
				if (HasYmin)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Ymin);
				}
				if (HasXmin)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Xmin);
				}
				if (HasYmax)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Ymax);
				}
				if (HasXmax)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Xmax);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BoxBoundariesIndices other)
			{
				if (other != null)
				{
					if (other.HasYmin)
					{
						Ymin = other.Ymin;
					}
					if (other.HasXmin)
					{
						Xmin = other.Xmin;
					}
					if (other.HasYmax)
					{
						Ymax = other.Ymax;
					}
					if (other.HasXmax)
					{
						Xmax = other.Xmax;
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
						Ymin = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						Xmin = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						Ymax = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 32u:
						Xmax = ((ParseContext)(ref input)).ReadInt32();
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
		public static readonly Extension<CalculatorOptions, TensorsToDetectionsCalculatorOptions> Ext = new Extension<CalculatorOptions, TensorsToDetectionsCalculatorOptions>(335742639, FieldCodec.ForMessage<TensorsToDetectionsCalculatorOptions>(2685941114u, Parser));
	}

	private static readonly MessageParser<TensorsToDetectionsCalculatorOptions> _parser = new MessageParser<TensorsToDetectionsCalculatorOptions>((Func<TensorsToDetectionsCalculatorOptions>)(() => new TensorsToDetectionsCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int NumClassesFieldNumber = 1;

	private static readonly int NumClassesDefaultValue = 0;

	private int numClasses_;

	public const int NumBoxesFieldNumber = 2;

	private static readonly int NumBoxesDefaultValue = 0;

	private int numBoxes_;

	public const int NumCoordsFieldNumber = 3;

	private static readonly int NumCoordsDefaultValue = 0;

	private int numCoords_;

	public const int KeypointCoordOffsetFieldNumber = 9;

	private static readonly int KeypointCoordOffsetDefaultValue = 0;

	private int keypointCoordOffset_;

	public const int NumKeypointsFieldNumber = 10;

	private static readonly int NumKeypointsDefaultValue = 0;

	private int numKeypoints_;

	public const int NumValuesPerKeypointFieldNumber = 11;

	private static readonly int NumValuesPerKeypointDefaultValue = 2;

	private int numValuesPerKeypoint_;

	public const int BoxCoordOffsetFieldNumber = 12;

	private static readonly int BoxCoordOffsetDefaultValue = 0;

	private int boxCoordOffset_;

	public const int XScaleFieldNumber = 4;

	private static readonly float XScaleDefaultValue = 0f;

	private float xScale_;

	public const int YScaleFieldNumber = 5;

	private static readonly float YScaleDefaultValue = 0f;

	private float yScale_;

	public const int WScaleFieldNumber = 6;

	private static readonly float WScaleDefaultValue = 0f;

	private float wScale_;

	public const int HScaleFieldNumber = 7;

	private static readonly float HScaleDefaultValue = 0f;

	private float hScale_;

	public const int ApplyExponentialOnBoxSizeFieldNumber = 13;

	private static readonly bool ApplyExponentialOnBoxSizeDefaultValue = false;

	private bool applyExponentialOnBoxSize_;

	public const int ReverseOutputOrderFieldNumber = 14;

	private static readonly bool ReverseOutputOrderDefaultValue = false;

	private bool reverseOutputOrder_;

	public const int IgnoreClassesFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_ignoreClasses_codec = FieldCodec.ForInt32(64u);

	private readonly RepeatedField<int> ignoreClasses_ = new RepeatedField<int>();

	public const int AllowClassesFieldNumber = 21;

	private static readonly FieldCodec<int> _repeated_allowClasses_codec = FieldCodec.ForInt32(170u);

	private readonly RepeatedField<int> allowClasses_ = new RepeatedField<int>();

	public const int SigmoidScoreFieldNumber = 15;

	private static readonly bool SigmoidScoreDefaultValue = false;

	private bool sigmoidScore_;

	public const int ScoreClippingThreshFieldNumber = 16;

	private static readonly float ScoreClippingThreshDefaultValue = 0f;

	private float scoreClippingThresh_;

	public const int FlipVerticallyFieldNumber = 18;

	private static readonly bool FlipVerticallyDefaultValue = false;

	private bool flipVertically_;

	public const int MinScoreThreshFieldNumber = 19;

	private static readonly float MinScoreThreshDefaultValue = 0f;

	private float minScoreThresh_;

	public const int MaxResultsFieldNumber = 20;

	private static readonly int MaxResultsDefaultValue = -1;

	private int maxResults_;

	public const int TensorMappingFieldNumber = 22;

	private Types.TensorMapping tensorMapping_;

	public const int BoxBoundariesIndicesFieldNumber = 23;

	public const int BoxFormatFieldNumber = 24;

	private static readonly Types.BoxFormat BoxFormatDefaultValue = Types.BoxFormat.Unspecified;

	private Types.BoxFormat boxFormat_;

	private object boxIndices_;

	private BoxIndicesOneofCase boxIndicesCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TensorsToDetectionsCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TensorsToDetectionsCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumClasses
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numClasses_;
			}
			return NumClassesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numClasses_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumClasses => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumBoxes
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return numBoxes_;
			}
			return NumBoxesDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			numBoxes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumBoxes => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumCoords
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return numCoords_;
			}
			return NumCoordsDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			numCoords_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumCoords => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KeypointCoordOffset
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return keypointCoordOffset_;
			}
			return KeypointCoordOffsetDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			keypointCoordOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKeypointCoordOffset => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumKeypoints
	{
		get
		{
			if (((uint)_hasBits0 & 0x100u) != 0)
			{
				return numKeypoints_;
			}
			return NumKeypointsDefaultValue;
		}
		set
		{
			_hasBits0 |= 256;
			numKeypoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumKeypoints => (_hasBits0 & 0x100) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumValuesPerKeypoint
	{
		get
		{
			if (((uint)_hasBits0 & 0x200u) != 0)
			{
				return numValuesPerKeypoint_;
			}
			return NumValuesPerKeypointDefaultValue;
		}
		set
		{
			_hasBits0 |= 512;
			numValuesPerKeypoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumValuesPerKeypoint => (_hasBits0 & 0x200) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BoxCoordOffset
	{
		get
		{
			if (((uint)_hasBits0 & 0x400u) != 0)
			{
				return boxCoordOffset_;
			}
			return BoxCoordOffsetDefaultValue;
		}
		set
		{
			_hasBits0 |= 1024;
			boxCoordOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoxCoordOffset => (_hasBits0 & 0x400) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float XScale
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return xScale_;
			}
			return XScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			xScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasXScale => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float YScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return yScale_;
			}
			return YScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			yScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasYScale => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float WScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return wScale_;
			}
			return WScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			wScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWScale => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HScale
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return hScale_;
			}
			return HScaleDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			hScale_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHScale => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ApplyExponentialOnBoxSize
	{
		get
		{
			if (((uint)_hasBits0 & 0x800u) != 0)
			{
				return applyExponentialOnBoxSize_;
			}
			return ApplyExponentialOnBoxSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2048;
			applyExponentialOnBoxSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasApplyExponentialOnBoxSize => (_hasBits0 & 0x800) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReverseOutputOrder
	{
		get
		{
			if (((uint)_hasBits0 & 0x1000u) != 0)
			{
				return reverseOutputOrder_;
			}
			return ReverseOutputOrderDefaultValue;
		}
		set
		{
			_hasBits0 |= 4096;
			reverseOutputOrder_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasReverseOutputOrder => (_hasBits0 & 0x1000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> IgnoreClasses => ignoreClasses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AllowClasses => allowClasses_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SigmoidScore
	{
		get
		{
			if (((uint)_hasBits0 & 0x2000u) != 0)
			{
				return sigmoidScore_;
			}
			return SigmoidScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 8192;
			sigmoidScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSigmoidScore => (_hasBits0 & 0x2000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScoreClippingThresh
	{
		get
		{
			if (((uint)_hasBits0 & 0x4000u) != 0)
			{
				return scoreClippingThresh_;
			}
			return ScoreClippingThreshDefaultValue;
		}
		set
		{
			_hasBits0 |= 16384;
			scoreClippingThresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasScoreClippingThresh => (_hasBits0 & 0x4000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FlipVertically
	{
		get
		{
			if (((uint)_hasBits0 & 0x8000u) != 0)
			{
				return flipVertically_;
			}
			return FlipVerticallyDefaultValue;
		}
		set
		{
			_hasBits0 |= 32768;
			flipVertically_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFlipVertically => (_hasBits0 & 0x8000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinScoreThresh
	{
		get
		{
			if (((uint)_hasBits0 & 0x10000u) != 0)
			{
				return minScoreThresh_;
			}
			return MinScoreThreshDefaultValue;
		}
		set
		{
			_hasBits0 |= 65536;
			minScoreThresh_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinScoreThresh => (_hasBits0 & 0x10000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxResults
	{
		get
		{
			if (((uint)_hasBits0 & 0x20000u) != 0)
			{
				return maxResults_;
			}
			return MaxResultsDefaultValue;
		}
		set
		{
			_hasBits0 |= 131072;
			maxResults_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxResults => (_hasBits0 & 0x20000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.TensorMapping TensorMapping
	{
		get
		{
			return tensorMapping_;
		}
		set
		{
			tensorMapping_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BoxBoundariesIndices BoxBoundariesIndices
	{
		get
		{
			if (boxIndicesCase_ != BoxIndicesOneofCase.BoxBoundariesIndices)
			{
				return null;
			}
			return (Types.BoxBoundariesIndices)boxIndices_;
		}
		set
		{
			boxIndices_ = value;
			boxIndicesCase_ = ((value != null) ? BoxIndicesOneofCase.BoxBoundariesIndices : BoxIndicesOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BoxFormat BoxFormat
	{
		get
		{
			if (((uint)_hasBits0 & 0x40000u) != 0)
			{
				return boxFormat_;
			}
			return BoxFormatDefaultValue;
		}
		set
		{
			_hasBits0 |= 262144;
			boxFormat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoxFormat => (_hasBits0 & 0x40000) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxIndicesOneofCase BoxIndicesCase => boxIndicesCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToDetectionsCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToDetectionsCalculatorOptions(TensorsToDetectionsCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		numClasses_ = other.numClasses_;
		numBoxes_ = other.numBoxes_;
		numCoords_ = other.numCoords_;
		keypointCoordOffset_ = other.keypointCoordOffset_;
		numKeypoints_ = other.numKeypoints_;
		numValuesPerKeypoint_ = other.numValuesPerKeypoint_;
		boxCoordOffset_ = other.boxCoordOffset_;
		xScale_ = other.xScale_;
		yScale_ = other.yScale_;
		wScale_ = other.wScale_;
		hScale_ = other.hScale_;
		applyExponentialOnBoxSize_ = other.applyExponentialOnBoxSize_;
		reverseOutputOrder_ = other.reverseOutputOrder_;
		ignoreClasses_ = other.ignoreClasses_.Clone();
		allowClasses_ = other.allowClasses_.Clone();
		sigmoidScore_ = other.sigmoidScore_;
		scoreClippingThresh_ = other.scoreClippingThresh_;
		flipVertically_ = other.flipVertically_;
		minScoreThresh_ = other.minScoreThresh_;
		maxResults_ = other.maxResults_;
		tensorMapping_ = ((other.tensorMapping_ != null) ? other.tensorMapping_.Clone() : null);
		boxFormat_ = other.boxFormat_;
		if (other.BoxIndicesCase == BoxIndicesOneofCase.BoxBoundariesIndices)
		{
			BoxBoundariesIndices = other.BoxBoundariesIndices.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToDetectionsCalculatorOptions Clone()
	{
		return new TensorsToDetectionsCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumClasses()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumBoxes()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumCoords()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKeypointCoordOffset()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumKeypoints()
	{
		_hasBits0 &= -257;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumValuesPerKeypoint()
	{
		_hasBits0 &= -513;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoxCoordOffset()
	{
		_hasBits0 &= -1025;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearXScale()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearYScale()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWScale()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHScale()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearApplyExponentialOnBoxSize()
	{
		_hasBits0 &= -2049;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearReverseOutputOrder()
	{
		_hasBits0 &= -4097;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSigmoidScore()
	{
		_hasBits0 &= -8193;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScoreClippingThresh()
	{
		_hasBits0 &= -16385;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFlipVertically()
	{
		_hasBits0 &= -32769;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinScoreThresh()
	{
		_hasBits0 &= -65537;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxResults()
	{
		_hasBits0 &= -131073;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoxFormat()
	{
		_hasBits0 &= -262145;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoxIndices()
	{
		boxIndicesCase_ = BoxIndicesOneofCase.None;
		boxIndices_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TensorsToDetectionsCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TensorsToDetectionsCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NumClasses != other.NumClasses)
		{
			return false;
		}
		if (NumBoxes != other.NumBoxes)
		{
			return false;
		}
		if (NumCoords != other.NumCoords)
		{
			return false;
		}
		if (KeypointCoordOffset != other.KeypointCoordOffset)
		{
			return false;
		}
		if (NumKeypoints != other.NumKeypoints)
		{
			return false;
		}
		if (NumValuesPerKeypoint != other.NumValuesPerKeypoint)
		{
			return false;
		}
		if (BoxCoordOffset != other.BoxCoordOffset)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(XScale, other.XScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(YScale, other.YScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(WScale, other.WScale))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HScale, other.HScale))
		{
			return false;
		}
		if (ApplyExponentialOnBoxSize != other.ApplyExponentialOnBoxSize)
		{
			return false;
		}
		if (ReverseOutputOrder != other.ReverseOutputOrder)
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
		if (SigmoidScore != other.SigmoidScore)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScoreClippingThresh, other.ScoreClippingThresh))
		{
			return false;
		}
		if (FlipVertically != other.FlipVertically)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinScoreThresh, other.MinScoreThresh))
		{
			return false;
		}
		if (MaxResults != other.MaxResults)
		{
			return false;
		}
		if (!object.Equals(TensorMapping, other.TensorMapping))
		{
			return false;
		}
		if (!object.Equals(BoxBoundariesIndices, other.BoxBoundariesIndices))
		{
			return false;
		}
		if (BoxFormat != other.BoxFormat)
		{
			return false;
		}
		if (BoxIndicesCase != other.BoxIndicesCase)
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
		if (HasNumClasses)
		{
			num ^= NumClasses.GetHashCode();
		}
		if (HasNumBoxes)
		{
			num ^= NumBoxes.GetHashCode();
		}
		if (HasNumCoords)
		{
			num ^= NumCoords.GetHashCode();
		}
		if (HasKeypointCoordOffset)
		{
			num ^= KeypointCoordOffset.GetHashCode();
		}
		if (HasNumKeypoints)
		{
			num ^= NumKeypoints.GetHashCode();
		}
		if (HasNumValuesPerKeypoint)
		{
			num ^= NumValuesPerKeypoint.GetHashCode();
		}
		if (HasBoxCoordOffset)
		{
			num ^= BoxCoordOffset.GetHashCode();
		}
		if (HasXScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(XScale);
		}
		if (HasYScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(YScale);
		}
		if (HasWScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(WScale);
		}
		if (HasHScale)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HScale);
		}
		if (HasApplyExponentialOnBoxSize)
		{
			num ^= ApplyExponentialOnBoxSize.GetHashCode();
		}
		if (HasReverseOutputOrder)
		{
			num ^= ReverseOutputOrder.GetHashCode();
		}
		num ^= ((object)ignoreClasses_).GetHashCode();
		num ^= ((object)allowClasses_).GetHashCode();
		if (HasSigmoidScore)
		{
			num ^= SigmoidScore.GetHashCode();
		}
		if (HasScoreClippingThresh)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScoreClippingThresh);
		}
		if (HasFlipVertically)
		{
			num ^= FlipVertically.GetHashCode();
		}
		if (HasMinScoreThresh)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinScoreThresh);
		}
		if (HasMaxResults)
		{
			num ^= MaxResults.GetHashCode();
		}
		if (tensorMapping_ != null)
		{
			num ^= TensorMapping.GetHashCode();
		}
		if (boxIndicesCase_ == BoxIndicesOneofCase.BoxBoundariesIndices)
		{
			num ^= BoxBoundariesIndices.GetHashCode();
		}
		if (HasBoxFormat)
		{
			num ^= BoxFormat.GetHashCode();
		}
		num ^= (int)boxIndicesCase_;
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
		if (HasNumClasses)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(NumClasses);
		}
		if (HasNumBoxes)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(NumBoxes);
		}
		if (HasNumCoords)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(NumCoords);
		}
		if (HasXScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)37);
			((WriteContext)(ref output)).WriteFloat(XScale);
		}
		if (HasYScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)45);
			((WriteContext)(ref output)).WriteFloat(YScale);
		}
		if (HasWScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)53);
			((WriteContext)(ref output)).WriteFloat(WScale);
		}
		if (HasHScale)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(HScale);
		}
		ignoreClasses_.WriteTo(ref output, _repeated_ignoreClasses_codec);
		if (HasKeypointCoordOffset)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteInt32(KeypointCoordOffset);
		}
		if (HasNumKeypoints)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)80);
			((WriteContext)(ref output)).WriteInt32(NumKeypoints);
		}
		if (HasNumValuesPerKeypoint)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)88);
			((WriteContext)(ref output)).WriteInt32(NumValuesPerKeypoint);
		}
		if (HasBoxCoordOffset)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)96);
			((WriteContext)(ref output)).WriteInt32(BoxCoordOffset);
		}
		if (HasApplyExponentialOnBoxSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)104);
			((WriteContext)(ref output)).WriteBool(ApplyExponentialOnBoxSize);
		}
		if (HasReverseOutputOrder)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)112);
			((WriteContext)(ref output)).WriteBool(ReverseOutputOrder);
		}
		if (HasSigmoidScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)120);
			((WriteContext)(ref output)).WriteBool(SigmoidScore);
		}
		if (HasScoreClippingThresh)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)133, (byte)1);
			((WriteContext)(ref output)).WriteFloat(ScoreClippingThresh);
		}
		if (HasFlipVertically)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)144, (byte)1);
			((WriteContext)(ref output)).WriteBool(FlipVertically);
		}
		if (HasMinScoreThresh)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)157, (byte)1);
			((WriteContext)(ref output)).WriteFloat(MinScoreThresh);
		}
		if (HasMaxResults)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)160, (byte)1);
			((WriteContext)(ref output)).WriteInt32(MaxResults);
		}
		allowClasses_.WriteTo(ref output, _repeated_allowClasses_codec);
		if (tensorMapping_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)178, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)TensorMapping);
		}
		if (boxIndicesCase_ == BoxIndicesOneofCase.BoxBoundariesIndices)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)186, (byte)1);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)BoxBoundariesIndices);
		}
		if (HasBoxFormat)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)192, (byte)1);
			((WriteContext)(ref output)).WriteEnum((int)BoxFormat);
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
		if (HasNumClasses)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumClasses);
		}
		if (HasNumBoxes)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumBoxes);
		}
		if (HasNumCoords)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumCoords);
		}
		if (HasKeypointCoordOffset)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeypointCoordOffset);
		}
		if (HasNumKeypoints)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumKeypoints);
		}
		if (HasNumValuesPerKeypoint)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumValuesPerKeypoint);
		}
		if (HasBoxCoordOffset)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoxCoordOffset);
		}
		if (HasXScale)
		{
			num += 5;
		}
		if (HasYScale)
		{
			num += 5;
		}
		if (HasWScale)
		{
			num += 5;
		}
		if (HasHScale)
		{
			num += 5;
		}
		if (HasApplyExponentialOnBoxSize)
		{
			num += 2;
		}
		if (HasReverseOutputOrder)
		{
			num += 2;
		}
		num += ignoreClasses_.CalculateSize(_repeated_ignoreClasses_codec);
		num += allowClasses_.CalculateSize(_repeated_allowClasses_codec);
		if (HasSigmoidScore)
		{
			num += 2;
		}
		if (HasScoreClippingThresh)
		{
			num += 6;
		}
		if (HasFlipVertically)
		{
			num += 3;
		}
		if (HasMinScoreThresh)
		{
			num += 6;
		}
		if (HasMaxResults)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MaxResults);
		}
		if (tensorMapping_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TensorMapping);
		}
		if (boxIndicesCase_ == BoxIndicesOneofCase.BoxBoundariesIndices)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoxBoundariesIndices);
		}
		if (HasBoxFormat)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)BoxFormat);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TensorsToDetectionsCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasNumClasses)
		{
			NumClasses = other.NumClasses;
		}
		if (other.HasNumBoxes)
		{
			NumBoxes = other.NumBoxes;
		}
		if (other.HasNumCoords)
		{
			NumCoords = other.NumCoords;
		}
		if (other.HasKeypointCoordOffset)
		{
			KeypointCoordOffset = other.KeypointCoordOffset;
		}
		if (other.HasNumKeypoints)
		{
			NumKeypoints = other.NumKeypoints;
		}
		if (other.HasNumValuesPerKeypoint)
		{
			NumValuesPerKeypoint = other.NumValuesPerKeypoint;
		}
		if (other.HasBoxCoordOffset)
		{
			BoxCoordOffset = other.BoxCoordOffset;
		}
		if (other.HasXScale)
		{
			XScale = other.XScale;
		}
		if (other.HasYScale)
		{
			YScale = other.YScale;
		}
		if (other.HasWScale)
		{
			WScale = other.WScale;
		}
		if (other.HasHScale)
		{
			HScale = other.HScale;
		}
		if (other.HasApplyExponentialOnBoxSize)
		{
			ApplyExponentialOnBoxSize = other.ApplyExponentialOnBoxSize;
		}
		if (other.HasReverseOutputOrder)
		{
			ReverseOutputOrder = other.ReverseOutputOrder;
		}
		ignoreClasses_.Add((IEnumerable<int>)other.ignoreClasses_);
		allowClasses_.Add((IEnumerable<int>)other.allowClasses_);
		if (other.HasSigmoidScore)
		{
			SigmoidScore = other.SigmoidScore;
		}
		if (other.HasScoreClippingThresh)
		{
			ScoreClippingThresh = other.ScoreClippingThresh;
		}
		if (other.HasFlipVertically)
		{
			FlipVertically = other.FlipVertically;
		}
		if (other.HasMinScoreThresh)
		{
			MinScoreThresh = other.MinScoreThresh;
		}
		if (other.HasMaxResults)
		{
			MaxResults = other.MaxResults;
		}
		if (other.tensorMapping_ != null)
		{
			if (tensorMapping_ == null)
			{
				TensorMapping = new Types.TensorMapping();
			}
			TensorMapping.MergeFrom(other.TensorMapping);
		}
		if (other.HasBoxFormat)
		{
			BoxFormat = other.BoxFormat;
		}
		if (other.BoxIndicesCase == BoxIndicesOneofCase.BoxBoundariesIndices)
		{
			if (BoxBoundariesIndices == null)
			{
				BoxBoundariesIndices = new Types.BoxBoundariesIndices();
			}
			BoxBoundariesIndices.MergeFrom(other.BoxBoundariesIndices);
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
				NumClasses = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				NumBoxes = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				NumCoords = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 37u:
				XScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 45u:
				YScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 53u:
				WScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 61u:
				HScale = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 64u:
			case 66u:
				ignoreClasses_.AddEntriesFrom(ref input, _repeated_ignoreClasses_codec);
				break;
			case 72u:
				KeypointCoordOffset = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 80u:
				NumKeypoints = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 88u:
				NumValuesPerKeypoint = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 96u:
				BoxCoordOffset = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 104u:
				ApplyExponentialOnBoxSize = ((ParseContext)(ref input)).ReadBool();
				break;
			case 112u:
				ReverseOutputOrder = ((ParseContext)(ref input)).ReadBool();
				break;
			case 120u:
				SigmoidScore = ((ParseContext)(ref input)).ReadBool();
				break;
			case 133u:
				ScoreClippingThresh = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 144u:
				FlipVertically = ((ParseContext)(ref input)).ReadBool();
				break;
			case 157u:
				MinScoreThresh = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 160u:
				MaxResults = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 168u:
			case 170u:
				allowClasses_.AddEntriesFrom(ref input, _repeated_allowClasses_codec);
				break;
			case 178u:
				if (tensorMapping_ == null)
				{
					TensorMapping = new Types.TensorMapping();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)TensorMapping);
				break;
			case 186u:
			{
				Types.BoxBoundariesIndices boxBoundariesIndices = new Types.BoxBoundariesIndices();
				if (boxIndicesCase_ == BoxIndicesOneofCase.BoxBoundariesIndices)
				{
					boxBoundariesIndices.MergeFrom(BoxBoundariesIndices);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)boxBoundariesIndices);
				BoxBoundariesIndices = boxBoundariesIndices;
				break;
			}
			case 192u:
				BoxFormat = (Types.BoxFormat)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
