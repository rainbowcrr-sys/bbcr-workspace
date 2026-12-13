using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
	[SerializeField]
	private Character character;

	[SerializeField]
	protected Navigator navigator;

	[SerializeField]
	private PosterObject poster;

	public EnvironmentController ec;

	public Looker looker;

	public Collider[] baseTrigger = new Collider[0];

	public GameObject spriteBase;

	public SpriteRenderer[] spriteRenderer = new SpriteRenderer[0];

	public List<PlayerManager> players = new List<PlayerManager>();

	public List<RoomCategory> spawnableRooms = new List<RoomCategory>
	{
		RoomCategory.Class,
		RoomCategory.Faculty,
		RoomCategory.Hall,
		RoomCategory.Office
	};

	private IEnumerator guiltTimer;

	private MaterialPropertyBlock _propertyBlock;

	private List<PlayerDetour> playerDetours = new List<PlayerDetour>();

	private string brokenRule;

	private Vector3 afterDetourTarget;

	private float guiltTime;

	private int disables;

	private int normalLayer;

	public bool controlOverride;

	[SerializeField]
	protected bool ignorePlayerOnSpawn;

	[SerializeField]
	protected bool ignoreBelts;

	protected bool aggroed;

	protected bool disobeying;

	protected bool onDetour;

	protected bool returningFromDetour;

	public Navigator Navigator => navigator;

	public Character Character => character;

	public bool Aggroed => aggroed;

	public PosterObject Poster => poster;

	public bool Disobeying => disobeying;

	public string BrokenRule => brokenRule;

	public bool IgnorePlayerOnSpawn => ignorePlayerOnSpawn;

	public bool IgnoreBelts => ignoreBelts;

	private void Awake()
	{
		normalLayer = base.gameObject.layer;
	}

	public virtual void Initialize()
	{
	}

	public virtual float DistanceCheck(float val)
	{
		return val;
	}

	public virtual void DestinationEmpty()
	{
		if (onDetour)
		{
			if (playerDetours.Count > 0)
			{
				onDetour = false;
				TargetPlayer(afterDetourTarget);
			}
			else
			{
				onDetour = false;
				TargetPosition(afterDetourTarget);
				returningFromDetour = true;
			}
		}
		else
		{
			returningFromDetour = false;
		}
	}

	public virtual void Hear(Vector3 position, int value)
	{
	}

	public virtual void PlayerInSight(PlayerManager player)
	{
	}

	public virtual void PlayerSighted(PlayerManager player)
	{
	}

	public virtual void PlayerLost(PlayerManager player)
	{
	}

	public virtual void TargetPosition(Vector3 target)
	{
		onDetour = false;
		returningFromDetour = false;
		Navigator.FindPath(base.transform.position, target);
	}

	public virtual void TargetPlayer(Vector3 playerPosition)
	{
		returningFromDetour = false;
		if (!onDetour)
		{
			Vector3 targetPos = Vector3.zero;
			bool success = false;
			for (int i = 0; i < playerDetours.Count; i++)
			{
				targetPos = playerDetours[i].GetPosition(base.transform.position, out success);
				if (success)
				{
					break;
				}
			}
			if (success)
			{
				Navigator.FindPath(base.transform.position, targetPos);
				onDetour = true;
				afterDetourTarget = playerPosition;
			}
			else
			{
				Navigator.FindPath(base.transform.position, playerPosition);
			}
		}
		else
		{
			afterDetourTarget = playerPosition;
		}
	}

	public virtual void WanderRandom()
	{
		ClearDetourState();
		navigator.WanderRandom();
	}

	public virtual void WanderRounds()
	{
		ClearDetourState();
		navigator.WanderRounds();
	}

	public virtual void ClearDetourState()
	{
		onDetour = false;
		returningFromDetour = false;
	}

	protected void SetGuilt(float time, string rule)
	{
		if (disobeying)
		{
			guiltTime = time;
			brokenRule = rule;
			return;
		}
		disobeying = true;
		guiltTime = time;
		brokenRule = rule;
		guiltTimer = GuiltTimer();
		StartCoroutine(guiltTimer);
	}

	private IEnumerator GuiltTimer()
	{
		while (guiltTime > 0f)
		{
			guiltTime -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		ClearGuilt();
	}

	public void ClearGuilt()
	{
		disobeying = false;
	}

	public virtual void Sighted()
	{
	}

	public virtual void Unsighted()
	{
	}

	public virtual void Despawn()
	{
		ec.Npcs.Remove(this);
		Object.Destroy(base.gameObject);
	}

	public virtual void SetSpriteRotation(float degrees)
	{
		if (_propertyBlock == null)
		{
			_propertyBlock = new MaterialPropertyBlock();
		}
		SpriteRenderer[] array = spriteRenderer;
		foreach (SpriteRenderer obj in array)
		{
			obj.GetPropertyBlock(_propertyBlock);
			_propertyBlock.SetFloat("_SpriteRotation", degrees);
			obj.SetPropertyBlock(_propertyBlock);
		}
		spriteBase.transform.eulerAngles = Vector3.forward * degrees;
	}

	public void DisableCollision(bool disable)
	{
		if (disable)
		{
			disables++;
			base.gameObject.layer = 19;
			return;
		}
		disables--;
		if (disables <= 0)
		{
			base.gameObject.layer = normalLayer;
			disables = 0;
		}
	}

	public void AddDetour(PlayerDetour detour)
	{
		int num = 0;
		for (num = 0; num < playerDetours.Count && detour.priority < playerDetours[num].priority; num++)
		{
		}
		playerDetours.Insert(num, detour);
	}

	public void RemoveDetour(PlayerDetour detour)
	{
		playerDetours.Remove(detour);
	}

	public bool ContainsDetour(PlayerDetour detour)
	{
		return playerDetours.Contains(detour);
	}
}
