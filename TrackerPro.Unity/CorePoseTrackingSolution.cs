using System;
using System.Collections;
using System.Collections.Generic;
using TrackerPro.Unity.PoseTracking;
using UnityEngine;

namespace TrackerPro.Unity;

public class CorePoseTrackingSolution : ImageSourceSolution<PoseTrackingGraph>
{
	public Detection poseDetection;

	[HideInInspector]
	public NormalizedLandmarkList poseLandmarks;

	[HideInInspector]
	public List<NormalizedLandmarkList> handLandmarks;

	[HideInInspector]
	public List<LandmarkList> handWorldLandmarks;

	[HideInInspector]
	public LandmarkList poseWorldLandmarks;

	[HideInInspector]
	public ImageFrame segmentationMask;

	[HideInInspector]
	public NormalizedRect roiFromLandmarks;

	[HideInInspector]
	public List<ClassificationList> handedness;

	protected override void SetupScreen(ImageSource imageSource)
	{
		base.SetupScreen(imageSource);
	}

	protected override void OnStartRun()
	{
		if (!runningMode.IsSynchronous())
		{
			graphRunner.OnPoseDetectionOutput += OnPoseDetectionOutput;
			graphRunner.OnPoseLandmarksOutput += OnPoseLandmarksOutput;
			graphRunner.OnPoseWorldLandmarksOutput += OnPoseWorldLandmarksOutput;
			graphRunner.OnSegmentationMaskOutput += OnSegmentationMaskOutput;
			graphRunner.OnRoiFromLandmarksOutput += OnRoiFromLandmarksOutput;
		}
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out poseDetection, out poseLandmarks, out poseWorldLandmarks, out segmentationMask, out roiFromLandmarks);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out poseDetection, out poseLandmarks, out poseWorldLandmarks, out segmentationMask, out roiFromLandmarks, allowBlock: false)));
		}
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnPoseUpdateEvent.Invoke((Solution)this);
		}
	}

	private void OnPoseDetectionOutput(object stream, OutputEventArgs<Detection> eventArgs)
	{
	}

	private void OnPoseLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
	}

	private void OnPoseWorldLandmarksOutput(object stream, OutputEventArgs<LandmarkList> eventArgs)
	{
	}

	private void OnSegmentationMaskOutput(object stream, OutputEventArgs<ImageFrame> eventArgs)
	{
	}

	private void OnRoiFromLandmarksOutput(object stream, OutputEventArgs<NormalizedRect> eventArgs)
	{
	}

	private void OnHandLandmarksOutput(object stream, OutputEventArgs<List<NormalizedLandmarkList>> eventArgs)
	{
	}

	private void OnHandednessOutput(object stream, OutputEventArgs<List<ClassificationList>> eventArgs)
	{
	}
}
