using TrackerPro.Unity.PoseTracking;
using UnityEngine;

namespace TrackerPro.Unity;

public class BoneMapper
{
	public Transform parent;

	public Transform child;

	public Transform refParent;

	public Transform refChild;

	public BoneType boneType;

	public Body boneName;

	public Quaternion initialRotation;

	public int hip;

	public BoneMapper(Transform parent, Transform child, BoneType boneType, Body boneName)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		this.parent = parent;
		this.child = child;
		this.boneType = boneType;
		this.boneName = boneName;
		initialRotation = parent.rotation;
		hip = (this.boneType.ToString().Contains("LEFT") ? 23 : 24);
	}
}
