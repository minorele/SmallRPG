using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public static class DataTool
{
    private static string SavePath => Application.persistentDataPath + "/inventory.json";

    public static void Save(BagData data)
    {
        string json = JsonUtility.ToJson(data, true);

        Debug.Log(Application.persistentDataPath);
        File.WriteAllText(SavePath, json);
    }

    public static BagData Load()
    {
        if (!File.Exists(SavePath)) return new BagData();
        string json = File.ReadAllText(SavePath);
        return JsonUtility.FromJson<BagData>(json);
    }
    
}
