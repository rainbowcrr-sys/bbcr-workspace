using System.Collections.Generic;
using UnityEngine;

public class BeltManager : MonoBehaviour, IButtonReceiver
{
	[SerializeField]
	private MovementModifier moveMod;

	[SerializeField]
	private List<MeshRenderer> belts = new List<MeshRenderer>();

	[SerializeField]
	private Direction dir;

	private List<ActivityModifier> currentActMods = new List<ActivityModifier>();

	[SerializeField]
	private TextureSlider textureSlider;

	[SerializeField]
	private BoxCollider boxCollider;

	[SerializeField]
	private Material sourceMaterial;

	public Material newMaterial;

	[SerializeField]
	private float speed = 5f;

	[SerializeField]
	private bool affectAll;

	public BoxCollider BoxCollider => boxCollider;

	public TextureSlider TextureSlider => textureSlider;

	private void Awake()
	{
		if (belts.Count <= 0)
		{
			return;
		}
		newMaterial = new Material(sourceMaterial);
		textureSlider.material = newMaterial;
		foreach (MeshRenderer belt in belts)
		{
			belt.sharedMaterial = newMaterial;
		}
	}

	public void Initialize()
	{
		newMaterial = new Material(sourceMaterial);
		textureSlider.material = newMaterial;
		SetSpeed(speed);
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((!(other.tag == "Player") && (!(other.tag == "NPC") || other.isTrigger)) || !(other.name != "CloudyCopter(Clone)") || !(other.name != "ClassicCloudyCopter(Clone)"))
		{
			return;
		}
		if (other.CompareTag("NPC"))
		{
			if (!other.GetComponent<NPC>().IgnoreBelts || affectAll)
			{
				ActivityModifier component = other.GetComponent<ActivityModifier>();
				currentActMods.Add(component);
				component.moveMods.Add(moveMod);
			}
		}
		else
		{
			ActivityModifier component2 = other.GetComponent<ActivityModifier>();
			currentActMods.Add(component2);
			component2.moveMods.Add(moveMod);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if ((!(other.tag == "Player") && (!(other.tag == "NPC") || other.isTrigger)) || !(other.name != "CloudyCopter(Clone)") || !(other.name != "ClassicCloudyCopter(Clone)"))
		{
			return;
		}
		if (other.CompareTag("NPC"))
		{
			if (other.GetComponent<NPC>().Character != Character.Baldi || affectAll)
			{
				ActivityModifier component = other.GetComponent<ActivityModifier>();
				currentActMods.Remove(component);
				component.moveMods.Remove(moveMod);
			}
		}
		else
		{
			ActivityModifier component2 = other.GetComponent<ActivityModifier>();
			currentActMods.Remove(component2);
			component2.moveMods.Remove(moveMod);
		}
	}

	public void SetDirection(Direction dir)
	{
		this.dir = dir;
		moveMod.movementAddend.x = (float)dir.ToIntVector2().x * speed;
		moveMod.movementAddend.z = (float)dir.ToIntVector2().z * speed;
		foreach (MeshRenderer belt in belts)
		{
			belt.transform.rotation = dir.ToRotation();
			belt.transform.eulerAngles += Vector3.right * 90f;
		}
	}

	public void SetSpeed(float val)
	{
		speed = val;
		textureSlider.speed.y = (0f - speed) / 10f;
		SetDirection(dir);
	}

	public void AddBelt(MeshRenderer belt)
	{
		belts.Add(belt);
		belt.sharedMaterial = newMaterial;
	}

	public void ButtonPressed(bool val)
	{
		SetDirection(dir.GetOpposite());
	}

	private void OnDisable()
	{
		while (currentActMods.Count > 0)
		{
			currentActMods[0].moveMods.Remove(moveMod);
			currentActMods.RemoveAt(0);
		}
	}
}
