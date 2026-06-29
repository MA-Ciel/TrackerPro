using System;
using System.Collections.Generic;
using System.Linq;
using TrackerPro.Unity.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TrackerPro.Unity;

public class TrackerProVideoConfig : ModalContents
{
	private const string _RunningModePath = "Scroll View/Viewport/Contents/Running Mode/Dropdown";

	private const string _TimeoutMillisecPath = "Scroll View/Viewport/Contents/Timeout Millisec/InputField";

	private TrackerProVideoSolution _solution;

	private Dropdown _runningModeInput;

	private InputField _timeoutMillisecInput;

	private bool _isChanged;

	private void Start()
	{
		_solution = GameObject.Find("Solution").GetComponent<TrackerProVideoSolution>();
		InitializeContents();
	}

	public override void Exit()
	{
		GetModal().CloseAndResume(_isChanged);
	}

	public void SwitchRunningMode()
	{
		string text = _runningModeInput.options[_runningModeInput.value].text;
		_solution.runningMode = (RunningMode)Enum.Parse(typeof(RunningMode), text);
		_isChanged = true;
	}

	public void SetTimeoutMillisec()
	{
		if (int.TryParse(_timeoutMillisecInput.text, out var result))
		{
			_solution.timeoutMillisec = result;
			_isChanged = true;
		}
	}

	private void InitializeContents()
	{
		InitializeRunningMode();
		InitializeTimeoutMillisec();
	}

	private void InitializeRunningMode()
	{
		_runningModeInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Running Mode/Dropdown")).gameObject.GetComponent<Dropdown>();
		_runningModeInput.ClearOptions();
		List<string> list = (from name in Enum.GetNames(typeof(RunningMode))
			where name != RunningMode.Async.ToString()
			select name).ToList();
		_runningModeInput.AddOptions(list);
		RunningMode currentRunningMode = _solution.runningMode;
		int num = list.FindIndex((string option) => option == currentRunningMode.ToString());
		if (num >= 0)
		{
			_runningModeInput.value = num;
		}
		((UnityEvent<int>)(object)_runningModeInput.onValueChanged).AddListener((UnityAction<int>)delegate
		{
			SwitchRunningMode();
		});
	}

	private void InitializeTimeoutMillisec()
	{
		_timeoutMillisecInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Timeout Millisec/InputField")).gameObject.GetComponent<InputField>();
		_timeoutMillisecInput.text = _solution.timeoutMillisec.ToString();
		((UnityEvent<string>)(object)_timeoutMillisecInput.onValueChanged).AddListener((UnityAction<string>)delegate
		{
			SetTimeoutMillisec();
		});
	}
}
