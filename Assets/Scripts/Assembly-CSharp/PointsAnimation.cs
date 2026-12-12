using TMPro;
using UnityEngine;

public class PointsAnimation : MonoBehaviour
{
	public Animator animator;

	public TMP_Text total;

	public TMP_Text addition;

	private int player;

	public void AddScore(int points, int current, int player)
	{
		this.player = player;
		total.text = current.ToString();
		if (points > 0)
		{
			addition.text = "+" + points;
			animator.Play("AddPoints", -1, 0f);
		}
		else if (points < 0)
		{
			addition.text = points.ToString();
			animator.Play("AddPoints", -1, 0f);
		}
	}

	public void UpdateTotal()
	{
		total.text = Singleton<CoreGameManager>.Instance.GetPoints(player).ToString();
	}
}
