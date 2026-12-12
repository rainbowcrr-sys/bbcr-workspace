using Steamworks;

public class DigitalInputData
{
	public InputDigitalActionHandle_t handle;

	public bool[] active = new bool[16];

	public bool[] firstFrame = new bool[16];

	public DigitalInputData(InputDigitalActionHandle_t handle)
	{
		this.handle = handle;
	}
}
