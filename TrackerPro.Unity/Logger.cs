using System;
using System.Diagnostics;
using UnityEngine;

namespace TrackerPro.Unity;

public static class Logger
{
	public enum LogLevel
	{
		Fatal,
		Error,
		Warn,
		Info,
		Verbose,
		Debug
	}

	private class LoggerWrapper : IExtendedLogger, ILogger, ILogHandler
	{
		private readonly ILogger _logger;

		public LogType filterLogType
		{
			get
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				return _logger.filterLogType;
			}
			set
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				_logger.filterLogType = value;
			}
		}

		public bool logEnabled
		{
			get
			{
				return _logger.logEnabled;
			}
			set
			{
				_logger.logEnabled = value;
			}
		}

		public ILogHandler logHandler
		{
			get
			{
				return _logger.logHandler;
			}
			set
			{
				_logger.logHandler = value;
			}
		}

		public LoggerWrapper(ILogger logger)
		{
			_logger = logger;
		}

		public bool IsLogTypeAllowed(LogType logType)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _logger.IsLogTypeAllowed(logType);
		}

		public void Log(LogType logType, object message)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_logger.Log(logType, message);
		}

		public void Log(LogType logType, object message, Object context)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_logger.Log(logType, message, context);
		}

		public void Log(LogType logType, string tag, object message)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_logger.Log(logType, tag, message);
		}

		public void Log(LogType logType, string tag, object message, Object context)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_logger.Log(logType, tag, message, context);
		}

		public void Log(object message)
		{
			_logger.Log(message);
		}

		public void Log(string tag, object message)
		{
			_logger.Log(tag, message);
		}

		public void Log(string tag, object message, Object context)
		{
			_logger.Log(tag, message, context);
		}

		public void Log(LogLevel logLevel, string tag, object message, Object context)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_logger.Log(logLevel.GetLogType(), tag, message, context);
		}

		public void Log(LogLevel logLevel, string tag, object message)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_logger.Log(logLevel.GetLogType(), tag, message);
		}

		public void Log(LogLevel logLevel, object message, Object context)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_logger.Log(logLevel.GetLogType(), message, context);
		}

		public void Log(LogLevel logLevel, object message)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_logger.Log(logLevel.GetLogType(), message);
		}

		public void LogWarning(string tag, object message)
		{
			_logger.LogWarning(tag, message);
		}

		public void LogWarning(string tag, object message, Object context)
		{
			_logger.LogWarning(tag, message, context);
		}

		public void LogError(string tag, object message)
		{
			_logger.LogError(tag, message);
		}

		public void LogError(string tag, object message, Object context)
		{
			_logger.LogError(tag, message, context);
		}

		public void LogException(Exception exception)
		{
			_logger.LogException(exception);
		}

		public void LogException(Exception exception, Object context)
		{
			((ILogHandler)_logger).LogException(exception, context);
		}

		public void LogFormat(LogType logType, string format, params object[] args)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_logger.LogFormat(logType, format, args);
		}

		public void LogFormat(LogType logType, Object context, string format, params object[] args)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((ILogHandler)_logger).LogFormat(logType, context, format, args);
		}
	}

	private static IExtendedLogger _InternalLogger;

	public static LogLevel MinLogLevel { get; set; } = LogLevel.Info;


	public static IExtendedLogger InternalLogger
	{
		get
		{
			if (_InternalLogger == null)
			{
				_InternalLogger = new LoggerWrapper(Debug.unityLogger);
			}
			return _InternalLogger;
		}
	}

	public static void SetLogger(IExtendedLogger newLogger)
	{
		_InternalLogger = newLogger;
	}

	public static void SetLogger(ILogger newLogger)
	{
		_InternalLogger = new LoggerWrapper(newLogger);
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogException(Exception exception, Object context)
	{
		if (MinLogLevel >= LogLevel.Error)
		{
			((ILogHandler)InternalLogger).LogException(exception, context);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogException(Exception exception)
	{
		if (MinLogLevel >= LogLevel.Error)
		{
			((ILogger)InternalLogger).LogException(exception);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogError(string tag, object message, Object context)
	{
		if (MinLogLevel >= LogLevel.Error)
		{
			((ILogger)InternalLogger).LogError(tag, message, context);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogError(string tag, object message)
	{
		if (MinLogLevel >= LogLevel.Error)
		{
			((ILogger)InternalLogger).LogError(tag, message);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogError(object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarning(string tag, object message, Object context)
	{
		if (MinLogLevel >= LogLevel.Info)
		{
			((ILogger)InternalLogger).LogWarning(tag, message, context);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarning(string tag, object message)
	{
		if (MinLogLevel >= LogLevel.Info)
		{
			((ILogger)InternalLogger).LogWarning(tag, message);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogWarning(object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(LogLevel logLevel, string tag, object message, Object context)
	{
		if (MinLogLevel >= logLevel)
		{
			InternalLogger.Log(logLevel, tag, message, context);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(LogLevel logLevel, string tag, object message)
	{
		if (MinLogLevel >= logLevel)
		{
			InternalLogger.Log(logLevel, tag, message);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(LogLevel logLevel, object message, Object context)
	{
		if (MinLogLevel >= logLevel)
		{
			InternalLogger.Log(logLevel, message, context);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(LogLevel logLevel, object message)
	{
		if (MinLogLevel >= logLevel)
		{
			InternalLogger.Log(logLevel, message);
		}
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(string tag, object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogInfo(string tag, object message, Object context)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogInfo(string tag, object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogInfo(object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogVerbose(string tag, object message, Object context)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogVerbose(string tag, object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogVerbose(object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogDebug(string tag, object message, Object context)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogDebug(string tag, object message)
	{
	}

	[Conditional("DEBUG")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void LogDebug(object message)
	{
	}
}
