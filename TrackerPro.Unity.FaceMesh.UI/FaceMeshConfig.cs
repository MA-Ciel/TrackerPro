using System;
using System.Collections.Generic;
using TrackerPro.Unity.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TrackerPro.Unity.FaceMesh.UI;

public class FaceMeshConfig : ModalContents
{
	private const string _MaxNumFacesPath = "Scroll View/Viewport/Contents/Max Num Faces/InputField";

	private const string _RefineLandmarksPath = "Scroll View/Viewport/Contents/Refine Landmarks/Toggle";

	private const string _MinDetectionConfidencePath = "Scroll View/Viewport/Contents/Min Detection Confidence/InputField";

	private const string _MinTrackingConfidencePath = "Scroll View/Viewport/Contents/Min Tracking Confidence/InputField";

	private const string _RunningModePath = "Scroll View/Viewport/Contents/Running Mode/Dropdown";

	private const string _TimeoutMillisecPath = "Scroll View/Viewport/Contents/Timeout Millisec/InputField";

	private FaceMeshSolution _solution;

	private InputField _maxNumFacesInput;

	private Toggle _refineLandmarksInput;

	private InputField _minDetectionConfidenceInput;

	private InputField _minTrackingConfidenceInput;

	private Dropdown _runningModeInput;

	private InputField _timeoutMillisecInput;

	private bool _isChanged;

	private void Start()
	{
		_solution = GameObject.Find("Solution").GetComponent<FaceMeshSolution>();
		InitializeContents();
	}

	public override void Exit()
	{
		GetModal().CloseAndResume(_isChanged);
	}

	public void UpdateMaxNumFaces()
	{
		if (int.TryParse(_maxNumFacesInput.text, out var result))
		{
			_solution.maxNumFaces = Mathf.Max(0, result);
			_isChanged = true;
		}
	}

	public void ToggleRefineLandmarks()
	{
		_solution.refineLandmarks = _refineLandmarksInput.isOn;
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
		InitializeMaxNumFaces();
		InitializeRefineLandmarks();
		InitializeMinDetectionConfidence();
		InitializeMinTrackingConfidence();
		InitializeRunningMode();
		InitializeTimeoutMillisec();
	}

	private void InitializeMaxNumFaces()
	{
		_maxNumFacesInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Max Num Faces/InputField")).gameObject.GetComponent<InputField>();
		_maxNumFacesInput.text = _solution.maxNumFaces.ToString();
		((UnityEvent<string>)(object)_maxNumFacesInput.onEndEdit).AddListener((UnityAction<string>)delegate
		{
			UpdateMaxNumFaces();
		});
	}

	private void InitializeRefineLandmarks()
	{
		_refineLandmarksInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Refine Landmarks/Toggle")).gameObject.GetComponent<Toggle>();
		_refineLandmarksInput.isOn = _solution.refineLandmarks;
		((UnityEvent<bool>)(object)_refineLandmarksInput.onValueChanged).AddListener((UnityAction<bool>)delegate
		{
			ToggleRefineLandmarks();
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
