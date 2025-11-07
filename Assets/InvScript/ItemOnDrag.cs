using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;
public class ItemOnDrag : MonoBehaviour { 
    //IBeginDragHandler, IEndDragHandler, IDragHandler


    //    public Transform oriParent;
    //    public GearDatabase mybag;

    //    private int currentItemId;
    //    public void OnBeginDrag(PointerEventData eventData)
    //    {
    //       oriParent = transform.parent;
    //       Debug.Log($"拖拽开始{oriParent.name}");
    //       currentItemId = oriParent.GetComponent<Slot>().slotId;
    //       transform.SetParent(transform.parent.parent);
    //       transform.position = eventData.position;

    //        GetComponent<CanvasGroup>().blocksRaycasts = false;

    //    }

    //    public void OnDrag(PointerEventData eventData)
    //    {
    //        transform.position = eventData.position;

    //        //Debug.Log(eventData.pointerCurrentRaycast.gameObject.name);
    //    }

    //    public void OnEndDrag(PointerEventData eventData)
    //    {
    //        if (eventData.pointerCurrentRaycast.gameObject != null)
    //        {
    //            if (eventData.pointerCurrentRaycast.gameObject.name == "ItemImage")
    //            {


    //                // 将当前拖拽的物体放到目标格子(SLot)的原位置（也就是把 A 拖到 B 上，A 替换 B 的位置）
    //                // 把当前拖拽的物品的父物体设置（通常是 Slot）

    //                // 被拖拽的物品的目标slot
    //                Transform targetSlot = eventData.pointerCurrentRaycast.gameObject.transform.parent.parent;
    //                transform.SetParent(targetSlot);
    //                transform.position = targetSlot.position;


    //                var temp = mybag.items[currentItemId];
    //                // 当前编号变为投射物品的编号
    //                mybag.items[currentItemId] = mybag.items[eventData.pointerCurrentRaycast.gameObject.GetComponentInParent<Slot>().slotId];
    //                mybag.items[eventData.pointerCurrentRaycast.gameObject.GetComponentInParent<Slot>().slotId] = temp;


    //                // 投射到的对象，即被挡住的物品对象  他的父亲设置为原始的slot和对应的位置
    //                Transform targetImage = eventData.pointerCurrentRaycast.gameObject.transform;
    //                targetImage.parent.position = oriParent.position;
    //                targetImage.parent.SetParent(oriParent);

    //                GetComponent<CanvasGroup>().blocksRaycasts = true;
    //                return;

    //            }

    //            if (eventData.pointerCurrentRaycast.gameObject.name == "Slot(Clone)")
    //            {
    //                // 如果当前对象为空格子
    //                // 这个时候 投射的对象直接是slot 设置即可
    //                transform.SetParent(eventData.pointerCurrentRaycast.gameObject.transform);
    //                transform.position = eventData.pointerCurrentRaycast.gameObject.transform.position;

    //                mybag.items[eventData.pointerCurrentRaycast.gameObject.GetComponentInParent<Slot>().slotId] = mybag.items[currentItemId];

    //                if (eventData.pointerCurrentRaycast.gameObject.GetComponent<Slot>().slotId != currentItemId)
    //                {
    //                    mybag.items[currentItemId] = null;
    //                }
    //                GetComponent<CanvasGroup>().blocksRaycasts = true;
    //                return;
    //            }

    //        }
    //        //其他任何位置都归位
    //        transform.SetParent(oriParent);
    //        transform.position = oriParent.position;
    //        GetComponent<CanvasGroup>().blocksRaycasts = true;

    //    }



}
