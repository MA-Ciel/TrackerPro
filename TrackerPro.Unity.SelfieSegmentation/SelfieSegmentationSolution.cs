using System;
using System.Collections;
using UnityEngine;

namespace TrackerPro.Unity.SelfieSegmentation;

public class SelfieSegmentationSolution : ImageSourceSolution<SelfieSegmentationGraph>
{
	[SerializeField]
	public MaskAnnotationController _segmentationMaskAnnotationController;

	protected override void OnStartRun()
	{
		if (!runningMode.IsSynchronous())
		{
			graphRunner.OnSegmentationMaskOutput += OnSegmentationMaskOutput;
		}
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		Solution.SetupAnnotationController(_segmentationMaskAnnotationController, imageSource);
		_segmentationMaskAnnotationController.InitScreen(imageSource.textureWidth, imageSource.textureHeight);
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		ImageFrame segmentationMask = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out segmentationMask);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out segmentationMask, allowBlock: false)));
		}
		_segmentationMaskAnnotationController.DrawNow(segmentationMask);
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnPoseUpdateEvent.Invoke((Solution)this);
		}
	}

	private void OnSegmentationMaskOutput(object stream, OutputEventArgs<ImageFrame> eventArgs)
	{
		_segmentationMaskAnnotationController.DrawLater(eventArgs.value);
	}
}
