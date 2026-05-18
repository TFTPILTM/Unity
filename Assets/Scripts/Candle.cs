using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Candle : MonoBehaviour
{
    public GameObject Effect;
    public AudioClip PickClip;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Instantiate(Effect, transform.position, Quaternion.identity);
        GameManager.instance.candleCount++;
        if (GameManager.instance.candleCount == 3)
        {
            GameManager.instance.dialogInfoIndex = 6;
        }
        GameManager.instance.audioSource.PlayOneShot(PickClip);
        Destroy(gameObject);
    }
}
