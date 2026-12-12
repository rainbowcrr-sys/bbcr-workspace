using System.Collections;
using UnityEngine;

public class ITM_Nametag : Item
{
	[SerializeField]
	private Canvas canvas;

	[SerializeField]
	private float setTime = 30f;

	public override bool Use(PlayerManager pm)
	{
		pm.SetNametag(state: true);
		base.pm = pm;
		canvas.worldCamera = Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).canvasCam;
		StartCoroutine(Timer(setTime));
		return true;
	}

	private IEnumerator Timer(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * pm.PlayerTimeScale;
			yield return null;
		}
		pm.SetNametag(state: false);
		Object.Destroy(base.gameObject);
	}
}
