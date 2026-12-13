using UnityEngine;

public class KickEndManager : BaseGameManager
{
	private new void Update()
	{
		Singleton<MusicManager>.Instance.StopMidi();
	}

	public override void Initialize()
	{
		if (Singleton<CoreGameManager>.Instance.currentMode == Mode.Free)
		{
			Object.Destroy(Singleton<ElevatorScreen>.Instance.gameObject);
			Singleton<CoreGameManager>.Instance.Quit();
			Object.Destroy(base.gameObject);
		}
		else
		{
			Singleton<CoreGameManager>.Instance.SpawnPlayers(ec);
			Singleton<CoreGameManager>.Instance.readyToStart = true;
		}
	}

	public override void BeginPlay()
	{
		Time.timeScale = 1f;
		AudioListener.pause = false;
	}
}
