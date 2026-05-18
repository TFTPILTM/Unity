using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEditor.UIElements;

public class JumpArea : MonoBehaviour
{
    
    public Transform JumpA;
    public Transform JumpB;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Luna"))
        {
            LunaController lunaController = collision.GetComponent<LunaController>();
            lunaController.Jump(true);
            Transform targetTrans;
            float distanceA = Vector2.Distance(collision.transform.position, JumpA.position);
            float distanceB = Vector2.Distance(collision.transform.position, JumpB.position);
            targetTrans = distanceA > distanceB ? JumpA : JumpB;
            //Linear缓动函数，匀速运动
            lunaController.transform.DOMove(targetTrans.position, 0.4f).SetEase(Ease.Linear).OnComplete( ()=> { EndJump(lunaController); });

            Transform LunaLocalTrans = lunaController.transform.GetChild(0);
            Sequence sequence = DOTween.Sequence();
            sequence.Append(LunaLocalTrans.DOLocalMoveY(1.0f, 0.2f).SetEase(Ease.InOutSine))//InOutSine缓动函数，先加速后减速
                    .Append(LunaLocalTrans.DOLocalMoveY(0f, 0.2f).SetEase(Ease.InOutSine));
                   
            sequence.Play();
            
        }
    }
    private void EndJump(LunaController lunaController)
    {
        lunaController.Jump(false);
        //在跳跃结束时执行的逻辑，例如重置状态、播放动画等
    }
}
