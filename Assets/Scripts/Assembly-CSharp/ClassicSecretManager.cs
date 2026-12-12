using UnityEngine;

public class ClassicSecretManager : BaseGameManager
{
	public GameObject[] nullObjects = new GameObject[0];

	public GameObject[] standardObjects = new GameObject[0];

	public override void BeginPlay()
	{
		base.BeginPlay();
		if (!Singleton<PlayerFileManager>.Instance.flags[4])
		{
			GameObject[] array = nullObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: true);
			}
			array = standardObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
		}
		_ = Singleton<PlayerFileManager>.Instance.authenticMode;
	}

	protected override void Update()
	{
		base.Update();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.stamina = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.staminaMax * 2f;
	}
}
