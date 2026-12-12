using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Jumprope : MonoBehaviour
{
	[SerializeField]
	private Animator animator;

	[SerializeField]
	private MovementModifier moveMod = new MovementModifier(default, 0f);

	[SerializeField]
	private Canvas ropeCanvas;

	[SerializeField]
	private Canvas textCanvas;

	[SerializeField]
	private CanvasScaler textScaler;

	[SerializeField]
	private TMP_Text instructionsTmp;

	[SerializeField]
	private TMP_Text countTmp;

	public Playtime playtime;

	public PlayerManager player;

	public GameCamera gameCamera;

	private Vector3 initPos;

	[SerializeField]
	private float ropeDelay = 1f;

	[SerializeField]
	private float ropeTime = 0.9f;

	[SerializeField]
	private float jumpBuffer = 0.2f;

	[SerializeField]
	private float initVelocity = 2f;

	[SerializeField]
	private float accel = -2f;

	private float height;

	private float speedModifier = 1f;

	public float maxHeight;

	[SerializeField]
	private int maxJumps = 5;

	[SerializeField]
	private int startVal = 25;

	[SerializeField]
	private int penaltyVal = -5;

	private int jumps;

	private int totalPoints;

	private void Start()
	{
		if (Singleton<CoreGameManager>.Instance.hardMode)
		{
			maxJumps = 10;
			speedModifier = 1.6f;
			animator.speed = 1.6f;
		}
		base.transform.position = player.transform.position;
		initPos = base.transform.position;
		player.plm.am.moveMods.Add(moveMod);
		player.jumpropes.Add(this);
		Singleton<CoreGameManager>.Instance.GetCamera(player.playerNumber).UpdateTargets(base.transform, 24);
		ropeCanvas.worldCamera = Singleton<CoreGameManager>.Instance.GetCamera(player.playerNumber).canvasCam;
		ropeCanvas.transform.SetParent(null);
		ropeCanvas.transform.position = Vector3.zero;
		textCanvas.worldCamera = Singleton<CoreGameManager>.Instance.GetCamera(player.playerNumber).canvasCam;
		textCanvas.transform.SetParent(null);
		textCanvas.transform.position = Vector3.zero;
		if (!Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			textScaler.scaleFactor = Mathf.RoundToInt((float)Singleton<PlayerFileManager>.Instance.resolutionY / 360f);
		}
		instructionsTmp.text = string.Format(Singleton<LocalizationManager>.Instance.GetLocalizedText("Hud_Playtime_Instructions"), Singleton<InputManager>.Instance.GetInputButtonName("Interact"));
		UpdateCount();
		totalPoints = startVal;
		StartCoroutine(RopeTimer());
	}

	private void Update()
	{
		base.transform.position = player.transform.position + Singleton<CoreGameManager>.Instance.GetCamera(0).transform.up * height;
		base.transform.rotation = player.transform.rotation;
		if (Singleton<InputManager>.Instance.GetDigitalInput("Interact", onDown: true) && height <= 0f)
		{
			StartCoroutine(Jump());
		}
		if ((player.transform.position - initPos).magnitude > 10f || player.hidden)
		{
			End(success: false);
		}
	}

	private void RopeDown()
	{
		if (height > jumpBuffer)
		{
			jumps++;
			playtime.Count(jumps);
		}
		else
		{
			jumps = 0;
			playtime.JumpropeHit();
			totalPoints += penaltyVal;
			if (totalPoints < 0)
			{
				totalPoints = 0;
			}
		}
		UpdateCount();
	}

	private void UpdateCount()
	{
		countTmp.text = $"{jumps}/{maxJumps}";
	}

	public void End(bool success)
	{
		player.plm.am.moveMods.Remove(moveMod);
		Singleton<CoreGameManager>.Instance.GetCamera(player.playerNumber).UpdateTargets(null, 24);
		playtime.EndJumprope(success);
		player.jumpropes.Remove(this);
		if (success)
		{
			Singleton<CoreGameManager>.Instance.AddPoints(totalPoints, player.playerNumber, playAnimation: true);
		}
		Object.Destroy(textCanvas.gameObject);
		Object.Destroy(ropeCanvas.gameObject);
		Object.Destroy(base.gameObject);
	}

	private IEnumerator Jump()
	{
		float velocity = initVelocity;
		moveMod.movementMultiplier = 0.25f;
		while (height >= 0f)
		{
			height += velocity * Time.deltaTime + 0.5f * accel * Time.deltaTime * Time.deltaTime * speedModifier;
			velocity += accel * Time.deltaTime * speedModifier;
			if (height > maxHeight)
			{
				maxHeight = height;
			}
			if (height <= 0f)
			{
				break;
			}
			yield return null;
		}
		height = 0f;
		moveMod.movementMultiplier = 0f;
		initPos = base.transform.position;
	}

	private IEnumerator RopeTimer()
	{
		while (jumps < maxJumps)
		{
			float delay = ropeDelay;
			while (delay > 0f)
			{
				delay -= Time.deltaTime * speedModifier;
				yield return null;
			}
			animator.Play("Jumprope", -1, 0f);
			float hitTime = ropeTime;
			while (hitTime > 0f)
			{
				hitTime -= Time.deltaTime * speedModifier;
				yield return null;
			}
			RopeDown();
		}
		while (height > 0f)
		{
			yield return null;
		}
		End(success: true);
	}
}
