using UnityEngine;

namespace TrackerPro.Unity.UI;

public class ModalButton : MonoBehaviour
{
	[SerializeField]
	private GameObject _modalPanel;

	[SerializeField]
	private GameObject _contents;

	private Modal modal => _modalPanel.GetComponent<Modal>();

	public void Open()
	{
		if ((Object)(object)_contents != (Object)null)
		{
			modal.Open(_contents);
		}
	}

	public void OpenAndPause()
	{
		if ((Object)(object)_contents != (Object)null)
		{
			modal.OpenAndPause(_contents);
		}
	}
}
