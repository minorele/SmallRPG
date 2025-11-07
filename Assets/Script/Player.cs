using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Player : MonoBehaviour
{
    private Rigidbody2D m_Rigidbody;
    //Collider2D coll;
    //Animator anim;


    // 属性设置
    private float m_Speed = 5f;
    private Vector2 m_Movement = Vector2.zero;


    public GameObject mybag;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody2D>();
        //coll = GetComponent<Collider2D>();
        //anim = GetComponent<Animator>();
    }

    private void Update()
    {
        PlayerMove();
        PlayerOpenBag();
    }

    void PlayerMove()
    {
        m_Movement.x = Input.GetAxisRaw("Horizontal");
        m_Movement.y = Input.GetAxisRaw("Vertical");
        m_Rigidbody.MovePosition(m_Rigidbody.position + m_Movement * m_Speed * Time.deltaTime);
    }

    void PlayerOpenBag()
    {
    
        if (Input.GetKeyDown(KeyCode.O))
        {
            print("按下O键");
            if (UIManager.Instance.panelDict.ContainsKey(UIConst.UIBag))
            {
                UIManager.Instance.ClosePanel(UIConst.UIBag);
            }
            else
            {
                UIManager.Instance.OpenPanel(UIConst.UIBag);
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            print("按下Q键");
            if (UIManager.Instance.panelDict.ContainsKey(UIConst.UIBadge))
            {
                UIManager.Instance.ClosePanel(UIConst.UIBadge);
            }
            else
            {
                UIManager.Instance.OpenPanel(UIConst.UIBadge);
            }
        }
    }


    void SwitchAnim()//切换动画
    {
        //if (movement != Vector2.zero)//保证Horizontal归0时，保留movment的值来切换idle动画的blend tree
        //{
        //    anim.SetFloat("horizontal", movement.x);
        //    anim.SetFloat("vertical", movement.y);
        //}
        //anim.SetFloat("speed", movement.magnitude);//magnitude 也可以用 sqrMagnitude 具体可以参考Api 默认返回值永远>=0
    }
}
