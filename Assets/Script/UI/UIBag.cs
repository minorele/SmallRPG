using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class UIBag : BasePanel, IDragHandler
{

    private RectTransform m_RectTrans;
    private Button m_CloseBtn;
    private RectTransform m_BagContentRectTrans;
    private TMP_Text m_BagItemInfoText;


    protected override void Awake()
    {
        //m_RectTrans = GetComponent<RectTransform>();
        //m_CloseBtn = m_RectTrans.Find("Top/CloseBtn").GetComponent<Button>();

        //m_BagContentRectTrans = m_RectTrans.Find("Middle/Scroll/Viewport/Content").GetComponent<RectTransform>();
        //m_BagItemInfoText = m_RectTrans.Find("Bottm/ItemInfo").GetComponent<TMP_Text>();




        //m_CloseBtn.onClick.AddListener(base.ClosePanel); 

    }
    public void OnDrag(PointerEventData eventData)
    {
        m_RectTrans.anchoredPosition += eventData.delta;
    }

  
}
