using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RegionFlowFrame : IExtendableMessage<RegionFlowFrame>, IMessage<RegionFlowFrame>, IMessage, IEquatable<RegionFlowFrame>, IDeepCloneable<RegionFlowFrame>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class RegionFlow : IExtendableMessage<RegionFlow>, IMessage<RegionFlow>, IMessage, IEquatable<RegionFlow>, IDeepCloneable<RegionFlow>, IBufferMessage
		{
			private static readonly MessageParser<RegionFlow> _parser = new MessageParser<RegionFlow>((Func<RegionFlow>)(() => new RegionFlow()));

			private UnknownFieldSet _unknownFields;

			private ExtensionSet<RegionFlow> _extensions;

			private int _hasBits0;

			public const int RegionIdFieldNumber = 1;

			private static readonly int RegionIdDefaultValue = 0;

			private int regionId_;

			public const int CentroidXFieldNumber = 2;

			private static readonly float CentroidXDefaultValue = 0f;

			private float centroidX_;

			public const int CentroidYFieldNumber = 3;

			private static readonly float CentroidYDefaultValue = 0f;

			private float centroidY_;

			public const int FlowXFieldNumber = 4;

			private static readonly float FlowXDefaultValue = 0f;

			private float flowX_;

			public const int FlowYFieldNumber = 5;

			private static readonly float FlowYDefaultValue = 0f;

			private float flowY_;

			public const int FeatureFieldNumber = 7;

			private static readonly FieldCodec<RegionFlowFeature> _repeated_feature_codec = FieldCodec.ForMessage<RegionFlowFeature>(58u, RegionFlowFeature.Parser);

			private readonly RepeatedField<RegionFlowFeature> feature_ = new RepeatedField<RegionFlowFeature>();

			private ExtensionSet<RegionFlow> _Extensions => _extensions;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<RegionFlow> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RegionFlowFrame.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int RegionId
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return regionId_;
					}
					return RegionIdDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					regionId_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRegionId => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float CentroidX
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return centroidX_;
					}
					return CentroidXDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					centroidX_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCentroidX => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float CentroidY
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return centroidY_;
					}
					return CentroidYDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					centroidY_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCentroidY => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FlowX
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return flowX_;
					}
					return FlowXDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					flowX_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFlowX => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float FlowY
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return flowY_;
					}
					return FlowYDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					flowY_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFlowY => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<RegionFlowFeature> Feature => feature_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RegionFlow()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RegionFlow(RegionFlow other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				regionId_ = other.regionId_;
				centroidX_ = other.centroidX_;
				centroidY_ = other.centroidY_;
				flowX_ = other.flowX_;
				flowY_ = other.flowY_;
				feature_ = other.feature_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
				_extensions = ExtensionSet.Clone<RegionFlow>(other._extensions);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RegionFlow Clone()
			{
				return new RegionFlow(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRegionId()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCentroidX()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCentroidY()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFlowX()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFlowY()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as RegionFlow);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(RegionFlow other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (RegionId != other.RegionId)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CentroidX, other.CentroidX))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(CentroidY, other.CentroidY))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FlowX, other.FlowX))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FlowY, other.FlowY))
				{
					return false;
				}
				if (!feature_.Equals(other.feature_))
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
				if (HasRegionId)
				{
					num ^= RegionId.GetHashCode();
				}
				if (HasCentroidX)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CentroidX);
				}
				if (HasCentroidY)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(CentroidY);
				}
				if (HasFlowX)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FlowX);
				}
				if (HasFlowY)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FlowY);
				}
				num ^= ((object)feature_).GetHashCode();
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
				if (HasRegionId)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(RegionId);
				}
				if (HasCentroidX)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(CentroidX);
				}
				if (HasCentroidY)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)29);
					((WriteContext)(ref output)).WriteFloat(CentroidY);
				}
				if (HasFlowX)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(FlowX);
				}
				if (HasFlowY)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)45);
					((WriteContext)(ref output)).WriteFloat(FlowY);
				}
				feature_.WriteTo(ref output, _repeated_feature_codec);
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
				if (HasRegionId)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(RegionId);
				}
				if (HasCentroidX)
				{
					num += 5;
				}
				if (HasCentroidY)
				{
					num += 5;
				}
				if (HasFlowX)
				{
					num += 5;
				}
				if (HasFlowY)
				{
					num += 5;
				}
				num += feature_.CalculateSize(_repeated_feature_codec);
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
			public void MergeFrom(RegionFlow other)
			{
				if (other != null)
				{
					if (other.HasRegionId)
					{
						RegionId = other.RegionId;
					}
					if (other.HasCentroidX)
					{
						CentroidX = other.CentroidX;
					}
					if (other.HasCentroidY)
					{
						CentroidY = other.CentroidY;
					}
					if (other.HasFlowX)
					{
						FlowX = other.FlowX;
					}
					if (other.HasFlowY)
					{
						FlowY = other.FlowY;
					}
					feature_.Add((IEnumerable<RegionFlowFeature>)other.feature_);
					ExtensionSet.MergeFrom<RegionFlow>(ref _extensions, other._extensions);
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
					case 8u:
						RegionId = ((ParseContext)(ref input)).ReadInt32();
						continue;
					case 21u:
						CentroidX = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 29u:
						CentroidY = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 37u:
						FlowX = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 45u:
						FlowY = ((ParseContext)(ref input)).ReadFloat();
						continue;
					case 58u:
						feature_.AddEntriesFrom(ref input, _repeated_feature_codec);
						continue;
					}
					if (!ExtensionSet.TryMergeFieldFrom<RegionFlow>(ref _extensions, ref input))
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
					}
				}
			}

			public TValue GetExtension<TValue>(Extension<RegionFlow, TValue> extension)
			{
				return ExtensionSet.Get<RegionFlow, TValue>(ref _extensions, extension);
			}

			public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<RegionFlow, TValue> extension)
			{
				return ExtensionSet.Get<RegionFlow, TValue>(ref _extensions, extension);
			}

			public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<RegionFlow, TValue> extension)
			{
				return ExtensionSet.GetOrInitialize<RegionFlow, TValue>(ref _extensions, extension);
			}

			public void SetExtension<TValue>(Extension<RegionFlow, TValue> extension, TValue value)
			{
				ExtensionSet.Set<RegionFlow, TValue>(ref _extensions, extension, value);
			}

			public bool HasExtension<TValue>(Extension<RegionFlow, TValue> extension)
			{
				return ExtensionSet.Has<RegionFlow, TValue>(ref _extensions, extension);
			}

			public void ClearExtension<TValue>(Extension<RegionFlow, TValue> extension)
			{
				ExtensionSet.Clear<RegionFlow, TValue>(ref _extensions, extension);
			}

			public void ClearExtension<TValue>(RepeatedExtension<RegionFlow, TValue> extension)
			{
				ExtensionSet.Clear<RegionFlow, TValue>(ref _extensions, extension);
			}
		}

		public sealed class BlockDescriptor : IMessage<BlockDescriptor>, IMessage, IEquatable<BlockDescriptor>, IDeepCloneable<BlockDescriptor>, IBufferMessage
		{
			private static readonly MessageParser<BlockDescriptor> _parser = new MessageParser<BlockDescriptor>((Func<BlockDescriptor>)(() => new BlockDescriptor()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int BlockWidthFieldNumber = 1;

			private static readonly int BlockWidthDefaultValue = 0;

			private int blockWidth_;

			public const int BlockHeightFieldNumber = 2;

			private static readonly int BlockHeightDefaultValue = 0;

			private int blockHeight_;

			public const int NumBlocksXFieldNumber = 3;

			private static readonly int NumBlocksXDefaultValue = 0;

			private int numBlocksX_;

			public const int NumBlocksYFieldNumber = 4;

			private static readonly int NumBlocksYDefaultValue = 0;

			private int numBlocksY_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BlockDescriptor> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RegionFlowFrame.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int BlockWidth
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return blockWidth_;
					}
					return BlockWidthDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					blockWidth_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBlockWidth => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int BlockHeight
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return blockHeight_;
					}
					return BlockHeightDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					blockHeight_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBlockHeight => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NumBlocksX
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return numBlocksX_;
					}
					return NumBlocksXDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					numBlocksX_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumBlocksX => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int NumBlocksY
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return numBlocksY_;
					}
					return NumBlocksYDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					numBlocksY_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNumBlocksY => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BlockDescriptor()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BlockDescriptor(BlockDescriptor other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				blockWidth_ = other.blockWidth_;
				blockHeight_ = other.blockHeight_;
				numBlocksX_ = other.numBlocksX_;
				numBlocksY_ = other.numBlocksY_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BlockDescriptor Clone()
			{
				return new BlockDescriptor(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBlockWidth()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBlockHeight()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumBlocksX()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNumBlocksY()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as BlockDescriptor);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BlockDescriptor other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (BlockWidth != other.BlockWidth)
				{
					return false;
				}
				if (BlockHeight != other.BlockHeight)
				{
					return false;
				}
				if (NumBlocksX != other.NumBlocksX)
				{
					return false;
				}
				if (NumBlocksY != other.NumBlocksY)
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
				if (HasBlockWidth)
				{
					num ^= BlockWidth.GetHashCode();
				}
				if (HasBlockHeight)
				{
					num ^= BlockHeight.GetHashCode();
				}
				if (HasNumBlocksX)
				{
					num ^= NumBlocksX.GetHashCode();
				}
				if (HasNumBlocksY)
				{
					num ^= NumBlocksY.GetHashCode();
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
				if (HasBlockWidth)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(BlockWidth);
				}
				if (HasBlockHeight)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(BlockHeight);
				}
				if (HasNumBlocksX)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(NumBlocksX);
				}
				if (HasNumBlocksY)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteInt32(NumBlocksY);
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
				if (HasBlockWidth)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BlockWidth);
				}
				if (HasBlockHeight)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BlockHeight);
				}
				if (HasNumBlocksX)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NumBlocksX);
				}
				if (HasNumBlocksY)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(NumBlocksY);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BlockDescriptor other)
			{
				if (other != null)
				{
					if (other.HasBlockWidth)
					{
						BlockWidth = other.BlockWidth;
					}
					if (other.HasBlockHeight)
					{
						BlockHeight = other.BlockHeight;
					}
					if (other.HasNumBlocksX)
					{
						NumBlocksX = other.NumBlocksX;
					}
					if (other.HasNumBlocksY)
					{
						NumBlocksY = other.NumBlocksY;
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
						BlockWidth = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						BlockHeight = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						NumBlocksX = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 32u:
						NumBlocksY = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<RegionFlowFrame> _parser = new MessageParser<RegionFlowFrame>((Func<RegionFlowFrame>)(() => new RegionFlowFrame()));

	private UnknownFieldSet _unknownFields;

	private ExtensionSet<RegionFlowFrame> _extensions;

	private int _hasBits0;

	public const int RegionFlowFieldNumber = 1;

	private static readonly FieldCodec<Types.RegionFlow> _repeated_regionFlow_codec = FieldCodec.ForMessage<Types.RegionFlow>(10u, Types.RegionFlow.Parser);

	private readonly RepeatedField<Types.RegionFlow> regionFlow_ = new RepeatedField<Types.RegionFlow>();

	public const int NumTotalFeaturesFieldNumber = 2;

	private static readonly int NumTotalFeaturesDefaultValue = 0;

	private int numTotalFeatures_;

	public const int UnstableFrameFieldNumber = 4;

	private static readonly bool UnstableFrameDefaultValue = false;

	private bool unstableFrame_;

	public const int BlurScoreFieldNumber = 7;

	private static readonly float BlurScoreDefaultValue = 0f;

	private float blurScore_;

	public const int FrameWidthFieldNumber = 8;

	private static readonly int FrameWidthDefaultValue = 0;

	private int frameWidth_;

	public const int FrameHeightFieldNumber = 9;

	private static readonly int FrameHeightDefaultValue = 0;

	private int frameHeight_;

	public const int BlockDescriptorFieldNumber = 10;

	private Types.BlockDescriptor blockDescriptor_;

	private ExtensionSet<RegionFlowFrame> _Extensions => _extensions;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RegionFlowFrame> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RegionFlowReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.RegionFlow> RegionFlow => regionFlow_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NumTotalFeatures
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return numTotalFeatures_;
			}
			return NumTotalFeaturesDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			numTotalFeatures_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumTotalFeatures => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnstableFrame
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return unstableFrame_;
			}
			return UnstableFrameDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			unstableFrame_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasUnstableFrame => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float BlurScore
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return blurScore_;
			}
			return BlurScoreDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			blurScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBlurScore => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameWidth
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return frameWidth_;
			}
			return FrameWidthDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			frameWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameWidth => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameHeight
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return frameHeight_;
			}
			return FrameHeightDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			frameHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFrameHeight => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BlockDescriptor BlockDescriptor
	{
		get
		{
			return blockDescriptor_;
		}
		set
		{
			blockDescriptor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFrame()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFrame(RegionFlowFrame other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		regionFlow_ = other.regionFlow_.Clone();
		numTotalFeatures_ = other.numTotalFeatures_;
		unstableFrame_ = other.unstableFrame_;
		blurScore_ = other.blurScore_;
		frameWidth_ = other.frameWidth_;
		frameHeight_ = other.frameHeight_;
		blockDescriptor_ = ((other.blockDescriptor_ != null) ? other.blockDescriptor_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
		_extensions = ExtensionSet.Clone<RegionFlowFrame>(other._extensions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegionFlowFrame Clone()
	{
		return new RegionFlowFrame(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumTotalFeatures()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearUnstableFrame()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBlurScore()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameWidth()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFrameHeight()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RegionFlowFrame);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RegionFlowFrame other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!regionFlow_.Equals(other.regionFlow_))
		{
			return false;
		}
		if (NumTotalFeatures != other.NumTotalFeatures)
		{
			return false;
		}
		if (UnstableFrame != other.UnstableFrame)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(BlurScore, other.BlurScore))
		{
			return false;
		}
		if (FrameWidth != other.FrameWidth)
		{
			return false;
		}
		if (FrameHeight != other.FrameHeight)
		{
			return false;
		}
		if (!object.Equals(BlockDescriptor, other.BlockDescriptor))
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
		num ^= ((object)regionFlow_).GetHashCode();
		if (HasNumTotalFeatures)
		{
			num ^= NumTotalFeatures.GetHashCode();
		}
		if (HasUnstableFrame)
		{
			num ^= UnstableFrame.GetHashCode();
		}
		if (HasBlurScore)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(BlurScore);
		}
		if (HasFrameWidth)
		{
			num ^= FrameWidth.GetHashCode();
		}
		if (HasFrameHeight)
		{
			num ^= FrameHeight.GetHashCode();
		}
		if (blockDescriptor_ != null)
		{
			num ^= BlockDescriptor.GetHashCode();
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
		regionFlow_.WriteTo(ref output, _repeated_regionFlow_codec);
		if (HasNumTotalFeatures)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(NumTotalFeatures);
		}
		if (HasUnstableFrame)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(UnstableFrame);
		}
		if (HasBlurScore)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)61);
			((WriteContext)(ref output)).WriteFloat(BlurScore);
		}
		if (HasFrameWidth)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteInt32(FrameWidth);
		}
		if (HasFrameHeight)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)72);
			((WriteContext)(ref output)).WriteInt32(FrameHeight);
		}
		if (blockDescriptor_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)82);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)BlockDescriptor);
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
		num += regionFlow_.CalculateSize(_repeated_regionFlow_codec);
		if (HasNumTotalFeatures)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NumTotalFeatures);
		}
		if (HasUnstableFrame)
		{
			num += 2;
		}
		if (HasBlurScore)
		{
			num += 5;
		}
		if (HasFrameWidth)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameWidth);
		}
		if (HasFrameHeight)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameHeight);
		}
		if (blockDescriptor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BlockDescriptor);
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
	public void MergeFrom(RegionFlowFrame other)
	{
		if (other == null)
		{
			return;
		}
		regionFlow_.Add((IEnumerable<Types.RegionFlow>)other.regionFlow_);
		if (other.HasNumTotalFeatures)
		{
			NumTotalFeatures = other.NumTotalFeatures;
		}
		if (other.HasUnstableFrame)
		{
			UnstableFrame = other.UnstableFrame;
		}
		if (other.HasBlurScore)
		{
			BlurScore = other.BlurScore;
		}
		if (other.HasFrameWidth)
		{
			FrameWidth = other.FrameWidth;
		}
		if (other.HasFrameHeight)
		{
			FrameHeight = other.FrameHeight;
		}
		if (other.blockDescriptor_ != null)
		{
			if (blockDescriptor_ == null)
			{
				BlockDescriptor = new Types.BlockDescriptor();
			}
			BlockDescriptor.MergeFrom(other.BlockDescriptor);
		}
		ExtensionSet.MergeFrom<RegionFlowFrame>(ref _extensions, other._extensions);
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
				if (!ExtensionSet.TryMergeFieldFrom<RegionFlowFrame>(ref _extensions, ref input))
				{
					_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				}
				break;
			case 10u:
				regionFlow_.AddEntriesFrom(ref input, _repeated_regionFlow_codec);
				break;
			case 16u:
				NumTotalFeatures = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				UnstableFrame = ((ParseContext)(ref input)).ReadBool();
				break;
			case 61u:
				BlurScore = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 64u:
				FrameWidth = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 72u:
				FrameHeight = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 82u:
				if (blockDescriptor_ == null)
				{
					BlockDescriptor = new Types.BlockDescriptor();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)BlockDescriptor);
				break;
			}
		}
	}

	public TValue GetExtension<TValue>(Extension<RegionFlowFrame, TValue> extension)
	{
		return ExtensionSet.Get<RegionFlowFrame, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetExtension<TValue>(RepeatedExtension<RegionFlowFrame, TValue> extension)
	{
		return ExtensionSet.Get<RegionFlowFrame, TValue>(ref _extensions, extension);
	}

	public RepeatedField<TValue> GetOrInitializeExtension<TValue>(RepeatedExtension<RegionFlowFrame, TValue> extension)
	{
		return ExtensionSet.GetOrInitialize<RegionFlowFrame, TValue>(ref _extensions, extension);
	}

	public void SetExtension<TValue>(Extension<RegionFlowFrame, TValue> extension, TValue value)
	{
		ExtensionSet.Set<RegionFlowFrame, TValue>(ref _extensions, extension, value);
	}

	public bool HasExtension<TValue>(Extension<RegionFlowFrame, TValue> extension)
	{
		return ExtensionSet.Has<RegionFlowFrame, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(Extension<RegionFlowFrame, TValue> extension)
	{
		ExtensionSet.Clear<RegionFlowFrame, TValue>(ref _extensions, extension);
	}

	public void ClearExtension<TValue>(RepeatedExtension<RegionFlowFrame, TValue> extension)
	{
		ExtensionSet.Clear<RegionFlowFrame, TValue>(ref _extensions, extension);
	}
}
