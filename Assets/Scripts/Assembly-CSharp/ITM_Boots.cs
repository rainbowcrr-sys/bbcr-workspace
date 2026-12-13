using System.Collections;
using UnityEngine;

public class ITM_Boots : Item
{
	[SerializeField]
	private Canvas canvas;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private float setTime = 15f;

	public override bool Use(PlayerManager pm)
	{
		pm.plm.addendImmune = true;
		base.pm = pm;
		canvas.worldCamera = Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).canvasCam;
		StartCoroutine(Timer(setTime));
		return true;
	}

	private IEnumerator Timer(float time)
	{
		time = setTime;
		while (time > 0f)
		{
			time -= Time.deltaTime * pm.PlayerTimeScale;
			yield return null;
		}
		pm.plm.addendImmune = false;
		animator.Play("Up", -1, 0f);
		time = 2f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}
}
