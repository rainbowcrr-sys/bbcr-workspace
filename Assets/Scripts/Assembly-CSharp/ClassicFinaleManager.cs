using UnityEngine;
using UnityEngine.Playables;

public class ClassicFinaleManager : BaseGameManager
{
	[SerializeField]
	private ClassicMathBook bookPre;

	[SerializeField]
	private PlayableDirector director;

	[SerializeField]
	private GameObject finalNull;

	[SerializeField]
	private GameObject nullSprite;

	[SerializeField]
	private GameObject thanksMan;

	[SerializeField]
	private Material nullMat;

	private float shakeDistance;

	private int timesGlitched;

	private bool nullActivated;

	protected override void AwakeFunction()
	{
		base.AwakeFunction();
		specialManagerFunction = new SpecialManagerFunction[2];
		specialManagerFunction[0] = OpenMathBook;
		specialManagerFunction[1] = CloseMathBook;
		nullMat.SetVector("_Tiling", Vector2.one);
		nullMat.SetVector("_Offset", Vector2.zero);
		nullMat.SetInt("_ColorGlitching", 0);
	}

	private new void Update()
	{
		if (!(finalNull != null))
		{
			return;
		}
		nullSprite.transform.localPosition = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized * Random.Range(0f, shakeDistance);
		if (director.time > 12.0 && director.time < 14.0)
		{
			shakeDistance = Mathf.Pow((float)director.time - 12f, 2f);
			Shader.SetGlobalFloat("_VertexGlitchSeed", Random.Range(0f, 1000f));
			Shader.SetGlobalFloat("_TileVertexGlitchSeed", Random.Range(0f, 1000f));
			Shader.SetGlobalFloat("_VertexGlitchIntensity", Mathf.Pow((float)director.time - 12f, 4f));
			Shader.SetGlobalFloat("_TileVertexGlitchIntensity", Mathf.Pow((float)director.time - 12f, 4f));
		}
		else if ((float)director.time > 69f)
		{
			shakeDistance = 30f;
			finalNull.transform.position = new Vector3(55f, 4f, 65f);
			nullMat.SetFloat("_ColorGlitchVal", Random.Range(0f, 4096f));
			if (Random.Range(0f, 1f) <= 0.5f)
			{
				nullMat.SetInt("_AlphaGlitch", 1);
				nullMat.SetFloat("_ColorGlitchPercent", Mathf.Clamp(((float)director.time - 69f) * 0.1f, 0f, 1f));
			}
			else
			{
				nullMat.SetInt("_AlphaGlitch", 0);
				nullMat.SetFloat("_ColorGlitchPercent", 1f);
			}
		}
		else
		{
			if (timesGlitched <= 0)
			{
				shakeDistance = 0f;
			}
			Shader.SetGlobalFloat("_VertexGlitchIntensity", 0f);
			Shader.SetGlobalFloat("_TileVertexGlitchIntensity", 0f);
		}
		if (timesGlitched > 0)
		{
			if ((double)Random.Range(0f, 1f) <= 0.02)
			{
				nullMat.SetVector("_Tiling", new Vector2(Random.Range(0f, 10f), Random.Range(0f, 10f)));
				nullMat.SetVector("_Offset", new Vector2(Random.Range(0f, 10f), Random.Range(0f, 10f)));
			}
			else if (Random.Range(0f, 1f) <= 0.2f)
			{
				nullMat.SetVector("_Tiling", Vector2.one);
				nullMat.SetVector("_Offset", Vector2.zero);
			}
		}
		if (nullActivated && director.state != PlayState.Playing)
		{
			Object.Destroy(finalNull);
			Singleton<PlayerFileManager>.Instance.flags[4] = true;
			Singleton<AchievementManager>.Instance.Set(Achievement.NULL, status: true);
			Singleton<PlayerFileManager>.Instance.gamesSinceError = 0;
			Singleton<PlayerFileManager>.Instance.Save();
		}
	}

	public void Glitch(bool on)
	{
		if (on)
		{
			nullMat.SetInt("_ColorGlitching", 1);
			nullMat.SetFloat("_ColorGlitchPercent", Mathf.Clamp((float)timesGlitched * 0.05f, 0f, 1f));
			nullMat.SetFloat("_ColorGlitchVal", Random.Range(0f, 4096f));
			if (Random.Range(0f, 1f) <= (float)timesGlitched * 0.05f)
			{
				nullMat.SetInt("_ChunkGlitch", 1);
				nullMat.SetFloat("_ChunkGlitchThreshold", Mathf.Clamp(1f - (float)timesGlitched * 0.05f, 0f, 1f));
				nullMat.SetFloat("_ChunkGlitchFullThreshold", Mathf.Clamp(1f - (float)timesGlitched * 0.025f, 0f, 1f));
			}
			else
			{
				nullMat.SetInt("_ChunkGlitch", 0);
			}
			shakeDistance += 0.25f;
			timesGlitched++;
		}
		else
		{
			nullMat.SetInt("_ColorGlitching", 0);
		}
	}

	private void OpenMathBook(GameObject source)
	{
		Object.Instantiate(bookPre);
		AudioListener.pause = true;
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.disablePause = true;
		Singleton<InputManager>.Instance.ActivateActionSet("Interface");
		Singleton<CoreGameManager>.Instance.GetPlayer(0).Hide(val: true);
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			Singleton<CoreGameManager>.Instance.authenticScreen.gameObject.SetActive(value: false);
		}
		Singleton<GlobalCam>.Instance.FadeIn(UiTransition.Dither, 0.01666667f);
	}

	private void CloseMathBook(GameObject source)
	{
		Singleton<InputManager>.Instance.ActivateActionSet("InGame");
		Singleton<CoreGameManager>.Instance.disablePause = false;
		Time.timeScale = 1f;
		AudioListener.pause = false;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).Hide(val: false);
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			Singleton<CoreGameManager>.Instance.authenticScreen.gameObject.SetActive(value: true);
		}
		if (!nullActivated)
		{
			nullActivated = true;
			if (!Singleton<PlayerFileManager>.Instance.flags[4])
			{
				finalNull.SetActive(value: true);
				director.Play();
			}
			else
			{
				thanksMan.SetActive(value: true);
			}
		}
	}

	public void GlitchNull()
	{
	}
}
