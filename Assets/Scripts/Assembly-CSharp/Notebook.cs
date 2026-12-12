using UnityEngine;

public class Notebook : MonoBehaviour, IClickable<int>
{
	[SerializeField]
	private SpriteRenderer sprite;

	[SerializeField]
	private SphereCollider sphereCollider;

	[SerializeField]
	private Sprite[] sprites = new Sprite[0];

	public Activity activity;

	public MapIcon iconPre;

	public MapIcon icon;

	private void Start()
	{
		sprite.sprite = sprites[Random.Range(0, sprites.Length)];
	}

	public void Clicked(int player)
	{
		Hide(hide: true);
		Singleton<BaseGameManager>.Instance.CollectNotebook(this);
		Singleton<CoreGameManager>.Instance.GetPlayer(player).plm.AddStamina(Singleton<CoreGameManager>.Instance.GetPlayer(player).plm.staminaMax, limited: true);
	}

	public void Hide(bool hide)
	{
		if (hide)
		{
			sprite.gameObject.SetActive(value: false);
			sphereCollider.enabled = false;
			if (icon != null)
			{
				icon.sprite.enabled = false;
			}
		}
		else
		{
			sprite.gameObject.SetActive(value: true);
			sphereCollider.enabled = true;
			if (icon != null)
			{
				icon.sprite.enabled = true;
			}
		}
	}
}
