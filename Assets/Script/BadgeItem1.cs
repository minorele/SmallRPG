using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MintGame.Market.UI
{
    public class BadgeItem1 : MonoBehaviour,IBeginDragHandler, IEndDragHandler, IDragHandler
    {

        private Transform m_BadgeTrans;
        private Vector3 m_BadgeLocalPos;

        void Awake()
        {
            m_BadgeTrans = transform.Find("Badge").GetComponent<Transform>(); 
            m_BadgeLocalPos = m_BadgeTrans.localPosition;
        }

        void OnDestroy()
        {
            m_FloatSequence?.Kill();
            m_RotateSequence?.Kill();
            m_SlideOriginTween?.Kill();
            m_InertiaSlideTween?.Kill();
        }
        void Start()
        {
            StartFloatAndRoate();
        }


        #region 自定义事件
        private Vector2 m_DragStartPos;
        private Vector2 m_DragEndPos;
        /// <summary>
        /// 拖动事件开始
        /// </summary>
        public void OnBeginDrag(PointerEventData InEventData)
        {
            print("OnBeginDrag");
            StopCurTween();
            m_DragStartPos = InEventData.position;

        }

        /// <summary>
        /// 拖动事件中
        /// </summary>
        public void OnDrag(PointerEventData InEventData)
        {

            float deltaX = InEventData.delta.x;
            float rotationSpeed = 0.3f;
            m_BadgeTrans.localRotation *= Quaternion.Euler(0, -deltaX * rotationSpeed, 0);

        }

        /// <summary>
        /// 拖动事件结束
        /// </summary>
        public void OnEndDrag(PointerEventData InEventData)
        {
            m_DragEndPos = InEventData.position;
            StartInertiaSilde();
        }
        #endregion




        #region 动画
        private float m_FloatDistance = 10.0f;
        private float m_RotationAngle = 15.0f;
        private float m_Duration = 2.0f;
        private Sequence m_FloatSequence;
        private Sequence m_RotateSequence;
        private Tween m_InertiaSlideTween;
        private Tween m_SlideOriginTween;
        /// <summary>
        /// 开始徽章悬浮旋转循环动画
        /// </summary>
        public void StartFloatAndRoate()
        {
            // 悬浮动画
            if (m_FloatSequence == null)
            {
                m_FloatSequence = DOTween.Sequence()
                    .Append(m_BadgeTrans.DOLocalMoveY(m_BadgeLocalPos.y + m_FloatDistance, m_Duration).SetEase(Ease.InOutSine))
                    .SetLoops(-1, LoopType.Yoyo);
            }
            // 旋转动画
            m_RotateSequence = DOTween.Sequence()
                .Append(m_BadgeTrans.DOLocalRotateQuaternion(Quaternion.Euler(new Vector3(0, m_RotationAngle, 0)), m_Duration).SetEase(Ease.Linear))
                .Append(m_BadgeTrans.DOLocalRotateQuaternion(Quaternion.Euler(Vector3.zero), m_Duration).SetEase(Ease.Linear))
                .Append(m_BadgeTrans.DOLocalRotateQuaternion(Quaternion.Euler(new Vector3(0, -m_RotationAngle, 0)), m_Duration).SetEase(Ease.Linear))
                .Append(m_BadgeTrans.DOLocalRotateQuaternion(Quaternion.Euler(Vector3.zero), m_Duration).SetEase(Ease.Linear))
                .SetLoops(-1);
        }

        /// <summary>
        /// 停止当前存在的动画
        /// </summary>
        private void StopCurTween()
        {
            if (m_RotateSequence != null && m_RotateSequence.IsPlaying())
            {
                m_RotateSequence.Pause();
            }
            if (m_InertiaSlideTween != null && m_InertiaSlideTween.IsActive())
            {
                m_InertiaSlideTween.Kill();
                m_InertiaSlideTween = null;
            }
            if (m_SlideOriginTween != null && m_SlideOriginTween.IsActive())
            {
                m_SlideOriginTween.Kill();
                m_SlideOriginTween = null;
            }

        }
        /// <summary>
        /// 恢复自动旋转动画播放
        /// </summary>
        private void RecoveryRotate()
        {

            if (m_RotateSequence != null && m_FloatSequence.IsActive())
            {
                m_RotateSequence.Rewind();
                m_RotateSequence.Play();
            }

        }

        /// <summary>
        /// 开始惯性滑动动画
        /// </summary>
        private float m_InertiaDurationCoef = 0.005f;
        private float m_InertiaSlideCoef = 0.1f;
        private void StartInertiaSilde()
        {
            float moveX = m_DragStartPos.x - m_DragEndPos.x;

            float duration = Math.Abs(moveX) * m_InertiaDurationCoef;
            float rotateAngle = moveX * m_InertiaSlideCoef;
            Quaternion rotate = Quaternion.Euler(m_BadgeTrans.localRotation.eulerAngles + new Vector3(0, rotateAngle, 0));
            m_InertiaSlideTween = m_BadgeTrans.DOLocalRotateQuaternion(rotate, duration)
                .SetEase(Ease.OutSine)
                .OnComplete(() =>
                {
                    m_InertiaSlideTween = null;
                    DOVirtual.DelayedCall(1f, () =>
                    {
                        StartSlideOrigin();
                    });
                });
        }

        /// <summary>
        /// 开始滑动至原来位置动画
        /// </summary>
        private void StartSlideOrigin()
        {
            float duration = 5f;
            m_SlideOriginTween = m_BadgeTrans.DOLocalRotateQuaternion(Quaternion.Euler(Vector3.zero), duration)
                .SetEase(Ease.InOutSine)
                .OnComplete(() =>
                {
                    m_SlideOriginTween = null;
                    RecoveryRotate();


                });
        }
        #endregion
    }
}


