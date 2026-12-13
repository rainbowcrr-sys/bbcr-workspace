public static class ArrayManagement
{
	public static void ShiftForward<T>(this T[] array)
	{
		for (int num = array.Length - 1; num > 0; num--)
		{
			array[num] = array[num - 1];
		}
	}

	public static void ShiftBack<T>(this T[] array)
	{
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i + 1];
		}
	}

	public static T[,] ConvertTo2d<T>(this T[] array, int sizeX, int sizeZ)
	{
		T[,] array2 = new T[sizeX, sizeZ];
		for (int i = 0; i < sizeX; i++)
		{
			for (int j = 0; j < sizeZ; j++)
			{
				array2[i, j] = array[i * sizeZ + j];
			}
		}
		return array2;
	}

	public static T[] ConvertTo1d<T>(this T[,] array, int sizeX, int sizeZ)
	{
		T[] array2 = new T[sizeX * sizeZ];
		for (int i = 0; i < sizeX; i++)
		{
			for (int j = 0; j < sizeZ; j++)
			{
				array2[i * sizeZ + j] = array[i, j];
			}
		}
		return array2;
	}
}
