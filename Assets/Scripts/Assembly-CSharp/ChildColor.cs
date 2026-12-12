using UnityEngine;
using UnityEngine.UI;

public class ChildColor : MonoBehaviour
{
	[SerializeField]
	private Image[] image = new Image[0];

	public Color color;

	private void Update()
	{
		Image[] array = image;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].color = color;
		}
	}
}
