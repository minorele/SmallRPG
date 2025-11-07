using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(menuName = "Bag/Item", fileName = "New")]
public class BagItemDatabase : ScriptableObject
{
    public List<ItemData> itemDatas = new List<ItemData>();
}

[System.Serializable]
public class ItemData
{
    public int id;
    public int type;
    public int star;
    public string itemName;
    [TextArea(2, 6)]
    public string description;
    [TextArea(2, 6)]
    public string skillDescription;
    public string imagePath;

}

