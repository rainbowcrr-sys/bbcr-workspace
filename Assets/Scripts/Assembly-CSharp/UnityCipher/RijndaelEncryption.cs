using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace UnityCipher
{
	public class RijndaelEncryption
	{
		private static int BufferKeySize = 32;

		private static int BlockSize = 256;

		private static int KeySize = 256;

		private static RijndaelManaged SetupRijndaelManaged => new RijndaelManaged
		{
			BlockSize = BlockSize,
			KeySize = KeySize,
			Mode = CipherMode.CBC,
			Padding = PaddingMode.PKCS7
		};

		public static void UpdateEncryptionKeySize(int bufferKeySize = 32, int blockSize = 256, int keySize = 256)
		{
			BufferKeySize = bufferKeySize;
			BlockSize = blockSize;
			KeySize = keySize;
		}

		public static string Encrypt(string plane, string password)
		{
			return Convert.ToBase64String(Encrypt(Encoding.UTF8.GetBytes(plane), password));
		}

		public static byte[] Encrypt(byte[] src, string password)
		{
			RijndaelManaged setupRijndaelManaged = SetupRijndaelManaged;
			Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(password, BufferKeySize);
			byte[] array = new byte[BufferKeySize];
			array = rfc2898DeriveBytes.Salt;
			byte[] bytes = rfc2898DeriveBytes.GetBytes(BufferKeySize);
			setupRijndaelManaged.Key = bytes;
			setupRijndaelManaged.GenerateIV();
			using ICryptoTransform cryptoTransform = setupRijndaelManaged.CreateEncryptor(setupRijndaelManaged.Key, setupRijndaelManaged.IV);
			byte[] collection = cryptoTransform.TransformFinalBlock(src, 0, src.Length);
			List<byte> list = new List<byte>(array);
			list.AddRange(setupRijndaelManaged.IV);
			list.AddRange(collection);
			return list.ToArray();
		}

		public static string Decrypt(string encrtpted, string password)
		{
			byte[] bytes = Decrypt(Convert.FromBase64String(encrtpted), password);
			return Encoding.UTF8.GetString(bytes);
		}

		public static byte[] Decrypt(byte[] src, string password)
		{
			RijndaelManaged setupRijndaelManaged = SetupRijndaelManaged;
			List<byte> list = new List<byte>(src);
			List<byte> range = list.GetRange(0, BufferKeySize);
			List<byte> range2 = list.GetRange(BufferKeySize, BufferKeySize);
			setupRijndaelManaged.IV = range2.ToArray();
			byte[] bytes = new Rfc2898DeriveBytes(password, range.ToArray()).GetBytes(BufferKeySize);
			setupRijndaelManaged.Key = bytes;
			byte[] array = list.GetRange(BufferKeySize * 2, list.Count - BufferKeySize * 2).ToArray();
			using ICryptoTransform cryptoTransform = setupRijndaelManaged.CreateDecryptor(setupRijndaelManaged.Key, setupRijndaelManaged.IV);
			return cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		}
	}
}
