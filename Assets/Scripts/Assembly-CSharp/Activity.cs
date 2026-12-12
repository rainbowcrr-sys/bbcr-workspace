using System.Collections;
using UnityEngine;

public class Activity : MonoBehaviour
{
	[SerializeField]
	protected Notebook notebook;

	public RoomController room;

	[SerializeField]
	protected ColliderGroup trigger;

	[SerializeField]
	protected AudioManager audMan;

	[SerializeField]
	protected SoundObject audRespawn;

	[SerializeField]
	protected float baldiPause = 1f;

	protected bool completed;

	protected bool corrupted;

	protected bool bonusMode;

	public bool IsCompleted => completed;

	public bool Corrupted => corrupted;

	public bool InBonusMode => bonusMode;

	public virtual void Completed(int player, bool correct, Activity activity)
	{
		Completed(player);
		completed = true;
		Singleton<BaseGameManager>.Instance.ActivityCompleted(correct, activity);
	}

	public virtual void Completed(int player)
	{
		if (!bonusMode)
		{
			notebook.gameObject.SetActive(value: true);
			notebook.Hide(hide: false);
		}
	}

	public void SetNotebook(Notebook val)
	{
		notebook = val;
		val.activity = this;
	}

	public virtual void ReInit()
	{
		if (notebook.icon != null && !bonusMode)
		{
			notebook.icon.sprite.enabled = true;
		}
	}

	public virtual void Corrupt(bool val)
	{
		corrupted = val;
	}

	public virtual void SetBonusMode(bool val)
	{
		bonusMode = val;
	}

	public virtual void StartResetTimer(float time)
	{
		StartCoroutine(ResetTimer(time));
	}

	private IEnumerator ResetTimer(float time)
	{
		while (time > 0f)
		{
			if (!trigger.HasPlayer)
			{
				time -= Time.deltaTime * room.ec.EnvironmentTimeScale;
			}
			yield return null;
		}
		ReInit();
		audMan.PlaySingle(audRespawn);
	}
}
