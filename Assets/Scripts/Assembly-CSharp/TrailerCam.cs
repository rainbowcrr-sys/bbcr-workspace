using UnityEngine;

public class TrailerCam : MonoBehaviour
{
	[SerializeField]
	private PlayerManager player;

	private Direction direction;

	public float speed;

	public float radius = 2f;

	private bool sliding;

	public bool snapToGrid;

	public bool snapRotation;

	public bool noClip;

	public bool noHud;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.I))
		{
			direction = Direction.North;
			StartSlide();
		}
		else if (Input.GetKeyDown(KeyCode.K))
		{
			direction = Direction.East;
			StartSlide();
		}
		else if (Input.GetKeyDown(KeyCode.M))
		{
			direction = Direction.South;
			StartSlide();
		}
		else if (Input.GetKeyDown(KeyCode.J))
		{
			direction = Direction.West;
			StartSlide();
		}
		else if (Input.GetKeyDown(KeyCode.O))
		{
			EndSlide();
		}
		else if (Input.GetKeyDown(KeyCode.U))
		{
			speed++;
		}
		else if (Input.GetKeyDown(KeyCode.H))
		{
			speed--;
		}
		else if (Input.GetKeyDown(KeyCode.Alpha7))
		{
			snapToGrid = !snapToGrid;
		}
		else if (Input.GetKeyDown(KeyCode.Alpha8))
		{
			snapRotation = !snapRotation;
		}
		else if (Input.GetKeyDown(KeyCode.Alpha9))
		{
			noClip = !noClip;
		}
		else if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			noHud = !noHud;
		}
		else if (Input.GetKeyDown(KeyCode.Y))
		{
			radius++;
			player.plm.cc.radius = radius;
		}
		else if (Input.GetKeyDown(KeyCode.G))
		{
			radius--;
			player.plm.cc.radius = radius;
		}
		if (sliding)
		{
			player.transform.position += direction.ToVector3() * Time.deltaTime * speed;
		}
	}

	private void StartSlide()
	{
		if (noClip)
		{
			player.gameObject.layer = 12;
		}
		if (snapRotation)
		{
			player.transform.eulerAngles = new Vector3(0f, Mathf.Round(player.transform.localEulerAngles.y / 90f) * 90f, 0f);
		}
		if (snapToGrid)
		{
			Vector3 position = new Vector3
			{
				x = Mathf.Floor(player.transform.position.x / 10f) * 10f + 5.001f,
				z = Mathf.Floor(player.transform.position.z / 10f) * 10f + 5.001f,
				y = player.transform.position.y
			};
			player.transform.position = position;
		}
		Singleton<CoreGameManager>.Instance.GetCamera(0).canvasCam.enabled = !noHud;
		sliding = true;
	}

	private void EndSlide()
	{
		player.gameObject.layer = 16;
		sliding = false;
		Singleton<CoreGameManager>.Instance.GetCamera(0).canvasCam.enabled = true;
	}
}
