using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ItemAcceptor : MonoBehaviour, IItemAcceptor
{
	public UnityEvent OnInsert;

	[SerializeField]
	private List<Items> acceptibleItems = new List<Items>();

	public void InsertItem(PlayerManager player, EnvironmentController ec)
	{
		OnInsert.Invoke();
	}

	public bool ItemFits(Items item)
	{
		if (acceptibleItems.Contains(item))
		{
			return true;
		}
		return false;
	}
}
