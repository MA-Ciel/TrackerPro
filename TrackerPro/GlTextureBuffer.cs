using System;

namespace TrackerPro;

public class GlTextureBuffer : MpResourceHandle
{
	public delegate void DeletionCallback(uint name, IntPtr glSyncToken);

	private class SharedPtr : SharedPtrHandle
	{
		public SharedPtr(IntPtr ptr, bool isOwner = true)
			: base(ptr, isOwner)
		{
		}

		protected override void DeleteMpPtr()
		{
			UnsafeNativeMethods.mp_SharedGlTextureBuffer__delete(base.ptr);
		}

		public override IntPtr Get()
		{
			return SafeNativeMethods.mp_SharedGlTextureBuffer__get(base.mpPtr);
		}

		public override void Reset()
		{
			UnsafeNativeMethods.mp_SharedGlTextureBuffer__reset(base.mpPtr);
		}
	}

	private SharedPtrHandle _sharedPtrHandle;

	public IntPtr sharedPtr
	{
		get
		{
			if (_sharedPtrHandle != null)
			{
				return _sharedPtrHandle.mpPtr;
			}
			return IntPtr.Zero;
		}
	}

	public GlTextureBuffer(IntPtr ptr, bool isOwner = true)
		: base(isOwner)
	{
		_sharedPtrHandle = new SharedPtr(ptr, isOwner);
		base.ptr = _sharedPtrHandle.Get();
	}

	public GlTextureBuffer(uint target, uint name, int width, int height, GpuBufferFormat format, DeletionCallback callback, GlContext glContext)
	{
		UnsafeNativeMethods.mp_SharedGlTextureBuffer__ui_ui_i_i_ui_PF_PSgc(target, name, width, height, format, callback, glContext?.sharedPtr ?? IntPtr.Zero, out var sharedGlTextureBuffer).Assert();
		_sharedPtrHandle = new SharedPtr(sharedGlTextureBuffer);
		base.ptr = _sharedPtrHandle.Get();
	}

	public GlTextureBuffer(uint name, int width, int height, GpuBufferFormat format, DeletionCallback callback, GlContext glContext = null)
		: this(Gl.GL_TEXTURE_2D, name, width, height, format, callback, glContext)
	{
	}

	protected override void DisposeManaged()
	{
		if (_sharedPtrHandle != null)
		{
			_sharedPtrHandle.Dispose();
			_sharedPtrHandle = null;
		}
		base.DisposeManaged();
	}

	protected override void DeleteMpPtr()
	{
	}

	public uint Name()
	{
		return SafeNativeMethods.mp_GlTextureBuffer__name(base.mpPtr);
	}

	public uint Target()
	{
		return SafeNativeMethods.mp_GlTextureBuffer__target(base.mpPtr);
	}

	public int Width()
	{
		return SafeNativeMethods.mp_GlTextureBuffer__width(base.mpPtr);
	}

	public int Height()
	{
		return SafeNativeMethods.mp_GlTextureBuffer__height(base.mpPtr);
	}

	public GpuBufferFormat Format()
	{
		return SafeNativeMethods.mp_GlTextureBuffer__format(base.mpPtr);
	}

	public void WaitUntilComplete()
	{
		UnsafeNativeMethods.mp_GlTextureBuffer__WaitUntilComplete(base.mpPtr).Assert();
	}

	public void WaitOnGpu()
	{
		UnsafeNativeMethods.mp_GlTextureBuffer__WaitOnGpu(base.mpPtr).Assert();
	}

	public void Reuse()
	{
		UnsafeNativeMethods.mp_GlTextureBuffer__Reuse(base.mpPtr).Assert();
	}

	public void Updated(GlSyncPoint prodToken)
	{
		UnsafeNativeMethods.mp_GlTextureBuffer__Updated__Pgst(base.mpPtr, prodToken.sharedPtr).Assert();
	}

	public void DidRead(GlSyncPoint consToken)
	{
		UnsafeNativeMethods.mp_GlTextureBuffer__DidRead__Pgst(base.mpPtr, consToken.sharedPtr).Assert();
	}

	public void WaitForConsumers()
	{
		UnsafeNativeMethods.mp_GlTextureBuffer__WaitForConsumers(base.mpPtr).Assert();
	}

	public void WaitForConsumersOnGpu()
	{
		UnsafeNativeMethods.mp_GlTextureBuffer__WaitForConsumersOnGpu(base.mpPtr).Assert();
	}

	public GlContext GetProducerContext()
	{
		return new GlContext(SafeNativeMethods.mp_GlTextureBuffer__GetProducerContext(base.mpPtr), isOwner: false);
	}
}
