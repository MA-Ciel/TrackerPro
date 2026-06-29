using TrackerPro.Unity.PoseTracking;
using UnityEngine;

namespace TrackerPro;

public class BoneConstraint
{
	public Transform parent;

	public Transform child;

	public BoneType boneType;

	public Body body;
}
