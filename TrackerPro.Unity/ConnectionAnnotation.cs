using UnityEngine;

namespace TrackerPro.Unity;

public class ConnectionAnnotation : LineAnnotation
{
	private Connection _currentTarget;

	public bool isEmpty => _currentTarget == null;

	public void Draw(Connection target)
	{
		_currentTarget = target;
		if (ActivateFor(_currentTarget))
		{
			Draw(((Component)_currentTarget.start).gameObject, ((Component)_currentTarget.end).gameObject);
		}
	}

	public void Redraw()
	{
		Draw(_currentTarget);
	}

	protected bool ActivateFor(Connection target)
	{
		if (target == null || !target.start.isActiveInHierarchy || !target.end.isActiveInHierarchy)
		{
			SetActive(isActive: false);
			return false;
		}
		SetActive(isActive: true);
		return true;
	}
}
