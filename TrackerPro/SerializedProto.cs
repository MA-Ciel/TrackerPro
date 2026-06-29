using System;
using System.Runtime.InteropServices;
using Google.Protobuf;

namespace TrackerPro;

internal readonly struct SerializedProto
{
	private readonly IntPtr _str;

	private readonly int _length;

	public void Dispose()
	{
		UnsafeNativeMethods.delete_array__PKc(_str);
	}

	public T Deserialize<T>(MessageParser<T> parser) where T : IMessage<T>
	{
		byte[] array = new byte[_length];
		Marshal.Copy(_str, array, 0, array.Length);
		return parser.ParseFrom(array);
	}
}
