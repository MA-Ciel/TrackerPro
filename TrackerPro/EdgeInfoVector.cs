using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace TrackerPro;

internal readonly struct EdgeInfoVector
{
	private readonly struct EdgeInfoTmp
	{
		private readonly int _upstream;

		private readonly NodeRef _parentNode;

		private readonly IntPtr _name;

		[MarshalAs(UnmanagedType.U1)]
		private readonly bool _backEdge;

		public EdgeInfo Copy()
		{
			string name = Marshal.PtrToStringAnsi(_name);
			return new EdgeInfo(_upstream, _parentNode, name, _backEdge);
		}
	}

	private readonly IntPtr _data;

	private readonly int _size;

	public void Dispose()
	{
		UnsafeNativeMethods.mp_api_EdgeInfoArray__delete(_data, _size);
	}

	public unsafe List<EdgeInfo> Copy()
	{
		List<EdgeInfo> list = new List<EdgeInfo>(_size);
		EdgeInfoTmp* ptr = (EdgeInfoTmp*)(void*)_data;
		for (int i = 0; i < _size; i++)
		{
			list.Add(Marshal.PtrToStructure<EdgeInfoTmp>((IntPtr)(ptr++)).Copy());
		}
		return list;
	}
}
