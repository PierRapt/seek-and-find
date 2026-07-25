using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class JsonEncryption
{
    // Generate your own 32-byte key!
    // Example:
    // openssl rand -base64 32
    private static readonly byte[] EncryptionKey =
    {
        0x17,0x35,0xA2,0x6D,0x11,0xAF,0x72,0x83,
        0x99,0xD2,0x5F,0x18,0x77,0xAA,0xE4,0x92,
        0x3D,0xF1,0x42,0x0B,0xC8,0x6E,0x54,0xAB,
        0xCD,0xFE,0x81,0x25,0x39,0x4A,0x63,0x11
    };

    // Can be different from EncryptionKey.
    private static readonly byte[] HmacKey =
    {
        0x55,0xA1,0x93,0x22,0x8F,0x74,0x0A,0xBE,
        0x43,0x51,0xD2,0xEE,0x19,0xB6,0x7C,0x28,
        0x6F,0x0C,0xD9,0xB4,0xE7,0x10,0x82,0x39,
        0x1A,0x4F,0x72,0x63,0x88,0x91,0x3B,0xE0
    };

    public static void EncryptToFile(string json, string path)
    {
        using Aes aes = Aes.Create();

        aes.Key = EncryptionKey;
        aes.GenerateIV();

        byte[] plainBytes = Encoding.UTF8.GetBytes(json);

        using MemoryStream encryptedStream = new();

        encryptedStream.Write(aes.IV, 0, aes.IV.Length);

        using (CryptoStream crypto = new(
                   encryptedStream,
                   aes.CreateEncryptor(),
                   CryptoStreamMode.Write))
        {
            crypto.Write(plainBytes, 0, plainBytes.Length);
            crypto.FlushFinalBlock();
        }

        byte[] encryptedData = encryptedStream.ToArray();

        using HMACSHA256 hmac = new(HmacKey);
        byte[] hash = hmac.ComputeHash(encryptedData);

        using FileStream fs = new(path, FileMode.Create, FileAccess.Write);

        fs.Write(hash, 0, hash.Length);
        fs.Write(encryptedData, 0, encryptedData.Length);
    }

    public static string DecryptFromFile(string path)
    {
        byte[] file = File.ReadAllBytes(path);

        byte[] storedHash = new byte[32];
        Buffer.BlockCopy(file, 0, storedHash, 0, 32);

        byte[] encrypted = new byte[file.Length - 32];
        Buffer.BlockCopy(file, 32, encrypted, 0, encrypted.Length);

        using HMACSHA256 hmac = new(HmacKey);
        byte[] computed = hmac.ComputeHash(encrypted);

        if (!CryptographicOperations.FixedTimeEquals(storedHash, computed))
            throw new Exception("Save file integrity check failed.");

        byte[] iv = new byte[16];
        Buffer.BlockCopy(encrypted, 0, iv, 0, 16);

        using Aes aes = Aes.Create();
        aes.Key = EncryptionKey;
        aes.IV = iv;

        using MemoryStream input = new(encrypted, 16, encrypted.Length - 16);

        using CryptoStream crypto = new(
            input,
            aes.CreateDecryptor(),
            CryptoStreamMode.Read);

        using StreamReader reader = new(crypto);

        return reader.ReadToEnd();
    }
}