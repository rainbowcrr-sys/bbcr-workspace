using UnityEngine;

public class CinematicsController : MonoBehaviour
{
	public PlayerManager player;

	private Vector3 _position;

	private Vector3 _rotation;

	public float moveSpeed = 1f;

	public static bool hideHud;

	private bool gridSnap;

	private bool moveBack;

	private bool attractBaldi;
}
