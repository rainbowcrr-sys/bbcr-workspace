using System.Collections;
using UnityEngine;

public class GameInitializer : MonoBehaviour
{
	private SceneObject sceneObject;

	[SerializeField]
	private EnvironmentController ecPre;

	[SerializeField]
	private LevelBuilder generatorPre;

	[SerializeField]
	private LevelBuilder loaderPre;

	private IEnumerator waitForGenerator;

	private void Start()
	{
		Initialize();
	}

	public virtual void Initialize()
	{
		sceneObject = Singleton<CoreGameManager>.Instance.sceneObject;
		Time.timeScale = 0f;
		Shader.SetGlobalTexture("_Skybox", sceneObject.skybox);
		Shader.SetGlobalColor("_SkyboxColor", sceneObject.skyboxColor);
		EnvironmentController ec = Object.Instantiate(ecPre);
		LevelBuilder levelBuilder = null;
		if (sceneObject.levelObject != null)
		{
			levelBuilder = Object.Instantiate(generatorPre);
			levelBuilder.ld = sceneObject.levelObject;
		}
		else if (sceneObject.levelAsset != null)
		{
			levelBuilder = Object.Instantiate(loaderPre);
			levelBuilder.levelAsset = sceneObject.levelAsset;
			levelBuilder.extraAsset = sceneObject.extraAsset;
		}
		else if (sceneObject.levelContainer != null)
		{
			levelBuilder = Object.Instantiate(loaderPre);
			levelBuilder.levelContainer = sceneObject.levelContainer;
			levelBuilder.extraAsset = sceneObject.extraAsset;
		}
		BaseGameManager baseGameManager = Object.Instantiate(sceneObject.manager);
		baseGameManager.levelObject = sceneObject.levelObject;
		baseGameManager.Ec = ec;
		baseGameManager.CurrentLevel = sceneObject.levelNo;
		levelBuilder.Ec = ec;
		levelBuilder.seedOffset = sceneObject.levelNo;
		levelBuilder.StartGenerate();
		waitForGenerator = WaitForGenerator(levelBuilder, baseGameManager);
		StartCoroutine(waitForGenerator);
	}

	protected IEnumerator WaitForGenerator(LevelBuilder lb, BaseGameManager gm)
	{
		while (lb.levelInProgress && !lb.levelCreated)
		{
			yield return null;
		}
		RenderSettings.skybox.SetColor("_Tint", Color.gray);
		gm.Initialize();
	}
}
