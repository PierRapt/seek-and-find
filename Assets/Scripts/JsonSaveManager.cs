using System.IO;
using UnityEngine;

public static class JsonSaveManager
{
    private static readonly string SaveFolder =
        Application.persistentDataPath;

    public static void Save<T>(string filename, T data)
    {
        string path = Path.Combine(SaveFolder, filename);

        string json = JsonUtility.ToJson(data, true);

        JsonEncryption.EncryptToFile(json, path);
    }

    public static T Load<T>(string filename) where T : new()
    {
        string path = Path.Combine(SaveFolder, filename);

        if (!File.Exists(path))
            return new T();

        try
        {
            string json = JsonEncryption.DecryptFromFile(path);

            return JsonUtility.FromJson<T>(json);
        }
        catch
        {
            Debug.LogError("Failed to load save.");

            return new T();
        }
    }

    public static bool Exists(string filename)
    {
        return File.Exists(Path.Combine(SaveFolder, filename));
    }

    public static void Delete(string filename)
    {
        string path = Path.Combine(SaveFolder, filename);

        if (File.Exists(path))
            File.Delete(path);
    }
}