using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GmCmd
{
    [MenuItem("GmCmd/读取静态数据")]
    public static void ReadBagItems()
    {
        BagItemDatabase bagItemDatabase = Resources.Load<BagItemDatabase>("Data/BagItems");
        foreach (var item in bagItemDatabase.itemDatas)
        {
            Debug.Log($"ID: {item.id}, Name: {item.itemName}, Type: {item.type}, Star: {item.star}");
        }
    }





    [MenuItem("GmCmd/读取本地动态数据")]
    public static void ReadLocalBagItems()
    {
        //读取数据
        List<LocalItem> localItems = LocalBagItemData.Instance.LoadLocalItemData();

        foreach (var item in localItems)
        {
            Debug.Log($"UID: {item.uid},\n ID: {item.id}, Num: {item.num}, Level: {item.level}, IsNew: {item.isNew}");

        }

    }

    [MenuItem("GmCmd/存储本地动态数据")]
    public static void SaveLocalBagItems()
    {
        LocalBagItemData.Instance.localItems = new List<LocalItem>();
        for (int i = 0; i < 4; i++)
        {
            LocalItem item = new LocalItem();
            item.uid = Guid.NewGuid().ToString();
            item.id = i;
            item.num = i + 1;
            item.level = i + 1;
            item.isNew = i % 2 == 1;
            LocalBagItemData.Instance.localItems.Add(item);

        }
        LocalBagItemData.Instance.SaveLocalItemData();
    }

}
