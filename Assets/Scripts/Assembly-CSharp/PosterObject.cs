using UnityEngine;

[CreateAssetMenu(fileName = "PosterSet", menuName = "Custom Assets/Poster Set", order = 5)]
public class PosterObject : ScriptableObject
{
	public bool useLocalVersion;

	public Material[] material = new Material[0];

	public Material[] testMaterial = new Material[0];

	public Material[] frenchMaterial = new Material[0];

	public Material[] japaneseMaterial = new Material[0];

	public Texture2D baseTexture;

	public PosterTextData[] textData = new PosterTextData[0];

	public PosterObject[] multiPosterArray = new PosterObject[0];

	public bool loop;

	public Material GetMaterial(int val)
	{
		if (useLocalVersion)
		{
			Material[] localizedPoster = material;
			if (Singleton<LocalizationManager>.Instance != null)
			{
				localizedPoster = Singleton<LocalizationManager>.Instance.GetLocalizedPoster(this);
			}
			if (localizedPoster != null && val < localizedPoster.Length)
			{
				return localizedPoster[val];
			}
			Debug.LogWarning("No localized version of " + material[0].ToString() + " poster was found for language " + Singleton<PlayerFileManager>.Instance.textureLanguage.ToString() + ". Returning default material");
			return material[val];
		}
		return material[val];
	}
}
