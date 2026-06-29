using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class RefineLandmarksFromHeatmapCalculatorOptions : IMessage<RefineLandmarksFromHeatmapCalculatorOptions>, IMessage, IEquatable<RefineLandmarksFromHeatmapCalculatorOptions>, IDeepCloneable<RefineLandmarksFromHeatmapCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, RefineLandmarksFromHeatmapCalculatorOptions> Ext = new Extension<CalculatorOptions, RefineLandmarksFromHeatmapCalculatorOptions>(362281653, FieldCodec.ForMessage<RefineLandmarksFromHeatmapCalculatorOptions>(2898253226u, Parser));
	}

	private static readonly MessageParser<RefineLandmarksFromHeatmapCalculatorOptions> _parser = new MessageParser<RefineLandmarksFromHeatmapCalculatorOptions>((Func<RefineLandmarksFromHeatmapCalculatorOptions>)(() => new RefineLandmarksFromHeatmapCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int KernelSizeFieldNumber = 1;

	private static readonly int KernelSizeDefaultValue = 9;

	private int kernelSize_;

	public const int MinConfidenceToRefineFieldNumber = 2;

	private static readonly float MinConfidenceToRefineDefaultValue = 0.5f;

	private float minConfidenceToRefine_;

	public const int RefinePresenceFieldNumber = 3;

	private static readonly bool RefinePresenceDefaultValue = false;

	private bool refinePresence_;

	public const int RefineVisibilityFieldNumber = 4;

	private static readonly bool RefineVisibilityDefaultValue = false;

	private bool refineVisibility_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RefineLandmarksFromHeatmapCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => RefineLandmarksFromHeatmapCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KernelSize
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return kernelSize_;
			}
			return KernelSizeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			kernelSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKernelSize => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MinConfidenceToRefine
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return minConfidenceToRefine_;
			}
			return MinConfidenceToRefineDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			minConfidenceToRefine_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinConfidenceToRefine => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RefinePresence
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return refinePresence_;
			}
			return RefinePresenceDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			refinePresence_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRefinePresence => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RefineVisibility
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return refineVisibility_;
			}
			return RefineVisibilityDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			refineVisibility_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasRefineVisibility => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RefineLandmarksFromHeatmapCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RefineLandmarksFromHeatmapCalculatorOptions(RefineLandmarksFromHeatmapCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		kernelSize_ = other.kernelSize_;
		minConfidenceToRefine_ = other.minConfidenceToRefine_;
		refinePresence_ = other.refinePresence_;
		refineVisibility_ = other.refineVisibility_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RefineLandmarksFromHeatmapCalculatorOptions Clone()
	{
		return new RefineLandmarksFromHeatmapCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKernelSize()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinConfidenceToRefine()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRefinePresence()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearRefineVisibility()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RefineLandmarksFromHeatmapCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RefineLandmarksFromHeatmapCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (KernelSize != other.KernelSize)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MinConfidenceToRefine, other.MinConfidenceToRefine))
		{
			return false;
		}
		if (RefinePresence != other.RefinePresence)
		{
			return false;
		}
		if (RefineVisibility != other.RefineVisibility)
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
		if (HasKernelSize)
		{
			num ^= KernelSize.GetHashCode();
		}
		if (HasMinConfidenceToRefine)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MinConfidenceToRefine);
		}
		if (HasRefinePresence)
		{
			num ^= RefinePresence.GetHashCode();
		}
		if (HasRefineVisibility)
		{
			num ^= RefineVisibility.GetHashCode();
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
		if (HasKernelSize)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteInt32(KernelSize);
		}
		if (HasMinConfidenceToRefine)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)21);
			((WriteContext)(ref output)).WriteFloat(MinConfidenceToRefine);
		}
		if (HasRefinePresence)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteBool(RefinePresence);
		}
		if (HasRefineVisibility)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteBool(RefineVisibility);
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
		if (HasKernelSize)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KernelSize);
		}
		if (HasMinConfidenceToRefine)
		{
			num += 5;
		}
		if (HasRefinePresence)
		{
			num += 2;
		}
		if (HasRefineVisibility)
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
	public void MergeFrom(RefineLandmarksFromHeatmapCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasKernelSize)
			{
				KernelSize = other.KernelSize;
			}
			if (other.HasMinConfidenceToRefine)
			{
				MinConfidenceToRefine = other.MinConfidenceToRefine;
			}
			if (other.HasRefinePresence)
			{
				RefinePresence = other.RefinePresence;
			}
			if (other.HasRefineVisibility)
			{
				RefineVisibility = other.RefineVisibility;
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
				KernelSize = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 21u:
				MinConfidenceToRefine = ((ParseContext)(ref input)).ReadFloat();
				break;
			case 24u:
				RefinePresence = ((ParseContext)(ref input)).ReadBool();
				break;
			case 32u:
				RefineVisibility = ((ParseContext)(ref input)).ReadBool();
				break;
			}
		}
	}
}
