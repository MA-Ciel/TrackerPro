using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Google.Protobuf;

namespace TrackerPro;

internal readonly struct SerializedProtoVector
{
	private readonly IntPtr _data;

	private readonly int _size;

	public void Dispose()
	{
		UnsafeNativeMethods.mp_api_SerializedProtoArray__delete(_data, _size);
	}

	public unsafe List<T> Deserialize<T>(MessageParser<T> parser) where T : IMessage<T>
	{
		List<T> list = new List<T>(_size);
		SerializedProto* ptr = (SerializedProto*)(void*)_data;
		for (int i = 0; i < _size; i++)
		{
			list.Add(Marshal.PtrToStructure<SerializedProto>((IntPtr)(ptr++)).Deserialize<T>(parser));
		}
		return list;
	}
}
