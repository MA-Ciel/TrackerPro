using System;
using System.Threading;

namespace TrackerPro;

public abstract class DisposableObject : IDisposable
{
	private volatile int _disposeSignaled;

	public bool isDisposed { get; protected set; }

	protected bool isOwner { get; private set; }

	protected DisposableObject()
		: this(isOwner: true)
	{
	}

	protected DisposableObject(bool isOwner)
	{
		isDisposed = false;
		this.isOwner = isOwner;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (Interlocked.Exchange(ref _disposeSignaled, 1) == 0)
		{
			isDisposed = true;
			if (disposing)
			{
				DisposeManaged();
			}
			DisposeUnmanaged();
		}
	}

	~DisposableObject()
	{
		Dispose(disposing: false);
	}

	protected virtual void DisposeManaged()
	{
	}

	protected virtual void DisposeUnmanaged()
	{
	}

	public void TransferOwnership()
	{
		isOwner = false;
	}

	public void ThrowIfDisposed()
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}
}
