using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Potion : MonoBehaviour
{
    public GameObject Heal;
    public AudioClip PickClip;
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    //Debug.Log("血瓶被"+collision+"吃到了");
    //    //collision是碰撞到的物体，GetComponent<LunaController>()是获取这个物体上的LunaController组件，
    //    //如果有的话就返回这个组件的引用，如果没有就返回null
    //    LunaController lunaController = collision.GetComponent<LunaController>();
    //    if (lunaController != null)
    //    {
    //        if (lunaController.Currenthealth<lunaController.Maxhealth)
    //        {
    //            lunaController.ChangeHealth(1);
    //            Instantiate(Heal, transform.position, Quaternion.identity);
    //            Destroy(gameObject); 
    //        }

    //    }

    //}
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("血瓶被"+collision+"吃到了");
        //collision是碰撞到的物体，GetComponent<LunaController>()是获取这个物体上的LunaController组件，
        //如果有的话就返回这个组件的引用，如果没有就返回null
      
        if (GameManager.instance != null)
        {
            if (GameManager.instance.Currenthealth < GameManager.instance.Maxhealth)
            {
                GameManager.instance.ChangeHealth(50);
                Instantiate(Heal, transform.position, Quaternion.identity);
                GameManager.instance.PlaySound(PickClip);
                Destroy(gameObject);
            }

        }

    }
}
