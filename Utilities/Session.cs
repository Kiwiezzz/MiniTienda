using MiniTienda.Enums;
using MiniTienda.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MiniTienda.Utilities
{
    internal class Session
    {
        // File
        static string fileName = "users.dat";
        static string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", fileName);
        static string legacyFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
        // keys for encriptation
        static string key = "m8^qRz#d!LwT4pJx";  // 16 bytes para AES-128
        static string iv = "Yz2N@5sH*Bk7W#Qp"; // 16 bytes para AES
        // root credentials
        static string rootName = "root";
        static string rootPassword = "root";

        public static bool VerifyRootCredentials(string username, string password)
        {
            return username == rootName && password == rootPassword;
        }

        /// <summary>
        /// Encripta el json
        /// </summary>
        /// <param name="plainText"></param>
        /// <returns></returns>
        static byte[] Encrypt(string plainText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText);
                    }

                    return ms.ToArray();
                }
            }
        }

        /// <summary>
        /// Desencripta el json
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        static string Decrypt(byte[] cipherText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream ms = new MemoryStream(cipherText))
                using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        /// <summary>
        /// Guarda todos los usuarios
        /// </summary>
        /// <param name="users">Lista con todos los usuarios a guardar</param>
        public static void SaveUsers(List<User> users)
        {
            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string json = JsonConvert.SerializeObject(users, Newtonsoft.Json.Formatting.Indented);
            byte[] encryptedJson = Encrypt(json);
            File.WriteAllBytes(filePath, encryptedJson);
        }

        public static List<User> LoadUsers()
        {
            string pathToRead = File.Exists(filePath)
                ? filePath
                : (File.Exists(legacyFilePath) ? legacyFilePath : string.Empty);

            if (!string.IsNullOrEmpty(pathToRead) && new FileInfo(pathToRead).Length > 0)
            {
                try
                {
                    byte[] encryptedJson = File.ReadAllBytes(pathToRead);
                    string decryptedJson = Decrypt(encryptedJson);

                    return JsonConvert.DeserializeObject<List<User>>(decryptedJson) ?? new List<User>();
                }
                catch
                {
                    return new List<User>();
                }
            }
            return new List<User>();
        }

        public static bool VerifyPassword(User user, string password)
        {
            if (string.IsNullOrEmpty(user.Password) || string.IsNullOrEmpty(password))
                return false;

            try
            {
                return BCrypt.Net.BCrypt.Verify(password, user.Password);
            }
            catch
            {
                return false;
            }
        }

        public static string EncryptPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool IsUsernameValid(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            string trimmed = username.Trim();
            if (trimmed.Length < 3)
                return false;

            if (string.Equals(trimmed, rootName, StringComparison.OrdinalIgnoreCase))
                return false;

            return Regex.IsMatch(trimmed, @"^[a-zA-Z0-9_]+$");
        }
        public static bool IsPasswordSecure(string password)
        {
            if (password.Length < 6)
                return false;

            if (!Regex.IsMatch(password, @"[A-Z]"))
                return false;

            if (!Regex.IsMatch(password, @"[a-z]"))
                return false;

            if (!Regex.IsMatch(password, @"[0-9]"))
                return false;

            if (password.Contains(" "))
                return false;

            return true;
        }

	}
}
