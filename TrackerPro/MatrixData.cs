using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MatrixData : IMessage<MatrixData>, IMessage, IEquatable<MatrixData>, IDeepCloneable<MatrixData>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Layout
		{
			[OriginalName("COLUMN_MAJOR")]
			ColumnMajor,
			[OriginalName("ROW_MAJOR")]
			RowMajor
		}
	}

	private static readonly MessageParser<MatrixData> _parser = new MessageParser<MatrixData>((Func<MatrixData>)(() => new MatrixData()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int RowsFieldNumber = 1;

	private static readonly int RowsDefaultValue = 0;

	private int rows_;

	public const int ColsFieldNumber = 2;

	private static readonly int ColsDefaultValue = 0;

	private int cols_;

	public const int PackedDataFieldNumber = 3;

	private static readonly FieldCodec<float> _repeated_packedData_codec = FieldCodec.ForFloat(26u);

	private readonly RepeatedField<float> packedData_ = new RepeatedField<float>();

	public const int LayoutFieldNumber = 4;

	private static readonly Types.Layout LayoutDefaultValue = Types.Layout.ColumnMajor;

	private Types.Layout layout_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MatrixData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MatrixDataReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Rows
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return rows_;
			}
			return RowsDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			rows_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRows => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Cols
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return cols_;
			}
			return ColsDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			cols_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCols => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<float> PackedData => packedData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Layout Layout
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return layout_;
			}
			return LayoutDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			layout_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLayout => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatrixData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatrixData(MatrixData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		rows_ = other.rows_;
		cols_ = other.cols_;
		packedData_ = other.packedData_.Clone();
		layout_ = other.layout_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MatrixData Clone()
	{
		return new MatrixData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRows()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCols()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLayout()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MatrixData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MatrixData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Rows != other.Rows)
		{
			return false;
		}
		if (Cols != other.Cols)
		{
			return false;
		}
		if (!packedData_.Equals(other.packedData_))
		{
			return false;
		}
		if (Layout != other.Layout)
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
		if (HasRows)
		{
			num ^= Rows.GetHashCode();
		}
		if (HasCols)
		{
			num ^= Cols.GetHashCode();
		}
		num ^= ((object)packedData_).GetHashCode();
		if (HasLayout)
		{
			num ^= Layout.GetHashCode();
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
		if (HasRows)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(Rows);
		}
		if (HasCols)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(Cols);
		}
		packedData_.WriteTo(ref output, _repeated_packedData_codec);
		if (HasLayout)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteEnum((int)Layout);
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
		if (HasRows)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rows);
		}
		if (HasCols)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cols);
		}
		num += packedData_.CalculateSize(_repeated_packedData_codec);
		if (HasLayout)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Layout);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MatrixData other)
	{
		if (other != null)
		{
			if (other.HasRows)
			{
				Rows = other.Rows;
			}
			if (other.HasCols)
			{
				Cols = other.Cols;
			}
			packedData_.Add((IEnumerable<float>)other.packedData_);
			if (other.HasLayout)
			{
				Layout = other.Layout;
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
				Rows = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 16u:
				Cols = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 26u:
			case 29u:
				packedData_.AddEntriesFrom(ref input, _repeated_packedData_codec);
				break;
			case 32u:
				Layout = (Types.Layout)((ParseContext)(ref input)).ReadEnum();
				break;
			}
		}
	}
}
