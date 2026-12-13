using System.Collections;
using UnityEngine;

public class Trap : EnvironmentObject
{
	private ActivityModifier currentModifier;

	[SerializeField]
	private MovementModifier moveMod;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audTrigger;

	[SerializeField]
	private SpriteRenderer spriteRenderer;

	[SerializeField]
	private Sprite triggeredSprite;

	[SerializeField]
	private MeshRenderer meshRenderer;

	[SerializeField]
	private Material triggeredMaterial;

	[SerializeField]
	private float trapTime = 5f;

	private bool triggered;

	public bool Triggered => triggered;

	private void OnTriggerEnter(Collider other)
	{
		if (!triggered && (other.tag == "Player" || (other.tag == "NPC" && !other.isTrigger)))
		{
			currentModifier = other.GetComponent<ActivityModifier>();
			currentModifier.moveMods.Add(moveMod);
			StartCoroutine(Timer(trapTime));
			triggered = true;
			if (audMan != null)
			{
				audMan.PlaySingle(audTrigger);
			}
			if (spriteRenderer != null)
			{
				spriteRenderer.sprite = triggeredSprite;
			}
			if (meshRenderer != null)
			{
				meshRenderer.sharedMaterial = triggeredMaterial;
			}
		}
	}

	private IEnumerator Timer(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		currentModifier.moveMods.Remove(moveMod);
	}

	public void Set(bool active)
	{
		triggered = !active;
	}
}
