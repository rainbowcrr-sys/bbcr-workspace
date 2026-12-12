using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassicBaseManager : BaseGameManager
{
	public YCTP yctpPre;

	private YCTP currentYctp;

	[SerializeField]
	private GameObject lightBuzzPre;

	public ItemObject quarterItemObject;

	public Pickup itemPre;

	public bool spoopMode;

	public bool secretAvailable = true;

	public bool corruptMath;

	public bool gameFinished;

	public bool endless;

	protected Color[,] originalColors = new Color[0, 0];

	public bool MathCorrupted
	{
		get
		{
			if (corruptMath)
			{
				if (foundNotebooks != 2)
				{
					return !Singleton<CoreGameManager>.Instance.hardMode;
				}
				return true;
			}
			return false;
		}
	}

	public virtual void ActivateSpoopMode()
	{
		IntVector2 intVector = default;
		IntVector2 position = default;
		intVector.x = Random.Range(6, 20);
		intVector.z = Random.Range(3, 31);
		bool flag = false;
		for (int i = intVector.x; i < intVector.x + 8; i++)
		{
			for (int j = intVector.z; j < intVector.z + 8; j++)
			{
				position.x = i;
				position.z = j;
				if (ec.TileFromPos(position) != null && ec.TileFromPos(position).hasLight && !ec.TileFromPos(position).permanentLight)
				{
					ec.SetLight(on: false, ec.TileFromPos(position));
					ec.TileFromPos(position).hasLight = false;
					flag = true;
				}
			}
		}
		if (flag)
		{
			Vector3 position2 = new Vector3
			{
				x = intVector.x * 10 + 5,
				z = intVector.z * 10 + 5
			};
			Object.Instantiate(lightBuzzPre).transform.position = position2;
		}
		StartCoroutine(SpoopSoundDelay());
	}

	private IEnumerator SpoopSoundDelay()
	{
		yield return null;
		ec.MakeNoise(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position, 0);
	}

	public virtual void SpawnQuarter()
	{
	}

	public void SpawnHallQuarter()
	{
		List<TileController> list = ec.mainHall.AllTilesNoGarbage(includeOffLimits: false, includeWithObjects: false);
		TileController tileController = null;
		while (tileController == null)
		{
			int index = Random.Range(0, list.Count);
			if (list[index].position.z < 15)
			{
				list.RemoveAt(index);
			}
			else
			{
				tileController = list[index];
			}
		}
		Pickup pickup = Object.Instantiate(itemPre, tileController.transform);
		pickup.item = quarterItemObject;
		pickup.transform.localPosition = Vector3.up * 5f;
	}

	protected IEnumerator LightChanger(List<TileController> lights, bool on, float delay)
	{
		float time = delay;
		while (lights.Count > 0)
		{
			while (time > 0f)
			{
				time -= Time.deltaTime;
				yield return null;
			}
			time = delay;
			int index = Random.Range(0, lights.Count);
			originalColors[lights[index].position.x, lights[index].position.z] = lights[index].lightColor;
			lights[index].lightColor = Color.red;
			ec.SetLight(on, lights[index]);
			lights.RemoveAt(index);
		}
	}

	protected virtual void OpenNotebook()
	{
		currentYctp = Object.Instantiate(yctpPre);
		currentYctp.Initialize(this);
		Singleton<GlobalCam>.Instance.FadeIn(UiTransition.Dither, 0.01666667f);
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			Singleton<CoreGameManager>.Instance.authenticScreen.gameObject.SetActive(value: false);
		}
		if (!Singleton<CoreGameManager>.Instance.hardMode)
		{
			AudioListener.pause = true;
			Time.timeScale = 0f;
		}
		else
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).PlayerTimeScale = 0f;
		}
		Singleton<CoreGameManager>.Instance.disablePause = true;
	}

	public override void EndGame(Transform player, Baldi baldi, bool fieldTrip)
	{
		base.EndGame(player, baldi, fieldTrip);
		if (currentYctp != null)
		{
			Object.Destroy(currentYctp.gameObject);
		}
	}

	protected void CheckForNullUnlock()
	{
		if (!Singleton<CoreGameManager>.Instance.mirrorMode || !Singleton<CoreGameManager>.Instance.lightsOut || !Singleton<CoreGameManager>.Instance.hardMode)
		{
			return;
		}
		if (!Singleton<PlayerFileManager>.Instance.flags[0] && !Singleton<PlayerFileManager>.Instance.CheatsActive)
		{
			Singleton<PlayerFileManager>.Instance.flags[0] = true;
			Singleton<PlayerFileManager>.Instance.revealUnlock = true;
			if (Singleton<PlayerFileManager>.Instance.flags[4])
			{
				Singleton<PlayerFileManager>.Instance.unlockString = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_UnlockNotif") + Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_GlitchStyleUnlock");
			}
			else
			{
				Singleton<PlayerFileManager>.Instance.unlockString = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_UnlockNotif") + "NULL";
			}
			Singleton<PlayerFileManager>.Instance.Save();
		}
		Singleton<AchievementManager>.Instance.Set(Achievement.allFun, status: true);
	}
}
