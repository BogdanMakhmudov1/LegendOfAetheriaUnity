using System.IO;
using UnityEngine;

public static class SaveSystem
{
    [System.Serializable]
    public class SaveData
    {
        public CharacterStats stats;
        public string faction;
        public int betrayalsTotal;
        public bool badEndingLocked;
        public bool sphereTaken;
        public int spherePowerLevel;
        public Vector3 playerPosition;
    }

    private static string PathFor(string slot) =>
        Path.Combine(Application.persistentDataPath, $"{slot}.json");

    public static void Save(string slot, SaveData data)
    {
        var json = JsonUtility.ToJson(data, true);
        File.WriteAllText(PathFor(slot), json);
        Debug.Log($"Saved: {PathFor(slot)}");
    }

    public static SaveData Load(string slot)
    {
        var path = PathFor(slot);
        if (!File.Exists(path)) return null;
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
    }
}