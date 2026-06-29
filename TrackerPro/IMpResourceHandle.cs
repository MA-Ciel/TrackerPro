using System;

namespace TrackerPro;

public interface IMpResourceHandle : IDisposable
{
	IntPtr mpPtr { get; }

	void ReleaseMpResource();

	void TransferOwnership();

	bool OwnsResource();
}
