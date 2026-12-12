using System.Collections;
using UnityEngine;

public class TapePlayer : MonoBehaviour, IItemAcceptor
{
	[SerializeField]
	private Items requiredItem = Items.Tape;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject beep;

	[SerializeField]
	private SpriteRenderer spriteToChange;

	[SerializeField]
	private Sprite usedSprite;

	[SerializeField]
	private float time = 30f;

	[SerializeField]
	private bool changeOnUse;

	private bool active;

	public void InsertItem(PlayerManager player, EnvironmentController ec)
	{
		ec.MakeSilent(time);
		audMan.PlaySingle(beep);
		active = true;
		StartCoroutine(Cooldown());
		if (changeOnUse)
		{
			spriteToChange.sprite = usedSprite;
		}
		if (ec.GetBaldi() != null)
		{
			ec.GetBaldi().Distract();
		}
	}

	public bool ItemFits(Items checkItem)
	{
		if (requiredItem == checkItem)
		{
			return !active;
		}
		return false;
	}

	private IEnumerator Cooldown()
	{
		while (audMan.IsPlaying)
		{
			yield return null;
		}
		active = false;
	}
}
