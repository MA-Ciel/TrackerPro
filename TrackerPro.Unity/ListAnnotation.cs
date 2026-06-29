using System;
using System.Collections.Generic;
using UnityEngine;

namespace TrackerPro.Unity;

public abstract class ListAnnotation<T> : HierarchicalAnnotation where T : HierarchicalAnnotation
{
	[SerializeField]
	private GameObject _annotationPrefab;

	private List<T> _children;

	protected List<T> children
	{
		get
		{
			if (_children == null)
			{
				_children = new List<T>();
			}
			return _children;
		}
	}

	public T this[int index] => children[index];

	public int count => children.Count;

	public override bool isMirrored
	{
		set
		{
			foreach (T child in children)
			{
				child.isMirrored = value;
			}
			base.isMirrored = value;
		}
	}

	public override RotationAngle rotationAngle
	{
		set
		{
			foreach (T child in children)
			{
				child.rotationAngle = value;
			}
			base.rotationAngle = value;
		}
	}

	public void Fill(int count)
	{
		while (children.Count < count)
		{
			children.Add(InstantiateChild(isActive: false));
		}
	}

	public void Add(T element)
	{
		children.Add(element);
	}

	protected virtual void Destroy()
	{
		foreach (T child in children)
		{
			Object.Destroy((Object)(object)child);
		}
		_children = null;
	}

	protected virtual T InstantiateChild(bool isActive = true)
	{
		T val = InstantiateChild<T>(_annotationPrefab);
		val.SetActive(isActive);
		return val;
	}

	protected void CallActionForAll<TArg>(IList<TArg> argumentList, Action<T, TArg> action)
	{
		for (int i = 0; i < Mathf.Max(children.Count, argumentList.Count); i++)
		{
			if (i >= argumentList.Count)
			{
				action(children[i], default(TArg));
				continue;
			}
			if (i >= children.Count)
			{
				children.Add(InstantiateChild());
			}
			else if ((Object)(object)children[i] == (Object)null)
			{
				children[i] = InstantiateChild();
			}
			action(children[i], argumentList[i]);
		}
	}
}
