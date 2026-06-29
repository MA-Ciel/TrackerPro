using System;
using System.Collections;
using UnityEngine;

namespace TrackerPro.Unity;

public class TrackerProVideoSolution : ImageSourceSolution<TrackerProVideoGraph>
{
	private Texture2D _outputTexture;

	protected override void SetupScreen(ImageSource imageSource)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		screen.Resize(imageSource.textureWidth, imageSource.textureHeight);
		screen.Rotate(imageSource.rotation.Reverse());
		if (graphRunner.configType == GraphRunner.ConfigType.OpenGLES)
		{
			if (!textureFramePool.TryGetTextureFrame(out TextureFrame outFrame))
			{
				throw new InternalException("Failed to get the output texture");
			}
			outFrame.RemoveAllReleaseListeners();
			graphRunner.SetupOutputPacket(outFrame);
			screen.texture = (Texture)(object)Texture2D.CreateExternalTexture(outFrame.width, outFrame.height, outFrame.format, false, false, outFrame.GetNativeTexturePtr());
		}
		else
		{
			_outputTexture = new Texture2D(imageSource.textureWidth, imageSource.textureHeight, (TextureFormat)4, false);
			screen.texture = (Texture)(object)_outputTexture;
		}
	}

	protected override void OnStartRun()
	{
	}

	protected override void AddTextureFrameToInputStream(TextureFrame textureFrame)
	{
		graphRunner.AddTextureFrameToInputStream(textureFrame);
	}

	protected override void RenderCurrentFrame(TextureFrame textureFrame)
	{
	}

	protected override IEnumerator WaitForNextValue()
	{
		if (graphRunner.configType == GraphRunner.ConfigType.OpenGLES)
		{
			yield break;
		}
		ImageFrame outputVideo = null;
		if (runningMode == RunningMode.Sync)
		{
			graphRunner.TryGetNext(out outputVideo);
		}
		else if (runningMode == RunningMode.NonBlockingSync)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => graphRunner.TryGetNext(out outputVideo, allowBlock: false)));
		}
		DrawNow(outputVideo);
	}

	private void DrawNow(ImageFrame imageFrame)
	{
		if (imageFrame != null)
		{
			_outputTexture.LoadRawTextureData(imageFrame.MutablePixelData(), imageFrame.PixelDataSize());
			_outputTexture.Apply();
		}
	}
}
