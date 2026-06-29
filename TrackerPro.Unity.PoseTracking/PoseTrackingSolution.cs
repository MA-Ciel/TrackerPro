using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity.PoseTracking;

public class PoseTrackingSolution : ImageSourceSolution<PoseTrackingGraph>
{
	public static PoseTrackingSolution Instance;

	[SerializeField]
	private RectTransform _worldAnnotationArea;

	[SerializeField]
	private DetectionAnnotationController _poseDetectionAnnotationController;

	[SerializeField]
	private MaskAnnotationController _segmentationMaskAnnotationController;

	public PoseLandmarkListAnnotationController poseLandmarksAnnotationController;

	public PoseWorldLandmarkListAnnotationController poseWorldLandmarksAnnotationController;

	public MultiHandLandmarkListAnnotationController multiHandLandmarkListAnnotationController;

	public NormalizedRectAnnotationController roiFromLandmarksAnnotationController;

	public PoseTrackingGraph.ModelComplexity modelComplexity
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

	private void Awake()
	{
		Instance = this;
	}

	protected override void SetupScreen(ImageSource imageSource)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		base.SetupScreen(imageSource);
		((Transform)_worldAnnotationArea).localEulerAngles = imageSource.rotation.Reverse().GetEulerAngles();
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
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		Solution.SetupAnnotationController(_poseDetectionAnnotationController, imageSource);
		Solution.SetupAnnotationController(poseLandmarksAnnotationController, imageSource);
		Solution.SetupAnnotationController(poseWorldLandmarksAnnotationController, imageSource);
		Solution.SetupAnnotationController(_segmentationMaskAnnotationController, imageSource);
		Solution.SetupAnnotationController(multiHandLandmarkListAnnotationController, imageSource);
		_segmentationMaskAnnotationController.InitScreen(imageSource.textureWidth, imageSource.textureHeight);
		Solution.SetupAnnotationController(roiFromLandmarksAnnotationController, imageSource);
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		Detection poseDetection = null;
		NormalizedLandmarkList poseLandmarks = null;
		List<NormalizedLandmarkList> handLandmarks = null;
		LandmarkList poseWorldLandmarks = null;
		ImageFrame segmentationMask = null;
		NormalizedRect roiFromLandmarks = null;
		List<ClassificationList> handedness = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out poseDetection, out poseLandmarks, out poseWorldLandmarks, out segmentationMask, out roiFromLandmarks);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out poseDetection, out poseLandmarks, out poseWorldLandmarks, out segmentationMask, out roiFromLandmarks, allowBlock: false)));
		}
		_poseDetectionAnnotationController.DrawNow(poseDetection);
		poseLandmarksAnnotationController.DrawNow(poseLandmarks);
		multiHandLandmarkListAnnotationController.DrawNow(handLandmarks, handedness);
		poseWorldLandmarksAnnotationController.DrawNow(poseWorldLandmarks);
		_segmentationMaskAnnotationController.DrawNow(segmentationMask);
		roiFromLandmarksAnnotationController.DrawNow(roiFromLandmarks);
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnPoseUpdateEvent.Invoke((Solution)this);
		}
	}

	private void OnPoseDetectionOutput(object stream, OutputEventArgs<Detection> eventArgs)
	{
		_poseDetectionAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnPoseLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
		poseLandmarksAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnPoseWorldLandmarksOutput(object stream, OutputEventArgs<LandmarkList> eventArgs)
	{
		poseWorldLandmarksAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnSegmentationMaskOutput(object stream, OutputEventArgs<ImageFrame> eventArgs)
	{
		_segmentationMaskAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnRoiFromLandmarksOutput(object stream, OutputEventArgs<NormalizedRect> eventArgs)
	{
		roiFromLandmarksAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnHandLandmarksOutput(object stream, OutputEventArgs<List<NormalizedLandmarkList>> eventArgs)
	{
		multiHandLandmarkListAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnHandednessOutput(object stream, OutputEventArgs<List<ClassificationList>> eventArgs)
	{
		multiHandLandmarkListAnnotationController.DrawLater(eventArgs.value);
	}
}
