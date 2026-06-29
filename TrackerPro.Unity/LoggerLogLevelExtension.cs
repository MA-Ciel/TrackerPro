using UnityEngine;

namespace TrackerPro.Unity;

public static class LoggerLogLevelExtension
{
	public static LogType GetLogType(this Logger.LogLevel logLevel)
	{
		switch (logLevel)
		{
		case Logger.LogLevel.Fatal:
		case Logger.LogLevel.Error:
			return (LogType)0;
		case Logger.LogLevel.Warn:
			return (LogType)2;
		default:
			return (LogType)3;
		}
	}
}
