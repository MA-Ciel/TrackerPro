using System.Collections.Generic;
using TMPro;
using TrackerPro.Unity.CoordinateSystem;
using TrackerPro.Unity.PoseTracking;
using UnityEngine;
using UnityEngine.Events;

namespace TrackerPro.Unity;

public class Skeleton : TrackingEventHandler
{
	public TextMeshProUGUI log;

	public GameObject tPoseInstruction;

	[SerializeField]
	private Transform _bonePrefab;

	[SerializeField]
	public Animator avatar;

	[SerializeField]
	public bool visualizeZ;

	private bool isInTPose;

	[SerializeField]
	private float avatarScaleFactor = 1f;

	[SerializeField]
	public RectTransform skeletonParent;

	[SerializeField]
	private int _numberOfBones = 33;

	[HideInInspector]
	public List<Transform> bones = new List<Transform>();

	public List<Vector3> bonesWorld = new List<Vector3>();

	private CorePoseTrackingSolution _corePoseTrackingSolution;

	[HideInInspector]
	public Transform virtualHip;

	[HideInInspector]
	public Transform virtualNeck;

	private List<BoneMapper> boneMappers = new List<BoneMapper>();

	private int[] tPoseBodyPoint = new int[6] { 16, 14, 12, 11, 13, 15 };

	public UnityEvent OnTPose;

	[HideInInspector]
	public float hipLength;

	[HideInInspector]
	public float shoulderLength;

	[HideInInspector]
	public float verticalHeight;

	[HideInInspector]
	public float verticalRotation;

	public float initialWidth = 1f;

	public float y;

	public float z;

