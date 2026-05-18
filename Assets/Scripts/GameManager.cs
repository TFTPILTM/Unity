using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private int maxhealth = 100;
    private int currenthealth;
    public int Currenthealth { get { return currenthealth; } }
    public int Maxhealth { get { return maxhealth; } }

    private int LunaMP = 100;//Luna最大蓝量
    private int LunaCurrentMP;

    public GameObject Battlego;//战斗界面
    public bool isInBattle = false;


    public int dialogInfoIndex;
    public bool canControl;

    public bool hasPetDog;
    public int candleCount;
    public int monsterCount;

    public AudioSource audioSource;
    public AudioClip NormalClip;
    public AudioClip BattleClip;

    private void Awake()
    {
      
       
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        canControl = true;//游戏开始时默认可以控制角色
        EnterOrExitBattle(false);//游戏开始时默认不在战斗状态，隐藏战斗界面

        currenthealth = 100;
        float fillPercent = (float)currenthealth / maxhealth;//当前血量占最大血量的百分比
        UIManager.Instance.SetHPval(fillPercent);//调用UIManager的SetHPval方法来更新血量显示

        LunaCurrentMP = LunaMP;//初始化当前蓝量为最大蓝量
        float fillMPPercent = (float)LunaCurrentMP / LunaMP;//当前蓝量占最大蓝量的百分比
        UIManager.Instance.SetMPval(fillMPPercent);//调用UIManager的SetMPval方法来更新蓝量显示

    }
    private void Start()
    {
        
        UIManager.Instance.ShowOrHideTalkUI(false);//隐藏对话UI
        UIManager.Instance.ShowOrHideBattleUI(false);//隐藏战斗UI
        NPCDialog npcDialog = FindObjectOfType<NPCDialog>();
        npcDialog.DisplayFirstDialog();
        
    }
    //Luna的血量变化方法，amount为血量变化的数值，可以是正数（回血）或负数（受伤）
    public void ChangeHealth(int amount)
    {
        currenthealth = Mathf.Clamp(currenthealth + amount, 0, maxhealth);
        Debug.Log(currenthealth + "/" + maxhealth);

        float fillPercent = (float)currenthealth / maxhealth;
        UIManager.Instance.SetHPval(fillPercent);

        if (currenthealth <= 0)
        {
            Debug.Log("Luna Dead");

            EnterOrExitBattle(false); // 退出战斗
        }
    }
    //Luna的蓝量变化方法，amount为蓝量变化的数值，可以是正数（回复）或负数（消耗）
    public void ChangeMP(int amount)
    {
        LunaCurrentMP = Mathf.Clamp(LunaCurrentMP + amount, 0, LunaMP);
        Debug.Log(LunaCurrentMP + "/" + LunaMP);

        float fillPercent = (float)LunaCurrentMP / LunaMP;
        UIManager.Instance.SetMPval(fillPercent);

        if (LunaCurrentMP <= 0)
        {
            LunaCurrentMP = 0;
            Debug.Log("Luna No MP");
        }
    }

    //技能使用判定方法，skillCost为技能的蓝量消耗值，返回值为一个布尔值，表示是否可以使用技能
    public bool CanUseSkill(int skillCost)
    {
        return LunaCurrentMP >= skillCost;
    }
    public void EnterOrExitBattle(bool enter = true)
    {
        isInBattle = enter;
        Battlego.SetActive(enter);
        if (enter)
        {
            PlayMusic(BattleClip);
        }
        else
        {
            PlayMusic(NormalClip);
        }
    }

    public void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
 
    public void PlayMusic(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }
}
