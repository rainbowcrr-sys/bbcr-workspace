using UnityEngine;

public class Item : MonoBehaviour
{
	protected PlayerManager pm;

	public virtual bool Use(PlayerManager pm)
	{
		Object.Destroy(base.gameObject);
		return false;
	}
}
