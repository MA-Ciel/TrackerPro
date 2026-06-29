using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class BoxDetectorOptions : IMessage<BoxDetectorOptions>, IMessage, IEquatable<BoxDetectorOptions>, IDeepCloneable<BoxDetectorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum IndexType
		{
			[OriginalName("INDEX_UNSPECIFIED")]
			IndexUnspecified,
			[OriginalName("OPENCV_BF")]
			OpencvBf
		}

		public sealed class ImageQuerySettings : IMessage<ImageQuerySettings>, IMessage, IEquatable<ImageQuerySettings>, IDeepCloneable<ImageQuerySettings>, IBufferMessage
		{
			private static readonly MessageParser<ImageQuerySettings> _parser = new MessageParser<ImageQuerySettings>((Func<ImageQuerySettings>)(() => new ImageQuerySettings()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int PyramidBottomSizeFieldNumber = 1;

			private static readonly int PyramidBottomSizeDefaultValue = 640;

			private int pyramidBottomSize_;

			public const int PyramidScaleFactorFieldNumber = 2;

			private static readonly float PyramidScaleFactorDefaultValue = 1.2f;

			private float pyramidScaleFactor_;

			public const int MaxPyramidLevelsFieldNumber = 3;

			private static readonly int MaxPyramidLevelsDefaultValue = 4;

			private int maxPyramidLevels_;

			public const int MaxFeaturesFieldNumber = 4;

			private static readonly int MaxFeaturesDefaultValue = 500;

			private int maxFeatures_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ImageQuerySettings> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => BoxDetectorOptions.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int PyramidBottomSize
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return pyramidBottomSize_;
					}
					return PyramidBottomSizeDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					pyramidBottomSize_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasPyramidBottomSize => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float PyramidScaleFactor
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return pyramidScaleFactor_;
					}
					return PyramidScaleFactorDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					pyramidScaleFactor_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasPyramidScaleFactor => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MaxPyramidLevels
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return maxPyramidLevels_;
					}
					return MaxPyramidLevelsDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					maxPyramidLevels_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxPyramidLevels => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int MaxFeatures
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return maxFeatures_;
					}
					return MaxFeaturesDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					maxFeatures_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasMaxFeatures => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ImageQuerySettings()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ImageQuerySettings(ImageQuerySettings other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				pyramidBottomSize_ = other.pyramidBottomSize_;
				pyramidScaleFactor_ = other.pyramidScaleFactor_;
				maxPyramidLevels_ = other.maxPyramidLevels_;
				maxFeatures_ = other.maxFeatures_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ImageQuerySettings Clone()
			{
				return new ImageQuerySettings(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearPyramidBottomSize()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearPyramidScaleFactor()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxPyramidLevels()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearMaxFeatures()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as ImageQuerySettings);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ImageQuerySettings other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (PyramidBottomSize != other.PyramidBottomSize)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(PyramidScaleFactor, other.PyramidScaleFactor))
				{
					return false;
				}
				if (MaxPyramidLevels != other.MaxPyramidLevels)
				{
					return false;
				}
				if (MaxFeatures != other.MaxFeatures)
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
				if (HasPyramidBottomSize)
				{
					num ^= PyramidBottomSize.GetHashCode();
				}
				if (HasPyramidScaleFactor)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(PyramidScaleFactor);
				}
				if (HasMaxPyramidLevels)
				{
					num ^= MaxPyramidLevels.GetHashCode();
				}
				if (HasMaxFeatures)
				{
					num ^= MaxFeatures.GetHashCode();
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
				if (HasPyramidBottomSize)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(PyramidBottomSize);
				}
				if (HasPyramidScaleFactor)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(PyramidScaleFactor);
				}
				if (HasMaxPyramidLevels)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(MaxPyramidLevels);
				}
				if (HasMaxFeatures)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteInt32(MaxFeatures);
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
				if (HasPyramidBottomSize)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(PyramidBottomSize);
				}
				if (HasPyramidScaleFactor)
				{
					num += 5;
				}
				if (HasMaxPyramidLevels)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MaxPyramidLevels);
				}
				if (HasMaxFeatures)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MaxFeatures);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ImageQuerySettings other)
			{
				if (other != null)
				{
					if (other.HasPyramidBottomSize)
					{
						PyramidBottomSize = other.PyramidBottomSize;
					}
					if (other.HasPyramidScaleFactor)
					{
						PyramidScaleFactor = other.PyramidScaleFactor;
					}
					if (other.HasMaxPyramidLevels)
					{
						MaxPyramidLevels = other.MaxPyramidLevels;
					}
					if (other.HasMaxFeatures)
					{
						MaxFeatures = other.MaxFeatures;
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
						PyramidBottomSize = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 21u:
						PyramidScaleFactor = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 24u:
						MaxPyramidLevels = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 32u:
						MaxFeatures = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<BoxDetectorOptions> _parser = new MessageParser<BoxDetectorOptions>((Func<BoxDetectorOptions>)(() => new BoxDetectorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IndexTypeFieldNumber = 1;

	private static readonly Types.IndexType IndexTypeDefaultValue = Types.IndexType.OpencvBf;

	private Types.IndexType indexType_;

	public const int DetectEveryNFrameFieldNumber = 2;

	private static readonly int DetectEveryNFrameDefaultValue = 0;

	private int detectEveryNFrame_;

	public const int DetectOutOfFovFieldNumber = 4;

	private static readonly bool DetectOutOfFovDefaultValue = false;

	private bool detectOutOfFov_;

	public const int ImageQuerySettingsFieldNumber = 3;

	private Types.ImageQuerySettings imageQuerySettings_;

	public const int DescriptorDimsFieldNumber = 5;

	private static readonly int DescriptorDimsDefaultValue = 40;

	private int descriptorDims_;

	public const int MinNumCorrespondenceFieldNumber = 6;

	private static readonly int MinNumCorrespondenceDefaultValue = 5;

	private int minNumCorrespondence_;

	public const int RansacReprojectionThresholdFieldNumber = 7;

	private static readonly float RansacReprojectionThresholdDefaultValue = 0.005f;

	private float ransacReprojectionThreshold_;

	public const int MaxMatchDistanceFieldNumber = 8;

	private static readonly float MaxMatchDistanceDefaultValue = 0.9f;

	private float maxMatchDistance_;

	public const int MaxPerspectiveFactorFieldNumber = 9;

	private static readonly float MaxPerspectiveFactorDefaultValue = 0.1f;

	private float maxPerspectiveFactor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BoxDetectorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BoxDetectorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.IndexType IndexType
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return indexType_;
			}
			return IndexTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			indexType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIndexType => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DetectEveryNFrame
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return detectEveryNFrame_;
			}
			return DetectEveryNFrameDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			detectEveryNFrame_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDetectEveryNFrame => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DetectOutOfFov
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return detectOutOfFov_;
			}
			return DetectOutOfFovDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			detectOutOfFov_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDetectOutOfFov => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.ImageQuerySettings ImageQuerySettings
	{
		get
		{
			return imageQuerySettings_;
		}
		set
		{
			imageQuerySettings_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DescriptorDims
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return descriptorDims_;
			}
			return DescriptorDimsDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			descriptorDims_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDescriptorDims => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinNumCorrespondence
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return minNumCorrespondence_;
			}
			return MinNumCorrespondenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			minNumCorrespondence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinNumCorrespondence => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float RansacReprojectionThreshold
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return ransacReprojectionThreshold_;
			}
			return RansacReprojectionThresholdDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			ransacReprojectionThreshold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRansacReprojectionThreshold => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxMatchDistance
	{
		get
		{
			if (((uint)_hasBits0 & 0x40u) != 0)
			{
				return maxMatchDistance_;
			}
			return MaxMatchDistanceDefaultValue;
		}
		set
		{
			_hasBits0 |= 64;
			maxMatchDistance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxMatchDistance => (_hasBits0 & 0x40) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxPerspectiveFactor
	{
		get
		{
			if (((uint)_hasBits0 & 0x80u) != 0)
			{
				return maxPerspectiveFactor_;
			}
			return MaxPerspectiveFactorDefaultValue;
		}
		set
		{
			_hasBits0 |= 128;
			maxPerspectiveFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMaxPerspectiveFactor => (_hasBits0 & 0x80) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorOptions(BoxDetectorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		indexType_ = other.indexType_;
		detectEveryNFrame_ = other.detectEveryNFrame_;
		detectOutOfFov_ = other.detectOutOfFov_;
		imageQuerySettings_ = ((other.imageQuerySettings_ != null) ? other.imageQuerySettings_.Clone() : null);
		descriptorDims_ = other.descriptorDims_;
		minNumCorrespondence_ = other.minNumCorrespondence_;
		ransacReprojectionThreshold_ = other.ransacReprojectionThreshold_;
		maxMatchDistance_ = other.maxMatchDistance_;
		maxPerspectiveFactor_ = other.maxPerspectiveFactor_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoxDetectorOptions Clone()
	{
		return new BoxDetectorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIndexType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDetectEveryNFrame()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDetectOutOfFov()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDescriptorDims()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinNumCorrespondence()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRansacReprojectionThreshold()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxMatchDistance()
	{
		_hasBits0 &= -65;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMaxPerspectiveFactor()
	{
		_hasBits0 &= -129;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoxDetectorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoxDetectorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IndexType != other.IndexType)
		{
			return false;
		}
		if (DetectEveryNFrame != other.DetectEveryNFrame)
		{
			return false;
		}
		if (DetectOutOfFov != other.DetectOutOfFov)
		{
			return false;
		}
		if (!object.Equals(ImageQuerySettings, other.ImageQuerySettings))
		{
			return false;
		}
		if (DescriptorDims != other.DescriptorDims)
		{
			return false;
		}
		if (MinNumCorrespondence != other.MinNumCorrespondence)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(RansacReprojectionThreshold, other.RansacReprojectionThreshold))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxMatchDistance, other.MaxMatchDistance))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxPerspectiveFactor, other.MaxPerspectiveFactor))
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
		if (HasIndexType)
		{
			num ^= IndexType.GetHashCode();
		}
		if (HasDetectEveryNFrame)
		{
			num ^= DetectEveryNFrame.GetHashCode();
		}
		if (HasDetectOutOfFov)
		{
			num ^= DetectOutOfFov.GetHashCode();
		}
		if (imageQuerySettings_ != null)
		{
			num ^= ImageQuerySettings.GetHashCode();
		}
		if (HasDescriptorDims)
		{
			num ^= DescriptorDims.GetHashCode();
		}
		if (HasMinNumCorrespondence)
		{
			num ^= MinNumCorrespondence.GetHashCode();
		}
		if (HasRansacReprojectionThreshold)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(RansacReprojectionThreshold);
		}
		if (HasMaxMatchDistance)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxMatchDistance);
		}
		if (HasMaxPerspectiveFactor)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxPerspectiveFactor);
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
		if (HasIndexType)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)IndexType);
		}
		if (HasDetectEveryNFrame)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(DetectEveryNFrame);
		}
		if (imageQuerySettings_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)ImageQuerySettings);
		}
		if (HasDetectOutOfFov)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(DetectOutOfFov);
		}
		if (HasDescriptorDims)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteInt32(DescriptorDims);
		}
		if (HasMinNumCorrespondence)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteInt32(MinNumCorrespondence);
		}
		if (HasRansacReprojectionThreshold)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(RansacReprojectionThreshold);
		}
		if (HasMaxMatchDistance)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)69);
			((WriteContext)(ref output)).WriteFloat(MaxMatchDistance);
		}
		if (HasMaxPerspectiveFactor)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(MaxPerspectiveFactor);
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
		if (HasIndexType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IndexType);
		}
		if (HasDetectEveryNFrame)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DetectEveryNFrame);
		}
		if (HasDetectOutOfFov)
		{
			num += 2;
		}
		if (imageQuerySettings_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ImageQuerySettings);
		}
		if (HasDescriptorDims)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DescriptorDims);
		}
		if (HasMinNumCorrespondence)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinNumCorrespondence);
		}
		if (HasRansacReprojectionThreshold)
		{
			num += 5;
		}
		if (HasMaxMatchDistance)
		{
			num += 5;
		}
		if (HasMaxPerspectiveFactor)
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
	public void MergeFrom(BoxDetectorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasIndexType)
		{
			IndexType = other.IndexType;
		}
		if (other.HasDetectEveryNFrame)
		{
			DetectEveryNFrame = other.DetectEveryNFrame;
		}
		if (other.HasDetectOutOfFov)
		{
			DetectOutOfFov = other.DetectOutOfFov;
		}
		if (other.imageQuerySettings_ != null)
		{
			if (imageQuerySettings_ == null)
			{
				ImageQuerySettings = new Types.ImageQuerySettings();
			}
			ImageQuerySettings.MergeFrom(other.ImageQuerySettings);
		}
		if (other.HasDescriptorDims)
		{
			DescriptorDims = other.DescriptorDims;
		}
		if (other.HasMinNumCorrespondence)
		{
			MinNumCorrespondence = other.MinNumCorrespondence;
		}
		if (other.HasRansacReprojectionThreshold)
		{
			RansacReprojectionThreshold = other.RansacReprojectionThreshold;
		}
		if (other.HasMaxMatchDistance)
		{
			MaxMatchDistance = other.MaxMatchDistance;
		}
		if (other.HasMaxPerspectiveFactor)
		{
			MaxPerspectiveFactor = other.MaxPerspectiveFactor;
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
				IndexType = (Types.IndexType)((ParseContext)(ref input)).ReadEnum();
				break;
			case 16u:
				DetectEveryNFrame = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 26u:
				if (imageQuerySettings_ == null)
				{
					ImageQuerySettings = new Types.ImageQuerySettings();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)ImageQuerySettings);
				break;
			case 32u:
				DetectOutOfFov = ((ParseContext)(ref input)).ReadBool();
				break;
			case 40u:
				DescriptorDims = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 48u:
				MinNumCorrespondence = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 61u:
				RansacReprojectionThreshold = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 69u:
				MaxMatchDistance = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 77u:
				MaxPerspectiveFactor = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
