using TMPro;
using TrackerPro.Unity;
using TrackerPro.Unity.PoseTracking;
using UnityEngine;
using UnityEngine.Events;

namespace TrackerPro;

public class TrackerProAvatarController : MonoBehaviour
{
	public static TrackerProAvatarController Instance;

	[SerializeField]
	public PoseTrackingSolution poseTrackingSolution;

	[HideInInspector]
	public Animator model;

	[SerializeField]
	private Transform hip;

	[SerializeField]
	private float scaleFactor = 1f;

	[SerializeField]
	private Transform mediaNeck;

	private float width = 1f;

	[SerializeField]
	private BoneConstraint[] _boneConstraints = new BoneConstraint[10];

	private Vector3[] previousPos = (Vector3[])(object)new Vector3[10];

	[SerializeField]
	private TextMeshProUGUI _textMeshProUGUI;

	private GameObject neck;

	private GameObject nose;

	private bool boneMapped;

	private Vector3 currentPos;

	private Vector3 currentScale;

	[HideInInspector]
	public PoseLandmarkListAnnotation poseLandmarkListAnnotation;

	[HideInInspector]
	public PoseLandmarkListAnnotation poseWorldLandmarkListAnnotation;

	[HideInInspector]
	public MultiHandLandmarkListAnnotation handLandmarksAnnotation;

	[HideInInspector]
	public NormalizedRectAnnotationController roiFromLandmarksAnnotationController;

	[HideInInspector]
	public UnityEvent OnAvatarUpdate;

	[SerializeField]
	private float LerpTime = 1f;

	private float previousShouldWidth;

	[HideInInspector]
	public Transform currentSelected;

	public bool isUserDetected;

	private bool tracking;

	private bool showDressModel;

	private Transform modelNeck;

	private float zAngle;

	private float shoulderDistance;

	private float hipYRotation;

