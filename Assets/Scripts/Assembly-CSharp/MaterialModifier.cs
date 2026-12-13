using UnityEngine;

public class MaterialModifier : MonoBehaviour
{
	public static void ChangeMaterial(MeshRenderer mesh, Material[] material)
	{
		mesh.sharedMaterials = material;
	}

	public static void SetBase(MeshRenderer mesh, Texture tex)
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		mesh.GetPropertyBlock(materialPropertyBlock, 0);
		materialPropertyBlock.SetTexture("_MainTex", tex);
		mesh.SetPropertyBlock(materialPropertyBlock, 0);
	}

	public static void ChangeOverlay(MeshRenderer mesh, Material overlay)
	{
		ChangeMaterial(mesh, new Material[2]
		{
			mesh.sharedMaterials[0],
			overlay
		});
	}

	public static void ChangeHole(MeshRenderer mesh, Material mask, Material overlay)
	{
		Material material = mesh.sharedMaterials[0];
		Texture texture = null;
		if (material.HasProperty("_MainTex"))
		{
			texture = material.GetTexture("_MainTex");
		}
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		if (texture == null)
		{
			mesh.GetPropertyBlock(materialPropertyBlock, 0);
			texture = materialPropertyBlock.GetTexture("_MainTex");
		}
		ChangeMaterial(mesh, new Material[2] { mask, overlay });
		mesh.GetPropertyBlock(materialPropertyBlock, 0);
		if (texture != null)
		{
			materialPropertyBlock.SetTexture("_MainTex", texture);
		}
		if (material.shader.name == "Shader Graphs/StandardTransparent")
		{
			materialPropertyBlock.SetFloat("_RenderSky", material.GetFloat("_RenderSky"));
		}
		else if (material.shader.name == "Shader Graphs/MaskedStandard")
		{
			materialPropertyBlock.SetFloat("_RenderSky", materialPropertyBlock.GetFloat("_RenderSky"));
		}
		mesh.SetPropertyBlock(materialPropertyBlock, 0);
	}

	public static void ChangeHoleBackground(MeshRenderer mesh, Material background)
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		mesh.GetPropertyBlock(materialPropertyBlock, 0);
		materialPropertyBlock.SetTexture("_MainTex", background.GetTexture("_MainTex"));
		if (background.shader.name == "Shader Graphs/StandardTransparent" || background.shader.name == "Shader Graphs/MaskedStandard")
		{
			materialPropertyBlock.SetFloat("_RenderSky", background.GetFloat("_RenderSky"));
		}
		mesh.SetPropertyBlock(materialPropertyBlock, 0);
	}

	public static void ChangeColor(MeshRenderer mesh, Color color, int[] layers)
	{
	}

	public static Color[] GetColorsForTileTexture(Texture2D toCopy, int size)
	{
		Color[] array = new Color[size * size];
		int num = 0;
		float num2 = 1f;
		num2 = (float)toCopy.width / (float)size;
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				num = i * size + j;
				array[num] = toCopy.GetPixel(Mathf.FloorToInt((float)j * num2), Mathf.FloorToInt((float)i * num2));
			}
		}
		return array;
	}
}
