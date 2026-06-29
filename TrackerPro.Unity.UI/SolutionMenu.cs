using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrackerPro.Unity.UI;

public class SolutionMenu : ModalContents
{
	[SerializeField]
	private GameObject _solutionRowPrefab;

	private const string _GridPath = "Scroll View/Viewport/Contents/Solution Grid";

	private Transform _solutionGrid;

	private void Start()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		_solutionGrid = ((Component)this).transform.Find("Scroll View/Viewport/Contents/Solution Grid");
		int sceneCountInBuildSettings = SceneManager.sceneCountInBuildSettings;
		Transform row = null;
		for (int i = 1; i < sceneCountInBuildSettings; i++)
		{
			if (i % 2 == 1)
			{
				row = InitializeRow();
			}
			Button buttonInRow = GetButtonInRow(row, (i - 1) % 2);
			int buildIndex = i;
			((Component)((Component)buttonInRow).transform).GetComponentInChildren<Text>().text = GetSceneNameByBuildIndex(buildIndex);
			((UnityEvent)buttonInRow.onClick).AddListener((UnityAction)delegate
			{
				((MonoBehaviour)this).StartCoroutine(LoadSceneAsync(buildIndex));
			});
		}
		if (sceneCountInBuildSettings % 2 == 0)
		{
			Button buttonInRow2 = GetButtonInRow(row, 1);
			HideButton(buttonInRow2);
		}
	}

	public override void Exit()
	{
		GetModal().CloseAndResume();
	}

	private Transform InitializeRow()
	{
		return Object.Instantiate<GameObject>(_solutionRowPrefab, _solutionGrid).transform;
	}

	private Button GetButtonInRow(Transform row, int index)
	{
		Transform child = row.GetChild(index);
		if (!((Object)(object)child == (Object)null) && !((Object)(object)((Component)child).gameObject == (Object)null))
		{
			return ((Component)child).gameObject.GetComponent<Button>();
		}
		return null;
	}

	private void HideButton(Button button)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)((Component)button).gameObject.GetComponent<Image>()).color = new Color(0f, 0f, 0f, 0f);
		((Component)((Component)button).transform).GetComponentInChildren<Text>().text = null;
	}

	private string GetSceneNameByBuildIndex(int buildIndex)
	{
		return Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(buildIndex));
	}

	private IEnumerator LoadSceneAsync(int buildIndex)
	{
		AsyncOperation sceneLoadReq = SceneManager.LoadSceneAsync(buildIndex);
		yield return (object)new WaitUntil((Func<bool>)(() => sceneLoadReq.isDone));
	}
}
