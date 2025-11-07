using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalBagItemData
{ 
    private static LocalBagItemData _instance;
    public static LocalBagItemData Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new LocalBagItemData();
            }
            return _instance;
        }
    }
    public List<LocalItem> localItems;

    public void SaveLocalItemData()
    {
        string bagJson = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("LocalBagItemData", bagJson);
        PlayerPrefs.Save();

    }

    public List<LocalItem> LoadLocalItemData()
    {
        if (localItems != null)
        {
            return localItems;
        }
        if (PlayerPrefs.HasKey("LocalBagItemData"))
        {
            string bagJson = PlayerPrefs.GetString("LocalBagItemData");
            List<LocalItem> items = JsonUtility.FromJson<LocalBagItemData>(bagJson).localItems;
            return items;
        }
        else
        {
            return new List<LocalItem>();
        }
    }
}

[System.Serializable]
public class LocalItem
{
    public string uid;
    public int id;
    public int num;
    public int level;
    public bool isNew;


}

