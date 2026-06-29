using System;

namespace TrackerPro;

public class GlCalculatorHelper : MpResourceHandle
{
	public delegate Status.StatusArgs NativeGlStatusFunction();

	public delegate void GlFunction();

	public uint framebuffer => SafeNativeMethods.mp_GlCalculatorHelper__framebuffer(base.mpPtr);

	public GlCalculatorHelper()
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__(out var glCalculatorHelper).Assert();
		base.ptr = glCalculatorHelper;
	}

	protected override void DeleteMpPtr()
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__delete(base.ptr);
	}

	public void InitializeForTest(GpuResources gpuResources)
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__InitializeForTest__Pgr(base.mpPtr, gpuResources.mpPtr).Assert();
		GC.KeepAlive(gpuResources);
		GC.KeepAlive(this);
	}

	public Status RunInGlContext(NativeGlStatusFunction nativeGlStatusFunction)
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__RunInGlContext__PF(base.mpPtr, nativeGlStatusFunction, out var status).Assert();
		GC.KeepAlive(this);
		return new Status(status);
	}

	public Status RunInGlContext(GlFunction glFunction)
	{
		GlFunction glFunction2 = glFunction;
		return RunInGlContext(delegate
		{
			try
			{
				glFunction2();
				return Status.StatusArgs.Ok();
			}
			catch (Exception ex)
			{
				return Status.StatusArgs.Internal(ex.ToString());
			}
		});
	}

	public GlTexture CreateSourceTexture(ImageFrame imageFrame)
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__CreateSourceTexture__Rif(base.mpPtr, imageFrame.mpPtr, out var glTexture).Assert();
		GC.KeepAlive(this);
		GC.KeepAlive(imageFrame);
		return new GlTexture(glTexture);
	}

	public GlTexture CreateSourceTexture(GpuBuffer gpuBuffer)
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__CreateSourceTexture__Rgb(base.mpPtr, gpuBuffer.mpPtr, out var glTexture).Assert();
		GC.KeepAlive(this);
		GC.KeepAlive(gpuBuffer);
		return new GlTexture(glTexture);
	}

	public GlTexture CreateDestinationTexture(int width, int height, GpuBufferFormat format)
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__CreateDestinationTexture__i_i_ui(base.mpPtr, width, height, format, out var glTexture).Assert();
		GC.KeepAlive(this);
		return new GlTexture(glTexture);
	}

	public GlTexture CreateDestinationTexture(GpuBuffer gpuBuffer)
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__CreateDestinationTexture__Rgb(base.mpPtr, gpuBuffer.mpPtr, out var glTexture).Assert();
		GC.KeepAlive(this);
		GC.KeepAlive(gpuBuffer);
		return new GlTexture(glTexture);
	}

	public void BindFramebuffer(GlTexture glTexture)
	{
		UnsafeNativeMethods.mp_GlCalculatorHelper__BindFrameBuffer__Rtexture(base.mpPtr, glTexture.mpPtr).Assert();
		GC.KeepAlive(glTexture);
		GC.KeepAlive(this);
	}

	public GlContext GetGlContext()
	{
		IntPtr intPtr = SafeNativeMethods.mp_GlCalculatorHelper__GetGlContext(base.mpPtr);
		GC.KeepAlive(this);
		return new GlContext(intPtr, isOwner: false);
	}

	public bool Initialized()
	{
		return SafeNativeMethods.mp_GlCalculatorHelper__Initialized(base.mpPtr);
	}
}
