using UnityEngine;

namespace TrackerPro.Unity.UI;

public class ModalContents : MonoBehaviour
{
	protected Modal GetModal()
	{
		return ((Component)((Component)this).gameObject.transform.parent).gameObject.GetComponent<Modal>();
	}

	public virtual void Exit()
	{
		GetModal().Close();
	}
}
