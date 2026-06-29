using System;
using System.Collections.Generic;
using TrackerPro.Unity.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TrackerPro.Unity.FaceDetection.UI;

public class FaceDetectionConfig : ModalContents
{
	private const string _ModelSelectionPath = "Scroll View/Viewport/Contents/Model Selection/Dropdown";

	private const string _MinDetectionConfidencePath = "Scroll View/Viewport/Contents/Min Detection Confidence/InputField";

	private const string _RunningModePath = "Scroll View/Viewport/Contents/Running Mode/Dropdown";

	private const string _TimeoutMillisecPath = "Scroll View/Viewport/Contents/Timeout Millisec/InputField";

	private FaceDetectionSolution _solution;

	private Dropdown _modelSelectionInput;

	private InputField _minDetectionConfidenceInput;

	private Dropdown _runningModeInput;

	private InputField _timeoutMillisecInput;

	private bool _isChanged;

	private void Start()
	{
		_solution = GameObject.Find("Solution").GetComponent<FaceDetectionSolution>();
		InitializeContents();
	}

	public override void Exit()
	{
		GetModal().CloseAndResume(_isChanged);
	}

	public void SwitchModelType()
	{
		_solution.modelType = (FaceDetectionGraph.ModelType)_modelSelectionInput.value;
		_isChanged = true;
	}

	public void SetMinDetectionConfidence()
	{
		if (float.TryParse(_minDetectionConfidenceInput.text, out var result))
		{
			_solution.minDetectionConfidence = result;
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
		InitializeModelSelection();
		InitializeMinDetectionConfidence();
		InitializeRunningMode();
		InitializeTimeoutMillisec();
	}

	private void InitializeModelSelection()
	{
		_modelSelectionInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Model Selection/Dropdown")).gameObject.GetComponent<Dropdown>();
		_modelSelectionInput.ClearOptions();
		List<string> list = new List<string>(Enum.GetNames(typeof(FaceDetectionGraph.ModelType)));
		_modelSelectionInput.AddOptions(list);
		FaceDetectionGraph.ModelType currentModelType = _solution.modelType;
		int num = list.FindIndex((string option) => option == currentModelType.ToString());
		if (num >= 0)
		{
			_modelSelectionInput.value = num;
		}
		((UnityEvent<int>)(object)_modelSelectionInput.onValueChanged).AddListener((UnityAction<int>)delegate
		{
			SwitchModelType();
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
