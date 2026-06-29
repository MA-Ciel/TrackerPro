using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RenderViewport : IMessage<RenderViewport>, IMessage, IEquatable<RenderViewport>, IDeepCloneable<RenderViewport>, IBufferMessage
{
	private static readonly MessageParser<RenderViewport> _parser = new MessageParser<RenderViewport>((Func<RenderViewport>)(() => new RenderViewport()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IdFieldNumber = 1;

	private static readonly string IdDefaultValue = "";

	private string id_;

	public const int WidthPxFieldNumber = 2;

	private static readonly int WidthPxDefaultValue = 0;

	private int widthPx_;

	public const int HeightPxFieldNumber = 3;

	private static readonly int HeightPxDefaultValue = 0;

	private int heightPx_;

	public const int ComposeOnVideoFieldNumber = 4;

	private static readonly bool ComposeOnVideoDefaultValue = false;

	private bool composeOnVideo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RenderViewport> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RenderDataReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Id
	{
		get
		{
			return id_ ?? IdDefaultValue;
		}
		set
		{
			id_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasId => id_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WidthPx
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return widthPx_;
			}
			return WidthPxDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			widthPx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasWidthPx => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeightPx
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return heightPx_;
			}
			return HeightPxDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			heightPx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHeightPx => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ComposeOnVideo
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return composeOnVideo_;
			}
			return ComposeOnVideoDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			composeOnVideo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasComposeOnVideo => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderViewport()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderViewport(RenderViewport other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		id_ = other.id_;
		widthPx_ = other.widthPx_;
		heightPx_ = other.heightPx_;
		composeOnVideo_ = other.composeOnVideo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderViewport Clone()
	{
		return new RenderViewport(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearId()
	{
		id_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearWidthPx()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHeightPx()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearComposeOnVideo()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RenderViewport);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RenderViewport other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (WidthPx != other.WidthPx)
		{
			return false;
		}
		if (HeightPx != other.HeightPx)
		{
			return false;
		}
		if (ComposeOnVideo != other.ComposeOnVideo)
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
		if (HasId)
		{
			num ^= Id.GetHashCode();
		}
		if (HasWidthPx)
		{
			num ^= WidthPx.GetHashCode();
		}
		if (HasHeightPx)
		{
			num ^= HeightPx.GetHashCode();
		}
		if (HasComposeOnVideo)
		{
			num ^= ComposeOnVideo.GetHashCode();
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
		if (HasId)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteString(Id);
		}
		if (HasWidthPx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteInt32(WidthPx);
		}
		if (HasHeightPx)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(HeightPx);
		}
		if (HasComposeOnVideo)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(ComposeOnVideo);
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
		if (HasId)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Id);
		}
		if (HasWidthPx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WidthPx);
		}
		if (HasHeightPx)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeightPx);
		}
		if (HasComposeOnVideo)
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
	public void MergeFrom(RenderViewport other)
	{
		if (other != null)
		{
			if (other.HasId)
			{
				Id = other.Id;
			}
			if (other.HasWidthPx)
			{
				WidthPx = other.WidthPx;
			}
			if (other.HasHeightPx)
			{
				HeightPx = other.HeightPx;
			}
			if (other.HasComposeOnVideo)
			{
				ComposeOnVideo = other.ComposeOnVideo;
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
				Id = ((ParseContext)(ref input)).ReadString();
				break;
			case 16u:
				WidthPx = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 24u:
				HeightPx = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 32u:
				ComposeOnVideo = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
