using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class TensorsToSegmentationCalculatorOptions : IMessage<TensorsToSegmentationCalculatorOptions>, IMessage, IEquatable<TensorsToSegmentationCalculatorOptions>, IDeepCloneable<TensorsToSegmentationCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum Activation
		{
			[OriginalName("NONE")]
			None,
			[OriginalName("SIGMOID")]
			Sigmoid,
			[OriginalName("SOFTMAX")]
			Softmax
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, TensorsToSegmentationCalculatorOptions> Ext = new Extension<CalculatorOptions, TensorsToSegmentationCalculatorOptions>(374311106, FieldCodec.ForMessage<TensorsToSegmentationCalculatorOptions>(2994488850u, Parser));
	}

	private static readonly MessageParser<TensorsToSegmentationCalculatorOptions> _parser = new MessageParser<TensorsToSegmentationCalculatorOptions>((Func<TensorsToSegmentationCalculatorOptions>)(() => new TensorsToSegmentationCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int GpuOriginFieldNumber = 1;

	private static readonly GpuOrigin.Types.Mode GpuOriginDefaultValue = TrackerPro.GpuOrigin.Types.Mode.Default;

	private GpuOrigin.Types.Mode gpuOrigin_;

	public const int ActivationFieldNumber = 2;

	private static readonly Types.Activation ActivationDefaultValue = Types.Activation.None;

	private Types.Activation activation_;

	public const int OutputLayerIndexFieldNumber = 3;

	private static readonly int OutputLayerIndexDefaultValue = 1;

	private int outputLayerIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TensorsToSegmentationCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => TensorsToSegmentationCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GpuOrigin.Types.Mode GpuOrigin
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return gpuOrigin_;
			}
			return GpuOriginDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			gpuOrigin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasGpuOrigin => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Activation Activation
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return activation_;
			}
			return ActivationDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			activation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasActivation => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OutputLayerIndex
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return outputLayerIndex_;
			}
			return OutputLayerIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			outputLayerIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputLayerIndex => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToSegmentationCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToSegmentationCalculatorOptions(TensorsToSegmentationCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		gpuOrigin_ = other.gpuOrigin_;
		activation_ = other.activation_;
		outputLayerIndex_ = other.outputLayerIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TensorsToSegmentationCalculatorOptions Clone()
	{
		return new TensorsToSegmentationCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearGpuOrigin()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearActivation()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputLayerIndex()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TensorsToSegmentationCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TensorsToSegmentationCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GpuOrigin != other.GpuOrigin)
		{
			return false;
		}
		if (Activation != other.Activation)
		{
			return false;
		}
		if (OutputLayerIndex != other.OutputLayerIndex)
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
		if (HasGpuOrigin)
		{
			num ^= GpuOrigin.GetHashCode();
		}
		if (HasActivation)
		{
			num ^= Activation.GetHashCode();
		}
		if (HasOutputLayerIndex)
		{
			num ^= OutputLayerIndex.GetHashCode();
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
		if (HasGpuOrigin)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)8);
			((WriteContext)(ref output)).WriteEnum((int)GpuOrigin);
		}
		if (HasActivation)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)16);
			((WriteContext)(ref output)).WriteEnum((int)Activation);
		}
		if (HasOutputLayerIndex)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)24);
			((WriteContext)(ref output)).WriteInt32(OutputLayerIndex);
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
		if (HasGpuOrigin)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GpuOrigin);
		}
		if (HasActivation)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Activation);
		}
		if (HasOutputLayerIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutputLayerIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TensorsToSegmentationCalculatorOptions other)
	{
		if (other != null)
		{
			if (other.HasGpuOrigin)
			{
				GpuOrigin = other.GpuOrigin;
			}
			if (other.HasActivation)
			{
				Activation = other.Activation;
			}
			if (other.HasOutputLayerIndex)
			{
				OutputLayerIndex = other.OutputLayerIndex;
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
				GpuOrigin = (GpuOrigin.Types.Mode)((ParseContext)(ref input)).ReadEnum();
				break;
			case 16u:
				Activation = (Types.Activation)((ParseContext)(ref input)).ReadEnum();
				break;
			case 24u:
				OutputLayerIndex = ((ParseContext)(ref input)).ReadInt32();
				break;
			}
		}
	}
}
