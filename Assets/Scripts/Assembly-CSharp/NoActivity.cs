public class NoActivity : Activity
{
	private void Start()
	{
		ReInit();
	}

	public override void ReInit()
	{
		Completed(0);
	}
}
