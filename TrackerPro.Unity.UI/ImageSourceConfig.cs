using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace TrackerPro.Unity.UI;

public class ImageSourceConfig : ModalContents
{
	private const string _SourceTypePath = "Scroll View/Viewport/Contents/SourceType/Dropdown";

	private const string _SourcePath = "Scroll View/Viewport/Contents/Source/Dropdown";

	private const string _ResolutionPath = "Scroll View/Viewport/Contents/Resolution/Dropdown";

	private const string _IsHorizontallyFlippedPath = "Scroll View/Viewport/Contents/IsHorizontallyFlipped/Toggle";

	private Solution _solution;

	private Dropdown _sourceTypeInput;

	private Dropdown _sourceInput;

	private Dropdown _resolutionInput;

	private Toggle _isHorizontallyFlippedInput;

	private bool _isChanged;

	private void Start()
	{
		_solution = GameObject.Find("Solution").GetComponent<Solution>();
		InitializeContents();
	}

	public override void Exit()
	{
		GetModal().CloseAndResume(_isChanged);
	}

	private void InitializeContents()
	{
		InitializeSourceType();
		InitializeSource();
		InitializeResolution();
		InitializeIsHorizontallyFlipped();
	}

	private void InitializeSourceType()
	{
		_sourceTypeInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/SourceType/Dropdown")).gameObject.GetComponent<Dropdown>();
		_sourceTypeInput.ClearOptions();
		((UnityEventBase)_sourceTypeInput.onValueChanged).RemoveAllListeners();
		List<string> list = (from x in Enum.GetNames(typeof(ImageSourceType))
			where x != ImageSourceType.Unknown.ToString()
			select x).ToList();
		_sourceTypeInput.AddOptions(list);
		ImageSourceType currentSourceType = ImageSourceProvider.CurrentSourceType;
		int num = list.FindIndex((string option) => option == currentSourceType.ToString());
		if (num >= 0)
		{
			_sourceTypeInput.value = num;
		}
		((UnityEvent<int>)(object)_sourceTypeInput.onValueChanged).AddListener((UnityAction<int>)delegate
		{
			ImageSourceProvider.ImageSource = _solution.bootstrap.GetImageSource((ImageSourceType)_sourceTypeInput.value);
			_isChanged = true;
			InitializeContents();
		});
	}

	private void InitializeSource()
	{
		_sourceInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Source/Dropdown")).gameObject.GetComponent<Dropdown>();
		_sourceInput.ClearOptions();
		((UnityEventBase)_sourceInput.onValueChanged).RemoveAllListeners();
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		string[] sourceCandidateNames = imageSource.sourceCandidateNames;
		if (sourceCandidateNames == null)
		{
			((Behaviour)_sourceInput).enabled = false;
			return;
		}
		List<string> list = new List<string>(sourceCandidateNames);
		_sourceInput.AddOptions(list);
		string currentSourceName = imageSource.sourceName;
		int num = list.FindIndex((string option) => option == currentSourceName);
		if (num >= 0)
		{
			_sourceInput.value = num;
		}
		((UnityEvent<int>)(object)_sourceInput.onValueChanged).AddListener((UnityAction<int>)delegate
		{
			imageSource.SelectSource(_sourceInput.value);
			_isChanged = true;
			InitializeResolution();
		});
	}

	private void InitializeResolution()
	{
		_resolutionInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/Resolution/Dropdown")).gameObject.GetComponent<Dropdown>();
		_resolutionInput.ClearOptions();
		((UnityEventBase)_resolutionInput.onValueChanged).RemoveAllListeners();
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		ImageSource.ResolutionStruct[] availableResolutions = imageSource.availableResolutions;
		if (availableResolutions == null)
		{
			((Behaviour)_resolutionInput).enabled = false;
			return;
		}
		List<string> list = availableResolutions.Select((ImageSource.ResolutionStruct resolution) => resolution.ToString()).ToList();
		_resolutionInput.AddOptions(list);
		string currentResolutionStr = imageSource.resolution.ToString();
		int num = list.FindIndex((string option) => option == currentResolutionStr);
		if (num >= 0)
		{
			_resolutionInput.value = num;
		}
		((UnityEvent<int>)(object)_resolutionInput.onValueChanged).AddListener((UnityAction<int>)delegate
		{
			imageSource.SelectResolution(_resolutionInput.value);
			_isChanged = true;
		});
	}

	private void InitializeIsHorizontallyFlipped()
	{
		_isHorizontallyFlippedInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/IsHorizontallyFlipped/Toggle")).gameObject.GetComponent<Toggle>();
		ImageSource imageSource = ImageSourceProvider.ImageSource;
		_isHorizontallyFlippedInput.isOn = imageSource.isHorizontallyFlipped;
		((UnityEvent<bool>)(object)_isHorizontallyFlippedInput.onValueChanged).AddListener((UnityAction<bool>)delegate
		{
			imageSource.isHorizontallyFlipped = _isHorizontallyFlippedInput.isOn;
			_isChanged = true;
		});
	}
}
