using System;
using System.Collections.Generic;
using TrackerPro.Unity.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TrackerPro.Unity.Holistic.UI;

public class HolisticTrackingConfig : ModalContents
{
	private const string _ModelComplexityPath = "Scroll View/Viewport/Contents/Model Complexity/Dropdown";

	private const string _SmoothLandmarksPath = "Scroll View/Viewport/Contents/Smooth Landmarks/Toggle";

	private const string _RefineFaceLandmarksPath = "Scroll View/Viewport/Contents/Refine Face Landmarks/Toggle";

	private const string _EnableSegmentationPath = "Scroll View/Viewport/Contents/Enable Segmentation/Toggle";

	private const string _SmoothSegmentationPath = "Scroll View/Viewport/Contents/Smooth Segmentation/Toggle";

	private const string _MinDetectionConfidencePath = "Scroll View/Viewport/Contents/Min Detection Confidence/InputField";

	private const string _MinTrackingConfidencePath = "Scroll View/Viewport/Contents/Min Tracking Confidence/InputField";

	private const string _RunningModePath = "Scroll View/Viewport/Contents/Running Mode/Dropdown";

	private const string _TimeoutMillisecPath = "Scroll View/Viewport/Contents/Timeout Millisec/InputField";

	private HolisticTrackingSolution _solution;

	private Dropdown _modelComplexityInput;

	private Toggle _smoothLandmarksInput;

	private Toggle _refineFaceLandmarksInput;

	private Toggle _enableSegmentationInput;

	private Toggle _smoothSegmentationInput;

	private InputField _minDetectionConfidenceInput;

	private InputField _minTrackingConfidenceInput;

	private Dropdown _runningModeInput;

	private InputField _timeoutMillisecInput;

	private bool _isChanged;

	private void Start()
	{
		_solution = GameObject.Find("Solution").GetComponent<HolisticTrackingSolution>();
		InitializeContents();
	}

	public override void Exit()
	{
		GetModal().CloseAndResume(_isChanged);
	}

	public void SwitchModelComplexity()
	{
		_solution.modelComplexity = (HolisticTrackingGraph.ModelComplexity)_modelComplexityInput.value;
		_isChanged = true;
	}

	public void ToggleSmoothLandmarks()
	{
		_solution.smoothLandmarks = _smoothLandmarksInput.isOn;
		_isChanged = true;
	}

	public void ToggleRefineFaceLandmarks()
	{
		_solution.refineFaceLandmarks = _refineFaceLandmarksInput.isOn;
		_isChanged = true;
	}

	public void ToggleEnableSegmentation()
	{
		_solution.enableSegmentation = _enableSegmentationInput.isOn;
		_isChanged = true;
	}

	public void ToggleSmoothSegmentation()
	{
		_solution.smoothSegmentation = _smoothSegmentationInput.isOn;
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

	public void SetTimeoutMillisec()
	{
		if (int.TryParse(_timeoutMillisecInput.text, out var result))
		{
			_solution.timeoutMillisec = result;
			_isChanged = true;
		}
	}

	public void SwitchRunningMode()
	{
		_solution.runningMode = (RunningMode)_runningModeInput.value;
		_isChanged = true;
	}

	private void InitializeContents()
	{
		InitializeModelComplexity();
		InitializeSmoothLandmarks();
		InitializeRefineFaceLandmarks();
		InitializeEnableSegmentationInput();
		InitializeSmoothSegmentationInput();
		InitializeMinDetectionConfidence();
		InitializeMinTrackingConfidence();
		InitializeRunningMode();
		InitializeTimeoutMillisec();
	}

	private void InitializeModelComplexity()
	{
		_modelComplexityInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Model Complexity/Dropdown")).gameObject.GetComponent<Dropdown>();
		_modelComplexityInput.ClearOptions();
		List<string> list = new List<string>(Enum.GetNames(typeof(HolisticTrackingGraph.ModelComplexity)));
		_modelComplexityInput.AddOptions(list);
		HolisticTrackingGraph.ModelComplexity currentModelComplexity = _solution.modelComplexity;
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

	private void InitializeSmoothLandmarks()
	{
		_smoothLandmarksInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Smooth Landmarks/Toggle")).gameObject.GetComponent<Toggle>();
		_smoothLandmarksInput.isOn = _solution.smoothLandmarks;
		((UnityEvent<bool>)(object)_smoothLandmarksInput.onValueChanged).AddListener((UnityAction<bool>)delegate
		{
			ToggleSmoothLandmarks();
		});
	}

	private void InitializeRefineFaceLandmarks()
	{
		_refineFaceLandmarksInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Refine Face Landmarks/Toggle")).gameObject.GetComponent<Toggle>();
		_refineFaceLandmarksInput.isOn = _solution.refineFaceLandmarks;
		((UnityEvent<bool>)(object)_refineFaceLandmarksInput.onValueChanged).AddListener((UnityAction<bool>)delegate
		{
			ToggleRefineFaceLandmarks();
		});
	}

	private void InitializeEnableSegmentationInput()
	{
		_enableSegmentationInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Enable Segmentation/Toggle")).gameObject.GetComponent<Toggle>();
		_enableSegmentationInput.isOn = _solution.enableSegmentation;
		((UnityEvent<bool>)(object)_enableSegmentationInput.onValueChanged).AddListener((UnityAction<bool>)delegate
		{
			ToggleEnableSegmentation();
		});
	}

	private void InitializeSmoothSegmentationInput()
	{
		_smoothSegmentationInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Smooth Segmentation/Toggle")).gameObject.GetComponent<Toggle>();
		_smoothSegmentationInput.isOn = _solution.smoothSegmentation;
		((UnityEvent<bool>)(object)_smoothSegmentationInput.onValueChanged).AddListener((UnityAction<bool>)delegate
		{
			ToggleSmoothSegmentation();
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
