using UnityEngine;

namespace TrackerPro.Unity;

public abstract class HierarchicalAnnotation : MonoBehaviour, IHierachicalAnnotation
{
	private IHierachicalAnnotation _root;

	public IHierachicalAnnotation root
	{
		get
		{
			if (_root == null)
			{
				GameObject val = (((Object)(object)((Component)this).transform.parent == (Object)null) ? null : ((Component)((Component)this).transform.parent).gameObject);
				IHierachicalAnnotation hierachicalAnnotation = default(IHierachicalAnnotation);
				object obj;
				if (!((Object)(object)val != (Object)null) || !val.TryGetComponent<IHierachicalAnnotation>(ref hierachicalAnnotation))
				{
					obj = this;
				}
				else
				{
					obj = hierachicalAnnotation.root;
				}
				_root = (IHierachicalAnnotation)obj;
			}
			return _root;
		}
		protected set
		{
			_root = value;
		}
	}

	public bool isActive => ((Component)this).gameObject.activeSelf;

	public bool isActiveInHierarchy => ((Component)this).gameObject.activeInHierarchy;

	public virtual bool isMirrored { get; set; }

	public virtual RotationAngle rotationAngle { get; set; }

	public RectTransform GetAnnotationLayer()
	{
		return ((Component)root.transform.parent).gameObject.GetComponent<RectTransform>();
	}

	public Rect GetScreenRect()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetAnnotationLayer().rect;
	}

	public void SetActive(bool isActive)
	{
		if (this.isActive != isActive)
		{
			((Component)this).gameObject.SetActive(isActive);
		}
	}

	protected bool ActivateFor<T>(T target)
	{
		if (target == null)
		{
			SetActive(isActive: false);
			return false;
		}
		SetActive(isActive: true);
		return true;
	}

	protected TAnnotation InstantiateChild<TAnnotation>(GameObject prefab) where TAnnotation : HierarchicalAnnotation
	{
		TAnnotation component = Object.Instantiate<GameObject>(prefab, ((Component)this).transform).GetComponent<TAnnotation>();
		component.isMirrored = isMirrored;
		component.rotationAngle = rotationAngle;
		return component;
	}

	protected TAnnotation InstantiateChild<TAnnotation>(string name = "Game Object") where TAnnotation : HierarchicalAnnotation
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name);
		val.transform.SetParent(((Component)this).transform);
		return val.AddComponent<TAnnotation>();
	}

	Transform IHierachicalAnnotation.get_transform()
	{
		return ((Component)this).transform;
	}
}
