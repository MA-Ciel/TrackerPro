using System;
using System.Collections.Generic;

namespace TrackerPro.Unity.ObjectDetection;

public class ObjectDetectionGraph : GraphRunner
{
	private const string _InputStreamName = "input_video";

	private const string _OutputDetectionsStreamName = "output_detections";

	private OutputStream<DetectionVectorPacket, List<Detection>> _outputDetectionsStream;

	public event EventHandler<OutputEventArgs<List<Detection>>> OnOutputDetectionsOutput
	{
		add
		{
			_outputDetectionsStream.AddListener(value);
		}
		remove
		{
			_outputDetectionsStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_outputDetectionsStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_outputDetectionsStream?.Close();
		_outputDetectionsStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out List<Detection> outputDetections, bool allowBlock = true)
	{
		return TryGetNext(_outputDetectionsStream, out outputDetections, allowBlock, GetCurrentTimestampMicrosec());
	}

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult>
		{
			WaitForAsset("ssdlite_object_detection_labelmap.txt"),
			WaitForAsset("ssdlite_object_detection.bytes")
		};
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_outputDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "output_detections", config.AddPacketPresenceCalculator("output_detections"), base.timeoutMicrosec);
		}
		else
		{
			_outputDetectionsStream = new OutputStream<DetectionVectorPacket, List<Detection>>(base.calculatorGraph, "output_detections", observeTimestampBounds: true, base.timeoutMicrosec);
		}
		return base.calculatorGraph.Initialize(config);
	}

	private PacketMap BuildSidePacket(ImageSource imageSource)
	{
		PacketMap packetMap = new PacketMap();
		SetImageTransformationOptions(packetMap, imageSource);
		return packetMap;
	}
}
