using System;
using System.Collections.Generic;
using TrackerPro.Unity.CoordinateSystem;

namespace TrackerPro.Unity.SelfieSegmentation;

public class SelfieSegmentationGraph : GraphRunner
{
	private const string _InputStreamName = "input_video";

	private const string _SegmentationMaskStreamName = "segmentation_mask";

	private OutputStream<ImageFramePacket, ImageFrame> _segmentationMaskStream;

	public event EventHandler<OutputEventArgs<ImageFrame>> OnSegmentationMaskOutput
	{
		add
		{
			_segmentationMaskStream.AddListener(value);
		}
		remove
		{
			_segmentationMaskStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_segmentationMaskStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_segmentationMaskStream?.Close();
		_segmentationMaskStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out ImageFrame segmentationMask, bool allowBlock = true)
	{
		return TryGetNext(_segmentationMaskStream, out segmentationMask, allowBlock, GetCurrentTimestampMicrosec());
	}

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult> { WaitForAsset("selfie_segmentation.bytes") };
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_segmentationMaskStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "segmentation_mask", config.AddPacketPresenceCalculator("segmentation_mask"), base.timeoutMicrosec);
		}
		else
		{
			_segmentationMaskStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "segmentation_mask", observeTimestampBounds: true, base.timeoutMicrosec);
		}
		return base.calculatorGraph.Initialize(config);
	}

	private PacketMap BuildSidePacket(ImageSource imageSource)
	{
		PacketMap packetMap = new PacketMap();
		SetImageTransformationOptions(packetMap, imageSource);
		bool flag = ImageCoordinate.IsInverted(imageSource.rotation);
		RotationAngle rotationAngle = imageSource.rotation;
		bool flag2 = !flag && imageSource.isHorizontallyFlipped;
		bool flag3 = (!base.runningMode.IsSynchronous() && imageSource.isVerticallyFlipped) ^ (flag && imageSource.isHorizontallyFlipped);
		if ((flag2 && flag3) || rotationAngle == RotationAngle.Rotation180)
		{
			rotationAngle = rotationAngle.Add(RotationAngle.Rotation180);
			flag2 = !flag2;
			flag3 = !flag3;
		}
		packetMap.Emplace("output_rotation", new IntPacket((int)rotationAngle));
		packetMap.Emplace("output_horizontally_flipped", new BoolPacket(flag2));
		packetMap.Emplace("output_vertically_flipped", new BoolPacket(flag3));
		return packetMap;
	}
}
