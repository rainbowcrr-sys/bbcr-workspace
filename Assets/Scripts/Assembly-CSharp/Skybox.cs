using UnityEngine;

public class Skybox : MonoBehaviour
{
	public Material skyboxMat;

	private Material verticalMat;

	private Material horizontalMat;

	[SerializeField]
	private MeshRenderer[] verticalMesh;

	[SerializeField]
	private MeshRenderer[] horizontalMesh;

	public void InitializeMaterials(Texture tex, int sizeX, int sizeZ)
	{
		verticalMat = new Material(skyboxMat);
		verticalMat.SetTexture("_MainTex", tex);
		verticalMat.SetFloat("_Tiling", sizeZ);
		horizontalMat = new Material(verticalMat);
		horizontalMat.SetFloat("_Tiling", sizeX);
		MeshRenderer[] array = verticalMesh;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sharedMaterial = verticalMat;
		}
		array = horizontalMesh;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sharedMaterial = horizontalMat;
		}
	}
}
