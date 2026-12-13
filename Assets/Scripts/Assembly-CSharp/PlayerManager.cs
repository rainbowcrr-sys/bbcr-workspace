using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
	public delegate void PlayerTeleportedFunction(PlayerManager player, Vector3 pos, Vector3 positionDelta);

	public PlayerTeleportedFunction onPlayerTeleport;

	public EnvironmentController ec;

	public ItemManager itm;

	public PlayerMovement plm;

	public PlayerClick pc;

	[SerializeField]
	private ActivityModifier am;

	public List<Jumprope> jumpropes = new List<Jumprope>();

	public List<CameraModifier> camMods = new List<CameraModifier>();

	private float playerTimeScale = 1f;

	public static int playerCount;

	private int tags;

	private int hides;

	public int playerNumber;

	public string ruleBreak;

	private float guiltTime;

	public bool disobeying;

	public bool invincible;

	public bool hidden;

	public bool tagged;

	public bool reversed;

	public float PlayerTimeScale
	{
		get
		{
			return playerTimeScale;
		}
		set
		{
			playerTimeScale = value;
		}
	}

	public bool Disobeying => disobeying;

	public ActivityModifier Am => am;

	public bool Tagged => tagged;

	private void Update()
	{
		if (Singleton<InputManager>.Instance.GetDigitalInput("Pause", onDown: true))
		{
			Singleton<CoreGameManager>.Instance.Pause(openScreen: true);
		}
		if (guiltTime > 0f)
		{
			guiltTime -= Time.deltaTime * playerTimeScale;
		}
		else if (disobeying)
		{
			disobeying = false;
			guiltTime = 0f;
		}
	}

	public void RuleBreak(string rule, float linger)
	{
		if (linger >= guiltTime)
		{
			ruleBreak = rule;
			disobeying = true;
			guiltTime = linger;
		}
	}

	public void ClearGuilt()
	{
		ruleBreak = "";
		disobeying = false;
		guiltTime = 0f;
	}

	public void Hide(bool val)
	{
		if (val)
		{
			hides++;
			base.gameObject.layer = 19;
			pc.enabled = !val;
			hidden = val;
			return;
		}
		hides--;
		if (hides <= 0)
		{
			base.gameObject.layer = 16;
			if (hides < 0)
			{
				hides = 0;
			}
			pc.enabled = !val;
			hidden = val;
		}
	}

	public void Teleport(Vector3 pos)
	{
		pos.y = plm.height;
		onPlayerTeleport?.Invoke(this, pos, pos - base.transform.position);
		base.transform.position = pos;
	}

	public void SetNametag(bool state)
	{
		if (state)
		{
			tagged = true;
			tags++;
			return;
		}
		tags--;
		if (tags <= 0)
		{
			tagged = false;
			if (tags < 0)
			{
				tags = 0;
			}
		}
	}

	public void Reverse()
	{
		reversed = !reversed;
	}
}
