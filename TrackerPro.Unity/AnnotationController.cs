using UnityEngine;

namespace TrackerPro.Unity;

public abstract class AnnotationController<T> : MonoBehaviour where T : HierarchicalAnnotation
{
	[SerializeField]
	public T annotation;

	protected bool isStale;

	public bool isMirrored
	{
		get
		{
			return annotation.isMirrored;
		}
		set
		{
			if (annotation.isMirrored != value)
			{
				annotation.isMirrored = value;
			}
		}
	}

	public RotationAngle rotationAngle
	{
		get
		{
			return annotation.rotationAngle;
		}
		set
		{
			if (annotation.rotationAngle != value)
			{
				annotation.rotationAngle = value;
			}
		}
	}

	protected virtual void Start()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = default(RectTransform);
		if (!((Component)this).TryGetComponent<RectTransform>(ref val))
		{
			RectTransform obj = ((Component)this).gameObject.AddComponent<RectTransform>();
			obj.pivot = new Vector2(0.5f, 0.5f);
			obj.anchorMin = Vector2.zero;
			obj.anchorMax = Vector2.one;
			obj.anchoredPosition3D = Vector3.zero;
			obj.sizeDelta = Vector2.zero;
		}
	}

	protected virtual void Update()
	{
		if (isStale)
		{
			SyncNow();
		}
	}

	protected virtual void OnDestroy()
	{
		if ((Object)(object)annotation != (Object)null)
		{
			Object.Destroy((Object)(object)annotation);
			annotation = null;
		}
		isStale = false;
	}

	protected abstract void SyncNow();

	protected void UpdateCurrentTarget<TValue>(TValue newTarget, ref TValue currentTarget)
	{
		if (IsTargetChanged(newTarget, currentTarget))
		{
			currentTarget = newTarget;
			isStale = true;
		}
	}

	protected bool IsTargetChanged<TValue>(TValue newTarget, TValue currentTarget)
	{
		if (currentTarget == null)
		{
			return newTarget != null;
		}
		return true;
	}
}
