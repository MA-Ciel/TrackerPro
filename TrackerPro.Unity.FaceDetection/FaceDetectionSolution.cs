using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity.FaceDetection;

public class FaceDetectionSolution : ImageSourceSolution<FaceDetectionGraph>
{
	[SerializeField]
	public DetectionListAnnotationController faceDetectionsAnnotationController;

	public FaceDetectionGraph.ModelType modelType
	{
		get
		{
			return graphRunner.modelType;
		}
		set
		{
			graphRunner.modelType = value;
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

	protected override void OnStartRun()
	{
		if (!runningMode.IsSynchronous())
		{
			graphRunner.OnFaceDetectionsOutput += OnFaceDetectionsOutput;
		}
		Solution.SetupAnnotationController(faceDetectionsAnnotationController, ImageSourceProvider.ImageSource);
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override IEnumerator WaitForNextValue()
	{
		List<Detection> faceDetections = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out faceDetections);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out faceDetections, allowBlock: false)));
		}
		faceDetectionsAnnotationController.DrawNow(faceDetections);
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].OnPoseUpdateEvent.Invoke((Solution)this);
		}
	}

	private void OnFaceDetectionsOutput(object stream, OutputEventArgs<List<Detection>> eventArgs)
	{
		faceDetectionsAnnotationController.DrawLater(eventArgs.value);
	}
}
