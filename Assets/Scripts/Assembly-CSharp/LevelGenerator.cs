using System.Collections;
using UnityEngine;

public class LevelGenerator : LevelBuilder
{
	public override void StartGenerate()
	{
		base.StartGenerate();
		StartCoroutine(Generate());
	}

	public IEnumerator Generate()
	{
		Debug.Log("The random level generator has been removed from this version of the game. Please check out Baldi's Basics Plus for randomly generated chaos!");
		yield return null;
	}
}
