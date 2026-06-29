using System;
using System.Collections.Generic;
using TrackerPro.Unity.CoordinateSystem;

namespace TrackerPro.Unity.HairSegmentation;

public class HairSegmentationGraph : GraphRunner
{
	private const string _InputStreamName = "input_video";

	private const string _HairMaskStreamName = "hair_mask";

	private OutputStream<ImageFramePacket, ImageFrame> _hairMaskStream;

	public event EventHandler<OutputEventArgs<ImageFrame>> OnHairMaskOutput
	{
		add
		{
			_hairMaskStream.AddListener(value);
		}
		remove
		{
			_hairMaskStream.RemoveListener(value);
		}
	}

	public override void StartRun(ImageSource imageSource)
	{
		if (base.runningMode.IsSynchronous())
		{
			_hairMaskStream.StartPolling().AssertOk();
		}
		StartRun(BuildSidePacket(imageSource));
	}

	public override void Stop()
	{
		_hairMaskStream?.Close();
		_hairMaskStream = null;
		base.Stop();
	}

	public void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		AddTextureFrameToInputStream("input_video", textureFrame);
	}

	public bool TryGetNext(out ImageFrame hairMask, bool allowBlock = true)
	{
		return TryGetNext(_hairMaskStream, out hairMask, allowBlock, GetCurrentTimestampMicrosec());
	}

	protected override IList<WaitForResult> RequestDependentAssets()
	{
		return new List<WaitForResult> { WaitForAsset("hair_segmentation.bytes") };
	}

	protected override Status ConfigureCalculatorGraph(CalculatorGraphConfig config)
	{
		if (base.runningMode == RunningMode.NonBlockingSync)
		{
			_hairMaskStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "hair_mask", config.AddPacketPresenceCalculator("hair_mask"), base.timeoutMicrosec);
		}
		else
		{
			_hairMaskStream = new OutputStream<ImageFramePacket, ImageFrame>(base.calculatorGraph, "hair_mask", observeTimestampBounds: true, base.timeoutMicrosec);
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
