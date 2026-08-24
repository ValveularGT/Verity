using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Verity;

public class VerityController : MonoBehaviour
{
	private Transform _bodyTarget;

	private Transform _headTarget;

	private Renderer _renderer;

	private Material _matNormal;

	private Material _matTalk;

	private float _followDistance = 2.5f;

	private float _moveSpeed = 3.5f;

	private float _turnSpeed = 6f;

	private float _groundOffset = 0.2f;

	private const float GroundRayUp = 2.5f;

	private const float GroundRayDistance = 25f;

	private const int GroundMask = -1;

	private const float BaseScale = 13f;

	private const float TalkScaleZ = 23f;

	private readonly float[] _audioSamples = new float[256];

	private bool _crashTriggered;

	private Camera _eye;

	private RenderTexture _eyeRT;

	public bool Frozen { get; set; }

	public RenderTexture EyeTexture => _eyeRT;

	public void Configure(Transform bodyTarget, Transform headTarget, float followDistance, float moveSpeed, float turnSpeed, float lookThreshold, float groundOffset = 0.2f, Material matNormal = null, Material matTalk = null)
	{
		_bodyTarget = bodyTarget;
		_headTarget = headTarget;
		_followDistance = followDistance;
		_moveSpeed = moveSpeed;
		_turnSpeed = turnSpeed;
		_groundOffset = groundOffset;
		_matNormal = matNormal;
		_matTalk = matTalk;
		_renderer = ((Component)this).GetComponentInChildren<Renderer>();
		SetupEye();
	}

	private void SetupEye()
	{
		GameObject val = new GameObject("VerityEye");
		Object.DontDestroyOnLoad((Object)(object)val);
		_eye = val.AddComponent<Camera>();
		_eye.fieldOfView = 90f;
		_eye.nearClipPlane = 0.05f;
		_eye.farClipPlane = 200f;
		((Behaviour)_eye).enabled = false;
		_eyeRT = new RenderTexture(640, 480, 16, (RenderTextureFormat)0);
		_eye.targetTexture = _eyeRT;
	}

	public void SetEyeLive(bool on)
	{
		if ((Object)(object)_eye != (Object)null)
		{
			((Behaviour)_eye).enabled = on;
		}
	}

	public string CaptureViewAsBase64()
	{
		if ((Object)(object)_eye == (Object)null || (Object)(object)_eyeRT == (Object)null || (Object)(object)_bodyTarget == (Object)null)
		{
			return null;
		}
		((Component)_eye).transform.position = ((Component)this).transform.position;
		((Component)_eye).transform.LookAt(_bodyTarget.position + Vector3.up * 0.5f);
		_eye.Render();
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = _eyeRT;
		Texture2D val = new Texture2D(640, 480, (TextureFormat)3, false);
		val.ReadPixels(new Rect(0f, 0f, 640f, 480f), 0, 0);
		val.Apply();
		RenderTexture.active = active;
		byte[] inArray = ImageConversion.EncodeToJPG(val, 50);
		Object.Destroy((Object)(object)val);
		return Convert.ToBase64String(inArray);
	}

