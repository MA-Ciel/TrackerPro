using System;
using UnityEngine;
using UnityEngine.UI;

namespace TrackerPro.Unity;

public class LogLine : MonoBehaviour
{
	[SerializeField]
	private Text _utcTimeArea;

	[SerializeField]
	private Text _tagArea;

	[SerializeField]
	private Text _messageArea;

	public void SetLog(MemoizedLogger.LogStruct logStruct)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_utcTimeArea.text = FormatUtcTime(logStruct.utcTime);
		_tagArea.text = FormatTag(logStruct.tag);
		_messageArea.text = FormatMessage(logStruct.message);
		((Graphic)_messageArea).color = GetMessageColor(logStruct.logLevel);
	}

	private string FormatUtcTime(DateTime utcTime)
	{
		return utcTime.ToString("MMM dd hh:mm:ss.fff");
	}

	private string FormatTag(string tag)
	{
		if (tag != null && tag.Length != 0)
		{
			return tag + ":";
		}
		return null;
	}

	private string FormatMessage(object message)
	{
		if (message != null)
		{
			return message.ToString();
		}
		return "Null";
	}

	private Color GetMessageColor(Logger.LogLevel logLevel)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		switch (logLevel)
		{
		case Logger.LogLevel.Fatal:
		case Logger.LogLevel.Error:
			return Color.red;
		case Logger.LogLevel.Warn:
			return Color.yellow;
		case Logger.LogLevel.Info:
			return Color.green;
		case Logger.LogLevel.Debug:
			return Color.gray;
		default:
			return Color.white;
		}
	}
}
