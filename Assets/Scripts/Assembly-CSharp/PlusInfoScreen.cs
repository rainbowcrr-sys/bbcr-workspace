using System.Collections;
using UnityEngine;

public class PlusInfoScreen : MonoBehaviour
{
	[SerializeField]
	private GameObject forward;

	[SerializeField]
	private GameObject backward;

	[SerializeField]
	private GameObject cover;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audBaldi;

	[SerializeField]
	private CursorInitiator cursorInitiator;

	[SerializeField]
	private int maxPages = 3;

	private int page = 1;

	[SerializeField]
	private bool musicOnAwake = true;

	private void OnEnable()
	{
		if (musicOnAwake)
		{
			Singleton<MusicManager>.Instance.PlayMidi("Level_1_End", loop: true);
		}
		page = 1;
		ChangePage(0);
		animator.Play("PlusInfo_1", -1, 0f);
	}

	private void OnDisable()
	{
		Singleton<MusicManager>.Instance.StopMidi();
	}

	public void Initialize()
	{
		StartCoroutine(PlayIntro());
		audMan.PlaySingle(audBaldi);
		Singleton<MusicManager>.Instance.StopMidi();
	}

	private IEnumerator PlayIntro()
	{
		float time = 6.2f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		cover.SetActive(value: false);
		Singleton<MusicManager>.Instance.PlayMidi("Level_1_End", loop: true);
		cursorInitiator.enabled = true;
	}

	public void ChangePage(int val)
	{
		page = Mathf.Clamp(page + val, 1, maxPages);
		animator.SetInteger("CurrentPage", page);
		backward.SetActive(value: true);
		forward.SetActive(value: true);
		if (page == 1)
		{
			backward.SetActive(value: false);
		}
		if (page == maxPages)
		{
			forward.SetActive(value: false);
		}
	}

	public void ReturnToMenu()
	{
		Singleton<CoreGameManager>.Instance.Quit();
		AudioListener.pause = false;
		Object.Destroy(base.gameObject);
	}

	public void InitiateSelfDestruct()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		StartCoroutine(SelfDestruct());
	}

	private IEnumerator SelfDestruct()
	{
		yield return null;
		while (Time.timeScale == 0f)
		{
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}
}
