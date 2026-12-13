using System.Collections.Generic;
using UnityEngine;

public class MoveModsManager
{
	private List<MovementModifier> moveMods = new List<MovementModifier>();

	private List<Transform> transforms = new List<Transform>();

	public int Count
	{
		get
		{
			for (int i = 0; i < moveMods.Count; i++)
			{
				if (transforms[i] == null)
				{
					transforms.RemoveAt(i);
					moveMods.RemoveAt(i);
					i--;
				}
			}
			return moveMods.Count;
		}
	}

	public Transform trans(int val)
	{
		return transforms[val];
	}

	public MovementModifier moveMod(int val)
	{
		return moveMods[val];
	}

	public void AddMoveMod(Transform transform)
	{
		transforms.Add(transform);
		moveMods.Add(new MovementModifier(Vector3.zero, 1f));
		transform.GetComponent<ActivityModifier>().moveMods.Add(moveMods[moveMods.Count - 1]);
	}

	public void Remove(Transform transform)
	{
		for (int i = 0; i < transforms.Count; i++)
		{
			if (transforms[i] == transform)
			{
				transform.GetComponent<ActivityModifier>().moveMods.Remove(moveMods[i]);
				transforms.RemoveAt(i);
				moveMods.RemoveAt(i);
				i--;
			}
		}
	}

	public void RemoveAll()
	{
		while (moveMods.Count > 0)
		{
			moveMods.RemoveAt(0);
			transforms.RemoveAt(0);
		}
	}
}