	private void Awake()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		Instance = this;
		poseLandmarkListAnnotation = poseTrackingSolution.poseLandmarksAnnotationController.annotation;
		poseWorldLandmarkListAnnotation = poseTrackingSolution.poseWorldLandmarksAnnotationController.annotation;
		handLandmarksAnnotation = poseTrackingSolution.multiHandLandmarkListAnnotationController.annotation;
		roiFromLandmarksAnnotationController = poseTrackingSolution.roiFromLandmarksAnnotationController;
		for (int i = 0; i < _boneConstraints.Length; i++)
		{
			_boneConstraints[i] = new BoneConstraint();
		}
		neck = new GameObject("neck");
		nose = new GameObject("nose");
		model = ((Component)hip).GetComponentInParent<Animator>();
		tracking = true;
		poseTrackingSolution.OnPoseUpdate.AddListener(new UnityAction(OnPoseUpdate));
	}

	private void Start()
	{
	}

	public void ShowDress()
	{
		((Component)model).gameObject.SetActive(true);
		showDressModel = true;
		Debug.Log((object)"Dress Chn");
	}

	public void ChangeModelVisibility(bool visibility)
	{
		((Component)model).gameObject.SetActive(visibility);
		showDressModel = visibility;
	}

	public void ChangeColor(Color color)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		((Component)currentSelected).GetComponent<Renderer>().material.color = color;
	}

	private void OnPoseUpdate()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		UnityEvent onAvatarUpdate = OnAvatarUpdate;
		if (onAvatarUpdate != null)
		{
			onAvatarUpdate.Invoke();
		}
		if (poseTrackingSolution.roiFromLandmarksAnnotationController._currentTarget != null)
		{
			width = poseTrackingSolution.roiFromLandmarksAnnotationController._currentTarget.Width;
		}
		if (!tracking)
		{
			currentScale = scaleFactor * width * Vector3.one;
			currentPos = new Vector3((((Component)poseLandmarkListAnnotation[23]).transform.position.x + ((Component)poseLandmarkListAnnotation[24]).transform.position.x) / 2f, (((Component)poseLandmarkListAnnotation[23]).transform.position.y + ((Component)poseLandmarkListAnnotation[24]).transform.position.y) / 2f, 0f);
			return;
		}
		if (!isUserDetected)
		{
			((Component)model).gameObject.SetActive(false);
			return;
		}
		poseLandmarkListAnnotation = poseTrackingSolution.poseLandmarksAnnotationController.annotation;
		poseWorldLandmarkListAnnotation = poseTrackingSolution.poseWorldLandmarksAnnotationController.annotation;
		roiFromLandmarksAnnotationController = poseTrackingSolution.roiFromLandmarksAnnotationController;
		if (poseLandmarkListAnnotation._landmarkListAnnotation.count > 0 && !boneMapped)
		{
			((Component)model).gameObject.SetActive(true);
			MapBones();
		}
		AdjustTransform();
		for (int i = 0; i < _boneConstraints.Length; i++)
		{
			if ((Object)(object)_boneConstraints[i].parent != (Object)null)
			{
				RotateToward(_boneConstraints[i]);
				previousPos[i] = _boneConstraints[i].child.position;
			}
		}
	}

	private void AdjustTransform()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		float num = -0.012f;
		hipYRotation = ((Component)poseLandmarkListAnnotation[12]).transform.position.z - ((Component)poseLandmarkListAnnotation[11]).transform.position.z;
		float num2 = hipYRotation;
		if (poseTrackingSolution.roiFromLandmarksAnnotationController._currentTarget != null)
		{
			width = poseTrackingSolution.roiFromLandmarksAnnotationController.annotation.width;
			shoulderDistance = ((Component)poseLandmarkListAnnotation[11]).transform.position.x - ((Component)poseLandmarkListAnnotation[12]).transform.position.x;
			currentScale = scaleFactor * width * Vector3.one + new Vector3(0f, 0.03f, 0f);
			((Component)model).transform.localScale = currentScale;
			previousShouldWidth = shoulderDistance;
		}
		float num3 = 0f;
		if (((Component)poseLandmarkListAnnotation[13]).transform.position.y > ((Component)poseLandmarkListAnnotation[11]).transform.position.y)
		{
			num3 = ((Component)poseLandmarkListAnnotation[13]).transform.position.y - ((Component)poseLandmarkListAnnotation[11]).transform.position.y;
		}
		else if (((Component)poseLandmarkListAnnotation[14]).transform.position.y > ((Component)poseLandmarkListAnnotation[12]).transform.position.y)
		{
			num3 = ((Component)poseLandmarkListAnnotation[14]).transform.position.y - ((Component)poseLandmarkListAnnotation[12]).transform.position.y;
		}
		hipYRotation = ((Mathf.Abs(hipYRotation) > 1.5f) ? (hipYRotation * 11f) : 0f);
		num -= num2 * 0.012f;
		Transform transform = ((Component)model).transform;
		transform.localScale -= Vector3.one * num3 * 0.45f;
		hip.position = Vector3.Lerp(hip.position, new Vector3((((Component)poseLandmarkListAnnotation[23]).transform.position.x + ((Component)poseLandmarkListAnnotation[24]).transform.position.x) / 2f, (((Component)poseLandmarkListAnnotation[11]).transform.position.y + ((Component)poseLandmarkListAnnotation[12]).transform.position.y) / 2f, 0f) + new Vector3(num, neck.transform.position.y - modelNeck.position.y - 0.09f, 0f), Time.deltaTime * LerpTime * 2f);
		if (Mathf.Abs(hipYRotation) > 50f)
		{
			((Component)model).gameObject.SetActive(false);
		}
		else if (showDressModel)
		{
			((Component)model).gameObject.SetActive(true);
		}
		hip.eulerAngles = new Vector3(hip.eulerAngles.x, Mathf.LerpAngle(hip.eulerAngles.y, hipYRotation, Time.deltaTime * LerpTime), hip.eulerAngles.z);
		neck.transform.position = new Vector3((((Component)poseLandmarkListAnnotation[12]).transform.position.x + ((Component)poseLandmarkListAnnotation[11]).transform.position.x) / 2f, (((Component)poseLandmarkListAnnotation[12]).transform.position.y + ((Component)poseLandmarkListAnnotation[11]).transform.position.y) / 2f, ((Component)poseLandmarkListAnnotation[11]).transform.position.z) + new Vector3(num, 0f, 0f);
		nose.transform.position = Vector3.Lerp(neck.transform.position, ((Component)poseLandmarkListAnnotation[0]).transform.position, 0.3f) + new Vector3(num, 0f, 0f);
		mediaNeck.position = neck.transform.position;
	}

	private void MapBones()
	{
		boneMapped = true;
		Debug.Log((object)("Bone Maps:" + ((Object)model).name));
		_boneConstraints[0].parent = model.GetBoneTransform((HumanBodyBones)14);
		_boneConstraints[0].child = ((Component)poseLandmarkListAnnotation[13]).transform;
		_boneConstraints[0].boneType = BoneType.LEFT;
		_boneConstraints[0].body = Body.LEFT_SHOULDER;
		_boneConstraints[1].parent = model.GetBoneTransform((HumanBodyBones)16);
		_boneConstraints[1].child = ((Component)poseLandmarkListAnnotation[15]).transform;
		_boneConstraints[1].boneType = BoneType.LEFT;
		_boneConstraints[1].body = Body.LEFT_ELBOW;
		_boneConstraints[2].parent = model.GetBoneTransform((HumanBodyBones)13);
		_boneConstraints[2].child = ((Component)poseLandmarkListAnnotation[14]).transform;
		_boneConstraints[2].boneType = BoneType.RIGHT;
		_boneConstraints[2].body = Body.RIGHT_SHOULDER;
		_boneConstraints[3].parent = model.GetBoneTransform((HumanBodyBones)15);
		_boneConstraints[3].child = ((Component)poseLandmarkListAnnotation[16]).transform;
		_boneConstraints[3].boneType = BoneType.RIGHT;
		_boneConstraints[3].body = Body.RIGHT_ELBOW;
		_boneConstraints[8].parent = model.GetBoneTransform((HumanBodyBones)8);
		_boneConstraints[8].child = nose.transform;
		_boneConstraints[8].boneType = BoneType.MIDDLE;
		_boneConstraints[9].parent = model.GetBoneTransform((HumanBodyBones)7);
		_boneConstraints[9].child = neck.transform;
		_boneConstraints[9].boneType = BoneType.MIDDLE;
		modelNeck = model.GetBoneTransform((HumanBodyBones)54);
		((Component)model).gameObject.SetActive(false);
	}

	private void Update()
	{
	}

	private void RotateToward(BoneConstraint bone)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		if (Mathf.Abs(hipYRotation) > 2f && (bone.body == Body.LEFT_SHOULDER || bone.body == Body.RIGHT_SHOULDER || bone.body == Body.LEFT_WRIST || bone.body == Body.RIGHT_WRIST))
		{
			return;
		}
		if (bone.body == Body.LEFT_SHOULDER)
		{
			if (((Component)poseWorldLandmarkListAnnotation[15]).transform.position.z <= -2f)
			{
				zAngle = 30f;
				if (Vector3.Distance(((Component)poseWorldLandmarkListAnnotation[11]).transform.position, ((Component)poseWorldLandmarkListAnnotation[12]).transform.position) - Vector3.Distance(((Component)poseWorldLandmarkListAnnotation[15]).transform.position, ((Component)poseWorldLandmarkListAnnotation[16]).transform.position) < 4f)
				{
					zAngle = 0f;
				}
			}
			else
			{
				zAngle = 0f;
			}
		}
		else if (bone.body == Body.RIGHT_SHOULDER)
		{
			if (((Component)poseWorldLandmarkListAnnotation[16]).transform.position.z <= -2f)
			{
				zAngle = -30f;
				if (Vector3.Distance(((Component)poseWorldLandmarkListAnnotation[11]).transform.position, ((Component)poseWorldLandmarkListAnnotation[12]).transform.position) - Vector3.Distance(((Component)poseWorldLandmarkListAnnotation[15]).transform.position, ((Component)poseWorldLandmarkListAnnotation[16]).transform.position) < 4f)
				{
					zAngle = 0f;
				}
			}
			else
			{
				zAngle = 0f;
			}
		}
		else
		{
			zAngle = 0f;
		}
		zAngle = 0f;
		_ = bone.parent.localEulerAngles;
		Vector2 val = Vector2.op_Implicit(bone.child.position - bone.parent.position);
		if (bone.body >= Body.LEFT_SHOULDER && bone.body <= Body.RIGHT_WRIST && !shouldLerp())
		{
			bone.parent.up = Vector2.op_Implicit(new Vector2(val.x, val.y));
		}
		else
		{
			bone.parent.up = Vector3.Lerp(bone.parent.up, Vector2.op_Implicit(new Vector2(val.x, val.y)), Time.deltaTime * LerpTime);
		}
		bone.parent.localEulerAngles = ((bone.boneType == BoneType.MIDDLE) ? new Vector3(0f, 0f, bone.parent.localEulerAngles.z) : new Vector3((bone.boneType == BoneType.LEFT) ? (0f - bone.parent.localEulerAngles.z) : bone.parent.localEulerAngles.z, (float)((bone.body == Body.LEFT_WRIST) ? 90 : ((bone.body == Body.RIGHT_WRIST) ? (-90) : 0)), zAngle));
	}

	public bool shouldLerp()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		if (((Component)poseWorldLandmarkListAnnotation[15]).transform.position.z <= -2f)
		{
			num = 30f;
			if (Vector3.Distance(((Component)poseWorldLandmarkListAnnotation[11]).transform.position, ((Component)poseWorldLandmarkListAnnotation[12]).transform.position) - Vector3.Distance(((Component)poseWorldLandmarkListAnnotation[15]).transform.position, ((Component)poseWorldLandmarkListAnnotation[16]).transform.position) < 4f)
			{
				num = 0f;
			}
		}
		else if (((Component)poseWorldLandmarkListAnnotation[16]).transform.position.z <= -2f)
		{
			num = -30f;
			if (Vector3.Distance(((Component)poseWorldLandmarkListAnnotation[11]).transform.position, ((Component)poseWorldLandmarkListAnnotation[12]).transform.position) - Vector3.Distance(((Component)poseWorldLandmarkListAnnotation[15]).transform.position, ((Component)poseWorldLandmarkListAnnotation[16]).transform.position) < 4f)
			{
				num = 0f;
			}
		}
		return Mathf.Abs(num) <= 0f;
	}
}
