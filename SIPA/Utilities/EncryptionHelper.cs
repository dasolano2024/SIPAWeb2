using System;
using System.Security.Cryptography;
using System.Text;

namespace SIPA.Utilities
{
	public class EncryptionHelper
	{
        private static readonly byte[] Key = GetKeyFromText("3Excel$2023*");
        private static readonly byte[] IV = GetKeyFromText("1v876hsg.srw$md.hwg$dh");

        public static string Encrypt(string plainText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                    }
                    return Convert.ToBase64String(msEncrypt.ToArray());
                }
            }
        }

        public static string Decrypt(string cipherText)
        {
            byte[] cipherTextBytes = Convert.FromBase64String(cipherText);
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                using (MemoryStream msDecrypt = new MemoryStream(cipherTextBytes))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }

        static byte[] GetKeyFromText(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);
                // Tomar solo los primeros 16 bytes (128 bits) del hash
                byte[] key = new byte[16];
                Array.Copy(hashBytes, key, 16);
                return key;
            }
        }

        static string GetUtf8String(string msg)
        {
            string utftext = "";
            msg = msg.Replace("\r", "");
            msg = msg.Replace("\n", "");
            msg = msg.Replace("\r\n", "");
            msg = msg.Replace("\r\r", "");
            msg = msg.Replace("\n\n", "");

            msg = msg.Replace("\\r", "");
            msg = msg.Replace("\\n", "");
            msg = msg.Replace("\\r\\n", "");
            msg = msg.Replace("\\r\\r", "");
            msg = msg.Replace("\\n\\n", "");
            for (var n = 0; n < msg.Length; n++)
            {

                int c = msg[n];

                if (c < 128)
                {
                    utftext += Convert.ToChar(c);
                }
                else if ((c > 127) && (c < 2048))
                {
                    utftext += Convert.ToChar((c >> 6) | 192);
                    utftext += Convert.ToChar((c & 63) | 128);
                }
                else
                {
                    utftext += Convert.ToChar((c >> 12) | 224);
                    utftext += Convert.ToChar(((c >> 6) & 63) | 128);
                    utftext += Convert.ToChar((c & 63) | 128);
                }

            }

            return utftext;
        }
    }
}

