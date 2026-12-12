using System.Collections.Generic;
using UnityEngine;

public class NullBlocker : MonoBehaviour
{
	private ClassicNullManager cnm;

	private TileController currentTile;

	[SerializeField]
	private GameObject block;

	[SerializeField]
	private Animator animator;

	private List<Direction> availableDirs = new List<Direction>();

	private float timeLeft = 1f;

	private bool entered;

	private bool blocked;

	private void Update()
	{
		if (entered)
		{
			timeLeft -= Time.deltaTime;
			if (timeLeft <= 0f)
			{
				cnm.BlockerDespawned(currentTile);
				Object.Destroy(base.gameObject);
			}
		}
	}

	public void Init(TileController tile, ClassicNullManager cnm)
	{
		this.cnm = cnm;
		availableDirs.AddRange(tile.AllOpenNavDirections);
		currentTile = tile;
	}

	public void Block(Direction dir)
	{
		if (!blocked)
		{
			availableDirs.Remove(dir);
			if (availableDirs.Count > 0)
			{
				Direction direction = availableDirs[Random.Range(0, availableDirs.Count)];
				block.SetActive(value: true);
				animator.Play("Block", -1, 0f);
				block.transform.rotation = direction.ToRotation();
				blocked = true;
			}
		}
	}

	public void PlayerIn()
	{
		timeLeft = 1f;
		entered = true;
	}
}