	private void Awake()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < _numberOfBones; i++)
		{
			Transform val = Object.Instantiate<Transform>(_bonePrefab, (Transform)(object)skeletonParent);
			Body body = (Body)i;
			((Object)val).name = body.ToString();
			bones.Add(val);
		}
		virtualNeck = new GameObject().transform;
		virtualNeck.parent = (Transform)(object)skeletonParent;
		virtualNeck.localEulerAngles = Vector3.zero;
		((Object)virtualNeck).name = "NECK";
		virtualHip = new GameObject().transform;
		virtualHip.parent = (Transform)(object)skeletonParent;
		((Object)virtualHip).name = "HIP";
		virtualHip.localEulerAngles = Vector3.zero;
		Debug.Log((object)"Virtaul Bone Created");
	}

	private void Start()
	{
		if ((Object)(object)avatar != (Object)null)
		{
			MapBones();
		}
	}

	public void MapBones()
	{
		virtualHip = avatar.GetBoneTransform((HumanBodyBones)0);
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)13), bones[14], BoneType.RIGHT_HAND, Body.RIGHT_SHOULDER));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)14), bones[13], BoneType.LEFT_HAND, Body.LEFT_SHOULDER));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)15), bones[16], BoneType.RIGHT_HAND, Body.RIGHT_WRIST));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)16), bones[15], BoneType.LEFT_HAND, Body.LEFT_WRIST));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)1), bones[26], BoneType.RIGHT_LEG, Body.RIGHT_KNEE));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)2), bones[25], BoneType.LEFT_LEG, Body.LEFT_KNEE));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)3), bones[28], BoneType.RIGHT_LEG, Body.RIGHT_ANKLE));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)4), bones[27], BoneType.LEFT_LEG, Body.LEFT_ANKLE));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)7), virtualNeck, BoneType.MIDDLE, Body.LEFT_SHOULDER));
		boneMappers.Add(new BoneMapper(avatar.GetBoneTransform((HumanBodyBones)9), bones[0], BoneType.MIDDLE, Body.RIGHT_ANKLE));
	}

	public override void OnPoseUpdate(Solution solution)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		_corePoseTrackingSolution = (CorePoseTrackingSolution)solution;
		if (_corePoseTrackingSolution.poseLandmarks == null)
		{
			foreach (BoneMapper boneMapper in boneMappers)
			{
				boneMapper.parent.rotation = boneMapper.initialRotation;
			}
			isInTPose = false;
			tPoseInstruction.SetActive(true);
			return;
		}
		for (int i = 0; i < _numberOfBones; i++)
		{
			Vector3 point = skeletonParent.rect.GetPoint(_corePoseTrackingSolution.poseLandmarks.Landmark[i], RotationAngle.Rotation0, isMirrored: true);
			Vector3 point2 = skeletonParent.rect.GetPoint(_corePoseTrackingSolution.poseWorldLandmarks.Landmark[i], Vector3.one * _corePoseTrackingSolution.roiFromLandmarks.Width * 510f, RotationAngle.Rotation0, isMirrored: true);
			if (visualizeZ)
			{
				point.z = point2.z;
			}
			else
			{
				point.z = point2.z;
			}
			bones[i].position = ((Transform)skeletonParent).TransformPoint(point) + new Vector3(_corePoseTrackingSolution.roiFromLandmarks.Width * -6f, 0f, 0f);
		}
		((TMP_Text)log).text = "initialWidth:" + initialWidth.ToString("F2") + ",hipLength:" + hipLength.ToString("F2") + ",now:" + Vector2.Distance(Vector2.op_Implicit(((Component)bones[23]).transform.position), Vector2.op_Implicit(((Component)bones[24]).transform.position)).ToString("F2");
		if (!isInTPose && CheckTPose())
		{
			hipLength = Vector2.Distance(Vector2.op_Implicit(((Component)bones[23]).transform.position), Vector2.op_Implicit(((Component)bones[24]).transform.position)) - 1.5f;
			y = Mathf.Abs(((Component)bones[23]).transform.position.y - ((Component)bones[24]).transform.position.y);
			z = Mathf.Abs(((Component)bones[23]).transform.position.z - ((Component)bones[24]).transform.position.z);
			verticalRotation = ((Component)bones[23]).transform.position.x - ((Component)bones[24]).transform.position.x + 1f;
			initialWidth = _corePoseTrackingSolution.roiFromLandmarks.Width - 0.02f;
			verticalHeight = Mathf.Abs(((bones[11].position + bones[12].position) / 2f).y - ((bones[23].position + bones[24].position) / 2f).y);
			UnityEvent onTPose = OnTPose;
			if (onTPose != null)
			{
				onTPose.Invoke();
			}
			tPoseInstruction.SetActive(false);
		}
		if ((Object)(object)avatar != (Object)null)
		{
			UpdateAvatar();
		}
	}

	public void UpdateAvatar()
	{
		AdjustPosition();
		AdjustIndependentRotation();
		AdjustScale();
	}

	public void AdjustPosition()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		virtualNeck.localPosition = (bones[11].localPosition + bones[12].localPosition) / 2f;
		virtualHip.position = (bones[23].position + bones[24].position) / 2f;
		virtualHip.position = new Vector3(virtualHip.position.x, virtualHip.position.y, ((Transform)skeletonParent).position.z - 30f);
		virtualNeck.localPosition = new Vector3(virtualNeck.localPosition.x, virtualNeck.localPosition.y, bones[12].localPosition.z);
	}

	public void AdjustIndependentRotation()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		foreach (BoneMapper boneMapper in boneMappers)
		{
			Vector3 val = boneMapper.child.position - boneMapper.parent.position;
			Vector3 normalized = ((Vector3)(ref val)).normalized;
			val = new Vector3(normalized.x, normalized.y, 0f);
			Vector3 normalized2 = ((Vector3)(ref val)).normalized;
			Quaternion val2 = Quaternion.FromToRotation(Vector2.op_Implicit(Vector2.op_Implicit(boneMapper.parent.up)), Vector2.op_Implicit(Vector2.op_Implicit(normalized2))) * boneMapper.parent.rotation;
			boneMapper.parent.eulerAngles = new Vector3(((Quaternion)(ref val2)).eulerAngles.x, ((Quaternion)(ref val2)).eulerAngles.y, ((Quaternion)(ref val2)).eulerAngles.z);
		}
	}

	public void AdjustDependentRotation()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		foreach (BoneMapper boneMapper in boneMappers)
		{
			float num = (boneMapper.child.position.z - bones[24].position.z) * 0.8f;
			float num2 = Vector2.SignedAngle(Vector2.op_Implicit(boneMapper.child.position - boneMapper.parent.position), Vector2.up);
			float num3 = (boneMapper.boneType.ToString().Contains("WRIST") ? 0f : Mathf.Clamp(num, -30f, 30f));
			if (boneMapper.boneType.ToString().Contains("HAND"))
			{
				int num4 = ((!boneMapper.boneType.ToString().Contains("LEFT")) ? 1 : (-1));
				boneMapper.parent.eulerAngles = new Vector3(num2 * (float)num4, (float)(num4 * 90), (float)num4 * num3);
			}
			else
			{
				boneMapper.parent.eulerAngles = new Vector3(0f, 180f, num2);
			}
		}
	}

	public void AdjustScale()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		virtualHip.localScale = Vector3.one * _corePoseTrackingSolution.roiFromLandmarks.Height * avatarScaleFactor;
	}

	public void CheckPauseGesture()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		_ = (double)(bones[16].position.y - bones[0].position.y);
		_ = 1.2;
	}

	public bool CheckTPose()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < tPoseBodyPoint.Length - 1; i++)
		{
			num += Vector2.Distance(Vector2.op_Implicit(((Component)bones[tPoseBodyPoint[i]]).transform.position), Vector2.op_Implicit(((Component)bones[tPoseBodyPoint[i + 1]]).transform.position));
			num2 += Mathf.Abs(((Component)bones[tPoseBodyPoint[i]]).transform.position.y - ((Component)bones[tPoseBodyPoint[i + 1]]).transform.position.y);
		}
		float num3 = Vector2.Distance(Vector2.op_Implicit(((Component)bones[tPoseBodyPoint[0]]).transform.position), Vector2.op_Implicit(((Component)bones[tPoseBodyPoint[tPoseBodyPoint.Length - 1]]).transform.position));
		isInTPose = false;
		if (Mathf.Abs(num3 - num) <= 15f && num > 10f && num2 < 50f)
		{
			isInTPose = true;
		}
		((TMP_Text)log).text = string.Format("calculatedTotalLength:{0},expectedTotalLength:{1},roiRectWidth:{2},Ydifference:{3},width:{4},isInTPose:{5}", num.ToString("F4"), num3.ToString("F4"), Mathf.Abs(num3 - num).ToString("F4"), num2.ToString("F4"), _corePoseTrackingSolution.roiFromLandmarks.Width, isInTPose);
		return isInTPose;
	}
}
