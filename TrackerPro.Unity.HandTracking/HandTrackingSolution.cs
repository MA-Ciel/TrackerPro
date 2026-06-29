using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity.HandTracking;

public class HandTrackingSolution : ImageSourceSolution<HandTrackingGraph>
{
	[SerializeField]
	public DetectionListAnnotationController palmDetectionsAnnotationController;

	[SerializeField]
	public NormalizedRectListAnnotationController handRectsFromPalmDetectionsAnnotationController;

	[SerializeField]
	public MultiHandLandmarkListAnnotationController handLandmarksAnnotationController;

	[SerializeField]
	public NormalizedRectListAnnotationController handRectsFromLandmarksAnnotationController;

	public HandTrackingGraph.ModelComplexity modelComplexity
	{
		get
		{
			return graphRunner.modelComplexity;
		}
		set
		{
			graphRunner.modelComplexity = value;
		}
	}

	public int maxNumHands
	{
		get
		{
			return graphRunner.maxNumHands;
		}
		set
		{
			graphRunner.maxNumHands = value;
		}
	}

	public float minDetectionConfidence
	{
		get
		{
			return graphRunner.minDetectionConfidence;
		}
		set
		{
			graphRunner.minDetectionConfidence = value;
		}
	}

	public float minTrackingConfidence
	{
		get
		{
			return graphRunner.minTrackingConfidence;
		}
		set
		{
			graphRunner.minTrackingConfidence = value;
		}
	}

	protected override void OnStartRun()
	{
		if (!runningMode.IsSynchronous())
		{
			graphRunner.OnPalmDetectectionsOutput += OnPalmDetectionsOutput;
			graphRunner.OnHandRectsFromPalmDetectionsOutput += OnHandRectsFromPalmDetectionsOutput;
			graphRunner.OnHandLandmarksOutput += OnHandLandmarksOutput;
			graphRunner.OnHandRectsFromLandmarksOutput += OnHandRectsFromLandmarksOutput;
			graphRunner.OnHandednessOutput += OnHandednessOutput;
		}
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		Solution.SetupAnnotationController(palmDetectionsAnnotationController, imageSource, expectedToBeMirrored: true);
		Solution.SetupAnnotationController(handRectsFromPalmDetectionsAnnotationController, imageSource, expectedToBeMirrored: true);
		Solution.SetupAnnotationController(handLandmarksAnnotationController, imageSource, expectedToBeMirrored: true);
		Solution.SetupAnnotationController(handRectsFromLandmarksAnnotationController, imageSource, expectedToBeMirrored: true);
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		List<Detection> palmDetections = null;
		List<NormalizedRect> handRectsFromPalmDetections = null;
		List<NormalizedLandmarkList> handLandmarks = null;
		List<LandmarkList> handWorldLandmarks = null;
		List<NormalizedRect> handRectsFromLandmarks = null;
		List<ClassificationList> handedness = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out palmDetections, out handRectsFromPalmDetections, out handLandmarks, out handWorldLandmarks, out handRectsFromLandmarks, out handedness);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out palmDetections, out handRectsFromPalmDetections, out handLandmarks, out handWorldLandmarks, out handRectsFromLandmarks, out handedness, allowBlock: false)));
		}
		Debug.Log((object)"Tracking Output");
		palmDetectionsAnnotationController.DrawNow(palmDetections);
		handRectsFromPalmDetectionsAnnotationController.DrawNow(handRectsFromPalmDetections);
		handLandmarksAnnotationController.DrawNow(handLandmarks, handedness);
		handRectsFromLandmarksAnnotationController.DrawNow(handRectsFromLandmarks);
	}

	private void OnPalmDetectionsOutput(object stream, OutputEventArgs<List<Detection>> eventArgs)
	{
		palmDetectionsAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnHandRectsFromPalmDetectionsOutput(object stream, OutputEventArgs<List<NormalizedRect>> eventArgs)
	{
		handRectsFromPalmDetectionsAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnHandLandmarksOutput(object stream, OutputEventArgs<List<NormalizedLandmarkList>> eventArgs)
	{
		handLandmarksAnnotationController.DrawLater(eventArgs.value);
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnPoseUpdateEvent.Invoke((Solution)this);
		}
	}

	private void OnHandRectsFromLandmarksOutput(object stream, OutputEventArgs<List<NormalizedRect>> eventArgs)
	{
		handRectsFromLandmarksAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnHandednessOutput(object stream, OutputEventArgs<List<ClassificationList>> eventArgs)
	{
		handLandmarksAnnotationController.DrawLater(eventArgs.value);
	}
}
