using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class InvManager : MonoBehaviour
{
    //// 实例
    //static InvManager instance;

    //// 背包中实际物体数据库
    //public GearDatabase gearDatabase;

    //public GameObject slotGrid;
    //public GameObject emptySlot;
    //public TMP_Text itemInfo;

    //public List<GameObject> slots = new List<GameObject>();
    //private void Awake()
    //{
    //    if (instance != null)
    //    {
    //        Destroy(this);
    //    }
    //    instance = this;
    //}


    //private void OnEnable()
    //{

    //    Debug.Log(" bag on enalbe");
    //    instance.itemInfo.text = "";
    //    RefreshItem();
        
    //}

    //public static void UpdateItemInfo(string itemInfo)
    //{
    //    instance.itemInfo.text = itemInfo;
    //}


    //public static void RefreshItem()
    //{
    //    for (int i = 0; i < instance.slotGrid.transform.childCount; i++)
    //    {
    //        Destroy(instance.slotGrid.transform.GetChild(i).gameObject);
    //    }
    //    Debug.Log($"mabbag items nums :{instance.gearDatabase.items.Count}");
    //    instance.slots.Clear();
    //    for (int i = 0; i < instance.gearDatabase.items.Count; i++)
    //    {
            
    //        //CreateNewItem(instance.mybag.items[i]);
            
    //        GameObject emotySlot = Instantiate(instance.emptySlot);
 
    //        instance.slots.Add(emotySlot);

    //        instance.slots[i].transform.SetParent(instance.slotGrid.transform);
    //        instance.slots[i].GetComponent<Slot>().slotId = i;
    //        instance.slots[i].GetComponent<Slot>().SetupSlot(instance.gearDatabase.items[i]);

    //        //Debug.Log(instance.mybag.items[i]?.itemInfo);

    //    }

    //}
}
