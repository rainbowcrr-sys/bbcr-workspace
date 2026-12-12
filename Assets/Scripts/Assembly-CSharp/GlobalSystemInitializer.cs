using UnityEngine;

public class GlobalSystemInitializer : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	public static void LoadMain()
	{
		Object.DontDestroyOnLoad(Object.Instantiate(Resources.Load("Main")) as GameObject);
	}
}
