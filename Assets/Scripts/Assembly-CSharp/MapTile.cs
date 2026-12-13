using UnityEngine;

public class MapTile : MonoBehaviour
{
	public IntVector2 position;

	[SerializeField]
	private SpriteRenderer spriteRenderer;

	private bool found;

	public SpriteRenderer SpriteRenderer => spriteRenderer;

	public bool Found => found;

	public void Find(Map map)
	{
		found = true;
		base.gameObject.SetActive(value: true);
		map.foundTiles[position.x, position.z] = true;
	}
}
