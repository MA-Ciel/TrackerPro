using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace TrackerPro;

public sealed class MotionAnalysisCalculatorOptions : IMessage<MotionAnalysisCalculatorOptions>, IMessage, IEquatable<MotionAnalysisCalculatorOptions>, IDeepCloneable<MotionAnalysisCalculatorOptions>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum SelectionAnalysis
		{
			[OriginalName("ANALYSIS_RECOMPUTE")]
			AnalysisRecompute = 1,
			[OriginalName("NO_ANALYSIS_USE_SELECTION")]
			NoAnalysisUseSelection,
			[OriginalName("ANALYSIS_FROM_FEATURES")]
			AnalysisFromFeatures,
			[OriginalName("ANALYSIS_WITH_SEED")]
			AnalysisWithSeed
		}

		public enum MetaAnalysis
		{
			[OriginalName("META_ANALYSIS_USE_META")]
			UseMeta = 1,
			[OriginalName("META_ANALYSIS_HYBRID")]
			Hybrid
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Extensions
	{
		public static readonly Extension<CalculatorOptions, MotionAnalysisCalculatorOptions> Ext = new Extension<CalculatorOptions, MotionAnalysisCalculatorOptions>(270698255, FieldCodec.ForMessage<MotionAnalysisCalculatorOptions>(2165586042u, Parser));
	}

	private static readonly MessageParser<MotionAnalysisCalculatorOptions> _parser = new MessageParser<MotionAnalysisCalculatorOptions>((Func<MotionAnalysisCalculatorOptions>)(() => new MotionAnalysisCalculatorOptions()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int AnalysisOptionsFieldNumber = 1;

	private MotionAnalysisOptions analysisOptions_;

	public const int SelectionAnalysisFieldNumber = 4;

	private static readonly Types.SelectionAnalysis SelectionAnalysisDefaultValue = Types.SelectionAnalysis.AnalysisWithSeed;

	private Types.SelectionAnalysis selectionAnalysis_;

	public const int HybridSelectionCameraFieldNumber = 5;

	private static readonly bool HybridSelectionCameraDefaultValue = false;

	private bool hybridSelectionCamera_;

	public const int MetaAnalysisFieldNumber = 8;

	private static readonly Types.MetaAnalysis MetaAnalysisDefaultValue = Types.MetaAnalysis.UseMeta;

	private Types.MetaAnalysis metaAnalysis_;

	public const int MetaModelsPerFrameFieldNumber = 6;

	private static readonly int MetaModelsPerFrameDefaultValue = 1;

	private int metaModelsPerFrame_;

	public const int MetaOutlierDomainRatioFieldNumber = 9;

	private static readonly float MetaOutlierDomainRatioDefaultValue = 0.0015f;

	private float metaOutlierDomainRatio_;

	public const int BypassModeFieldNumber = 7;

	private static readonly bool BypassModeDefaultValue = false;

	private bool bypassMode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotionAnalysisCalculatorOptions> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => MotionAnalysisCalculatorReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionAnalysisOptions AnalysisOptions
	{
		get
		{
			return analysisOptions_;
		}
		set
		{
			analysisOptions_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.SelectionAnalysis SelectionAnalysis
	{
		get
		{
			if (((uint)_hasBits0 & (true ? 1u : 0u)) != 0)
			{
				return selectionAnalysis_;
			}
			return SelectionAnalysisDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			selectionAnalysis_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSelectionAnalysis => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HybridSelectionCamera
	{
		get
		{
			if (((uint)_hasBits0 & 2u) != 0)
			{
				return hybridSelectionCamera_;
			}
			return HybridSelectionCameraDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			hybridSelectionCamera_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasHybridSelectionCamera => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.MetaAnalysis MetaAnalysis
	{
		get
		{
			if (((uint)_hasBits0 & 0x10u) != 0)
			{
				return metaAnalysis_;
			}
			return MetaAnalysisDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			metaAnalysis_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMetaAnalysis => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MetaModelsPerFrame
	{
		get
		{
			if (((uint)_hasBits0 & 4u) != 0)
			{
				return metaModelsPerFrame_;
			}
			return MetaModelsPerFrameDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			metaModelsPerFrame_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMetaModelsPerFrame => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MetaOutlierDomainRatio
	{
		get
		{
			if (((uint)_hasBits0 & 0x20u) != 0)
			{
				return metaOutlierDomainRatio_;
			}
			return MetaOutlierDomainRatioDefaultValue;
		}
		set
		{
			_hasBits0 |= 32;
			metaOutlierDomainRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMetaOutlierDomainRatio => (_hasBits0 & 0x20) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BypassMode
	{
		get
		{
			if (((uint)_hasBits0 & 8u) != 0)
			{
				return bypassMode_;
			}
			return BypassModeDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			bypassMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBypassMode => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionAnalysisCalculatorOptions()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionAnalysisCalculatorOptions(MotionAnalysisCalculatorOptions other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		analysisOptions_ = ((other.analysisOptions_ != null) ? other.analysisOptions_.Clone() : null);
		selectionAnalysis_ = other.selectionAnalysis_;
		hybridSelectionCamera_ = other.hybridSelectionCamera_;
		metaAnalysis_ = other.metaAnalysis_;
		metaModelsPerFrame_ = other.metaModelsPerFrame_;
		metaOutlierDomainRatio_ = other.metaOutlierDomainRatio_;
		bypassMode_ = other.bypassMode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotionAnalysisCalculatorOptions Clone()
	{
		return new MotionAnalysisCalculatorOptions(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSelectionAnalysis()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHybridSelectionCamera()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMetaAnalysis()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMetaModelsPerFrame()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMetaOutlierDomainRatio()
	{
		_hasBits0 &= -33;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBypassMode()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotionAnalysisCalculatorOptions);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotionAnalysisCalculatorOptions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(AnalysisOptions, other.AnalysisOptions))
		{
			return false;
		}
		if (SelectionAnalysis != other.SelectionAnalysis)
		{
			return false;
		}
		if (HybridSelectionCamera != other.HybridSelectionCamera)
		{
			return false;
		}
		if (MetaAnalysis != other.MetaAnalysis)
		{
			return false;
		}
		if (MetaModelsPerFrame != other.MetaModelsPerFrame)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MetaOutlierDomainRatio, other.MetaOutlierDomainRatio))
		{
			return false;
		}
		if (BypassMode != other.BypassMode)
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
		if (analysisOptions_ != null)
		{
			num ^= AnalysisOptions.GetHashCode();
		}
		if (HasSelectionAnalysis)
		{
			num ^= SelectionAnalysis.GetHashCode();
		}
		if (HasHybridSelectionCamera)
		{
			num ^= HybridSelectionCamera.GetHashCode();
		}
		if (HasMetaAnalysis)
		{
			num ^= MetaAnalysis.GetHashCode();
		}
		if (HasMetaModelsPerFrame)
		{
			num ^= MetaModelsPerFrame.GetHashCode();
		}
		if (HasMetaOutlierDomainRatio)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MetaOutlierDomainRatio);
		}
		if (HasBypassMode)
		{
			num ^= BypassMode.GetHashCode();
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
		if (analysisOptions_ != null)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)10);
			((WriteContext)(ref output)).WriteMessage((IMessage)(object)AnalysisOptions);
		}
		if (HasSelectionAnalysis)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)32);
			((WriteContext)(ref output)).WriteEnum((int)SelectionAnalysis);
		}
		if (HasHybridSelectionCamera)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)40);
			((WriteContext)(ref output)).WriteBool(HybridSelectionCamera);
		}
		if (HasMetaModelsPerFrame)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)48);
			((WriteContext)(ref output)).WriteInt32(MetaModelsPerFrame);
		}
		if (HasBypassMode)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)56);
			((WriteContext)(ref output)).WriteBool(BypassMode);
		}
		if (HasMetaAnalysis)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)64);
			((WriteContext)(ref output)).WriteEnum((int)MetaAnalysis);
		}
		if (HasMetaOutlierDomainRatio)
		{
			((WriteContext)(ref output)).WriteRawTag((byte)77);
			((WriteContext)(ref output)).WriteFloat(MetaOutlierDomainRatio);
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
		if (analysisOptions_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AnalysisOptions);
		}
		if (HasSelectionAnalysis)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SelectionAnalysis);
		}
		if (HasHybridSelectionCamera)
		{
			num += 2;
		}
		if (HasMetaAnalysis)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MetaAnalysis);
		}
		if (HasMetaModelsPerFrame)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MetaModelsPerFrame);
		}
		if (HasMetaOutlierDomainRatio)
		{
			num += 5;
		}
		if (HasBypassMode)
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
	public void MergeFrom(MotionAnalysisCalculatorOptions other)
	{
		if (other == null)
		{
			return;
		}
		if (other.analysisOptions_ != null)
		{
			if (analysisOptions_ == null)
			{
				AnalysisOptions = new MotionAnalysisOptions();
			}
			AnalysisOptions.MergeFrom(other.AnalysisOptions);
		}
		if (other.HasSelectionAnalysis)
		{
			SelectionAnalysis = other.SelectionAnalysis;
		}
		if (other.HasHybridSelectionCamera)
		{
			HybridSelectionCamera = other.HybridSelectionCamera;
		}
		if (other.HasMetaAnalysis)
		{
			MetaAnalysis = other.MetaAnalysis;
		}
		if (other.HasMetaModelsPerFrame)
		{
			MetaModelsPerFrame = other.MetaModelsPerFrame;
		}
		if (other.HasMetaOutlierDomainRatio)
		{
			MetaOutlierDomainRatio = other.MetaOutlierDomainRatio;
		}
		if (other.HasBypassMode)
		{
			BypassMode = other.BypassMode;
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
				if (analysisOptions_ == null)
				{
					AnalysisOptions = new MotionAnalysisOptions();
				}
				((ParseContext)(ref input)).ReadMessage((IMessage)(object)AnalysisOptions);
				break;
			case 32u:
				SelectionAnalysis = (Types.SelectionAnalysis)((ParseContext)(ref input)).ReadEnum();
				break;
			case 40u:
				HybridSelectionCamera = ((ParseContext)(ref input)).ReadBool();
				break;
			case 48u:
				MetaModelsPerFrame = ((ParseContext)(ref input)).ReadInt32();
				break;
			case 56u:
				BypassMode = ((ParseContext)(ref input)).ReadBool();
				break;
			case 64u:
				MetaAnalysis = (Types.MetaAnalysis)((ParseContext)(ref input)).ReadEnum();
				break;
			case 77u:
				MetaOutlierDomainRatio = ((ParseContext)(ref input)).ReadFloat();
				break;
			}
		}
	}
}
