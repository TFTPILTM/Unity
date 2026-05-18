using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dog : MonoBehaviour
{
    private Animator animator;

    public AudioClip petClip;
    public AudioClip barkClip;

    private AudioSource audioSource; 
    void Start()
    {
        animator = GetComponent<Animator>();

        // 获取或添加 AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 开始狗叫（循环）
        audioSource.clip = barkClip;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void BeHappy()
    {
        animator.CrossFade("Befondled", 0);

        GameManager.instance.hasPetDog = true;
        GameManager.instance.dialogInfoIndex = 3;

        // 停止狗叫 ⭐核心修复
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        // 播放被抚摸音效（用GameManager没问题）
        GameManager.instance.PlaySound(petClip);

        Invoke("CanControlLuna", 0.75f);
        animator.SetBool("happy", true);
    }

    private void CanControlLuna()
    {
        GameManager.instance.canControl = true;
    }
}