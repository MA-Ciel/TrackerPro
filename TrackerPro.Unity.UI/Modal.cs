using UnityEngine;

namespace TrackerPro.Unity.UI;

public class Modal : MonoBehaviour
{
	[SerializeField]
	private Solution _solution;

	private GameObject _contents;

	public void Open(GameObject contents)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_contents = Object.Instantiate<GameObject>(contents, ((Component)this).gameObject.transform);
		_contents.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
		((Component)this).gameObject.SetActive(true);
	}

	public void OpenAndPause(GameObject contents)
	{
		Open(contents);
		if ((Object)(object)_solution != (Object)null)
		{
			_solution.Pause();
		}
	}

	public void Close()
	{
		((Component)this).gameObject.SetActive(false);
		if ((Object)(object)_contents != (Object)null)
		{
			Object.Destroy((Object)(object)_contents);
		}
	}

	public void CloseAndResume(bool forceRestart = false)
	{
		Close();
		if (!((Object)(object)_solution == (Object)null))
		{
			if (forceRestart)
			{
				_solution.Play();
			}
			else
			{
				_solution.Resume();
			}
		}
	}
}
