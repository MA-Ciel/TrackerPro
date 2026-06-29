using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RenderData : IMessage<RenderData>, IMessage, IEquatable<RenderData>, IDeepCloneable<RenderData>, IBufferMessage
{
	private static readonly MessageParser<RenderData> _parser = new MessageParser<RenderData>((Func<RenderData>)(() => new RenderData()));

	private UnknownFieldSet _unknownFields;

	public const int RenderAnnotationsFieldNumber = 1;

	private static readonly FieldCodec<RenderAnnotation> _repeated_renderAnnotations_codec = FieldCodec.ForMessage<RenderAnnotation>(10u, RenderAnnotation.Parser);

	private readonly RepeatedField<RenderAnnotation> renderAnnotations_ = new RepeatedField<RenderAnnotation>();

	public const int SceneClassFieldNumber = 2;

	private static readonly string SceneClassDefaultValue = "";

	private string sceneClass_;

	public const int SceneViewportFieldNumber = 3;

	private RenderViewport sceneViewport_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RenderData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RenderDataReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RenderAnnotation> RenderAnnotations => renderAnnotations_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SceneClass
	{
		get
		{
			return sceneClass_ ?? SceneClassDefaultValue;
		}
		set
		{
			sceneClass_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSceneClass => sceneClass_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderViewport SceneViewport
	{
		get
		{
			return sceneViewport_;
		}
		set
		{
			sceneViewport_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderData(RenderData other)
		: this()
	{
		renderAnnotations_ = other.renderAnnotations_.Clone();
		sceneClass_ = other.sceneClass_;
		sceneViewport_ = ((other.sceneViewport_ != null) ? other.sceneViewport_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenderData Clone()
	{
		return new RenderData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSceneClass()
	{
		sceneClass_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RenderData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RenderData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!renderAnnotations_.Equals(other.renderAnnotations_))
		{
			return false;
		}
		if (SceneClass != other.SceneClass)
		{
			return false;
		}
		if (!object.Equals(SceneViewport, other.SceneViewport))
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
		num ^= ((object)renderAnnotations_).GetHashCode();
		if (HasSceneClass)
		{
			num ^= SceneClass.GetHashCode();
		}
		if (sceneViewport_ != null)
		{
			num ^= SceneViewport.GetHashCode();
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
		renderAnnotations_.WriteTo(ref output, _repeated_renderAnnotations_codec);
		if (HasSceneClass)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)18);
			((WriteContext)(ref output)).WriteString(SceneClass);
		}
		if (sceneViewport_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)26);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)SceneViewport);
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
		num += renderAnnotations_.CalculateSize(_repeated_renderAnnotations_codec);
		if (HasSceneClass)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneClass);
		}
		if (sceneViewport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SceneViewport);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RenderData other)
	{
		if (other == null)
		{
			return;
		}
		renderAnnotations_.Add((IEnumerable<RenderAnnotation>)other.renderAnnotations_);
		if (other.HasSceneClass)
		{
			SceneClass = other.SceneClass;
		}
		if (other.sceneViewport_ != null)
		{
			if (sceneViewport_ == null)
			{
				SceneViewport = new RenderViewport();
			}
			SceneViewport.MergeFrom(other.SceneViewport);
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
				renderAnnotations_.AddEntriesFrom(ref input, _repeated_renderAnnotations_codec);
				break;
			case 18u:
				SceneClass = ((ParseContext)(ref input)).ReadString();
				break;
			case 26u:
				if (sceneViewport_ == null)
				{
					SceneViewport = new RenderViewport();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)SceneViewport);
				break;
			}
		}
	}
}