	private void OnDestroy()
	{
		if ((Object)(object)_eye != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)_eye).gameObject);
		}
		if ((Object)(object)_eyeRT != (Object)null)
		{
			_eyeRT.Release();
		}
	}

	private void Update()
	{
		if ((Object)(object)_bodyTarget == (Object)null || (Object)(object)_headTarget == (Object)null)
		{
			ResolveTargetsFromGame();
			if ((Object)(object)_bodyTarget == (Object)null)
			{
				return;
			}
		}
		FollowAtGroundLevel();
		FacePlayer();
		AnimateTalking();
		if (Plugin.CurrentStage == VerityStage.Crazy && !_crashTriggered)
		{
			CheckTouch();
		}
		if ((Object)(object)_eye != (Object)null && ((Behaviour)_eye).enabled && (Object)(object)_bodyTarget != (Object)null)
		{
			((Component)_eye).transform.position = ((Component)this).transform.position;
			((Component)_eye).transform.LookAt(_bodyTarget.position + Vector3.up * 0.5f);
		}
	}

	private void ResolveTargetsFromGame()
	{
		GorillaTagger instance = GorillaTagger.Instance;
		if (!((Object)(object)instance == (Object)null))
		{
			_bodyTarget = (((Object)(object)instance.bodyCollider != (Object)null) ? ((Component)instance.bodyCollider).transform : ((Component)instance).transform);
			GameObject obj = GameObject.Find("GorillaPlayer/TurnParent/Main Camera");
			_headTarget = ((obj != null) ? obj.transform : null) ?? (((Object)(object)instance.headCollider != (Object)null) ? ((Component)instance.headCollider).transform : _bodyTarget);
		}
	}

	private void CheckTouch()
	{
		if (!((Object)(object)_bodyTarget == (Object)null) && Vector3.Distance(((Component)this).transform.position, _bodyTarget.position) < 1.5f)
		{
			_crashTriggered = true;
			Plugin.Instance?.TriggerCrashSequence();
		}
	}

	private void FollowAtGroundLevel()
	{
		if (!Frozen)
		{
			Vector3 position = ((Component)this).transform.position;
			bool flag = Plugin.CurrentStage == VerityStage.Crazy;
			Vector3 distanceToPlayer = _bodyTarget.position - position;
			distanceToPlayer.y = 0f;
			float magnitude = distanceToPlayer.magnitude;
			float num = (flag ? 0f : _followDistance);
			float num2 = (flag ? (_moveSpeed * 1.5f) : _moveSpeed);
			if (magnitude > num)
			{
				Vector3 directionToPlayer = distanceToPlayer / Mathf.Max(magnitude, 0.0001f);
				Vector3 targetPosition = flag ? _bodyTarget.position : _bodyTarget.position - directionToPlayer * _followDistance;
				targetPosition.y = position.y;
				Vector3 nextPosition = Vector3.MoveTowards(position, targetPosition, num2 * Time.deltaTime);
				position.x = nextPosition.x;
				position.z = nextPosition.z;
			}
			Vector3 groundCheckOrigin = new Vector3(position.x, position.y + 2.5f, position.z);
			RaycastHit groundHit;
			if (Physics.Raycast(groundCheckOrigin, Vector3.down, out groundHit, 27.5f, -1, (QueryTriggerInteraction)1))
			{
				float groundHeight = groundHit.point.y + _groundOffset;
				float heightAdjustSpeed = groundHeight > position.y ? 20f : 8f;
				position.y = Mathf.Lerp(position.y, groundHeight, heightAdjustSpeed * Time.deltaTime);
			}
			((Component)this).transform.position = position;
		}
	}

	private void FacePlayer()
	{
		Vector3 directionToHead = _headTarget.position - ((Component)this).transform.position;
		if (directionToHead.sqrMagnitude >= 0.0001f)
		{
			Quaternion targetRotation = Quaternion.LookRotation(directionToHead) * Quaternion.Euler(-90f, 90f, 0f);
			((Component)this).transform.rotation = Quaternion.Slerp(((Component)this).transform.rotation, targetRotation, _turnSpeed * Time.deltaTime);
		}
	}

	private void AnimateTalking()
	{
		AudioSource component = ((Component)this).GetComponent<AudioSource>();
		Vector3 localScale = ((Component)this).transform.localScale;
		bool flag = false;
		if ((Object)(object)component != (Object)null && component.isPlaying)
		{
			component.GetOutputData(_audioSamples, 0);
			float num = 0f;
			float[] audioSamples = _audioSamples;
			foreach (float num2 in audioSamples)
			{
				num += num2 * num2;
			}
			float num3 = Mathf.Sqrt(num / (float)_audioSamples.Length);
			float num4 = Mathf.Clamp01(num3 * 8f);
			float num5 = Mathf.Lerp(13f, 23f, num4);
			localScale.z = Mathf.Lerp(localScale.z, num5, 25f * Time.deltaTime);
			flag = num4 > 0.1f;
		}
		else
		{
			localScale.z = 13f;
		}
		((Component)this).transform.localScale = localScale;
		if ((Object)(object)_renderer != (Object)null && (Object)(object)_matNormal != (Object)null && (Object)(object)_matTalk != (Object)null)
		{
			_renderer.material = (flag ? _matTalk : _matNormal);
		}
	}
}
