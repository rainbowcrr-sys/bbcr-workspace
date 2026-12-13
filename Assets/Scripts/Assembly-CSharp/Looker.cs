using System.Collections.Generic;
using UnityEngine;

public class Looker : MonoBehaviour
{
	[SerializeField]
	private NPC npc;

	private Ray ray;

	private RaycastHit[] hits = new RaycastHit[32];

	public List<Transform> _hitTransforms = new List<Transform>();

	[SerializeField]
	private LayerMask layerMask;

	private Vector3 _rayDir;

	public float distance = 10000f;

	[SerializeField]
	private float visibilityBuffer = -0.5f;

	private float _angle;

	private int hitCount;

	private bool[] playerSighted = new bool[4];

	private bool[] playerWasSighted = new bool[4];

	private bool visible;

	private bool wasVisible;

	private bool _castFailed;

	public bool PlayerInSight
	{
		get
		{
			for (int i = 0; i < npc.players.Count; i++)
			{
				if (playerWasSighted[i])
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsVisible => visible;

	private void Update()
	{
		for (int i = 0; i < npc.players.Count; i++)
		{
			playerSighted[i] = false;
		}
		visible = false;
		if (npc.ec.Active)
		{
			for (int j = 0; j < npc.players.Count; j++)
			{
				Raycast(npc.players[j].transform, Mathf.Min((base.transform.position - npc.players[j].transform.position).magnitude, Mathf.Min(distance, npc.ec.MaxRaycast)), out playerSighted[j]);
				if (playerSighted[j])
				{
					_angle = Vector3.Angle(-_rayDir, Singleton<CoreGameManager>.Instance.GetCamera(j).transform.forward);
					float aspectRatio = (float)Singleton<PlayerFileManager>.Instance.resolutionX / (float)Singleton<PlayerFileManager>.Instance.resolutionY;
					float num = Camera.VerticalToHorizontalFieldOfView(Singleton<GlobalCam>.Instance.Cam.fieldOfView, aspectRatio);
					if (_angle <= num / 2f + visibilityBuffer)
					{
						visible = true;
					}
					npc.PlayerInSight(npc.players[j]);
				}
			}
		}
		for (int k = 0; k < npc.players.Count; k++)
		{
			if (playerWasSighted[k])
			{
				if (!playerSighted[k])
				{
					playerWasSighted[k] = false;
					playerSighted[k] = false;
					npc.PlayerLost(npc.players[k]);
				}
			}
			else if (playerSighted[k])
			{
				playerWasSighted[k] = true;
				npc.PlayerSighted(npc.players[k]);
			}
		}
		if (!wasVisible)
		{
			if (visible)
			{
				wasVisible = true;
				npc.Sighted();
			}
		}
		else if (!visible)
		{
			wasVisible = false;
			npc.Unsighted();
		}
	}

	public void Raycast(Transform target, float rayDistance, out bool targetSighted)
	{
		targetSighted = false;
		_castFailed = false;
		if ((base.transform.position - target.position).magnitude > rayDistance)
		{
			_castFailed = true;
			return;
		}
		if ((int)layerMask != ((int)layerMask | (1 << target.gameObject.layer)))
		{
			_castFailed = true;
			return;
		}
		_rayDir = target.position - base.transform.position;
		ray.origin = base.transform.position;
		ray.direction = _rayDir;
		hitCount = Physics.RaycastNonAlloc(ray, hits, Mathf.Min(rayDistance, npc.ec.MaxRaycast), layerMask, QueryTriggerInteraction.Ignore);
		Debug.DrawLine(base.transform.position, base.transform.position + _rayDir.normalized * rayDistance, Color.red);
		_hitTransforms.Clear();
		for (int i = 0; i < hitCount; i++)
		{
			_hitTransforms.Add(hits[i].transform);
			if (!hits[i].transform.CompareTag("Player") && !hits[i].transform.CompareTag("NPC") && hits[i].transform != target)
			{
				_castFailed = true;
				break;
			}
		}
		if (hitCount == 32 && !_castFailed)
		{
			Debug.LogWarning("Looker hit count reached the max of 32 and no blocking objects were detected! The buffer size may need to be increased.");
		}
		if (!_castFailed)
		{
			targetSighted = true;
		}
	}

	public void Blink()
	{
		for (int i = 0; i < npc.players.Count; i++)
		{
			playerWasSighted[i] = false;
		}
	}
}
