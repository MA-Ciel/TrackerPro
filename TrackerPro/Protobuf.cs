using AOT;
using UnityEngine;

namespace TrackerPro;

public static class Protobuf
{
	public delegate void LogHandler(int level, string filename, int line, string message);

	public static readonly LogHandler DefaultLogHandler = LogProtobufMessage;

	public static void SetLogHandler(LogHandler logHandler)
	{
		UnsafeNativeMethods.google_protobuf__SetLogHandler__PF(logHandler).Assert();
	}

	public static void ResetLogHandler()
	{
		UnsafeNativeMethods.google_protobuf__ResetLogHandler().Assert();
	}

	[MonoPInvokeCallback(typeof(LogHandler))]
	private static void LogProtobufMessage(int level, string filename, int line, string message)
	{
		switch (level)
		{
		case 1:
			Debug.LogWarning((object)$"[libprotobuf WARNING {filename}:{line}] {message}");
			break;
		case 2:
			Debug.LogError((object)$"[libprotobuf ERROR {filename}:{line}] {message}");
			break;
		case 3:
			Debug.LogError((object)$"[libprotobuf FATAL {filename}:{line}] {message}");
			break;
		default:
			Debug.Log((object)$"[libprotobuf INFO {filename}:{line}] {message}");
			break;
		}
	}
}
