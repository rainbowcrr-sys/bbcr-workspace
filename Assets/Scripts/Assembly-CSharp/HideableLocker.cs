using System.Collections;
using UnityEngine;

public class HideableLocker : MonoBehaviour, IClickable<int>, IItemAcceptor
{
	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audSlam;

	[SerializeField]
	private Canvas hud;

	[SerializeField]
	private Transform cameraTransform;

	[SerializeField]
	private Transform targetTransform;

	[SerializeField]
	private float guiltTime = 1f;

	[SerializeField]
	[Range(0f, 127f)]
	private int noiseVal = 78;

	[SerializeField]
	[Range(0f, 127f)]
	private int noSqueeUses = 3;

	private int quietUses;

	private bool quiet;

	public void Clicked(int player)
	{
		Singleton<CoreGameManager>.Instance.GetPlayer(player).Hide(val: true);
		Singleton<CoreGameManager>.Instance.GetCamera(player).UpdateTargets(cameraTransform, 20);
		StartCoroutine(CameraReset(Singleton<CoreGameManager>.Instance.GetPlayer(player)));
		if (!quiet)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(player).ec.MakeNoise(targetTransform.position, noiseVal);
			audMan.PlaySingle(audSlam);
		}
		hud.gameObject.SetActive(value: true);
		hud.worldCamera = Singleton<CoreGameManager>.Instance.GetCamera(player).canvasCam;
	}

	private IEnumerator CameraReset(PlayerManager player)
	{
		Vector3 pos = player.transform.position;
		yield return null;
		while (player.hidden)
		{
			if (!quiet)
			{
				player.ec.MakeNoise(targetTransform.position, noiseVal);
			}
			if (!Singleton<CoreGameManager>.Instance.Paused && (Singleton<InputManager>.Instance.GetDigitalInput("Interact", onDown: true) || player.transform.position != pos))
			{
				player.Hide(val: false);
			}
			if (Singleton<CoreGameManager>.Instance.Paused)
			{
				hud.gameObject.SetActive(value: false);
			}
			else
			{
				hud.gameObject.SetActive(value: true);
			}
			yield return null;
		}
		if (!quiet)
		{
			player.ec.MakeNoise(targetTransform.position, noiseVal);
			audMan.PlaySingle(audSlam);
		}
		quietUses--;
		if (quietUses <= 0)
		{
			quiet = false;
			quietUses = 0;
		}
		Singleton<CoreGameManager>.Instance.GetCamera(player.playerNumber).UpdateTargets(null, 20);
		hud.gameObject.SetActive(value: false);
		player.RuleBreak("Lockers", guiltTime);
	}

	public void InsertItem(PlayerManager player, EnvironmentController ec)
	{
		MakeQuiet();
	}

	public bool ItemFits(Items item)
	{
		return item == Items.Wd40;
	}

	public void MakeQuiet()
	{
		quiet = true;
		quietUses += noSqueeUses;
	}
}
