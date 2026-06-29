using UnityEngine;

namespace TrackerPro.Unity;

public interface IExtendedLogger : ILogger, ILogHandler
{
	void Log(Logger.LogLevel logLevel, string tag, object message, Object context);

	void Log(Logger.LogLevel logLevel, string tag, object message);

	void Log(Logger.LogLevel logLevel, object message, Object context);

	void Log(Logger.LogLevel logLevel, object message);
}
