using System;
using System.Collections;
using TrackerPro.Unity.Holistic;
using UnityEngine;

namespace TrackerPro.Unity;

public class CoreHolisticTrackingSolution : ImageSourceSolution<HolisticTrackingGraph>
{
	[HideInInspector]
	public Detection poseDetection;

	[HideInInspector]
	public NormalizedLandmarkList faceLandmarks;

	[HideInInspector]
	public NormalizedLandmarkList poseLandmarks;

	[HideInInspector]
	public NormalizedLandmarkList leftHandLandmarks;

	[HideInInspector]
	public NormalizedLandmarkList rightHandLandmarks;

	[HideInInspector]
	public LandmarkList poseWorldLandmarks;

	[HideInInspector]
	public ImageFrame segmentationMask;

	[HideInInspector]
	public NormalizedRect poseRoi;

	public HolisticTrackingGraph.ModelComplexity modelComplexity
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

	public bool smoothLandmarks
	{
		get
		{
			return graphRunner.smoothLandmarks;
		}
		set
		{
			graphRunner.smoothLandmarks = value;
		}
	}

	public bool refineFaceLandmarks
	{
		get
		{
			return graphRunner.refineFaceLandmarks;
		}
		set
		{
			graphRunner.refineFaceLandmarks = value;
		}
	}

	public bool enableSegmentation
	{
		get
		{
			return graphRunner.enableSegmentation;
		}
		set
		{
			graphRunner.enableSegmentation = value;
		}
	}

	public bool smoothSegmentation
	{
		get
		{
			return graphRunner.smoothSegmentation;
		}
		set
		{
			graphRunner.smoothSegmentation = value;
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

	protected override void SetupScreen(ImageSource imageSource)
	{
		base.SetupScreen(imageSource);
	}

	protected override void OnStartRun()
	{
		if (!runningMode.IsSynchronous())
		{
			graphRunner.OnPoseDetectionOutput += OnPoseDetectionOutput;
			graphRunner.OnFaceLandmarksOutput += OnFaceLandmarksOutput;
			graphRunner.OnPoseLandmarksOutput += OnPoseLandmarksOutput;
			graphRunner.OnLeftHandLandmarksOutput += OnLeftHandLandmarksOutput;
			graphRunner.OnRightHandLandmarksOutput += OnRightHandLandmarksOutput;
			graphRunner.OnPoseWorldLandmarksOutput += OnPoseWorldLandmarksOutput;
			graphRunner.OnSegmentationMaskOutput += OnSegmentationMaskOutput;
			graphRunner.OnPoseRoiOutput += OnPoseRoiOutput;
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
			graphRunner.TryGetNext(out poseDetection, out poseLandmarks, out faceLandmarks, out leftHandLandmarks, out rightHandLandmarks, out poseWorldLandmarks, out segmentationMask, out poseRoi);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out poseDetection, out poseLandmarks, out faceLandmarks, out leftHandLandmarks, out rightHandLandmarks, out poseWorldLandmarks, out segmentationMask, out poseRoi, allowBlock: false)));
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

	private void OnFaceLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
	}

	private void OnPoseLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
	}

	private void OnLeftHandLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
	}

	private void OnRightHandLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
	}

	private void OnPoseWorldLandmarksOutput(object stream, OutputEventArgs<LandmarkList> eventArgs)
	{
	}

	private void OnSegmentationMaskOutput(object stream, OutputEventArgs<ImageFrame> eventArgs)
	{
	}

	private void OnPoseRoiOutput(object stream, OutputEventArgs<NormalizedRect> eventArgs)
	{
	}
}
