using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TrackerPro.Unity;

public class StartSceneController : MonoBehaviour
{
	private const string _TAG = "Bootstrap";

	[SerializeField]
	private Image _screen;

	[SerializeField]
	private GameObject _consolePrefab;

	private IEnumerator Start()
	{
		Object.Instantiate<GameObject>(_consolePrefab, ((Component)_screen).transform);
		Bootstrap bootstrap = ((Component)this).GetComponent<Bootstrap>();
		yield return (object)new WaitUntil((Func<bool>)(() => bootstrap.isFinished));
		Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
		AsyncOperation sceneLoadReq = SceneManager.LoadSceneAsync(1);
		yield return (object)new WaitUntil((Func<bool>)(() => sceneLoadReq.isDone));
	}
}
