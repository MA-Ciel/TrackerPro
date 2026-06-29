using System;
using System.Collections.Generic;
using TrackerPro.Unity.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TrackerPro.Unity.HandTracking.UI;

public class HandTrackingConfig : ModalContents
{
	private const string _ModelComplexityPath = "Scroll View/Viewport/Contents/Model Complexity/Dropdown";

	private const string _MaxNumHandsPath = "Scroll View/Viewport/Contents/Max Num Hands/InputField";

	private const string _MinDetectionConfidencePath = "Scroll View/Viewport/Contents/Min Detection Confidence/InputField";

	private const string _MinTrackingConfidencePath = "Scroll View/Viewport/Contents/Min Tracking Confidence/InputField";

	private const string _RunningModePath = "Scroll View/Viewport/Contents/Running Mode/Dropdown";

	private const string _TimeoutMillisecPath = "Scroll View/Viewport/Contents/Timeout Millisec/InputField";

	private HandTrackingSolution _solution;

	private Dropdown _modelComplexityInput;

	private InputField _maxNumHandsInput;

	private InputField _minDetectionConfidenceInput;

	private InputField _minTrackingConfidenceInput;

	private Dropdown _runningModeInput;

	private InputField _timeoutMillisecInput;

	private bool _isChanged;

	private void Start()
	{
		_solution = GameObject.Find("Solution").GetComponent<HandTrackingSolution>();
		InitializeContents();
	}

	public override void Exit()
	{
		GetModal().CloseAndResume(_isChanged);
	}

	public void SwitchModelComplexity()
	{
		_solution.modelComplexity = (HandTrackingGraph.ModelComplexity)_modelComplexityInput.value;
		_isChanged = true;
	}

	public void UpdateMaxNumHands()
	{
		if (int.TryParse(_maxNumHandsInput.text, out var result))
		{
			_solution.maxNumHands = Mathf.Max(0, result);
			_isChanged = true;
		}
	}

	public void SetMinDetectionConfidence()
	{
		if (float.TryParse(_minDetectionConfidenceInput.text, out var result))
		{
			_solution.minDetectionConfidence = result;
			_isChanged = true;
		}
	}

	public void SetMinTrackingConfidence()
	{
		if (float.TryParse(_minTrackingConfidenceInput.text, out var result))
		{
			_solution.minTrackingConfidence = result;
			_isChanged = true;
		}
	}

	public void SwitchRunningMode()
	{
		_solution.runningMode = (RunningMode)_runningModeInput.value;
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
		InitializeModelComplexity();
		InitializeMaxNumHands();
		InitializeMinDetectionConfidence();
		InitializeMinTrackingConfidence();
		InitializeRunningMode();
		InitializeTimeoutMillisec();
	}

	private void InitializeModelComplexity()
	{
		_modelComplexityInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Model Complexity/Dropdown")).gameObject.GetComponent<Dropdown>();
		_modelComplexityInput.ClearOptions();
		List<string> list = new List<string>(Enum.GetNames(typeof(HandTrackingGraph.ModelComplexity)));
		_modelComplexityInput.AddOptions(list);
		HandTrackingGraph.ModelComplexity currentModelComplexity = _solution.modelComplexity;
		int num = list.FindIndex((string option) => option == currentModelComplexity.ToString());
		if (num >= 0)
		{
			_modelComplexityInput.value = num;
		}
		((UnityEvent<int>)(object)_modelComplexityInput.onValueChanged).AddListener((UnityAction<int>)delegate
		{
			SwitchModelComplexity();
		});
	}

	private void InitializeMaxNumHands()
	{
		_maxNumHandsInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Max Num Hands/InputField")).gameObject.GetComponent<InputField>();
		_maxNumHandsInput.text = _solution.maxNumHands.ToString();
		((UnityEvent<string>)(object)_maxNumHandsInput.onEndEdit).AddListener((UnityAction<string>)delegate
		{
			UpdateMaxNumHands();
		});
	}

	private void InitializeMinDetectionConfidence()
	{
		_minDetectionConfidenceInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Min Detection Confidence/InputField")).gameObject.GetComponent<InputField>();
		_minDetectionConfidenceInput.text = _solution.minDetectionConfidence.ToString();
		((UnityEvent<string>)(object)_minDetectionConfidenceInput.onValueChanged).AddListener((UnityAction<string>)delegate
		{
			SetMinDetectionConfidence();
		});
	}

	private void InitializeMinTrackingConfidence()
	{
		_minTrackingConfidenceInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Min Tracking Confidence/InputField")).gameObject.GetComponent<InputField>();
		_minTrackingConfidenceInput.text = _solution.minTrackingConfidence.ToString();
		((UnityEvent<string>)(object)_minTrackingConfidenceInput.onValueChanged).AddListener((UnityAction<string>)delegate
		{
			SetMinTrackingConfidence();
		});
	}

	private void InitializeRunningMode()
	{
		_runningModeInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Running Mode/Dropdown")).gameObject.GetComponent<Dropdown>();
		_runningModeInput.ClearOptions();
		List<string> list = new List<string>(Enum.GetNames(typeof(RunningMode)));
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
