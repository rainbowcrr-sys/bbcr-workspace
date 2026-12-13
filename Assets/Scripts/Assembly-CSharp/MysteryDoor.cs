using UnityEngine;

public class MysteryDoor : MonoBehaviour
{
	[SerializeField]
	private StandardDoor door;

	[SerializeField]
	private MeshRenderer cover;

	[SerializeField]
	private GameObject[] doorObjects = new GameObject[0];

	[SerializeField]
	private BoxCollider doorCollider;

	public Door Door => door;

	public MeshRenderer Cover => cover;

	public void HideDoor(bool hide)
	{
		GameObject[] array = doorObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(!hide);
		}
		doorCollider.enabled = !hide;
		Cover.gameObject.SetActive(hide);
	}
}
