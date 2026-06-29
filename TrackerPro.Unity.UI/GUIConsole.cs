using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TrackerPro.Unity.UI;

public class GUIConsole : MonoBehaviour
{
	[SerializeField]
	private GameObject _logLinePrefab;

	[SerializeField]
	private int _maxLines = 200;

	private const string _ContentPath = "Viewport/Content";

	private Transform _contentRoot;

	private MemoizedLogger _logger;

	private Queue<MemoizedLogger.LogStruct> _scheduledLogs;

	private int _lines;

	private ScrollRect scrollRect => ((Component)this).gameObject.GetComponent<ScrollRect>();

	private void Start()
	{
		_scheduledLogs = new Queue<MemoizedLogger.LogStruct>();
		InitializeView();
	}

	private void LateUpdate()
	{
		RenderScheduledLogs();
	}

	private void OnDestroy()
	{
		_logger.OnLogOutput -= ScheduleLog;
	}

	private void InitializeView()
	{
		_contentRoot = ((Component)((Component)this).gameObject.transform.Find("Viewport/Content")).gameObject.transform;
		if (!(Logger.InternalLogger is MemoizedLogger))
		{
			return;
		}
		_logger = (MemoizedLogger)Logger.InternalLogger;
		lock (((ICollection)_logger.histories).SyncRoot)
		{
			foreach (MemoizedLogger.LogStruct history in _logger.histories)
			{
				AppendLog(history);
			}
			_logger.OnLogOutput += ScheduleLog;
		}
		((MonoBehaviour)this).StartCoroutine(ScrollToBottom());
	}

	private void ScheduleLog(MemoizedLogger.LogStruct logStruct)
	{
		lock (((ICollection)_scheduledLogs).SyncRoot)
		{
			_scheduledLogs.Enqueue(logStruct);
		}
	}

	private void RenderScheduledLogs()
	{
		lock (((ICollection)_scheduledLogs).SyncRoot)
		{
			while (_scheduledLogs.Count > 0)
			{
				AppendLog(_scheduledLogs.Dequeue());
			}
		}
		if ((double)scrollRect.verticalNormalizedPosition < 1E-06)
		{
			((MonoBehaviour)this).StartCoroutine(ScrollToBottom());
		}
	}

	private void AppendLog(MemoizedLogger.LogStruct logStruct)
	{
		Object.Instantiate<GameObject>(_logLinePrefab, _contentRoot).GetComponent<LogLine>().SetLog(logStruct);
		if (++_lines > _maxLines)
		{
			Object.Destroy((Object)(object)((Component)_contentRoot.GetChild(0)).gameObject);
			_lines--;
		}
	}

	private IEnumerator ScrollToBottom()
	{
		yield return (object)new WaitForEndOfFrame();
		Canvas.ForceUpdateCanvases();
		scrollRect.verticalNormalizedPosition = 0f;
	}
}
