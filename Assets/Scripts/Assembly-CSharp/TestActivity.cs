public class TestActivity : Activity, IClickable<int>
{
	public void Clicked(int playerNumber)
	{
		Completed(playerNumber);
		base.gameObject.SetActive(value: false);
	}
}
