using TMPro;
using UnityEngine;

public class BigScreen : MonoBehaviour
{
	public Animator animator;

	public GameObject resultsText;

	public GameObject timeText;

	public GameObject pointsText;

	public GameObject totalText;

	public GameObject gradeText;

	public GameObject timeBonusText;

	public GameObject gradeBonusText;

	public TMP_Text time;

	public TMP_Text points;

	public TMP_Text total;

	public TMP_Text grade;

	public TMP_Text timeBonus;

	public TMP_Text gradeBonus;

	public string[] grades = new string[18]
	{
		"A+", "A", "A-", "B+", "B", "B-", "C+", "C", "C-", "D+",
		"D", "D-", "E+", "E", "E-", "F+", "F", "F-"
	};
}
