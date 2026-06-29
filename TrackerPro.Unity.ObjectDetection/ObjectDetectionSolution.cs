using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity.ObjectDetection;

public class ObjectDetectionSolution : ImageSourceSolution<ObjectDetectionGraph>
{
	[SerializeField]
	public DetectionListAnnotationController _outputDetectionsAnnotationController;

	protected override void OnStartRun()
	{
		if (!runningMode.IsSynchronous())
		{
			graphRunner.OnOutputDetectionsOutput += OnOutputDetectionsOutput;
		}
		Solution.SetupAnnotationController(_outputDetectionsAnnotationController, ImageSourceProvider.ImageSource);
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		List<Detection> outputDetections = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out outputDetections);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out outputDetections, allowBlock: false)));
		}
		_outputDetectionsAnnotationController.DrawNow(outputDetections);
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnPoseUpdateEvent.Invoke((Solution)this);
		}
	}

	private void OnOutputDetectionsOutput(object stream, OutputEventArgs<List<Detection>> eventArgs)
	{
		_outputDetectionsAnnotationController.DrawLater(eventArgs.value);
	}
}
