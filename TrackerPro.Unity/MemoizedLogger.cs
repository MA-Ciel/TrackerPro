using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public class MemoizedLogger : IExtendedLogger, ILogger, ILogHandler
{
	public readonly struct LogStruct
	{
		public readonly Logger.LogLevel logLevel;

		public readonly string tag;

		public readonly object message;

		public readonly DateTime utcTime;

		public LogStruct(Logger.LogLevel logLevel, string tag, object message)
		{
			this.logLevel = logLevel;
			this.tag = tag;
			this.message = message;
			utcTime = DateTime.UtcNow;
		}

		public LogStruct(LogType logType, string tag, object message)
			: this(GetLogLevelFromLogType(logType), tag, message)
		{
		}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


		private static Logger.LogLevel GetLogLevelFromLogType(LogType logType)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected I4, but got Unknown
			switch ((int)logType)
			{
			case 0:
			case 4:
				return Logger.LogLevel.Error;
			case 2:
				return Logger.LogLevel.Warn;
			default:
				return Logger.LogLevel.Info;
			}
		}
	}

	public delegate void LogOutputEventHandler(LogStruct logStruct);

	private int _historySize;

	private Queue<LogStruct> _histories;

	private readonly ILogger _logger = Debug.unityLogger;

	public int historySize
	{
		get
		{
			return _historySize;
		}
		set
		{
			_historySize = value;
			while (_historySize < histories.Count)
			{
				histories.Dequeue();
			}
		}
	}

	public Queue<LogStruct> histories
	{
		get
		{
			if (_histories == null)
			{
				_histories = new Queue<LogStruct>(_historySize);
			}
			return _histories;
		}
	}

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

	public event LogOutputEventHandler OnLogOutput;

	public MemoizedLogger(int historySize = 0)
	{
		this.historySize = historySize;
	}

	public bool IsLogTypeAllowed(LogType logType)
	{
		return true;
	}

	public void Log(object message)
	{
		_logger.Log(message);
		RecordInfoLog(null, message);
	}

	public void Log(string tag, object message)
	{
		_logger.Log(tag, message);
		RecordInfoLog(tag, message);
	}

	public void Log(string tag, object message, Object context)
	{
		_logger.Log(tag, message, context);
		RecordInfoLog(tag, message);
	}

	public void Log(LogType logType, object message)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		_logger.Log(logType, message);
		RecordLog(logType, null, message);
	}

	public void Log(LogType logType, object message, Object context)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_logger.Log(logType, message, context);
		RecordLog(logType, null, message);
	}

	public void Log(LogType logType, string tag, object message)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		_logger.Log(logType, tag, message);
		RecordLog(logType, tag, message);
	}

	public void Log(LogType logType, string tag, object message, Object context)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		_logger.Log(logType, tag, message, context);
		RecordLog(logType, tag, message);
	}

	public void Log(Logger.LogLevel logLevel, string tag, object message, Object context)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		_logger.Log(logLevel.GetLogType(), tag, message, context);
		RecordLog(new LogStruct(logLevel, tag, message));
	}

	public void Log(Logger.LogLevel logLevel, string tag, object message)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		_logger.Log(logLevel.GetLogType(), tag, message);
		RecordLog(new LogStruct(logLevel, tag, message));
	}

	public void Log(Logger.LogLevel logLevel, object message, Object context)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		_logger.Log(logLevel.GetLogType(), message, context);
		RecordLog(new LogStruct(logLevel, null, message));
	}

	public void Log(Logger.LogLevel logLevel, object message)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		_logger.Log(logLevel.GetLogType(), message);
		RecordLog(new LogStruct(logLevel, null, message));
	}

	public void LogWarning(string tag, object message)
	{
		_logger.LogWarning(tag, message);
		RecordWarnLog(tag, message);
	}

	public void LogWarning(string tag, object message, Object context)
	{
		_logger.LogWarning(tag, message, context);
		RecordWarnLog(tag, message);
	}

	public void LogError(string tag, object message)
	{
		_logger.LogError(tag, message);
		RecordErrorLog(tag, message);
	}

	public void LogError(string tag, object message, Object context)
	{
		_logger.LogError(tag, message, context);
		RecordErrorLog(tag, message);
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

	public void LogException(Exception exception)
	{
		_logger.LogException(exception);
		RecordErrorLog(null, exception);
	}

	public void LogException(Exception exception, Object context)
	{
		((ILogHandler)_logger).LogException(exception, context);
		RecordErrorLog(null, exception);
	}

	public void RecordLog(LogStruct log)
	{
		lock (((ICollection)histories).SyncRoot)
		{
			while (histories.Count > 0 && _historySize <= histories.Count)
			{
				histories.Dequeue();
			}
			histories.Enqueue(log);
			this.OnLogOutput?.Invoke(log);
		}
	}

	private void RecordLog(LogType logType, string tag, object message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RecordLog(new LogStruct(logType, tag, message));
	}

	private void RecordInfoLog(string tag, object message)
	{
		RecordLog(new LogStruct(Logger.LogLevel.Info, tag, message));
	}

	private void RecordWarnLog(string tag, object message)
	{
		RecordLog(new LogStruct(Logger.LogLevel.Warn, tag, message));
	}

	private void RecordErrorLog(string tag, object message)
	{
		RecordLog(new LogStruct(Logger.LogLevel.Error, tag, message));
	}
}
