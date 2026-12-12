using System;
using UnityEngine;

public static class VA_Helper
{
	public static int MeshVertexLimit = 65000;

	private static AudioListener cachedAudioListener;

	public static bool GetListenerPosition(ref Vector3 position)
	{
		if (VA_AudioListener.Instances.Count > 0)
		{
			position = VA_AudioListener.Instances[0].transform.position;
			return true;
		}
		if (!Enabled(cachedAudioListener))
		{
			AudioListener[] array = UnityEngine.Object.FindObjectsOfType<AudioListener>();
			for (int num = array.Length - 1; num >= 0; num--)
			{
				AudioListener audioListener = array[num];
				if (audioListener.isActiveAndEnabled)
				{
					cachedAudioListener = audioListener;
					break;
				}
			}
		}
		if (Enabled(cachedAudioListener))
		{
			position = cachedAudioListener.transform.position;
			return true;
		}
		return false;
	}

	public static Camera GetCamera(Camera camera = null)
	{
		if (camera == null || !camera.isActiveAndEnabled)
		{
			camera = Camera.main;
		}
		return camera;
	}

	public static Vector2 SinCos(float a)
	{
		return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
	}

	public static void Destroy(UnityEngine.Object o)
	{
		UnityEngine.Object.Destroy(o);
	}

	public static bool Enabled(Behaviour b)
	{
		if (b != null)
		{
			return b.isActiveAndEnabled;
		}
		return false;
	}

	public static float Divide(float a, float b)
	{
		if (Zero(b))
		{
			return 0f;
		}
		return a / b;
	}

	public static float Reciprocal(float v)
	{
		if (Zero(v))
		{
			return 0f;
		}
		return 1f / v;
	}

	public static bool Zero(float v)
	{
		return Mathf.Approximately(v, 0f);
	}

	public static void MatrixTrs(Vector3 t, Quaternion q, Vector3 s, ref Matrix4x4 m)
	{
		float num = q.x * 2f;
		float num2 = q.y * 2f;
		float num3 = q.z * 2f;
		float num4 = q.x * num;
		float num5 = q.y * num2;
		float num6 = q.z * num3;
		float num7 = q.x * num2;
		float num8 = q.x * num3;
		float num9 = q.y * num3;
		float num10 = q.w * num;
		float num11 = q.w * num2;
		float num12 = q.w * num3;
		m.m00 = 1f - (num5 + num6);
		m.m10 = num7 + num12;
		m.m20 = num8 - num11;
		m.m30 = 0f;
		m.m01 = num7 - num12;
		m.m11 = 1f - (num4 + num6);
		m.m21 = num9 + num10;
		m.m31 = 0f;
		m.m02 = num8 + num11;
		m.m12 = num9 - num10;
		m.m22 = 1f - (num4 + num5);
		m.m32 = 0f;
		m.m03 = t.x;
		m.m13 = t.y;
		m.m23 = t.z;
		m.m33 = 1f;
		m.m00 *= s.x;
		m.m10 *= s.x;
		m.m20 *= s.x;
		m.m01 *= s.y;
		m.m11 *= s.y;
		m.m21 *= s.y;
		m.m02 *= s.z;
		m.m12 *= s.z;
		m.m22 *= s.z;
	}

	public static Matrix4x4 RotationMatrix(Quaternion q)
	{
		return Matrix4x4.TRS(Vector3.zero, q, Vector3.one);
	}

	public static Matrix4x4 TranslationMatrix(Vector3 xyz)
	{
		return TranslationMatrix(xyz.x, xyz.y, xyz.z);
	}

	public static Matrix4x4 TranslationMatrix(float x, float y, float z)
	{
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m03 = x;
		identity.m13 = y;
		identity.m23 = z;
		return identity;
	}

	public static Matrix4x4 ScalingMatrix(float xyz)
	{
		return ScalingMatrix(xyz, xyz, xyz);
	}

	public static Matrix4x4 ScalingMatrix(Vector3 xyz)
	{
		return ScalingMatrix(xyz.x, xyz.y, xyz.z);
	}

	public static Matrix4x4 ScalingMatrix(float x, float y, float z)
	{
		Matrix4x4 identity = Matrix4x4.identity;
		identity.m00 = x;
		identity.m11 = y;
		identity.m22 = z;
		return identity;
	}

	public static float DampenFactor(float dampening, float elapsed)
	{
		return 1f - Mathf.Pow((float)Math.E, (0f - dampening) * elapsed);
	}

	public static Quaternion Dampen(Quaternion current, Quaternion target, float dampening, float elapsed, float minStep = 0f)
	{
		float num = DampenFactor(dampening, elapsed);
		float maxDelta = Quaternion.Angle(current, target) * num + minStep * elapsed;
		return MoveTowards(current, target, maxDelta);
	}

	public static float Dampen(float current, float target, float dampening, float elapsed, float minStep = 0f)
	{
		float num = DampenFactor(dampening, elapsed);
		float maxDelta = Mathf.Abs(target - current) * num + minStep * elapsed;
		return MoveTowards(current, target, maxDelta);
	}

	public static Vector3 Dampen3(Vector3 current, Vector3 target, float dampening, float elapsed, float minStep = 0f)
	{
		float num = DampenFactor(dampening, elapsed);
		float maxDistanceDelta = Mathf.Abs((target - current).magnitude) * num + minStep * elapsed;
		return Vector3.MoveTowards(current, target, maxDistanceDelta);
	}

	public static Quaternion MoveTowards(Quaternion current, Quaternion target, float maxDelta)
	{
		float b = Quaternion.Angle(current, target);
		return Quaternion.Slerp(current, target, Divide(maxDelta, b));
	}

	public static float MoveTowards(float current, float target, float maxDelta)
	{
		current = ((!(target > current)) ? Math.Max(target, current - maxDelta) : Math.Min(target, current + maxDelta));
		return current;
	}

	public static Vector3 ClosestPointToLineSegment(Vector3 a, Vector3 b, Vector3 point)
	{
		float magnitude = (b - a).magnitude;
		Vector3 normalized = (b - a).normalized;
		return a + Mathf.Clamp(Vector3.Dot(point - a, normalized), 0f, magnitude) * normalized;
	}

	public static bool PointLeftOfLine(Vector2 a, Vector2 b, Vector2 p)
	{
		return (b.x - a.x) * (p.y - a.y) - (p.x - a.x) * (b.y - a.y) >= 0f;
	}

	public static bool PointLeftOfLine(float ax, float ay, float bx, float by, float px, float py)
	{
		return (bx - ax) * (py - ay) - (px - ax) * (by - ay) >= 0f;
	}

	public static bool PointRightOfLine(Vector2 a, Vector2 b, Vector2 p)
	{
		return (b.x - a.x) * (p.y - a.y) - (p.x - a.x) * (b.y - a.y) <= 0f;
	}

	public static Vector2 VectorXY(Vector3 xyz)
	{
		return new Vector2(xyz.x, xyz.y);
	}
}
