using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BagData
{
    public List<BagItem> items = new List<BagItem>();
}

[System.Serializable]
public class BagItem
{
    public string itemID;
    public int count;
}

