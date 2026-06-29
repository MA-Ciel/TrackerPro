using System;
using System.Collections.Generic;

namespace TrackerPro;

internal readonly struct FloatVector
{
	private readonly IntPtr _data;

	private readonly int _size;

	public void Dispose()
	{
		UnsafeNativeMethods.delete_array__Pf(_data);
	}

	public unsafe List<float> Copy()
	{
		List<float> list = new List<float>(_size);
		float* ptr = (float*)(void*)_data;
		for (int i = 0; i < _size; i++)
		{
			list.Add(*(ptr++));
		}
		return list;
	}
}
