using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameButton : GameButtonBase
{
	[SerializeField]
	private MeshRenderer meshRenderer;

	[SerializeField]
	private Material unPressed;

	[SerializeField]
	private Material pressed;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audPress;

	[SerializeField]
	private SoundObject audUnpress;

	[SerializeField]
	private float resetTime = 0.12f;

	protected override void Pressed(int playerNumber)
	{
		base.Pressed(playerNumber);
		foreach (IButtonReceiver buttonReceiver in buttonReceivers)
		{
			buttonReceiver.ButtonPressed(val: true);
		}
		meshRenderer.sharedMaterial = pressed;
		audMan.PlaySingle(audPress);
		StopAllCoroutines();
		StartCoroutine(Reset());
	}

	public static GameButton BuildInArea(EnvironmentController ec, IntVector2 posA, IntVector2 posB, int buttonRange, GameObject receiver, GameButton buttonPre, System.Random cRng)
	{
		GameButton gameButton = null;
		List<TileController> list = ec.FindNearbyTiles(posA, posB, buttonRange);
		TileController tileController = null;
		while (tileController == null && list.Count > 0)
		{
			int index = cRng.Next(0, list.Count);
			if (!list[index].containsObject && list[index].HasFreeWall)
			{
				tileController = list[index];
			}
			else
			{
				list.RemoveAt(index);
			}
		}
		if (tileController != null)
		{
			gameButton = UnityEngine.Object.Instantiate(buttonPre, tileController.transform);
			gameButton.SetUp(receiver.GetComponent<IButtonReceiver>());
			gameButton.transform.rotation = tileController.RandomFreeDirection(cRng).ToRotation();
			tileController.containsObject = true;
		}
		return gameButton;
	}

	private IEnumerator Reset()
	{
		float time = resetTime;
		while (time >= 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		meshRenderer.sharedMaterial = unPressed;
		audMan.PlaySingle(audUnpress);
	}
}
