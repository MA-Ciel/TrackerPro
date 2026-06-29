using System;
using System.Collections;
using UnityEngine;

namespace TrackerPro.Unity;

public abstract class Solution : MonoBehaviour
{
	[HideInInspector]
	public TrackingEventHandler[] trackingEventHandlers;

	public Bootstrap bootstrap;

	public bool isPaused;

	protected virtual string TAG => ((object)this).GetType().Name;

	protected virtual IEnumerator Start()
	{
		trackingEventHandlers = Object.FindObjectsOfType<TrackingEventHandler>();
		TrackingEventHandler[] array = trackingEventHandlers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].InitializeEvent();
		}
		bootstrap = FindBootstrap();
		Debug.Log((object)$"bootstrap.isFinished:{bootstrap.isFinished},event count:{trackingEventHandlers.Length}");
		yield return (object)new WaitUntil((Func<bool>)(() => bootstrap.isFinished));
		Play();
	}

	public virtual void Play()
	{
		isPaused = false;
	}

	public virtual void Pause()
	{
		isPaused = true;
	}

	public virtual void Resume()
	{
		isPaused = false;
	}

	public virtual void Stop()
	{
		isPaused = true;
	}

	protected static void SetupAnnotationController<T>(AnnotationController<T> annotationController, ImageSource imageSource, bool expectedToBeMirrored = false) where T : HierarchicalAnnotation
	{
		annotationController.isMirrored = expectedToBeMirrored ^ imageSource.isHorizontallyFlipped ^ imageSource.isFrontFacing;
		annotationController.rotationAngle = imageSource.rotation.Reverse();
	}

	protected static void ReadFromImageSource(ImageSource imageSource, TextureFrame textureFrame)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		Texture currentTexture = imageSource.GetCurrentTexture();
		Type type = ((object)currentTexture).GetType();
		if (type == typeof(WebCamTexture))
		{
			textureFrame.ReadTextureFromOnCPU((WebCamTexture)currentTexture);
		}
		else if (type == typeof(Texture2D))
		{
			textureFrame.ReadTextureFromOnCPU((Texture2D)currentTexture);
		}
		else
		{
			textureFrame.ReadTextureFromOnCPU(currentTexture);
		}
	}

	protected Bootstrap FindBootstrap()
	{
		GameObject val = GameObject.Find("Bootstrap");
		if ((Object)(object)val != (Object)null)
		{
			return val.GetComponent<Bootstrap>();
		}
		Bootstrap component = ((Component)this).GetComponent<Bootstrap>();
		((Behaviour)component).enabled = true;
		DisableMenuButton();
		return component;
	}

	private void DisableMenuButton()
	{
		GameObject val = GameObject.Find("MenuButton");
		if ((Object)(object)val != (Object)null)
		{
			val.SetActive(false);
		}
	}
}
