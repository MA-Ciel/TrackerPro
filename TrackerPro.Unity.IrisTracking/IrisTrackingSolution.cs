using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity.IrisTracking;

public class IrisTrackingSolution : ImageSourceSolution<IrisTrackingGraph>
{
	[SerializeField]
	public DetectionListAnnotationController _faceDetectionsAnnotationController;

	[SerializeField]
	public NormalizedRectAnnotationController _faceRectAnnotationController;

	[SerializeField]
	public FaceLandmarkListAnnotationController _faceLandmarksWithIrisAnnotationController;

	protected override void OnStartRun()
	{
		if (!runningMode.IsSynchronous())
		{
			graphRunner.OnFaceDetectionsOutput += OnFaceDetectionsOutput;
			graphRunner.OnFaceRectOutput += OnFaceRectOutput;
			graphRunner.OnFaceLandmarksWithIrisOutput += OnFaceLandmarksWithIrisOutput;
		}
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		Solution.SetupAnnotationController(_faceDetectionsAnnotationController, imageSource);
		Solution.SetupAnnotationController(_faceRectAnnotationController, imageSource);
		Solution.SetupAnnotationController(_faceLandmarksWithIrisAnnotationController, imageSource);
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		List<Detection> faceDetections = null;
		NormalizedRect faceRect = null;
		NormalizedLandmarkList faceLandmarksWithIris = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out faceDetections, out faceRect, out faceLandmarksWithIris);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out faceDetections, out faceRect, out faceLandmarksWithIris, allowBlock: false)));
		}
		_faceDetectionsAnnotationController.DrawNow(faceDetections);
		_faceRectAnnotationController.DrawNow(faceRect);
		_faceLandmarksWithIrisAnnotationController.DrawNow(faceLandmarksWithIris);
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnPoseUpdateEvent.Invoke((Solution)this);
		}
	}

	private void OnFaceDetectionsOutput(object stream, OutputEventArgs<List<Detection>> eventArgs)
	{
		_faceDetectionsAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnFaceRectOutput(object stream, OutputEventArgs<NormalizedRect> eventArgs)
	{
		_faceRectAnnotationController.DrawLater(eventArgs.value);
	}

	private void OnFaceLandmarksWithIrisOutput(object stream, OutputEventArgs<NormalizedLandmarkList> eventArgs)
	{
		_faceLandmarksWithIrisAnnotationController.DrawLater(eventArgs.value);
	}
}
