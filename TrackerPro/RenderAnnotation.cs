using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RenderAnnotation : IMessage<RenderAnnotation>, IMessage, IEquatable<RenderAnnotation>, IDeepCloneable<RenderAnnotation>, IBufferMessage
{
	public enum DataOneofCase
	{
		None = 0,
		Rectangle = 1,
		FilledRectangle = 2,
		Oval = 3,
		FilledOval = 4,
		Point = 5,
		Line = 6,
		Arrow = 7,
		Text = 8,
		RoundedRectangle = 9,
		FilledRoundedRectangle = 10,
		GradientLine = 14,
		Scribble = 15
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class Rectangle : IMessage<Rectangle>, IMessage, IEquatable<Rectangle>, IDeepCloneable<Rectangle>, IBufferMessage
		{
			private static readonly MessageParser<Rectangle> _parser = new MessageParser<Rectangle>((Func<Rectangle>)(() => new Rectangle()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int LeftFieldNumber = 1;

			private static readonly double LeftDefaultValue = 0.0;

			private double left_;

			public const int TopFieldNumber = 2;

			private static readonly double TopDefaultValue = 0.0;

			private double top_;

			public const int RightFieldNumber = 3;

			private static readonly double RightDefaultValue = 0.0;

			private double right_;

			public const int BottomFieldNumber = 4;

			private static readonly double BottomDefaultValue = 0.0;

			private double bottom_;

			public const int NormalizedFieldNumber = 5;

			private static readonly bool NormalizedDefaultValue = false;

			private bool normalized_;

			public const int RotationFieldNumber = 6;

			private static readonly double RotationDefaultValue = 0.0;

			private double rotation_;

			public const int TopLeftThicknessFieldNumber = 7;

			private static readonly double TopLeftThicknessDefaultValue = 0.0;

			private double topLeftThickness_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Rectangle> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Left
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return left_;
					}
					return LeftDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					left_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLeft => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Top
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return top_;
					}
					return TopDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					top_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTop => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Right
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return right_;
					}
					return RightDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					right_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRight => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Bottom
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return bottom_;
					}
					return BottomDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					bottom_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBottom => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Normalized
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return normalized_;
					}
					return NormalizedDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					normalized_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNormalized => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Rotation
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return rotation_;
					}
					return RotationDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					rotation_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRotation => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double TopLeftThickness
			{
				get
				{
					if (((uint)_hasBits0 & 0x40u) != 0)
					{
						return topLeftThickness_;
					}
					return TopLeftThicknessDefaultValue;
				}
				set
				{
					_hasBits0 |= 64;
					topLeftThickness_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasTopLeftThickness => (_hasBits0 & 0x40) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Rectangle()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Rectangle(Rectangle other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				left_ = other.left_;
				top_ = other.top_;
				right_ = other.right_;
				bottom_ = other.bottom_;
				normalized_ = other.normalized_;
				rotation_ = other.rotation_;
				topLeftThickness_ = other.topLeftThickness_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Rectangle Clone()
			{
				return new Rectangle(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLeft()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTop()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRight()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBottom()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNormalized()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRotation()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearTopLeftThickness()
			{
				_hasBits0 &= -65;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Rectangle);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Rectangle other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Left, other.Left))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Top, other.Top))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Right, other.Right))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Bottom, other.Bottom))
				{
					return false;
				}
				if (Normalized != other.Normalized)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Rotation, other.Rotation))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(TopLeftThickness, other.TopLeftThickness))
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
				if (HasLeft)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Left);
				}
				if (HasTop)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Top);
				}
				if (HasRight)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Right);
				}
				if (HasBottom)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Bottom);
				}
				if (HasNormalized)
				{
					num ^= Normalized.GetHashCode();
				}
				if (HasRotation)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Rotation);
				}
				if (HasTopLeftThickness)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(TopLeftThickness);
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
				if (HasLeft)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)9);
					((WriteContext)(ref output)).WriteDouble(Left);
				}
				if (HasTop)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)17);
					((WriteContext)(ref output)).WriteDouble(Top);
				}
				if (HasRight)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)25);
					((WriteContext)(ref output)).WriteDouble(Right);
				}
				if (HasBottom)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)33);
					((WriteContext)(ref output)).WriteDouble(Bottom);
				}
				if (HasNormalized)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteBool(Normalized);
				}
				if (HasRotation)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)49);
					((WriteContext)(ref output)).WriteDouble(Rotation);
				}
				if (HasTopLeftThickness)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)57);
					((WriteContext)(ref output)).WriteDouble(TopLeftThickness);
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
				if (HasLeft)
				{
					num += 9;
				}
				if (HasTop)
				{
					num += 9;
				}
				if (HasRight)
				{
					num += 9;
				}
				if (HasBottom)
				{
					num += 9;
				}
				if (HasNormalized)
				{
					num += 2;
				}
				if (HasRotation)
				{
					num += 9;
				}
				if (HasTopLeftThickness)
				{
					num += 9;
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Rectangle other)
			{
				if (other != null)
				{
					if (other.HasLeft)
					{
						Left = other.Left;
					}
					if (other.HasTop)
					{
						Top = other.Top;
					}
					if (other.HasRight)
					{
						Right = other.Right;
					}
					if (other.HasBottom)
					{
						Bottom = other.Bottom;
					}
					if (other.HasNormalized)
					{
						Normalized = other.Normalized;
					}
					if (other.HasRotation)
					{
						Rotation = other.Rotation;
					}
					if (other.HasTopLeftThickness)
					{
						TopLeftThickness = other.TopLeftThickness;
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
					case 9u:
						Left = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 17u:
						Top = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 25u:
						Right = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 33u:
						Bottom = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 40u:
						Normalized = ((ParseContext)(ref input)).ReadBool();
						break;
					case 49u:
						Rotation = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 57u:
						TopLeftThickness = ((ParseContext)(ref input)).ReadDouble();
						break;
					}
				}
			}
		}

		public sealed class FilledRectangle : IMessage<FilledRectangle>, IMessage, IEquatable<FilledRectangle>, IDeepCloneable<FilledRectangle>, IBufferMessage
		{
			private static readonly MessageParser<FilledRectangle> _parser = new MessageParser<FilledRectangle>((Func<FilledRectangle>)(() => new FilledRectangle()));

			private UnknownFieldSet _unknownFields;

			public const int RectangleFieldNumber = 1;

			private Rectangle rectangle_;

			public const int FillColorFieldNumber = 2;

			private Color fillColor_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FilledRectangle> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[1];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Rectangle Rectangle
			{
				get
				{
					return rectangle_;
				}
				set
				{
					rectangle_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color FillColor
			{
				get
				{
					return fillColor_;
				}
				set
				{
					fillColor_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledRectangle()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledRectangle(FilledRectangle other)
				: this()
			{
				rectangle_ = ((other.rectangle_ != null) ? other.rectangle_.Clone() : null);
				fillColor_ = ((other.fillColor_ != null) ? other.fillColor_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledRectangle Clone()
			{
				return new FilledRectangle(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as FilledRectangle);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FilledRectangle other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!object.Equals(Rectangle, other.Rectangle))
				{
					return false;
				}
				if (!object.Equals(FillColor, other.FillColor))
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
				if (rectangle_ != null)
				{
					num ^= Rectangle.GetHashCode();
				}
				if (fillColor_ != null)
				{
					num ^= FillColor.GetHashCode();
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
				if (rectangle_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)10);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Rectangle);
				}
				if (fillColor_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)18);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)FillColor);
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
				if (rectangle_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rectangle);
				}
				if (fillColor_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FillColor);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FilledRectangle other)
			{
				if (other == null)
				{
					return;
				}
				if (other.rectangle_ != null)
				{
					if (rectangle_ == null)
					{
						Rectangle = new Rectangle();
					}
					Rectangle.MergeFrom(other.Rectangle);
				}
				if (other.fillColor_ != null)
				{
					if (fillColor_ == null)
					{
						FillColor = new Color();
					}
					FillColor.MergeFrom(other.FillColor);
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
						if (rectangle_ == null)
						{
							Rectangle = new Rectangle();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)Rectangle);
						break;
					case 18u:
						if (fillColor_ == null)
						{
							FillColor = new Color();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)FillColor);
						break;
					}
				}
			}
		}

		public sealed class RoundedRectangle : IMessage<RoundedRectangle>, IMessage, IEquatable<RoundedRectangle>, IDeepCloneable<RoundedRectangle>, IBufferMessage
		{
			private static readonly MessageParser<RoundedRectangle> _parser = new MessageParser<RoundedRectangle>((Func<RoundedRectangle>)(() => new RoundedRectangle()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int RectangleFieldNumber = 1;

			private Rectangle rectangle_;

			public const int CornerRadiusFieldNumber = 2;

			private static readonly int CornerRadiusDefaultValue = 0;

			private int cornerRadius_;

			public const int LineTypeFieldNumber = 3;

			private static readonly int LineTypeDefaultValue = 4;

			private int lineType_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<RoundedRectangle> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[2];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Rectangle Rectangle
			{
				get
				{
					return rectangle_;
				}
				set
				{
					rectangle_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CornerRadius
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return cornerRadius_;
					}
					return CornerRadiusDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					cornerRadius_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCornerRadius => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int LineType
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return lineType_;
					}
					return LineTypeDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					lineType_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLineType => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RoundedRectangle()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RoundedRectangle(RoundedRectangle other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				rectangle_ = ((other.rectangle_ != null) ? other.rectangle_.Clone() : null);
				cornerRadius_ = other.cornerRadius_;
				lineType_ = other.lineType_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RoundedRectangle Clone()
			{
				return new RoundedRectangle(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCornerRadius()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLineType()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as RoundedRectangle);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(RoundedRectangle other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!object.Equals(Rectangle, other.Rectangle))
				{
					return false;
				}
				if (CornerRadius != other.CornerRadius)
				{
					return false;
				}
				if (LineType != other.LineType)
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
				if (rectangle_ != null)
				{
					num ^= Rectangle.GetHashCode();
				}
				if (HasCornerRadius)
				{
					num ^= CornerRadius.GetHashCode();
				}
				if (HasLineType)
				{
					num ^= LineType.GetHashCode();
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
				if (rectangle_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)10);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Rectangle);
				}
				if (HasCornerRadius)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(CornerRadius);
				}
				if (HasLineType)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(LineType);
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
				if (rectangle_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rectangle);
				}
				if (HasCornerRadius)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(CornerRadius);
				}
				if (HasLineType)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(LineType);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(RoundedRectangle other)
			{
				if (other == null)
				{
					return;
				}
				if (other.rectangle_ != null)
				{
					if (rectangle_ == null)
					{
						Rectangle = new Rectangle();
					}
					Rectangle.MergeFrom(other.Rectangle);
				}
				if (other.HasCornerRadius)
				{
					CornerRadius = other.CornerRadius;
				}
				if (other.HasLineType)
				{
					LineType = other.LineType;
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
						if (rectangle_ == null)
						{
							Rectangle = new Rectangle();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)Rectangle);
						break;
					case 16u:
						CornerRadius = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						LineType = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}

		public sealed class FilledRoundedRectangle : IMessage<FilledRoundedRectangle>, IMessage, IEquatable<FilledRoundedRectangle>, IDeepCloneable<FilledRoundedRectangle>, IBufferMessage
		{
			private static readonly MessageParser<FilledRoundedRectangle> _parser = new MessageParser<FilledRoundedRectangle>((Func<FilledRoundedRectangle>)(() => new FilledRoundedRectangle()));

			private UnknownFieldSet _unknownFields;

			public const int RoundedRectangleFieldNumber = 1;

			private RoundedRectangle roundedRectangle_;

			public const int FillColorFieldNumber = 2;

			private Color fillColor_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FilledRoundedRectangle> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[3];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RoundedRectangle RoundedRectangle
			{
				get
				{
					return roundedRectangle_;
				}
				set
				{
					roundedRectangle_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color FillColor
			{
				get
				{
					return fillColor_;
				}
				set
				{
					fillColor_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledRoundedRectangle()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledRoundedRectangle(FilledRoundedRectangle other)
				: this()
			{
				roundedRectangle_ = ((other.roundedRectangle_ != null) ? other.roundedRectangle_.Clone() : null);
				fillColor_ = ((other.fillColor_ != null) ? other.fillColor_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledRoundedRectangle Clone()
			{
				return new FilledRoundedRectangle(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as FilledRoundedRectangle);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FilledRoundedRectangle other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!object.Equals(RoundedRectangle, other.RoundedRectangle))
				{
					return false;
				}
				if (!object.Equals(FillColor, other.FillColor))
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
				if (roundedRectangle_ != null)
				{
					num ^= RoundedRectangle.GetHashCode();
				}
				if (fillColor_ != null)
				{
					num ^= FillColor.GetHashCode();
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
				if (roundedRectangle_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)10);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)RoundedRectangle);
				}
				if (fillColor_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)18);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)FillColor);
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
				if (roundedRectangle_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoundedRectangle);
				}
				if (fillColor_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FillColor);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FilledRoundedRectangle other)
			{
				if (other == null)
				{
					return;
				}
				if (other.roundedRectangle_ != null)
				{
					if (roundedRectangle_ == null)
					{
						RoundedRectangle = new RoundedRectangle();
					}
					RoundedRectangle.MergeFrom(other.RoundedRectangle);
				}
				if (other.fillColor_ != null)
				{
					if (fillColor_ == null)
					{
						FillColor = new Color();
					}
					FillColor.MergeFrom(other.FillColor);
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
						if (roundedRectangle_ == null)
						{
							RoundedRectangle = new RoundedRectangle();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)RoundedRectangle);
						break;
					case 18u:
						if (fillColor_ == null)
						{
							FillColor = new Color();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)FillColor);
						break;
					}
				}
			}
		}

		public sealed class Oval : IMessage<Oval>, IMessage, IEquatable<Oval>, IDeepCloneable<Oval>, IBufferMessage
		{
			private static readonly MessageParser<Oval> _parser = new MessageParser<Oval>((Func<Oval>)(() => new Oval()));

			private UnknownFieldSet _unknownFields;

			public const int RectangleFieldNumber = 1;

			private Rectangle rectangle_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Oval> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[4];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Rectangle Rectangle
			{
				get
				{
					return rectangle_;
				}
				set
				{
					rectangle_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Oval()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Oval(Oval other)
				: this()
			{
				rectangle_ = ((other.rectangle_ != null) ? other.rectangle_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Oval Clone()
			{
				return new Oval(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Oval);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Oval other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!object.Equals(Rectangle, other.Rectangle))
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
				if (rectangle_ != null)
				{
					num ^= Rectangle.GetHashCode();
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
				if (rectangle_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)10);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Rectangle);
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
				if (rectangle_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rectangle);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Oval other)
			{
				if (other == null)
				{
					return;
				}
				if (other.rectangle_ != null)
				{
					if (rectangle_ == null)
					{
						Rectangle = new Rectangle();
					}
					Rectangle.MergeFrom(other.Rectangle);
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
					if (num != 10)
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						continue;
					}
					if (rectangle_ == null)
					{
						Rectangle = new Rectangle();
					}
					((ParseContext)(ref input)).ReadMessage((IMessage)(object)Rectangle);
				}
			}
		}

		public sealed class FilledOval : IMessage<FilledOval>, IMessage, IEquatable<FilledOval>, IDeepCloneable<FilledOval>, IBufferMessage
		{
			private static readonly MessageParser<FilledOval> _parser = new MessageParser<FilledOval>((Func<FilledOval>)(() => new FilledOval()));

			private UnknownFieldSet _unknownFields;

			public const int OvalFieldNumber = 1;

			private Oval oval_;

			public const int FillColorFieldNumber = 2;

			private Color fillColor_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FilledOval> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[5];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Oval Oval
			{
				get
				{
					return oval_;
				}
				set
				{
					oval_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color FillColor
			{
				get
				{
					return fillColor_;
				}
				set
				{
					fillColor_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledOval()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledOval(FilledOval other)
				: this()
			{
				oval_ = ((other.oval_ != null) ? other.oval_.Clone() : null);
				fillColor_ = ((other.fillColor_ != null) ? other.fillColor_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FilledOval Clone()
			{
				return new FilledOval(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as FilledOval);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FilledOval other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!object.Equals(Oval, other.Oval))
				{
					return false;
				}
				if (!object.Equals(FillColor, other.FillColor))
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
				if (oval_ != null)
				{
					num ^= Oval.GetHashCode();
				}
				if (fillColor_ != null)
				{
					num ^= FillColor.GetHashCode();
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
				if (oval_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)10);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Oval);
				}
				if (fillColor_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)18);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)FillColor);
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
				if (oval_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Oval);
				}
				if (fillColor_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FillColor);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FilledOval other)
			{
				if (other == null)
				{
					return;
				}
				if (other.oval_ != null)
				{
					if (oval_ == null)
					{
						Oval = new Oval();
					}
					Oval.MergeFrom(other.Oval);
				}
				if (other.fillColor_ != null)
				{
					if (fillColor_ == null)
					{
						FillColor = new Color();
					}
					FillColor.MergeFrom(other.FillColor);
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
						if (oval_ == null)
						{
							Oval = new Oval();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)Oval);
						break;
					case 18u:
						if (fillColor_ == null)
						{
							FillColor = new Color();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)FillColor);
						break;
					}
				}
			}
		}

		public sealed class Point : IMessage<Point>, IMessage, IEquatable<Point>, IDeepCloneable<Point>, IBufferMessage
		{
			private static readonly MessageParser<Point> _parser = new MessageParser<Point>((Func<Point>)(() => new Point()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int XFieldNumber = 1;

			private static readonly double XDefaultValue = 0.0;

			private double x_;

			public const int YFieldNumber = 2;

			private static readonly double YDefaultValue = 0.0;

			private double y_;

			public const int NormalizedFieldNumber = 3;

			private static readonly bool NormalizedDefaultValue = false;

			private bool normalized_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Point> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[6];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double X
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
			public double Y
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
			public bool Normalized
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return normalized_;
					}
					return NormalizedDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					normalized_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNormalized => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Point()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Point(Point other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				x_ = other.x_;
				y_ = other.y_;
				normalized_ = other.normalized_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Point Clone()
			{
				return new Point(this);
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
			public void ClearNormalized()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Point);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Point other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(X, other.X))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Y, other.Y))
				{
					return false;
				}
				if (Normalized != other.Normalized)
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
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(X);
				}
				if (HasY)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Y);
				}
				if (HasNormalized)
				{
					num ^= Normalized.GetHashCode();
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
					((WriteContext)(ref output)).WriteRawTag((byte)9);
					((WriteContext)(ref output)).WriteDouble(X);
				}
				if (HasY)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)17);
					((WriteContext)(ref output)).WriteDouble(Y);
				}
				if (HasNormalized)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteBool(Normalized);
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
					num += 9;
				}
				if (HasY)
				{
					num += 9;
				}
				if (HasNormalized)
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
			public void MergeFrom(Point other)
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
					if (other.HasNormalized)
					{
						Normalized = other.Normalized;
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
					case 9u:
						X = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 17u:
						Y = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 24u:
						Normalized = ((ParseContext)(ref input)).ReadBool();
						break;
					}
				}
			}
		}

		public sealed class Line : IMessage<Line>, IMessage, IEquatable<Line>, IDeepCloneable<Line>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class Types
			{
				public enum LineType
				{
					[OriginalName("UNKNOWN")]
					Unknown,
					[OriginalName("SOLID")]
					Solid,
					[OriginalName("DASHED")]
					Dashed
				}
			}

			private static readonly MessageParser<Line> _parser = new MessageParser<Line>((Func<Line>)(() => new Line()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int XStartFieldNumber = 1;

			private static readonly double XStartDefaultValue = 0.0;

			private double xStart_;

			public const int YStartFieldNumber = 2;

			private static readonly double YStartDefaultValue = 0.0;

			private double yStart_;

			public const int XEndFieldNumber = 3;

			private static readonly double XEndDefaultValue = 0.0;

			private double xEnd_;

			public const int YEndFieldNumber = 4;

			private static readonly double YEndDefaultValue = 0.0;

			private double yEnd_;

			public const int NormalizedFieldNumber = 5;

			private static readonly bool NormalizedDefaultValue = false;

			private bool normalized_;

			public const int LineTypeFieldNumber = 6;

			private static readonly Types.LineType LineTypeDefaultValue = Types.LineType.Solid;

			private Types.LineType lineType_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Line> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[7];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double XStart
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return xStart_;
					}
					return XStartDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					xStart_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXStart => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double YStart
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return yStart_;
					}
					return YStartDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					yStart_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYStart => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double XEnd
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return xEnd_;
					}
					return XEndDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					xEnd_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXEnd => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double YEnd
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return yEnd_;
					}
					return YEndDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					yEnd_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYEnd => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Normalized
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return normalized_;
					}
					return NormalizedDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					normalized_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNormalized => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Types.LineType LineType
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return lineType_;
					}
					return LineTypeDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					lineType_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLineType => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Line()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Line(Line other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				xStart_ = other.xStart_;
				yStart_ = other.yStart_;
				xEnd_ = other.xEnd_;
				yEnd_ = other.yEnd_;
				normalized_ = other.normalized_;
				lineType_ = other.lineType_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Line Clone()
			{
				return new Line(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXStart()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYStart()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXEnd()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYEnd()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNormalized()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLineType()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Line);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Line other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(XStart, other.XStart))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(YStart, other.YStart))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(XEnd, other.XEnd))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(YEnd, other.YEnd))
				{
					return false;
				}
				if (Normalized != other.Normalized)
				{
					return false;
				}
				if (LineType != other.LineType)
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
				if (HasXStart)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(XStart);
				}
				if (HasYStart)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(YStart);
				}
				if (HasXEnd)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(XEnd);
				}
				if (HasYEnd)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(YEnd);
				}
				if (HasNormalized)
				{
					num ^= Normalized.GetHashCode();
				}
				if (HasLineType)
				{
					num ^= LineType.GetHashCode();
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
				if (HasXStart)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)9);
					((WriteContext)(ref output)).WriteDouble(XStart);
				}
				if (HasYStart)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)17);
					((WriteContext)(ref output)).WriteDouble(YStart);
				}
				if (HasXEnd)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)25);
					((WriteContext)(ref output)).WriteDouble(XEnd);
				}
				if (HasYEnd)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)33);
					((WriteContext)(ref output)).WriteDouble(YEnd);
				}
				if (HasNormalized)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteBool(Normalized);
				}
				if (HasLineType)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)48);
					((WriteContext)(ref output)).WriteEnum((int)LineType);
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
				if (HasXStart)
				{
					num += 9;
				}
				if (HasYStart)
				{
					num += 9;
				}
				if (HasXEnd)
				{
					num += 9;
				}
				if (HasYEnd)
				{
					num += 9;
				}
				if (HasNormalized)
				{
					num += 2;
				}
				if (HasLineType)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)LineType);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Line other)
			{
				if (other != null)
				{
					if (other.HasXStart)
					{
						XStart = other.XStart;
					}
					if (other.HasYStart)
					{
						YStart = other.YStart;
					}
					if (other.HasXEnd)
					{
						XEnd = other.XEnd;
					}
					if (other.HasYEnd)
					{
						YEnd = other.YEnd;
					}
					if (other.HasNormalized)
					{
						Normalized = other.Normalized;
					}
					if (other.HasLineType)
					{
						LineType = other.LineType;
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
					case 9u:
						XStart = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 17u:
						YStart = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 25u:
						XEnd = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 33u:
						YEnd = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 40u:
						Normalized = ((ParseContext)(ref input)).ReadBool();
						break;
					case 48u:
						LineType = (Types.LineType)((ParseContext)(ref input)).ReadEnum();
						break;
					}
				}
			}
		}

		public sealed class GradientLine : IMessage<GradientLine>, IMessage, IEquatable<GradientLine>, IDeepCloneable<GradientLine>, IBufferMessage
		{
			private static readonly MessageParser<GradientLine> _parser = new MessageParser<GradientLine>((Func<GradientLine>)(() => new GradientLine()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int XStartFieldNumber = 1;

			private static readonly double XStartDefaultValue = 0.0;

			private double xStart_;

			public const int YStartFieldNumber = 2;

			private static readonly double YStartDefaultValue = 0.0;

			private double yStart_;

			public const int XEndFieldNumber = 3;

			private static readonly double XEndDefaultValue = 0.0;

			private double xEnd_;

			public const int YEndFieldNumber = 4;

			private static readonly double YEndDefaultValue = 0.0;

			private double yEnd_;

			public const int NormalizedFieldNumber = 5;

			private static readonly bool NormalizedDefaultValue = false;

			private bool normalized_;

			public const int Color1FieldNumber = 6;

			private Color color1_;

			public const int Color2FieldNumber = 7;

			private Color color2_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GradientLine> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[8];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double XStart
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return xStart_;
					}
					return XStartDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					xStart_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXStart => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double YStart
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return yStart_;
					}
					return YStartDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					yStart_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYStart => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double XEnd
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return xEnd_;
					}
					return XEndDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					xEnd_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXEnd => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double YEnd
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return yEnd_;
					}
					return YEndDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					yEnd_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYEnd => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Normalized
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return normalized_;
					}
					return NormalizedDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					normalized_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNormalized => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color Color1
			{
				get
				{
					return color1_;
				}
				set
				{
					color1_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color Color2
			{
				get
				{
					return color2_;
				}
				set
				{
					color2_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GradientLine()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GradientLine(GradientLine other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				xStart_ = other.xStart_;
				yStart_ = other.yStart_;
				xEnd_ = other.xEnd_;
				yEnd_ = other.yEnd_;
				normalized_ = other.normalized_;
				color1_ = ((other.color1_ != null) ? other.color1_.Clone() : null);
				color2_ = ((other.color2_ != null) ? other.color2_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GradientLine Clone()
			{
				return new GradientLine(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXStart()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYStart()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXEnd()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYEnd()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNormalized()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as GradientLine);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GradientLine other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(XStart, other.XStart))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(YStart, other.YStart))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(XEnd, other.XEnd))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(YEnd, other.YEnd))
				{
					return false;
				}
				if (Normalized != other.Normalized)
				{
					return false;
				}
				if (!object.Equals(Color1, other.Color1))
				{
					return false;
				}
				if (!object.Equals(Color2, other.Color2))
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
				if (HasXStart)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(XStart);
				}
				if (HasYStart)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(YStart);
				}
				if (HasXEnd)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(XEnd);
				}
				if (HasYEnd)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(YEnd);
				}
				if (HasNormalized)
				{
					num ^= Normalized.GetHashCode();
				}
				if (color1_ != null)
				{
					num ^= Color1.GetHashCode();
				}
				if (color2_ != null)
				{
					num ^= Color2.GetHashCode();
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
				if (HasXStart)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)9);
					((WriteContext)(ref output)).WriteDouble(XStart);
				}
				if (HasYStart)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)17);
					((WriteContext)(ref output)).WriteDouble(YStart);
				}
				if (HasXEnd)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)25);
					((WriteContext)(ref output)).WriteDouble(XEnd);
				}
				if (HasYEnd)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)33);
					((WriteContext)(ref output)).WriteDouble(YEnd);
				}
				if (HasNormalized)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteBool(Normalized);
				}
				if (color1_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)50);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Color1);
				}
				if (color2_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)58);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)Color2);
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
				if (HasXStart)
				{
					num += 9;
				}
				if (HasYStart)
				{
					num += 9;
				}
				if (HasXEnd)
				{
					num += 9;
				}
				if (HasYEnd)
				{
					num += 9;
				}
				if (HasNormalized)
				{
					num += 2;
				}
				if (color1_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Color1);
				}
				if (color2_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Color2);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GradientLine other)
			{
				if (other == null)
				{
					return;
				}
				if (other.HasXStart)
				{
					XStart = other.XStart;
				}
				if (other.HasYStart)
				{
					YStart = other.YStart;
				}
				if (other.HasXEnd)
				{
					XEnd = other.XEnd;
				}
				if (other.HasYEnd)
				{
					YEnd = other.YEnd;
				}
				if (other.HasNormalized)
				{
					Normalized = other.Normalized;
				}
				if (other.color1_ != null)
				{
					if (color1_ == null)
					{
						Color1 = new Color();
					}
					Color1.MergeFrom(other.Color1);
				}
				if (other.color2_ != null)
				{
					if (color2_ == null)
					{
						Color2 = new Color();
					}
					Color2.MergeFrom(other.Color2);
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
					case 9u:
						XStart = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 17u:
						YStart = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 25u:
						XEnd = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 33u:
						YEnd = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 40u:
						Normalized = ((ParseContext)(ref input)).ReadBool();
						break;
					case 50u:
						if (color1_ == null)
						{
							Color1 = new Color();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)Color1);
						break;
					case 58u:
						if (color2_ == null)
						{
							Color2 = new Color();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)Color2);
						break;
					}
				}
			}
		}

		public sealed class Scribble : IMessage<Scribble>, IMessage, IEquatable<Scribble>, IDeepCloneable<Scribble>, IBufferMessage
		{
			private static readonly MessageParser<Scribble> _parser = new MessageParser<Scribble>((Func<Scribble>)(() => new Scribble()));

			private UnknownFieldSet _unknownFields;

			public const int PointFieldNumber = 1;

			private static readonly FieldCodec<Point> _repeated_point_codec = FieldCodec.ForMessage<Point>(10u, Types.Point.Parser);

			private readonly RepeatedField<Point> point_ = new RepeatedField<Point>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Scribble> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[9];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<Point> Point => point_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Scribble()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Scribble(Scribble other)
				: this()
			{
				point_ = other.point_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Scribble Clone()
			{
				return new Scribble(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Scribble);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Scribble other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!point_.Equals(other.point_))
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
				num ^= ((object)point_).GetHashCode();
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
				point_.WriteTo(ref output, _repeated_point_codec);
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
				num += point_.CalculateSize(_repeated_point_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Scribble other)
			{
				if (other != null)
				{
					point_.Add((IEnumerable<Point>)other.point_);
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
					if (num != 10)
					{
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
					}
					else
					{
						point_.AddEntriesFrom(ref input, _repeated_point_codec);
					}
				}
			}
		}

		public sealed class Arrow : IMessage<Arrow>, IMessage, IEquatable<Arrow>, IDeepCloneable<Arrow>, IBufferMessage
		{
			private static readonly MessageParser<Arrow> _parser = new MessageParser<Arrow>((Func<Arrow>)(() => new Arrow()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int XStartFieldNumber = 1;

			private static readonly double XStartDefaultValue = 0.0;

			private double xStart_;

			public const int YStartFieldNumber = 2;

			private static readonly double YStartDefaultValue = 0.0;

			private double yStart_;

			public const int XEndFieldNumber = 3;

			private static readonly double XEndDefaultValue = 0.0;

			private double xEnd_;

			public const int YEndFieldNumber = 4;

			private static readonly double YEndDefaultValue = 0.0;

			private double yEnd_;

			public const int NormalizedFieldNumber = 5;

			private static readonly bool NormalizedDefaultValue = false;

			private bool normalized_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Arrow> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[10];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double XStart
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return xStart_;
					}
					return XStartDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					xStart_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXStart => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double YStart
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return yStart_;
					}
					return YStartDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					yStart_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYStart => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double XEnd
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return xEnd_;
					}
					return XEndDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					xEnd_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasXEnd => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double YEnd
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return yEnd_;
					}
					return YEndDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					yEnd_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasYEnd => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Normalized
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return normalized_;
					}
					return NormalizedDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					normalized_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNormalized => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Arrow()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Arrow(Arrow other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				xStart_ = other.xStart_;
				yStart_ = other.yStart_;
				xEnd_ = other.xEnd_;
				yEnd_ = other.yEnd_;
				normalized_ = other.normalized_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Arrow Clone()
			{
				return new Arrow(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXStart()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYStart()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearXEnd()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearYEnd()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNormalized()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Arrow);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Arrow other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(XStart, other.XStart))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(YStart, other.YStart))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(XEnd, other.XEnd))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(YEnd, other.YEnd))
				{
					return false;
				}
				if (Normalized != other.Normalized)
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
				if (HasXStart)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(XStart);
				}
				if (HasYStart)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(YStart);
				}
				if (HasXEnd)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(XEnd);
				}
				if (HasYEnd)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(YEnd);
				}
				if (HasNormalized)
				{
					num ^= Normalized.GetHashCode();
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
				if (HasXStart)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)9);
					((WriteContext)(ref output)).WriteDouble(XStart);
				}
				if (HasYStart)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)17);
					((WriteContext)(ref output)).WriteDouble(YStart);
				}
				if (HasXEnd)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)25);
					((WriteContext)(ref output)).WriteDouble(XEnd);
				}
				if (HasYEnd)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)33);
					((WriteContext)(ref output)).WriteDouble(YEnd);
				}
				if (HasNormalized)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteBool(Normalized);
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
				if (HasXStart)
				{
					num += 9;
				}
				if (HasYStart)
				{
					num += 9;
				}
				if (HasXEnd)
				{
					num += 9;
				}
				if (HasYEnd)
				{
					num += 9;
				}
				if (HasNormalized)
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
			public void MergeFrom(Arrow other)
			{
				if (other != null)
				{
					if (other.HasXStart)
					{
						XStart = other.XStart;
					}
					if (other.HasYStart)
					{
						YStart = other.YStart;
					}
					if (other.HasXEnd)
					{
						XEnd = other.XEnd;
					}
					if (other.HasYEnd)
					{
						YEnd = other.YEnd;
					}
					if (other.HasNormalized)
					{
						Normalized = other.Normalized;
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
					case 9u:
						XStart = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 17u:
						YStart = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 25u:
						XEnd = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 33u:
						YEnd = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 40u:
						Normalized = ((ParseContext)(ref input)).ReadBool();
						break;
					}
				}
			}
		}

		public sealed class Text : IMessage<Text>, IMessage, IEquatable<Text>, IDeepCloneable<Text>, IBufferMessage
		{
			private static readonly MessageParser<Text> _parser = new MessageParser<Text>((Func<Text>)(() => new Text()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int DisplayTextFieldNumber = 1;

			private static readonly string DisplayTextDefaultValue = "";

			private string displayText_;

			public const int LeftFieldNumber = 2;

			private static readonly double LeftDefaultValue = 0.0;

			private double left_;

			public const int BaselineFieldNumber = 3;

			private static readonly double BaselineDefaultValue = 0.0;

			private double baseline_;

			public const int FontHeightFieldNumber = 4;

			private static readonly double FontHeightDefaultValue = 8.0;

			private double fontHeight_;

			public const int NormalizedFieldNumber = 5;

			private static readonly bool NormalizedDefaultValue = false;

			private bool normalized_;

			public const int FontFaceFieldNumber = 6;

			private static readonly int FontFaceDefaultValue = 0;

			private int fontFace_;

			public const int CenterHorizontallyFieldNumber = 7;

			private static readonly bool CenterHorizontallyDefaultValue = false;

			private bool centerHorizontally_;

			public const int CenterVerticallyFieldNumber = 8;

			private static readonly bool CenterVerticallyDefaultValue = false;

			private bool centerVertically_;

			public const int OutlineThicknessFieldNumber = 11;

			private static readonly double OutlineThicknessDefaultValue = 0.0;

			private double outlineThickness_;

			public const int OutlineColorFieldNumber = 12;

			private Color outlineColor_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Text> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => RenderAnnotation.Descriptor.NestedTypes[11];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string DisplayText
			{
				get
				{
					return displayText_ ?? DisplayTextDefaultValue;
				}
				set
				{
					displayText_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasDisplayText => displayText_ != null;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Left
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return left_;
					}
					return LeftDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					left_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLeft => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double Baseline
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return baseline_;
					}
					return BaselineDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					baseline_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasBaseline => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double FontHeight
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return fontHeight_;
					}
					return FontHeightDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					fontHeight_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFontHeight => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Normalized
			{
				get
				{
					if (((uint)_hasBits0 & 8u) != 0)
					{
						return normalized_;
					}
					return NormalizedDefaultValue;
				}
				set
				{
					_hasBits0 |= 8;
					normalized_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasNormalized => (_hasBits0 & 8) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int FontFace
			{
				get
				{
					if (((uint)_hasBits0 & 0x10u) != 0)
					{
						return fontFace_;
					}
					return FontFaceDefaultValue;
				}
				set
				{
					_hasBits0 |= 16;
					fontFace_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasFontFace => (_hasBits0 & 0x10) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool CenterHorizontally
			{
				get
				{
					if (((uint)_hasBits0 & 0x20u) != 0)
					{
						return centerHorizontally_;
					}
					return CenterHorizontallyDefaultValue;
				}
				set
				{
					_hasBits0 |= 32;
					centerHorizontally_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCenterHorizontally => (_hasBits0 & 0x20) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool CenterVertically
			{
				get
				{
					if (((uint)_hasBits0 & 0x40u) != 0)
					{
						return centerVertically_;
					}
					return CenterVerticallyDefaultValue;
				}
				set
				{
					_hasBits0 |= 64;
					centerVertically_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasCenterVertically => (_hasBits0 & 0x40) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public double OutlineThickness
			{
				get
				{
					if (((uint)_hasBits0 & 0x80u) != 0)
					{
						return outlineThickness_;
					}
					return OutlineThicknessDefaultValue;
				}
				set
				{
					_hasBits0 |= 128;
					outlineThickness_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasOutlineThickness => (_hasBits0 & 0x80) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Color OutlineColor
			{
				get
				{
					return outlineColor_;
				}
				set
				{
					outlineColor_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Text()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Text(Text other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				displayText_ = other.displayText_;
				left_ = other.left_;
				baseline_ = other.baseline_;
				fontHeight_ = other.fontHeight_;
				normalized_ = other.normalized_;
				fontFace_ = other.fontFace_;
				centerHorizontally_ = other.centerHorizontally_;
				centerVertically_ = other.centerVertically_;
				outlineThickness_ = other.outlineThickness_;
				outlineColor_ = ((other.outlineColor_ != null) ? other.outlineColor_.Clone() : null);
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Text Clone()
			{
				return new Text(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearDisplayText()
			{
				displayText_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLeft()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearBaseline()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFontHeight()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearNormalized()
			{
				_hasBits0 &= -9;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearFontFace()
			{
				_hasBits0 &= -17;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCenterHorizontally()
			{
				_hasBits0 &= -33;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearCenterVertically()
			{
				_hasBits0 &= -65;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearOutlineThickness()
			{
				_hasBits0 &= -129;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Text);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Text other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (DisplayText != other.DisplayText)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Left, other.Left))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Baseline, other.Baseline))
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(FontHeight, other.FontHeight))
				{
					return false;
				}
				if (Normalized != other.Normalized)
				{
					return false;
				}
				if (FontFace != other.FontFace)
				{
					return false;
				}
				if (CenterHorizontally != other.CenterHorizontally)
				{
					return false;
				}
				if (CenterVertically != other.CenterVertically)
				{
					return false;
				}
				if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(OutlineThickness, other.OutlineThickness))
				{
					return false;
				}
				if (!object.Equals(OutlineColor, other.OutlineColor))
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
				if (HasDisplayText)
				{
					num ^= DisplayText.GetHashCode();
				}
				if (HasLeft)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Left);
				}
				if (HasBaseline)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Baseline);
				}
				if (HasFontHeight)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(FontHeight);
				}
				if (HasNormalized)
				{
					num ^= Normalized.GetHashCode();
				}
				if (HasFontFace)
				{
					num ^= FontFace.GetHashCode();
				}
				if (HasCenterHorizontally)
				{
					num ^= CenterHorizontally.GetHashCode();
				}
				if (HasCenterVertically)
				{
					num ^= CenterVertically.GetHashCode();
				}
				if (HasOutlineThickness)
				{
					num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(OutlineThickness);
				}
				if (outlineColor_ != null)
				{
					num ^= OutlineColor.GetHashCode();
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
				if (HasDisplayText)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)10);
					((WriteContext)(ref output)).WriteString(DisplayText);
				}
				if (HasLeft)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)17);
					((WriteContext)(ref output)).WriteDouble(Left);
				}
				if (HasBaseline)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)25);
					((WriteContext)(ref output)).WriteDouble(Baseline);
				}
				if (HasFontHeight)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)33);
					((WriteContext)(ref output)).WriteDouble(FontHeight);
				}
				if (HasNormalized)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)40);
					((WriteContext)(ref output)).WriteBool(Normalized);
				}
				if (HasFontFace)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)48);
					((WriteContext)(ref output)).WriteInt32(FontFace);
				}
				if (HasCenterHorizontally)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)56);
					((WriteContext)(ref output)).WriteBool(CenterHorizontally);
				}
				if (HasCenterVertically)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)64);
					((WriteContext)(ref output)).WriteBool(CenterVertically);
				}
				if (HasOutlineThickness)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)89);
					((WriteContext)(ref output)).WriteDouble(OutlineThickness);
				}
				if (outlineColor_ != null)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)98);
					((WriteContext)(ref output)).WriteMessage((IMessage)(object)OutlineColor);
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
				if (HasDisplayText)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(DisplayText);
				}
				if (HasLeft)
				{
					num += 9;
				}
				if (HasBaseline)
				{
					num += 9;
				}
				if (HasFontHeight)
				{
					num += 9;
				}
				if (HasNormalized)
				{
					num += 2;
				}
				if (HasFontFace)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(FontFace);
				}
				if (HasCenterHorizontally)
				{
					num += 2;
				}
				if (HasCenterVertically)
				{
					num += 2;
				}
				if (HasOutlineThickness)
				{
					num += 9;
				}
				if (outlineColor_ != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OutlineColor);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Text other)
			{
				if (other == null)
				{
					return;
				}
				if (other.HasDisplayText)
				{
					DisplayText = other.DisplayText;
				}
				if (other.HasLeft)
				{
					Left = other.Left;
				}
				if (other.HasBaseline)
				{
					Baseline = other.Baseline;
				}
				if (other.HasFontHeight)
				{
					FontHeight = other.FontHeight;
				}
				if (other.HasNormalized)
				{
					Normalized = other.Normalized;
				}
				if (other.HasFontFace)
				{
					FontFace = other.FontFace;
				}
				if (other.HasCenterHorizontally)
				{
					CenterHorizontally = other.CenterHorizontally;
				}
				if (other.HasCenterVertically)
				{
					CenterVertically = other.CenterVertically;
				}
				if (other.HasOutlineThickness)
				{
					OutlineThickness = other.OutlineThickness;
				}
				if (other.outlineColor_ != null)
				{
					if (outlineColor_ == null)
					{
						OutlineColor = new Color();
					}
					OutlineColor.MergeFrom(other.OutlineColor);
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
						DisplayText = ((ParseContext)(ref input)).ReadString();
						break;
					case 17u:
						Left = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 25u:
						Baseline = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 33u:
						FontHeight = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 40u:
						Normalized = ((ParseContext)(ref input)).ReadBool();
						break;
					case 48u:
						FontFace = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 56u:
						CenterHorizontally = ((ParseContext)(ref input)).ReadBool();
						break;
					case 64u:
						CenterVertically = ((ParseContext)(ref input)).ReadBool();
						break;
					case 89u:
						OutlineThickness = ((ParseContext)(ref input)).ReadDouble();
						break;
					case 98u:
						if (outlineColor_ == null)
						{
							OutlineColor = new Color();
						}
						((ParseContext)(ref input)).ReadMessage((IMessage)(object)OutlineColor);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<RenderAnnotation> _parser = new MessageParser<RenderAnnotation>((Func<RenderAnnotation>)(() => new RenderAnnotation()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int RectangleFieldNumber = 1;

	public const int FilledRectangleFieldNumber = 2;

	public const int OvalFieldNumber = 3;

	public const int FilledOvalFieldNumber = 4;

	public const int PointFieldNumber = 5;

	public const int LineFieldNumber = 6;

	public const int ArrowFieldNumber = 7;

	public const int TextFieldNumber = 8;

	public const int RoundedRectangleFieldNumber = 9;

	public const int FilledRoundedRectangleFieldNumber = 10;

	public const int GradientLineFieldNumber = 14;

	public const int ScribbleFieldNumber = 15;

	public const int ThicknessFieldNumber = 11;

	private static readonly double ThicknessDefaultValue = 1.0;

	private double thickness_;

	public const int ColorFieldNumber = 12;

	private Color color_;

	public const int SceneTagFieldNumber = 13;

	private static readonly string SceneTagDefaultValue = "";

	private string sceneTag_;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RenderAnnotation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RenderDataReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Rectangle Rectangle
	{
		get
		{
			if (dataCase_ != DataOneofCase.Rectangle)
			{
				return null;
			}
			return (Types.Rectangle)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Rectangle : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FilledRectangle FilledRectangle
	{
		get
		{
			if (dataCase_ != DataOneofCase.FilledRectangle)
			{
				return null;
			}
			return (Types.FilledRectangle)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FilledRectangle : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Oval Oval
	{
		get
		{
			if (dataCase_ != DataOneofCase.Oval)
			{
				return null;
			}
			return (Types.Oval)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Oval : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FilledOval FilledOval
	{
		get
		{
			if (dataCase_ != DataOneofCase.FilledOval)
			{
				return null;
			}
			return (Types.FilledOval)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FilledOval : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Point Point
	{
		get
		{
			if (dataCase_ != DataOneofCase.Point)
			{
				return null;
			}
			return (Types.Point)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Point : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Line Line
	{
		get
		{
			if (dataCase_ != DataOneofCase.Line)
			{
				return null;
			}
			return (Types.Line)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Line : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Arrow Arrow
	{
		get
		{
			if (dataCase_ != DataOneofCase.Arrow)
			{
				return null;
			}
			return (Types.Arrow)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Arrow : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Text Text
	{
		get
		{
			if (dataCase_ != DataOneofCase.Text)
			{
				return null;
			}
			return (Types.Text)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Text : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.RoundedRectangle RoundedRectangle
	{
		get
		{
			if (dataCase_ != DataOneofCase.RoundedRectangle)
			{
				return null;
			}
			return (Types.RoundedRectangle)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.RoundedRectangle : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.FilledRoundedRectangle FilledRoundedRectangle
	{
		get
		{
			if (dataCase_ != DataOneofCase.FilledRoundedRectangle)
			{
				return null;
			}
			return (Types.FilledRoundedRectangle)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.FilledRoundedRectangle : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.GradientLine GradientLine
	{
		get
		{
			if (dataCase_ != DataOneofCase.GradientLine)
			{
				return null;
			}
			return (Types.GradientLine)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GradientLine : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Scribble Scribble
	{
		get
		{
			if (dataCase_ != DataOneofCase.Scribble)
			{
				return null;
			}
			return (Types.Scribble)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.Scribble : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double Thickness
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return thickness_;
			}
			return ThicknessDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			thickness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasThickness => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Color Color
	{
		get
		{
			return color_;
		}
		set
		{
			color_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SceneTag
	{
		get
		{
			return sceneTag_ ?? SceneTagDefaultValue;
		}
		set
		{
			sceneTag_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSceneTag => sceneTag_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderAnnotation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderAnnotation(RenderAnnotation other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		thickness_ = other.thickness_;
		color_ = ((other.color_ != null) ? other.color_.Clone() : null);
		sceneTag_ = other.sceneTag_;
		switch (other.DataCase)
		{
		case DataOneofCase.Rectangle:
			Rectangle = other.Rectangle.Clone();
			break;
		case DataOneofCase.FilledRectangle:
			FilledRectangle = other.FilledRectangle.Clone();
			break;
		case DataOneofCase.Oval:
			Oval = other.Oval.Clone();
			break;
		case DataOneofCase.FilledOval:
			FilledOval = other.FilledOval.Clone();
			break;
		case DataOneofCase.Point:
			Point = other.Point.Clone();
			break;
		case DataOneofCase.Line:
			Line = other.Line.Clone();
			break;
		case DataOneofCase.Arrow:
			Arrow = other.Arrow.Clone();
			break;
		case DataOneofCase.Text:
			Text = other.Text.Clone();
			break;
		case DataOneofCase.RoundedRectangle:
			RoundedRectangle = other.RoundedRectangle.Clone();
			break;
		case DataOneofCase.FilledRoundedRectangle:
			FilledRoundedRectangle = other.FilledRoundedRectangle.Clone();
			break;
		case DataOneofCase.GradientLine:
			GradientLine = other.GradientLine.Clone();
			break;
		case DataOneofCase.Scribble:
			Scribble = other.Scribble.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderAnnotation Clone()
	{
		return new RenderAnnotation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearThickness()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSceneTag()
	{
		sceneTag_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RenderAnnotation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RenderAnnotation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Rectangle, other.Rectangle))
		{
			return false;
		}
		if (!object.Equals(FilledRectangle, other.FilledRectangle))
		{
			return false;
		}
		if (!object.Equals(Oval, other.Oval))
		{
			return false;
		}
		if (!object.Equals(FilledOval, other.FilledOval))
		{
			return false;
		}
		if (!object.Equals(Point, other.Point))
		{
			return false;
		}
		if (!object.Equals(Line, other.Line))
		{
			return false;
		}
		if (!object.Equals(Arrow, other.Arrow))
		{
			return false;
		}
		if (!object.Equals(Text, other.Text))
		{
			return false;
		}
		if (!object.Equals(RoundedRectangle, other.RoundedRectangle))
		{
			return false;
		}
		if (!object.Equals(FilledRoundedRectangle, other.FilledRoundedRectangle))
		{
			return false;
		}
		if (!object.Equals(GradientLine, other.GradientLine))
		{
			return false;
		}
		if (!object.Equals(Scribble, other.Scribble))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Thickness, other.Thickness))
		{
			return false;
		}
		if (!object.Equals(Color, other.Color))
		{
			return false;
		}
		if (SceneTag != other.SceneTag)
		{
			return false;
		}
		if (DataCase != other.DataCase)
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
		if (dataCase_ == DataOneofCase.Rectangle)
		{
			num ^= Rectangle.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FilledRectangle)
		{
			num ^= FilledRectangle.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Oval)
		{
			num ^= Oval.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FilledOval)
		{
			num ^= FilledOval.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Point)
		{
			num ^= Point.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Line)
		{
			num ^= Line.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Arrow)
		{
			num ^= Arrow.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Text)
		{
			num ^= Text.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.RoundedRectangle)
		{
			num ^= RoundedRectangle.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.FilledRoundedRectangle)
		{
			num ^= FilledRoundedRectangle.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GradientLine)
		{
			num ^= GradientLine.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.Scribble)
		{
			num ^= Scribble.GetHashCode();
		}
		if (HasThickness)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Thickness);
		}
		if (color_ != null)
		{
			num ^= Color.GetHashCode();
		}
		if (HasSceneTag)
		{
			num ^= SceneTag.GetHashCode();
		}
		num ^= (int)dataCase_;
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
		if (dataCase_ == DataOneofCase.Rectangle)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Rectangle);
		}
		if (dataCase_ == DataOneofCase.FilledRectangle)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)FilledRectangle);
		}
		if (dataCase_ == DataOneofCase.Oval)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Oval);
		}
		if (dataCase_ == DataOneofCase.FilledOval)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)FilledOval);
		}
		if (dataCase_ == DataOneofCase.Point)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)42);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Point);
		}
		if (dataCase_ == DataOneofCase.Line)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)50);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Line);
		}
		if (dataCase_ == DataOneofCase.Arrow)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)58);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Arrow);
		}
		if (dataCase_ == DataOneofCase.Text)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)66);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Text);
		}
		if (dataCase_ == DataOneofCase.RoundedRectangle)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)74);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)RoundedRectangle);
		}
		if (dataCase_ == DataOneofCase.FilledRoundedRectangle)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)82);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)FilledRoundedRectangle);
		}
		if (HasThickness)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)89);
			((WriteContext)(ref output)).WriteDouble(Thickness);
		}
		if (color_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)98);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Color);
		}
		if (HasSceneTag)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)106);
			((WriteContext)(ref output)).WriteString(SceneTag);
		}
		if (dataCase_ == DataOneofCase.GradientLine)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)114);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)GradientLine);
		}
		if (dataCase_ == DataOneofCase.Scribble)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)122);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)Scribble);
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
		if (dataCase_ == DataOneofCase.Rectangle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rectangle);
		}
		if (dataCase_ == DataOneofCase.FilledRectangle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FilledRectangle);
		}
		if (dataCase_ == DataOneofCase.Oval)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Oval);
		}
		if (dataCase_ == DataOneofCase.FilledOval)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FilledOval);
		}
		if (dataCase_ == DataOneofCase.Point)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Point);
		}
		if (dataCase_ == DataOneofCase.Line)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Line);
		}
		if (dataCase_ == DataOneofCase.Arrow)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Arrow);
		}
		if (dataCase_ == DataOneofCase.Text)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Text);
		}
		if (dataCase_ == DataOneofCase.RoundedRectangle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoundedRectangle);
		}
		if (dataCase_ == DataOneofCase.FilledRoundedRectangle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FilledRoundedRectangle);
		}
		if (dataCase_ == DataOneofCase.GradientLine)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GradientLine);
		}
		if (dataCase_ == DataOneofCase.Scribble)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Scribble);
		}
		if (HasThickness)
		{
			num += 9;
		}
		if (color_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Color);
		}
		if (HasSceneTag)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneTag);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RenderAnnotation other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasThickness)
		{
			Thickness = other.Thickness;
		}
		if (other.color_ != null)
		{
			if (color_ == null)
			{
				Color = new Color();
			}
			Color.MergeFrom(other.Color);
		}
		if (other.HasSceneTag)
		{
			SceneTag = other.SceneTag;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.Rectangle:
			if (Rectangle == null)
			{
				Rectangle = new Types.Rectangle();
			}
			Rectangle.MergeFrom(other.Rectangle);
			break;
		case DataOneofCase.FilledRectangle:
			if (FilledRectangle == null)
			{
				FilledRectangle = new Types.FilledRectangle();
			}
			FilledRectangle.MergeFrom(other.FilledRectangle);
			break;
		case DataOneofCase.Oval:
			if (Oval == null)
			{
				Oval = new Types.Oval();
			}
			Oval.MergeFrom(other.Oval);
			break;
		case DataOneofCase.FilledOval:
			if (FilledOval == null)
			{
				FilledOval = new Types.FilledOval();
			}
			FilledOval.MergeFrom(other.FilledOval);
			break;
		case DataOneofCase.Point:
			if (Point == null)
			{
				Point = new Types.Point();
			}
			Point.MergeFrom(other.Point);
			break;
		case DataOneofCase.Line:
			if (Line == null)
			{
				Line = new Types.Line();
			}
			Line.MergeFrom(other.Line);
			break;
		case DataOneofCase.Arrow:
			if (Arrow == null)
			{
				Arrow = new Types.Arrow();
			}
			Arrow.MergeFrom(other.Arrow);
			break;
		case DataOneofCase.Text:
			if (Text == null)
			{
				Text = new Types.Text();
			}
			Text.MergeFrom(other.Text);
			break;
		case DataOneofCase.RoundedRectangle:
			if (RoundedRectangle == null)
			{
				RoundedRectangle = new Types.RoundedRectangle();
			}
			RoundedRectangle.MergeFrom(other.RoundedRectangle);
			break;
		case DataOneofCase.FilledRoundedRectangle:
			if (FilledRoundedRectangle == null)
			{
				FilledRoundedRectangle = new Types.FilledRoundedRectangle();
			}
			FilledRoundedRectangle.MergeFrom(other.FilledRoundedRectangle);
			break;
		case DataOneofCase.GradientLine:
			if (GradientLine == null)
			{
				GradientLine = new Types.GradientLine();
			}
			GradientLine.MergeFrom(other.GradientLine);
			break;
		case DataOneofCase.Scribble:
			if (Scribble == null)
			{
				Scribble = new Types.Scribble();
			}
			Scribble.MergeFrom(other.Scribble);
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
				Types.Rectangle rectangle = new Types.Rectangle();
				if (dataCase_ == DataOneofCase.Rectangle)
				{
					rectangle.MergeFrom(Rectangle);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)rectangle);
				Rectangle = rectangle;
				break;
			}
			case 18u:
			{
				Types.FilledRectangle filledRectangle = new Types.FilledRectangle();
				if (dataCase_ == DataOneofCase.FilledRectangle)
				{
					filledRectangle.MergeFrom(FilledRectangle);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)filledRectangle);
				FilledRectangle = filledRectangle;
				break;
			}
			case 26u:
			{
				Types.Oval oval = new Types.Oval();
				if (dataCase_ == DataOneofCase.Oval)
				{
					oval.MergeFrom(Oval);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)oval);
				Oval = oval;
				break;
			}
			case 34u:
			{
				Types.FilledOval filledOval = new Types.FilledOval();
				if (dataCase_ == DataOneofCase.FilledOval)
				{
					filledOval.MergeFrom(FilledOval);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)filledOval);
				FilledOval = filledOval;
				break;
			}
			case 42u:
			{
				Types.Point point = new Types.Point();
				if (dataCase_ == DataOneofCase.Point)
				{
					point.MergeFrom(Point);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)point);
				Point = point;
				break;
			}
			case 50u:
			{
				Types.Line line = new Types.Line();
				if (dataCase_ == DataOneofCase.Line)
				{
					line.MergeFrom(Line);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)line);
				Line = line;
				break;
			}
			case 58u:
			{
				Types.Arrow arrow = new Types.Arrow();
				if (dataCase_ == DataOneofCase.Arrow)
				{
					arrow.MergeFrom(Arrow);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)arrow);
				Arrow = arrow;
				break;
			}
			case 66u:
			{
				Types.Text text = new Types.Text();
				if (dataCase_ == DataOneofCase.Text)
				{
					text.MergeFrom(Text);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)text);
				Text = text;
				break;
			}
			case 74u:
			{
				Types.RoundedRectangle roundedRectangle = new Types.RoundedRectangle();
				if (dataCase_ == DataOneofCase.RoundedRectangle)
				{
					roundedRectangle.MergeFrom(RoundedRectangle);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)roundedRectangle);
				RoundedRectangle = roundedRectangle;
				break;
			}
			case 82u:
			{
				Types.FilledRoundedRectangle filledRoundedRectangle = new Types.FilledRoundedRectangle();
				if (dataCase_ == DataOneofCase.FilledRoundedRectangle)
				{
					filledRoundedRectangle.MergeFrom(FilledRoundedRectangle);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)filledRoundedRectangle);
				FilledRoundedRectangle = filledRoundedRectangle;
				break;
			}
			case 89u:
				Thickness = ((ParseContext)(ref input)).ReadDouble();
				break;
			case 98u:
				if (color_ == null)
				{
					Color = new Color();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)Color);
				break;
			case 106u:
				SceneTag = ((ParseContext)(ref input)).ReadString();
				break;
			case 114u:
			{
				Types.GradientLine gradientLine = new Types.GradientLine();
				if (dataCase_ == DataOneofCase.GradientLine)
				{
					gradientLine.MergeFrom(GradientLine);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)gradientLine);
				GradientLine = gradientLine;
				break;
			}
			case 122u:
			{
				Types.Scribble scribble = new Types.Scribble();
				if (dataCase_ == DataOneofCase.Scribble)
				{
					scribble.MergeFrom(Scribble);
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)scribble);
				Scribble = scribble;
				break;
			}
			}
		}
	}
}
