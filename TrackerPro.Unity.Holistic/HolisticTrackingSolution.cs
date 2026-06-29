using System;
using System.Collections;
using UnityEngine;

namespace TrackerPro.Unity.Holistic;

public class HolisticTrackingSolution : ImageSourceSolution<HolisticTrackingGraph>
{
	[SerializeField]
	public RectTransform _worldAnnotationArea;

	[SerializeField]
	public DetectionAnnotationController _poseDetectionAnnotationController;

	[SerializeField]
	public HolisticLandmarkListAnnotationController _holisticAnnotationController;

	[SerializeField]
	public PoseWorldLandmarkListAnnotationController _poseWorldLandmarksAnnotationController;

	[SerializeField]
	public MaskAnnotationController _segmentationMaskAnnotationController;

	[SerializeField]
	public NormalizedRectAnnotationController _poseRoiAnnotationController;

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
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		base.SetupScreen(imageSource);
		((Transform)_worldAnnotationArea).localEulerAngles = imageSource.rotation.Reverse().GetEulerAngles();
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
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		Solution.SetupAnnotationController(_poseDetectionAnnotationController, imageSource);
		Solution.SetupAnnotationController(_holisticAnnotationController, imageSource);
		Solution.SetupAnnotationController(_poseWorldLandmarksAnnotationController, imageSource);
		Solution.SetupAnnotationController(_segmentationMaskAnnotationController, imageSource);
		_segmentationMaskAnnotationController.InitScreen(imageSource.textureWidth, imageSource.textureHeight);
		Solution.SetupAnnotationController(_poseRoiAnnotationController, imageSource);
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		Detection poseDetection = null;
		NormalizedLandmarkList faceLandmarks = null;
		NormalizedLandmarkList poseLandmarks = null;
		NormalizedLandmarkList leftHandLandmarks = null;
		NormalizedLandmarkList rightHandLandmarks = null;
		LandmarkList poseWorldLandmarks = null;
		ImageFrame segmentationMask = null;
		NormalizedRect poseRoi = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out poseDetection, out poseLandmarks, out faceLandmarks, out leftHandLandmarks, out rightHandLandmarks, out poseWorldLandmarks, out segmentationMask, out poseRoi);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out poseDetection, out poseLandmarks, out faceLandmarks, out leftHandLandmarks, out rightHandLandmarks, out poseWorldLandmarks, out segmentationMask, out poseRoi, allowBlock: false)));
		}
		_poseDetectionAnnotationController.DrawNow(poseDetection);
		_holisticAnnotationController.DrawNow(faceLandmarks, poseLandmarks, leftHandLandmarks, rightHandLandmarks);
		_poseWorldLandmarksAnnotationController.DrawNow(poseWorldLandmarks);
		_segmentationMaskAnnotationController.DrawNow(segmentationMask);
		_poseRoiAnnotationController.DrawNow(poseRoi);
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

	private void OnFaceLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
		_holisticAnnotationController.DrawFaceLandmarkListLater(eventArgs.value);
	}

	private void OnPoseLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
		_holisticAnnotationController.DrawPoseLandmarkListLater(eventArgs.value);
	}

	private void OnLeftHandLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
		_holisticAnnotationController.DrawLeftHandLandmarkListLater(eventArgs.value);
	}

	private void OnRightHandLandmarksOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
		_holisticAnnotationController.DrawRightHandLandmarkListLater(eventArgs.value);
	}

	private void OnPoseWorldLandmarksOutput(object stream, OutputEventArgs<LandmarkList> eventArgs)
	{
		_poseWorldLandmarksAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnSegmentationMaskOutput(object stream, OutputEventArgs<ImageFrame> eventArgs)
	{
		_segmentationMaskAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnPoseRoiOutput(object stream, OutputEventArgs<NormalizedRect> eventArgs)
	{
		_poseRoiAnnotationController.DrawLater(eventArgs.value);
	}
}
