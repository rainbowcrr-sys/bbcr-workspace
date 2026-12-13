using UnityEngine;
using UnityEngine.UI;

public class SubtitleManager : Singleton<SubtitleManager>
{
	public Canvas canvas;

	public CanvasScaler canvasScaler;

	private GameObject[] subsById = new GameObject[256];

	public static int totalIds = 256;

	public GameObject subtitlePrefab;

	private bool reversed;

	public bool Reversed => reversed;

	private void Update()
	{
		if (AudioListener.volume > 0f)
		{
			canvas.enabled = true;
		}
		else
		{
			canvas.enabled = false;
		}
	}

	public void CreateSub(SoundObject file, AudioManager source, int sourceId, float distance, bool loop, Color color)
	{
		if (subsById[sourceId] != null)
		{
			Object.Destroy(subsById[sourceId]);
		}
		subsById[sourceId] = Object.Instantiate(subtitlePrefab, base.gameObject.transform);
		SubtitleController component = subsById[sourceId].GetComponent<SubtitleController>();
		component.subMan = this;
		component.sourceAudMan = source;
		component.soundTran = source.transform;
		if (Singleton<CoreGameManager>.Instance != null && Singleton<CoreGameManager>.Instance.GetCamera(0) != null && source.positional)
		{
			component.camTran = Singleton<CoreGameManager>.Instance.GetCamera(0).transform;
			component.hasPosition = true;
		}
		component.soundObject = file;
		component.distance = distance;
		component.radius = canvasScaler.referenceResolution.y / 2.5f;
		component.contents = Singleton<LocalizationManager>.Instance.GetLocalizedText(file.soundKey, file.encrypted);
		component.currentKey = file.soundKey;
		component.loop = loop;
		component.color = color;
		component.duration = file.subDuration;
		component.Initialize();
	}

	public void DestroySub(int sourceId)
	{
		if (subsById[sourceId] != null)
		{
			Object.Destroy(subsById[sourceId]);
		}
	}

	public void DestroyAll()
	{
		for (int i = 0; i < subsById.Length; i++)
		{
			Object.Destroy(subsById[i]);
		}
	}

	public void Reverse()
	{
		reversed = !reversed;
	}
}
