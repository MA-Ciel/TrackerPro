using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class LocationData : IMessage<LocationData>, IMessage, IEquatable<LocationData>, IDeepCloneable<LocationData>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Format
		{
			[OriginalName("GLOBAL")]
			Global,
			[OriginalName("BOUNDING_BOX")]
			BoundingBox,
			[OriginalName("RELATIVE_BOUNDING_BOX")]
			RelativeBoundingBox,
			[OriginalName("MASK")]
			Mask
		}

		public sealed class BoundingBox : IMessage<BoundingBox>, IMessage, IEquatable<BoundingBox>, IDeepCloneable<BoundingBox>, IBufferMessage
		{
			private static readonly MessageParser<BoundingBox> _parser = new MessageParser<BoundingBox>((Func<BoundingBox>)(() => new BoundingBox()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int XminFieldNumber = 1;

			private static readonly int XminDefaultValue = 0;

			private int xmin_;

			public const int YminFieldNumber = 2;

			private static readonly int YminDefaultValue = 0;

			private int ymin_;

			public const int WidthFieldNumber = 3;

			private static readonly int WidthDefaultValue = 0;

			private int width_;

			public const int HeightFieldNumber = 4;

			private static readonly int HeightDefaultValue = 0;

			private int height_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BoundingBox> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => LocationData.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Xmin
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return xmin_;
					}
					return XminDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					xmin_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXmin => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Ymin
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return ymin_;
					}
					return YminDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					ymin_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYmin => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Width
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
			public int Height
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
			public BoundingBox()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BoundingBox(BoundingBox other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				xmin_ = other.xmin_;
				ymin_ = other.ymin_;
				width_ = other.width_;
				height_ = other.height_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BoundingBox Clone()
			{
				return new BoundingBox(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXmin()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYmin()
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
			public override bool Equals(object other)
			{
				return Equals(other as BoundingBox);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BoundingBox other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Xmin != other.Xmin)
				{
					return false;
				}
				if (Ymin != other.Ymin)
				{
					return false;
				}
				if (Width != other.Width)
				{
					return false;
				}
				if (Height != other.Height)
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
				if (HasXmin)
				{
					num ^= Xmin.GetHashCode();
				}
				if (HasYmin)
				{
					num ^= Ymin.GetHashCode();
				}
				if (HasWidth)
				{
					num ^= Width.GetHashCode();
				}
				if (HasHeight)
				{
					num ^= Height.GetHashCode();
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
				if (HasXmin)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(Xmin);
				}
				if (HasYmin)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(Ymin);
				}
				if (HasWidth)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(Width);
				}
				if (HasHeight)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)32);
					((WriteContext)(ref output)).WriteInt32(Height);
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
				if (HasXmin)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Xmin);
				}
				if (HasYmin)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Ymin);
				}
				if (HasWidth)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Width);
				}
				if (HasHeight)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Height);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BoundingBox other)
			{
				if (other != null)
				{
					if (other.HasXmin)
					{
						Xmin = other.Xmin;
					}
					if (other.HasYmin)
					{
						Ymin = other.Ymin;
					}
					if (other.HasWidth)
					{
						Width = other.Width;
					}
					if (other.HasHeight)
					{
						Height = other.Height;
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
						Xmin = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						Ymin = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						Width = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 32u:
						Height = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}

		public sealed class RelativeBoundingBox : IMessage<RelativeBoundingBox>, IMessage, IEquatable<RelativeBoundingBox>, IDeepCloneable<RelativeBoundingBox>, IBufferMessage
		{
			private static readonly MessageParser<RelativeBoundingBox> _parser = new MessageParser<RelativeBoundingBox>((Func<RelativeBoundingBox>)(() => new RelativeBoundingBox()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int XminFieldNumber = 1;

			private static readonly float XminDefaultValue = 0f;

			private float xmin_;

			public const int YminFieldNumber = 2;

			private static readonly float YminDefaultValue = 0f;

			private float ymin_;

			public const int WidthFieldNumber = 3;

			private static readonly float WidthDefaultValue = 0f;

			private float width_;

			public const int HeightFieldNumber = 4;

			private static readonly float HeightDefaultValue = 0f;

			private float height_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<RelativeBoundingBox> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => LocationData.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Xmin
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return xmin_;
					}
					return XminDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					xmin_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXmin => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Ymin
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return ymin_;
					}
					return YminDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					ymin_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYmin => (_hasBits0 & 2) != 0;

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
			public RelativeBoundingBox()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RelativeBoundingBox(RelativeBoundingBox other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				xmin_ = other.xmin_;
				ymin_ = other.ymin_;
				width_ = other.width_;
				height_ = other.height_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RelativeBoundingBox Clone()
			{
				return new RelativeBoundingBox(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXmin()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYmin()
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
			public override bool Equals(object other)
			{
				return Equals(other as RelativeBoundingBox);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(RelativeBoundingBox other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Xmin, other.Xmin))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Ymin, other.Ymin))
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
				return object.Equals(_unknownFields, other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HasXmin)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Xmin);
				}
				if (HasYmin)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Ymin);
				}
				if (HasWidth)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Width);
				}
				if (HasHeight)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Height);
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
				if (HasXmin)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(Xmin);
				}
				if (HasYmin)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(Ymin);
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
				if (HasXmin)
				{
					num += 5;
				}
				if (HasYmin)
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
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(RelativeBoundingBox other)
			{
				if (other != null)
				{
					if (other.HasXmin)
					{
						Xmin = other.Xmin;
					}
					if (other.HasYmin)
					{
						Ymin = other.Ymin;
					}
					if (other.HasWidth)
					{
						Width = other.Width;
					}
					if (other.HasHeight)
					{
						Height = other.Height;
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
						Xmin = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						Ymin = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 29u:
						Width = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 37u:
						Height = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}

		public sealed class BinaryMask : IMessage<BinaryMask>, IMessage, IEquatable<BinaryMask>, IDeepCloneable<BinaryMask>, IBufferMessage
		{
			private static readonly MessageParser<BinaryMask> _parser = new MessageParser<BinaryMask>((Func<BinaryMask>)(() => new BinaryMask()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int WidthFieldNumber = 1;

			private static readonly int WidthDefaultValue = 0;

			private int width_;

			public const int HeightFieldNumber = 2;

			private static readonly int HeightDefaultValue = 0;

			private int height_;

			public const int RasterizationFieldNumber = 3;

			private Rasterization rasterization_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BinaryMask> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => LocationData.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Width
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return width_;
					}
					return WidthDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					width_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasWidth => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Height
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return height_;
					}
					return HeightDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					height_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasHeight => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Rasterization Rasterization
			{
				get
				{
					return rasterization_;
				}
				set
				{
					rasterization_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BinaryMask()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BinaryMask(BinaryMask other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				width_ = other.width_;
				height_ = other.height_;
				rasterization_ = ((other.rasterization_ != null) ? other.rasterization_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BinaryMask Clone()
			{
				return new BinaryMask(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearWidth()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearHeight()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as BinaryMask);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BinaryMask other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Width != other.Width)
				{
					return false;
				}
				if (Height != other.Height)
				{
					return false;
				}
				if (!object.Equals(Rasterization, other.Rasterization))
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
				if (HasWidth)
				{
					num ^= Width.GetHashCode();
				}
				if (HasHeight)
				{
					num ^= Height.GetHashCode();
				}
				if (rasterization_ != null)
				{
					num ^= Rasterization.GetHashCode();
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
				if (HasWidth)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(Width);
				}
				if (HasHeight)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(Height);
				}
				if (rasterization_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)26);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Rasterization);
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
				if (HasWidth)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Width);
				}
				if (HasHeight)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Height);
				}
				if (rasterization_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rasterization);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BinaryMask other)
			{
				if (other == null)
				{
					return;
				}
				if (other.HasWidth)
				{
					Width = other.Width;
				}
				if (other.HasHeight)
				{
					Height = other.Height;
				}
				if (other.rasterization_ != null)
				{
					if (rasterization_ == null)
					{
						Rasterization = new Rasterization();
					}
					Rasterization.MergeFrom(other.Rasterization);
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
						Width = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						Height = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 26u:
						if (rasterization_ == null)
						{
							Rasterization = new Rasterization();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)Rasterization);
						break;
					}
				}
			}
		}

		public sealed class RelativeKeypoint : IMessage<RelativeKeypoint>, IMessage, IEquatable<RelativeKeypoint>, IDeepCloneable<RelativeKeypoint>, IBufferMessage
		{
			private static readonly MessageParser<RelativeKeypoint> _parser = new MessageParser<RelativeKeypoint>((Func<RelativeKeypoint>)(() => new RelativeKeypoint()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int XFieldNumber = 1;

			private static readonly float XDefaultValue = 0f;

			private float x_;

			public const int YFieldNumber = 2;

			private static readonly float YDefaultValue = 0f;

			private float y_;

			public const int KeypointLabelFieldNumber = 3;

			private static readonly string KeypointLabelDefaultValue = "";

			private string keypointLabel_;

			public const int ScoreFieldNumber = 4;

			private static readonly float ScoreDefaultValue = 0f;

			private float score_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<RelativeKeypoint> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => LocationData.Descriptor.NestedTypes[3];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float X
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return x_;
					}
					return XDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					x_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasX => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Y
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return y_;
					}
					return YDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					y_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasY => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string KeypointLabel
			{
				get
				{
					return keypointLabel_ ?? KeypointLabelDefaultValue;
				}
				set
				{
					keypointLabel_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasKeypointLabel => keypointLabel_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public float Score
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return score_;
					}
					return ScoreDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					score_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasScore => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RelativeKeypoint()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RelativeKeypoint(RelativeKeypoint other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				x_ = other.x_;
				y_ = other.y_;
				keypointLabel_ = other.keypointLabel_;
				score_ = other.score_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RelativeKeypoint Clone()
			{
				return new RelativeKeypoint(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearX()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearY()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearKeypointLabel()
			{
				keypointLabel_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearScore()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as RelativeKeypoint);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(RelativeKeypoint other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(X, other.X))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Y, other.Y))
				{
					return false;
				}
				if (KeypointLabel != other.KeypointLabel)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Score, other.Score))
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
				if (HasX)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(X);
				}
				if (HasY)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Y);
				}
				if (HasKeypointLabel)
				{
					num ^= KeypointLabel.GetHashCode();
				}
				if (HasScore)
				{
					num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Score);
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
				if (HasX)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)13);
					((WriteContext)(ref output)).WriteFloat(X);
				}
				if (HasY)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)21);
					((WriteContext)(ref output)).WriteFloat(Y);
				}
				if (HasKeypointLabel)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)26);
					((WriteContext)(ref output)).WriteString(KeypointLabel);
				}
				if (HasScore)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)37);
					((WriteContext)(ref output)).WriteFloat(Score);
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
				if (HasX)
				{
					num += 5;
				}
				if (HasY)
				{
					num += 5;
				}
				if (HasKeypointLabel)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(KeypointLabel);
				}
				if (HasScore)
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
			public void MergeFrom(RelativeKeypoint other)
			{
				if (other != null)
				{
					if (other.HasX)
					{
						X = other.X;
					}
					if (other.HasY)
					{
						Y = other.Y;
					}
					if (other.HasKeypointLabel)
					{
						KeypointLabel = other.KeypointLabel;
					}
					if (other.HasScore)
					{
						Score = other.Score;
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
						X = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 21u:
						Y = ((ParseContext)(ref input)).ReadFloat();
						break;
					case 26u:
						KeypointLabel = ((ParseContext)(ref input)).ReadString();
						break;
					case 37u:
						Score = ((ParseContext)(ref input)).ReadFloat();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<LocationData> _parser = new MessageParser<LocationData>((Func<LocationData>)(() => new LocationData()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FormatFieldNumber = 1;

	private static readonly Types.Format FormatDefaultValue = Types.Format.Global;

	private Types.Format format_;

	public const int BoundingBoxFieldNumber = 2;

	private Types.BoundingBox boundingBox_;

	public const int RelativeBoundingBoxFieldNumber = 3;

	private Types.RelativeBoundingBox relativeBoundingBox_;

	public const int MaskFieldNumber = 4;

	private Types.BinaryMask mask_;

	public const int RelativeKeypointsFieldNumber = 5;

	private static readonly FieldCodec<Types.RelativeKeypoint> _repeated_relativeKeypoints_codec = FieldCodec.ForMessage<Types.RelativeKeypoint>(42u, Types.RelativeKeypoint.Parser);

	private readonly RepeatedField<Types.RelativeKeypoint> relativeKeypoints_ = new RepeatedField<Types.RelativeKeypoint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LocationData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => LocationDataReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Format Format
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return format_;
			}
			return FormatDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			format_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFormat => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BoundingBox BoundingBox
	{
		get
		{
			return boundingBox_;
		}
		set
		{
			boundingBox_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.RelativeBoundingBox RelativeBoundingBox
	{
		get
		{
			return relativeBoundingBox_;
		}
		set
		{
			relativeBoundingBox_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.BinaryMask Mask
	{
		get
		{
			return mask_;
		}
		set
		{
			mask_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.RelativeKeypoint> RelativeKeypoints => relativeKeypoints_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LocationData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LocationData(LocationData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		format_ = other.format_;
		boundingBox_ = ((other.boundingBox_ != null) ? other.boundingBox_.Clone() : null);
		relativeBoundingBox_ = ((other.relativeBoundingBox_ != null) ? other.relativeBoundingBox_.Clone() : null);
		mask_ = ((other.mask_ != null) ? other.mask_.Clone() : null);
		relativeKeypoints_ = other.relativeKeypoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LocationData Clone()
	{
		return new LocationData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFormat()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LocationData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LocationData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Format != other.Format)
		{
			return false;
		}
		if (!object.Equals(BoundingBox, other.BoundingBox))
		{
			return false;
		}
		if (!object.Equals(RelativeBoundingBox, other.RelativeBoundingBox))
		{
			return false;
		}
		if (!object.Equals(Mask, other.Mask))
		{
			return false;
		}
		if (!relativeKeypoints_.Equals(other.relativeKeypoints_))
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
		if (HasFormat)
		{
			num ^= Format.GetHashCode();
		}
		if (boundingBox_ != null)
		{
			num ^= BoundingBox.GetHashCode();
		}
		if (relativeBoundingBox_ != null)
		{
			num ^= RelativeBoundingBox.GetHashCode();
		}
		if (mask_ != null)
		{
			num ^= Mask.GetHashCode();
		}
		num ^= ((object)relativeKeypoints_).GetHashCode();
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
		if (HasFormat)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)Format);
		}
		if (boundingBox_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)BoundingBox);
		}
		if (relativeBoundingBox_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)RelativeBoundingBox);
		}
		if (mask_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Mask);
		}
		relativeKeypoints_.WriteTo(ref output, _repeated_relativeKeypoints_codec);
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
		if (HasFormat)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Format);
		}
		if (boundingBox_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BoundingBox);
		}
		if (relativeBoundingBox_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RelativeBoundingBox);
		}
		if (mask_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Mask);
		}
		num += relativeKeypoints_.CalculateSize(_repeated_relativeKeypoints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LocationData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasFormat)
		{
			Format = other.Format;
		}
		if (other.boundingBox_ != null)
		{
			if (boundingBox_ == null)
			{
				BoundingBox = new Types.BoundingBox();
			}
			BoundingBox.MergeFrom(other.BoundingBox);
		}
		if (other.relativeBoundingBox_ != null)
		{
			if (relativeBoundingBox_ == null)
			{
				RelativeBoundingBox = new Types.RelativeBoundingBox();
			}
			RelativeBoundingBox.MergeFrom(other.RelativeBoundingBox);
		}
		if (other.mask_ != null)
		{
			if (mask_ == null)
			{
				Mask = new Types.BinaryMask();
			}
			Mask.MergeFrom(other.Mask);
		}
		relativeKeypoints_.Add((IEnumerable<Types.RelativeKeypoint>)other.relativeKeypoints_);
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
				Format = (Types.Format)((ParseContext)(ref input)).ReadEnum();
				break;
			case 18u:
				if (boundingBox_ == null)
				{
					BoundingBox = new Types.BoundingBox();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)BoundingBox);
				break;
			case 26u:
				if (relativeBoundingBox_ == null)
				{
					RelativeBoundingBox = new Types.RelativeBoundingBox();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)RelativeBoundingBox);
				break;
			case 34u:
				if (mask_ == null)
				{
					Mask = new Types.BinaryMask();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Mask);
				break;
			case 42u:
				relativeKeypoints_.AddEntriesFrom(ref input, _repeated_relativeKeypoints_codec);
				break;
			}
		}
	}
}
