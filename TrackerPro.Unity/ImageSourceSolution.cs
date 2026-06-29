using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace TrackerPro.Unity;

public abstract class ImageSourceSolution<T> : Solution where T : GraphRunner
{
	[SerializeField]
	protected Screen screen;

	[SerializeField]
	protected T graphRunner;

	[SerializeField]
	protected TextureFramePool textureFramePool;

	public UnityEvent OnPoseUpdate;

	private Coroutine _coroutine;

	public RunningMode runningMode;

	public long timeoutMillisec
	{
		get
		{
			return graphRunner.timeoutMillisec;
		}
		set
		{
			graphRunner.timeoutMillisec = value;
		}
	}

	public override void Play()
	{
		if (_coroutine != null)
		{
			Stop();
		}
		base.Play();
		_coroutine = ((MonoBehaviour)this).StartCoroutine(Run());
	}

	public override void Pause()
	{
		base.Pause();
		ImageSourceProvider.ImageSource.Pause();
	}

	public override void Resume()
	{
		base.Resume();
		((MonoBehaviour)this).StartCoroutine(ImageSourceProvider.ImageSource.Resume());
	}

	public override void Stop()
	{
		base.Stop();
		((MonoBehaviour)this).StopCoroutine(_coroutine);
		ImageSourceProvider.ImageSource.Stop();
		graphRunner.Stop();
	}

	private IEnumerator Run()
	{
		WaitForResult graphInitRequest = graphRunner.WaitForInit(runningMode);
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		yield return imageSource.Play();
		if (!imageSource.isPrepared)
		{
			yield break;
		}
		Debug.Log((object)$"Texture width:{imageSource.isPrepared},{imageSource.textureWidth},{imageSource.resolution}");
		textureFramePool.ResizeTexture(imageSource.textureWidth, imageSource.textureHeight, (TextureFormat)4);
		SetupScreen(imageSource);
		yield return graphInitRequest;
		if (graphInitRequest.isError)
		{
			yield break;
		}
		OnStartRun();
		graphRunner.StartRun(imageSource);
		WaitWhile waitWhilePausing = new WaitWhile((Func<bool>)(() => isPaused));
		while (true)
		{
			if (isPaused)
			{
				yield return waitWhilePausing;
			}
			if (!textureFramePool.TryGetTextureFrame(out TextureFrame textureFrame))
			{
				yield return (object)new WaitForEndOfFrame();
				continue;
			}
			Solution.ReadFromImageSource(imageSource, textureFrame);
			AddTextureFrameToInputStream(textureFrame);
			UnityEvent onPoseUpdate = OnPoseUpdate;
			if (onPoseUpdate != null)
			{
				onPoseUpdate.Invoke();
			}
			yield return (object)new WaitForEndOfFrame();
			if (runningMode.IsSynchronous())
			{
				RenderCurrentFrame(textureFrame);
				yield return WaitForNextValue();
			}
			textureFrame = null;
		}
	}

	protected virtual void SetupScreen(ImageSource imageSource)
	{
		screen.Initialize(imageSource);
	}

	protected virtual void RenderCurrentFrame(TextureFrame textureFrame)
	{
		screen.ReadSync(textureFrame);
	}

	protected abstract void OnStartRun();

	protected abstract void AddTextureFrameToInputStream(TextureFrame textureFrame);

	protected abstract IEnumerator WaitForNextValue();
}
