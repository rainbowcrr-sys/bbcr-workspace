using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace UnityCipher
{
	public class RSAEncryption
	{
		public static KeyValuePair<string, string> GenrateKeyPair(int keySize)
		{
			RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(keySize);
			string key = rSACryptoServiceProvider.ToXmlString(includePrivateParameters: false);
			string value = rSACryptoServiceProvider.ToXmlString(includePrivateParameters: true);
			return new KeyValuePair<string, string>(key, value);
		}

		public static string Encrypt(string plane, string publicKey)
		{
			return Convert.ToBase64String(Encrypt(Encoding.UTF8.GetBytes(plane), publicKey));
		}

		public static byte[] Encrypt(byte[] src, string publicKey)
		{
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
			rSACryptoServiceProvider.FromXmlString(publicKey);
			return rSACryptoServiceProvider.Encrypt(src, fOAEP: false);
		}

		public static string Decrypt(string encrtpted, string privateKey)
		{
			byte[] bytes = Decrypt(Convert.FromBase64String(encrtpted), privateKey);
			return Encoding.UTF8.GetString(bytes);
		}

		public static byte[] Decrypt(byte[] src, string privateKey)
		{
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
			rSACryptoServiceProvider.FromXmlString(privateKey);
			return rSACryptoServiceProvider.Decrypt(src, fOAEP: false);
		}
	}
}
