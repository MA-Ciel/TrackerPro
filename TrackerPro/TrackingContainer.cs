using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TrackingContainer : IMessage<TrackingContainer>, IMessage, IEquatable<TrackingContainer>, IDeepCloneable<TrackingContainer>, IBufferMessage
{
	private static readonly MessageParser<TrackingContainer> _parser = new MessageParser<TrackingContainer>((Func<TrackingContainer>)(() => new TrackingContainer()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int HeaderFieldNumber = 1;

	private static readonly string HeaderDefaultValue = "";

	private string header_;

	public const int VersionFieldNumber = 2;

	private static readonly uint VersionDefaultValue = 1u;

	private uint version_;

	public const int SizeFieldNumber = 3;

	private static readonly uint SizeDefaultValue = 0u;

	private uint size_;

	public const int DataFieldNumber = 4;

	private static readonly ByteString DataDefaultValue = ByteString.Empty;

	private ByteString data_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrackingContainer> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowPackagerReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Header
	{
		get
		{
			return header_ ?? HeaderDefaultValue;
		}
		set
		{
			header_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeader => header_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Version
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return version_;
			}
			return VersionDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVersion => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Size
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return size_;
			}
			return SizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			size_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSize => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString Data
	{
		get
		{
			return data_ ?? DataDefaultValue;
		}
		set
		{
			data_ = ProtoPreconditions.CheckNotNull<ByteString>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasData => data_ != (ByteString)null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainer()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainer(TrackingContainer other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		header_ = other.header_;
		version_ = other.version_;
		size_ = other.size_;
		data_ = other.data_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackingContainer Clone()
	{
		return new TrackingContainer(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeader()
	{
		header_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVersion()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSize()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackingContainer);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackingContainer other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Header != other.Header)
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (Size != other.Size)
		{
			return false;
		}
		if (Data != other.Data)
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
		if (HasHeader)
		{
			num ^= Header.GetHashCode();
		}
		if (HasVersion)
		{
			num ^= Version.GetHashCode();
		}
		if (HasSize)
		{
			num ^= Size.GetHashCode();
		}
		if (HasData)
		{
			num ^= ((object)Data).GetHashCode();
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
		if (HasHeader)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(Header);
		}
		if (HasVersion)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFixed32(Version);
		}
		if (HasSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)29);
			((WriteContext)(ref output)).WriteFixed32(Size);
		}
		if (HasData)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)34);
			((WriteContext)(ref output)).WriteBytes(Data);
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
		if (HasHeader)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Header);
		}
		if (HasVersion)
		{
			num += 5;
		}
		if (HasSize)
		{
			num += 5;
		}
		if (HasData)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(Data);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackingContainer other)
	{
		if (other != null)
		{
			if (other.HasHeader)
			{
				Header = other.Header;
			}
			if (other.HasVersion)
			{
				Version = other.Version;
			}
			if (other.HasSize)
			{
				Size = other.Size;
			}
			if (other.HasData)
			{
				Data = other.Data;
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
			case 10u:
				Header = ((ParseContext)(ref input)).ReadString();
				break;
			case 21u:
				Version = ((ParseContext)(ref input)).ReadFixed32();
				break;
			case 29u:
				Size = ((ParseContext)(ref input)).ReadFixed32();
				break;
			case 34u:
				Data = ((ParseContext)(ref input)).ReadBytes();
				break;
			}
		}
	}
}
