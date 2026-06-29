using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class Rasterization : IMessage<Rasterization>, IMessage, IEquatable<Rasterization>, IDeepCloneable<Rasterization>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class Interval : IMessage<Interval>, IMessage, IEquatable<Interval>, IDeepCloneable<Interval>, IBufferMessage
		{
			private static readonly MessageParser<Interval> _parser = new MessageParser<Interval>((Func<Interval>)(() => new Interval()));

			private UnknownFieldSet _unknownFields;

			private int _hasBits0;

			public const int YFieldNumber = 1;

			private static readonly int YDefaultValue = 0;

			private int y_;

			public const int LeftXFieldNumber = 2;

			private static readonly int LeftXDefaultValue = 0;

			private int leftX_;

			public const int RightXFieldNumber = 3;

			private static readonly int RightXDefaultValue = 0;

			private int rightX_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<Interval> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => Rasterization.Descriptor.NestedTypes[0];

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int Y
			{
				get
				{
					if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
					{
						return y_;
					}
					return YDefaultValue;
				}
				set
				{
					_hasBits0 |= 1;
					y_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasY => (_hasBits0 & 1) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int LeftX
			{
				get
				{
					if (((uint)_hasBits0 & 2u) != 0)
					{
						return leftX_;
					}
					return LeftXDefaultValue;
				}
				set
				{
					_hasBits0 |= 2;
					leftX_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasLeftX => (_hasBits0 & 2) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int RightX
			{
				get
				{
					if (((uint)_hasBits0 & 4u) != 0)
					{
						return rightX_;
					}
					return RightXDefaultValue;
				}
				set
				{
					_hasBits0 |= 4;
					rightX_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool HasRightX => (_hasBits0 & 4) != 0;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Interval()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Interval(Interval other)
				: this()
			{
				_hasBits0 = other._hasBits0;
				y_ = other.y_;
				leftX_ = other.leftX_;
				rightX_ = other.rightX_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Interval Clone()
			{
				return new Interval(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearY()
			{
				_hasBits0 &= -2;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearLeftX()
			{
				_hasBits0 &= -3;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void ClearRightX()
			{
				_hasBits0 &= -5;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Interval);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Interval other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Y != other.Y)
				{
					return false;
				}
				if (LeftX != other.LeftX)
				{
					return false;
				}
				if (RightX != other.RightX)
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
				if (HasY)
				{
					num ^= Y.GetHashCode();
				}
				if (HasLeftX)
				{
					num ^= LeftX.GetHashCode();
				}
				if (HasRightX)
				{
					num ^= RightX.GetHashCode();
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
				if (HasY)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)8);
					((WriteContext)(ref output)).WriteInt32(Y);
				}
				if (HasLeftX)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)16);
					((WriteContext)(ref output)).WriteInt32(LeftX);
				}
				if (HasRightX)
				{
					((WriteContext)(ref output)).WriteRawTag((byte)24);
					((WriteContext)(ref output)).WriteInt32(RightX);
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
				if (HasY)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Y);
				}
				if (HasLeftX)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(LeftX);
				}
				if (HasRightX)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(RightX);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Interval other)
			{
				if (other != null)
				{
					if (other.HasY)
					{
						Y = other.Y;
					}
					if (other.HasLeftX)
					{
						LeftX = other.LeftX;
					}
					if (other.HasRightX)
					{
						RightX = other.RightX;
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
						Y = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 16u:
						LeftX = ((ParseContext)(ref input)).ReadInt32();
						break;
					case 24u:
						RightX = ((ParseContext)(ref input)).ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<Rasterization> _parser = new MessageParser<Rasterization>((Func<Rasterization>)(() => new Rasterization()));

	private UnknownFieldSet _unknownFields;

	public const int IntervalFieldNumber = 1;

	private static readonly FieldCodec<Types.Interval> _repeated_interval_codec = FieldCodec.ForMessage<Types.Interval>(10u, Types.Interval.Parser);

	private readonly RepeatedField<Types.Interval> interval_ = new RepeatedField<Types.Interval>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Rasterization> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RasterizationReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.Interval> Interval => interval_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rasterization()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rasterization(Rasterization other)
		: this()
	{
		interval_ = other.interval_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rasterization Clone()
	{
		return new Rasterization(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Rasterization);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Rasterization other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!interval_.Equals(other.interval_))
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
		num ^= ((object)interval_).GetHashCode();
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
		interval_.WriteTo(ref output, _repeated_interval_codec);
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
		num += interval_.CalculateSize(_repeated_interval_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Rasterization other)
	{
		if (other != null)
		{
			interval_.Add((IEnumerable<Types.Interval>)other.interval_);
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
				interval_.AddEntriesFrom(ref input, _repeated_interval_codec);
			}
		}
	}
}
