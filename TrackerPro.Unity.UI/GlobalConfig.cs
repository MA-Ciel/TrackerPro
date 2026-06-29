using UnityEngine;
using UnityEngine.UI;

namespace TrackerPro.Unity.UI;

public class GlobalConfig : ModalContents
{
	private const string _GlogLogtostederrPath = "Scroll View/Viewport/Contents/GlogLogtostderr/Toggle";

	private const string _GlogStderrthresholdPath = "Scroll View/Viewport/Contents/GlogStderrthreshold/Dropdown";

	private const string _GlogMinloglevelPath = "Scroll View/Viewport/Contents/GlogMinloglevel/Dropdown";

	private const string _GlogVPath = "Scroll View/Viewport/Contents/GlogV/Dropdown";

	private const string _GlogLogDirPath = "Scroll View/Viewport/Contents/GlogLogDir/InputField";

	private Toggle _glogLogtostderrInput;

	private Dropdown _glogStderrthresholdInput;

	private Dropdown _glogMinloglevelInput;

	private Dropdown _glogVInput;

	private InputField _glogLogDirInput;

	private void Start()
	{
		InitializeGlogLogtostderr();
		InitializeGlogStderrthreshold();
		InitializeGlogMinloglevel();
		InitializeGlogV();
		InitializeGlogLogDir();
	}

	public void SaveAndExit()
	{
		GlobalConfigManager.GlogLogtostderr = _glogLogtostderrInput.isOn;
		GlobalConfigManager.GlogStderrthreshold = _glogStderrthresholdInput.value;
		GlobalConfigManager.GlogMinloglevel = _glogMinloglevelInput.value;
		GlobalConfigManager.GlogLogDir = _glogLogDirInput.text;
		GlobalConfigManager.GlogV = _glogVInput.value;
		GlobalConfigManager.Commit();
		Exit();
	}

	private void InitializeGlogLogtostderr()
	{
		_glogLogtostderrInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/GlogLogtostderr/Toggle")).gameObject.GetComponent<Toggle>();
		_glogLogtostderrInput.isOn = GlobalConfigManager.GlogLogtostderr;
	}

	private void InitializeGlogStderrthreshold()
	{
		_glogStderrthresholdInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/GlogStderrthreshold/Dropdown")).gameObject.GetComponent<Dropdown>();
		_glogStderrthresholdInput.value = GlobalConfigManager.GlogStderrthreshold;
	}

	private void InitializeGlogMinloglevel()
	{
		_glogMinloglevelInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/GlogMinloglevel/Dropdown")).gameObject.GetComponent<Dropdown>();
		_glogMinloglevelInput.value = GlobalConfigManager.GlogMinloglevel;
	}

	private void InitializeGlogV()
	{
		_glogVInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/GlogV/Dropdown")).gameObject.GetComponent<Dropdown>();
		_glogVInput.value = GlobalConfigManager.GlogV;
	}

	private void InitializeGlogLogDir()
	{
		_glogLogDirInput = ((Component)((Component)this).gameObject.transform.Find("Scroll View/Viewport/Contents/GlogLogDir/InputField")).gameObject.GetComponent<InputField>();
		_glogLogDirInput.text = GlobalConfigManager.GlogLogDir;
	}
}
