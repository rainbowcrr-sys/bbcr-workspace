using UnityEngine;

public class LightingDebug : MonoBehaviour
{
	public EnvironmentController ec;

	private void OnGUI()
	{
		if (GUI.Button(new Rect(10f, 100f, 100f, 30f), "All On"))
		{
			LightsOn();
		}
		if (GUI.Button(new Rect(10f, 140f, 100f, 30f), "All Off"))
		{
			LightsOff();
		}
		if (GUI.Button(new Rect(10f, 180f, 100f, 30f), "Gradient"))
		{
			LightsGradient();
		}
		if (GUI.Button(new Rect(10f, 220f, 100f, 30f), "Checker"))
		{
			LightsChecker();
		}
		if (GUI.Button(new Rect(10f, 260f, 100f, 30f), "Rave"))
		{
			LightsRave();
		}
	}

	private void LightsOn()
	{
		for (int i = 0; i < ec.levelSize.x; i++)
		{
			for (int j = 0; j < ec.levelSize.z; j++)
			{
				_ = ec.tiles[i, j] != null;
			}
		}
	}

	private void LightsOff()
	{
		for (int i = 0; i < ec.levelSize.x; i++)
		{
			for (int j = 0; j < ec.levelSize.z; j++)
			{
				_ = ec.tiles[i, j] != null;
			}
		}
	}

	private void LightsGradient()
	{
		for (int i = 0; i < ec.levelSize.x; i++)
		{
			for (int j = 0; j < ec.levelSize.z; j++)
			{
				if (ec.tiles[i, j] != null)
				{
					Mathf.Max((float)i / (float)ec.levelSize.x, (float)j / (float)ec.levelSize.z);
				}
			}
		}
	}

	private void LightsChecker()
	{
		for (int i = 0; i < ec.levelSize.x; i++)
		{
			for (int j = 0; j < ec.levelSize.z; j++)
			{
				if (ec.tiles[i, j] != null && (i % 2 != 0 || j % 2 != 0) && i % 2 == 1)
				{
					_ = j % 2;
					_ = 1;
				}
			}
		}
	}

	private void LightsRave()
	{
		for (int i = 0; i < ec.levelSize.x; i++)
		{
			for (int j = 0; j < ec.levelSize.z; j++)
			{
				_ = ec.tiles[i, j] != null;
			}
		}
	}
}
