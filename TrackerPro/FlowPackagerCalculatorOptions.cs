using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class FlowPackagerCalculatorOptions : IMessage<FlowPackagerCalculatorOptions>, IMessage, IEquatable<FlowPackagerCalculatorOptions>, IDeepCloneable<FlowPackagerCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, FlowPackagerCalculatorOptions> Ext = new Extension<CalculatorOptions, FlowPackagerCalculatorOptions>(271236147, FieldCodec.ForMessage<FlowPackagerCalculatorOptions>(2169889178u, Parser));
	}

	private static readonly MessageParser<FlowPackagerCalculatorOptions> _parser = new MessageParser<FlowPackagerCalculatorOptions>((Func<FlowPackagerCalculatorOptions>)(() => new FlowPackagerCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FlowPackagerOptionsFieldNumber = 1;

	private FlowPackagerOptions flowPackagerOptions_;

	public const int CachingChunkSizeMsecFieldNumber = 2;

	private static readonly int CachingChunkSizeMsecDefaultValue = 2500;

	private int cachingChunkSizeMsec_;

	public const int CacheFileFormatFieldNumber = 3;

	private static readonly string CacheFileFormatDefaultValue = Encoding.UTF8.GetString(Convert.FromBase64String("Y2h1bmtfJTA0ZA=="), 0, 10);

	private string cacheFileFormat_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FlowPackagerCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FlowPackagerCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowPackagerOptions FlowPackagerOptions
	{
		get
		{
			return flowPackagerOptions_;
		}
		set
		{
			flowPackagerOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CachingChunkSizeMsec
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return cachingChunkSizeMsec_;
			}
			return CachingChunkSizeMsecDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			cachingChunkSizeMsec_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCachingChunkSizeMsec => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CacheFileFormat
	{
		get
		{
			return cacheFileFormat_ ?? CacheFileFormatDefaultValue;
		}
		set
		{
			cacheFileFormat_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCacheFileFormat => cacheFileFormat_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowPackagerCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowPackagerCalculatorOptions(FlowPackagerCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		flowPackagerOptions_ = ((other.flowPackagerOptions_ != null) ? other.flowPackagerOptions_.Clone() : null);
		cachingChunkSizeMsec_ = other.cachingChunkSizeMsec_;
		cacheFileFormat_ = other.cacheFileFormat_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowPackagerCalculatorOptions Clone()
	{
		return new FlowPackagerCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCachingChunkSizeMsec()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCacheFileFormat()
	{
		cacheFileFormat_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowPackagerCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowPackagerCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FlowPackagerOptions, other.FlowPackagerOptions))
		{
			return false;
		}
		if (CachingChunkSizeMsec != other.CachingChunkSizeMsec)
		{
			return false;
		}
		if (CacheFileFormat != other.CacheFileFormat)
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
		if (flowPackagerOptions_ != null)
		{
			num ^= FlowPackagerOptions.GetHashCode();
		}
		if (HasCachingChunkSizeMsec)
		{
			num ^= CachingChunkSizeMsec.GetHashCode();
		}
		if (HasCacheFileFormat)
		{
			num ^= CacheFileFormat.GetHashCode();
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
		if (flowPackagerOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)FlowPackagerOptions);
		}
		if (HasCachingChunkSizeMsec)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(CachingChunkSizeMsec);
		}
		if (HasCacheFileFormat)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteString(CacheFileFormat);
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
		if (flowPackagerOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FlowPackagerOptions);
		}
		if (HasCachingChunkSizeMsec)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CachingChunkSizeMsec);
		}
		if (HasCacheFileFormat)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CacheFileFormat);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowPackagerCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.flowPackagerOptions_ != null)
		{
			if (flowPackagerOptions_ == null)
			{
				FlowPackagerOptions = new FlowPackagerOptions();
			}
			FlowPackagerOptions.MergeFrom(other.FlowPackagerOptions);
		}
		if (other.HasCachingChunkSizeMsec)
		{
			CachingChunkSizeMsec = other.CachingChunkSizeMsec;
		}
		if (other.HasCacheFileFormat)
		{
			CacheFileFormat = other.CacheFileFormat;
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
				if (flowPackagerOptions_ == null)
				{
					FlowPackagerOptions = new FlowPackagerOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)FlowPackagerOptions);
				break;
			case 16u:
				CachingChunkSizeMsec = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 26u:
				CacheFileFormat = ((ParseContext)(ref input)).ReadString();
				break;
			}
		}
	}
}
