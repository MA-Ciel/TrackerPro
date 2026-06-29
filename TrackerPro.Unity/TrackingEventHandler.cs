using System;
using UnityEngine;
using UnityEngine.Events;

namespace TrackerPro.Unity;

public abstract class TrackingEventHandler : MonoBehaviour
{
	public UnityAction<Solution> OnPoseUpdateEvent;

	public void InitializeEvent()
	{
		OnPoseUpdateEvent = (UnityAction<Solution>)(object)Delegate.Combine((Delegate?)(object)OnPoseUpdateEvent, (Delegate?)(object)(UnityAction<Solution>)delegate(Solution solution)
		{
			if (Object.op_Implicit((Object)(object)solution))
			{
				OnPoseUpdate(solution);
			}
		});
	}

	public abstract void OnPoseUpdate(Solution solution);
}
