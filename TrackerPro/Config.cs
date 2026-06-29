using UnityEngine;

namespace TrackerPro;

public class Config : MonoBehaviour
{
	public static Config Instance;

	[HideInInspector]
	public float cameraDistance;

	[HideInInspector]
	public Vector3 scaleOffset;

	[HideInInspector]
	public Vector3 positionOffset;

	private void Awake()
	{
		if ((Object)(object)Instance == (Object)null)
		{
			Instance = this;
			Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
		}
		else
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}
}
