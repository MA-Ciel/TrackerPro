using System;
using System.Collections;
using UnityEngine;

namespace TrackerPro.Unity.HairSegmentation;

public class HairSegmentationSolution : ImageSourceSolution<HairSegmentationGraph>
{
	[SerializeField]
	public MaskAnnotationController _hairMaskAnnotationController;

	protected override void OnStartRun()
	{
		if (!runningMode.IsSynchronous())
		{
			graphRunner.OnHairMaskOutput += OnHairMaskOutput;
		}
		Solution.SetupAnnotationController(_hairMaskAnnotationController, ImageSourceProvider.ImageSource);
		_hairMaskAnnotationController.InitScreen(512, 512);
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		ImageFrame hairMask = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out hairMask);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out hairMask, allowBlock: false)));
		}
		_hairMaskAnnotationController.DrawNow(hairMask);
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnPoseUpdateEvent.Invoke((Solution)this);
		}
	}

	private void OnHairMaskOutput(object stream, OutputEventArgs<ImageFrame> eventArgs)
	{
		_hairMaskAnnotationController.DrawLater(eventArgs.value);
	}
}
