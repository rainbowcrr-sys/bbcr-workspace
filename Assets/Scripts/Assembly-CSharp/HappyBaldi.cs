using System.Collections;
using UnityEngine;

public class HappyBaldi : MonoBehaviour
{
	[SerializeField]
	private Animator animator;

	[SerializeField]
	private SpriteRenderer sprite;

	[SerializeField]
	private EnvironmentController ec;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audIntro;

	[SerializeField]
	private SoundObject audHere;

	[SerializeField]
	private SoundObject[] audCountdown = new SoundObject[10];

	private bool activated;

	public EnvironmentController Ec
	{
		get
		{
			return ec;
		}
		set
		{
			ec = value;
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
			animator.Play("BAL_Wave", -1, 0f);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player" && !activated)
		{
			Activate();
		}
	}

	private void Activate()
	{
		activated = true;
		StartCoroutine(SpawnWait());
	}

	public void PlayIntroAudio()
	{
		audMan.PlaySingle(audIntro);
	}

	private IEnumerator SpawnWait()
	{
		yield return null;
		float time = 1f;
		int count = 9;
		while (audMan.IsPlaying || Singleton<CoreGameManager>.Instance.Paused)
		{
			yield return null;
		}
		while (count >= 0)
		{
			audMan.QueueAudio(audCountdown[count]);
			if (Random.value * 100f < 1f)
			{
				animator.Play("BAL_CountPeek", -1, 0f);
			}
			else
			{
				animator.Play("BAL_CountNormal", -1, 0f);
			}
			while (time > 0f)
			{
				time -= Time.deltaTime * ec.NpcTimeScale * 0.5f;
				yield return null;
			}
			count--;
			time = 1f;
		}
		audMan.QueueAudio(audHere);
		yield return null;
		while (audMan.IsPlaying || Singleton<CoreGameManager>.Instance.Paused)
		{
			yield return null;
		}
		Singleton<MusicManager>.Instance.StopMidi();
		Singleton<BaseGameManager>.Instance.BeginSpoopMode();
		ec.SpawnNPCs();
		if (Singleton<CoreGameManager>.Instance.currentMode == Mode.Main)
		{
			ec.GetBaldi().transform.position = base.transform.position;
		}
		else if (Singleton<CoreGameManager>.Instance.currentMode == Mode.Free)
		{
			ec.GetBaldi().Despawn();
		}
		ec.StartEventTimers();
		sprite.enabled = false;
		Object.Destroy(base.gameObject);
	}
}
