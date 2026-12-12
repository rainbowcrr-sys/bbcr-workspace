using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gum : MonoBehaviour
{
	public static List<Gum> playerGum = new List<Gum>();

	public EnvironmentController ec;

	public Beans beans;

	[SerializeField]
	private GameObject flyingSprite;

	[SerializeField]
	private GameObject groundedSprite;

	[SerializeField]
	private float speed = 10f;

	[SerializeField]
	private float setTime = 10f;

	[SerializeField]
	private MovementModifier moveMod = new MovementModifier(Vector3.zero, 0.1f);

	[SerializeField]
	private MovementModifier playerMod = new MovementModifier(Vector3.zero, 0.25f);

	[SerializeField]
	private LayerMaskObject layerMask;

	[SerializeField]
	private Collider collider;

	[SerializeField]
	private Canvas canvas;

	private ActivityModifier actMod;

	private bool hidden = true;

	private bool cut;

	public bool Hidden => hidden;

	public Collider Collider => collider;

	private void Update()
	{
		if (!hidden)
		{
			if (collider.enabled)
			{
				base.transform.position += base.transform.forward * speed * Time.deltaTime * ec.EnvironmentTimeScale;
			}
			else
			{
				base.transform.position = actMod.transform.position;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!layerMask.Contains(base.gameObject.layer))
		{
			return;
		}
		if (other.tag == "Player" || (other.tag == "NPC" && other.isTrigger))
		{
			actMod = other.GetComponent<ActivityModifier>();
			collider.enabled = false;
			flyingSprite.SetActive(value: false);
			groundedSprite.SetActive(value: true);
			StartCoroutine(Timer(setTime));
			if (other.CompareTag("Player"))
			{
				actMod.moveMods.Add(playerMod);
				canvas.gameObject.SetActive(value: true);
				canvas.worldCamera = Singleton<CoreGameManager>.Instance.GetCamera(other.GetComponent<PlayerManager>().playerNumber).canvasCam;
				playerGum.Add(this);
				beans.PlayPlayer();
			}
			else
			{
				actMod.moveMods.Add(moveMod);
				beans.PlayNPC();
			}
		}
		else if (!other.isTrigger && other.gameObject.layer != 2)
		{
			Hide();
		}
	}

	private IEnumerator Timer(float time)
	{
		while (time > 0f && !cut)
		{
			time -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		cut = false;
		actMod.moveMods.Remove(moveMod);
		actMod.moveMods.Remove(playerMod);
		playerGum.Remove(this);
		Hide();
	}

	public void Reset()
	{
		hidden = false;
		StopAllCoroutines();
		flyingSprite.SetActive(value: true);
		groundedSprite.SetActive(value: false);
		collider.enabled = true;
		canvas.gameObject.SetActive(value: false);
		if (actMod != null)
		{
			actMod.moveMods.Remove(moveMod);
		}
	}

	public void Hide()
	{
		hidden = true;
		flyingSprite.SetActive(value: false);
		groundedSprite.SetActive(value: false);
		collider.enabled = false;
		canvas.gameObject.SetActive(value: false);
	}

	public void Cut()
	{
		cut = true;
	}

	private void OnDisable()
	{
		playerGum.Remove(this);
	}
}
