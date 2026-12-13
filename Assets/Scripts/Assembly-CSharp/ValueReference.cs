using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class ValueReference
{
	public MemberInfo memberInfo;

	public MethodInfo methodInfo;

	public object referenceComponent;

	public string pathToObject;

	public object value;

	public ValueReference(MemberInfo memberInfo, object referenceObject, object value, string pathToObject)
	{
		this.memberInfo = memberInfo;
		referenceComponent = referenceObject;
		this.value = value;
		this.pathToObject = pathToObject;
	}

	public ValueReference(MethodInfo methodInfo, object referenceObject)
	{
		this.methodInfo = methodInfo;
		referenceComponent = referenceObject;
	}

	public void Resave()
	{
		SetValue(null, gameToEditor: true, reset: true);
	}

	public void SetValue(bool gameToEditor)
	{
		SetValue(value, gameToEditor);
	}

	private void SetValue(object value, bool gameToEditor, bool reset = false)
	{
		Debug.Log(string.Format("Setting... {0}.", (referenceComponent as Component).gameObject.name + "/" + referenceComponent.GetType().Name + "/" + pathToObject + memberInfo.Name));
		if (gameToEditor)
		{
			string text = GameObjectUtilties.BuildPathFromGameObject((referenceComponent as Component).gameObject);
			GameObject gameObject = GameObject.Find(text);
			if (!(gameObject != null))
			{
				Debug.LogWarning($"Cannot access GameObject at {text}, is it disabled?");
				referenceComponent = null;
				return;
			}
			referenceComponent = gameObject.GetComponent(referenceComponent.GetType());
		}
		object reference = GetReference(referenceComponent, pathToObject);
		if (memberInfo is PropertyInfo)
		{
			PropertyInfo propertyInfo = memberInfo as PropertyInfo;
			if (value != null)
			{
				if (propertyInfo.PropertyType == typeof(GameObject))
				{
					if (!(value is string name))
					{
						Debug.LogWarning($"Cannot access GameObject at {memberInfo.Name}, is it disabled?");
						return;
					}
					value = GameObject.Find(name);
				}
				else if (propertyInfo.PropertyType.IsSubclassOf(typeof(Component)) || propertyInfo.PropertyType == typeof(Component))
				{
					string text2 = (value as string) ?? "NO PATH";
					int num = text2.LastIndexOf('/');
					if (num < 0)
					{
						Debug.LogWarning($"Could not find Component {memberInfo.Name} at {text2}");
						return;
					}
					Debug.Log(text2.Substring(0, num));
					Debug.Log(text2.Substring(num + 1));
					GameObject gameObject2 = GameObject.Find(text2.Substring(0, num));
					if (!(gameObject2 != null))
					{
						Debug.LogWarning($"Cannot access GameObject at {memberInfo.Name}, is it disabled?");
						return;
					}
					value = gameObject2.GetComponent(text2.Substring(num + 1));
				}
				else if (propertyInfo.PropertyType.IsSubclassOf(typeof(Object)))
				{
					if (!(value is string))
					{
						value = null;
					}
					else
					{
						IEnumerable<Object> source = from o in Resources.FindObjectsOfTypeAll(propertyInfo.PropertyType)
							where o.name == value as string
							select o;
						if (source.Count() != 1)
						{
							if (source.Count() == 0)
							{
								Debug.LogError("Property is Object but couldn't find it by type!");
								Debug.Log("name: " + value);
								Debug.Log("type: " + propertyInfo.PropertyType.ToString());
							}
							else
							{
								Debug.LogError("Amibiguous Object!");
								Debug.Log("name: " + value);
								Debug.Log("type: " + propertyInfo.PropertyType.ToString());
							}
							return;
						}
						value = source.First();
					}
				}
				if (value != null)
				{
					propertyInfo.SetValue(reference, value, null);
					Debug.Log($"Set as {value.ToString()}");
				}
				else
				{
					propertyInfo.SetValue(reference, null, null);
					Debug.Log($"Set as null");
				}
			}
			else if (reset)
			{
				value = propertyInfo.GetValue(reference, null);
				Debug.Log($"Saved as {value.ToString()}");
			}
			else
			{
				propertyInfo.SetValue(reference, null, null);
				Debug.Log($"Set as null");
			}
		}
		else if (memberInfo is FieldInfo)
		{
			FieldInfo fieldInfo = memberInfo as FieldInfo;
			if (value != null)
			{
				if (fieldInfo.FieldType == typeof(GameObject))
				{
					if (!(value is string name2))
					{
						Debug.LogWarning($"Cannot access GameObject at {memberInfo.Name}, is it disabled?");
						return;
					}
					value = GameObject.Find(name2);
				}
				else if (fieldInfo.FieldType.IsSubclassOf(typeof(Component)) || fieldInfo.FieldType == typeof(Component))
				{
					string text3 = value as string;
					int num2 = text3.LastIndexOf('/');
					if (num2 < 0)
					{
						Debug.LogWarning($"Could not find Component {memberInfo.Name} at {text3}");
						return;
					}
					Debug.Log(text3.Substring(0, num2));
					Debug.Log(text3.Substring(num2 + 1));
					GameObject gameObject3 = GameObject.Find(text3.Substring(0, num2));
					if (!(gameObject3 != null))
					{
						Debug.LogWarning($"Cannot access GameObject at {memberInfo.Name}, is it disabled?");
						return;
					}
					value = gameObject3.GetComponent(text3.Substring(num2 + 1));
				}
				else if (fieldInfo.FieldType.IsSubclassOf(typeof(Object)))
				{
					if (!(value is string))
					{
						value = null;
					}
					else
					{
						IEnumerable<Object> source2 = from o in Resources.FindObjectsOfTypeAll(fieldInfo.FieldType)
							where o.name == value as string
							select o;
						if (source2.Count() != 1)
						{
							if (source2.Count() == 0)
							{
								Debug.LogError("Field is Object but couldn't find it by type!");
								Debug.Log("name: " + value);
								Debug.Log("type: " + fieldInfo.FieldType.ToString());
							}
							else
							{
								Debug.LogError("Amibiguous Object!");
								Debug.Log("name: " + value);
								Debug.Log("type: " + fieldInfo.FieldType.ToString());
							}
							return;
						}
						value = source2.First();
					}
				}
				if (value != null)
				{
					fieldInfo.SetValue(reference, value);
					Debug.Log($"Set as {value.ToString()}");
				}
				else
				{
					fieldInfo.SetValue(reference, null);
					Debug.Log($"Set as null");
				}
			}
			else if (reset)
			{
				value = fieldInfo.GetValue(reference);
				Debug.Log($"Saved as {value.ToString()}");
			}
			else
			{
				fieldInfo.SetValue(reference, null);
				Debug.Log($"Set as null");
			}
		}
		else
		{
			Debug.LogError("No reference is attached to this ValueReference");
		}
	}

	private object GetReference(object o, string path)
	{
		object obj = o;
		string[] array = path.Split('/');
		foreach (string text in array)
		{
			if (text.Length <= 0)
			{
				break;
			}
			obj = obj.GetType().GetField(text).GetValue(obj);
		}
		return obj;
	}
}
