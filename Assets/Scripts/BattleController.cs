using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BattleController : MonoBehaviour
{
    public static BattleController Instance;
    public EnemyController enemyController; 
    public Animator BattleLuna;
    public Animator BattleMonster;
    public Transform LunaTransform;
    public Transform MonsterTransform;
    private Vector3 MonsterInitPos;
    private Vector3 LunaInitPos;
    public SpriteRenderer MonsterSpriteRenderer;
    public SpriteRenderer LunaSpriteRenderer;
    private int monsterHP = 80;
    public GameObject SkillEffect;
    public GameObject HealEffect;

    public AudioClip AttackSound;
    public AudioClip LunaAttackSound;
    public AudioClip MonsterAttackSound;
    public AudioClip MonsterHurtSound;
    public AudioClip SkillSound;
    public AudioClip HealSound;
    public AudioClip LunaHurtSound;
    public AudioClip LunaDieSound;


    private void Awake()
    {
        Instance = this;
        MonsterInitPos = MonsterTransform.localPosition;
        LunaInitPos = LunaTransform.localPosition;
    }

    private void OnEnable()
    {
        LunaSpriteRenderer.color = new Color(1, 1, 1, 1);
        MonsterSpriteRenderer.color = new Color(1, 1, 1, 1);
        LunaTransform.localPosition = LunaInitPos;
        MonsterTransform.localPosition = MonsterInitPos;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void LunaAttack()//示例攻击方法
    {
        StartCoroutine(PerformAttackLogic());//启动攻击协程
    }

    //战斗设置方法，在每次进入战斗时调用，重置怪物状态和血量
    public void SetupBattle(EnemyController currentEnemy)
    {
        this.enemyController = currentEnemy;
        this.monsterHP = 80; // 重点：每次开战重置血量为80

        // 如果不同怪物血量不同，可以让 EnemyController 传值进来
        // this.monsterHP = currentEnemy.maxHP; 

        // 重置怪物的显示状态（防止上一场战斗留下的淡出效果）
        MonsterSpriteRenderer.color = Color.white;
        MonsterTransform.localPosition = MonsterInitPos;
    }


    //协程，是Unity中一种特殊的函数，可以在多个帧之间暂停执行，适用于处理需要等待的操作，例如动画、计时器等
    IEnumerator PerformAttackLogic()//示例攻击协程
    {
        //隐藏战斗UI
        UIManager.Instance.ShowOrHideBattleUI(false);
        //Luna向左移动
        BattleLuna.SetBool("MoveState", true);
        BattleLuna.SetFloat("MoveVal", -1);
        LunaTransform.DOLocalMove(MonsterInitPos + new Vector3(1.5f, 0, 0), 0.5f).OnComplete
            (
                () =>//匿名函数，攻击动画播放完成后的逻辑
                {
                    StartCoroutine(AttackAnimation());//启动攻击动画协程
                }
            );
        yield return new WaitForSeconds(0.1f);//等待0.1秒，直到Luna移动完成
        

    }
    IEnumerator LunaBack()
    {
        yield return new WaitForSeconds(0.4f);

        BattleLuna.SetBool("MoveState", true);
        BattleLuna.SetFloat("MoveVal", 1);

        LunaTransform.DOLocalMove(LunaInitPos, 0.35f);

        yield return new WaitForSeconds(0.35f); // 等回位完成

        BattleLuna.SetBool("MoveState", false);

        // 再触发 Monster攻击
        StartCoroutine(MonsterATAnimation());
    }
    IEnumerator AttackAnimation()
    {
        GameManager.instance.PlaySound(AttackSound);
        GameManager.instance.PlaySound(LunaAttackSound); 
        BattleLuna.SetBool("MoveState", false);
        BattleLuna.SetFloat("MoveVal", 0);
        BattleLuna.CrossFade("Attack", 0);//播放攻击动画,0表示立即切换到攻击动画
        yield return new WaitForSeconds(0.3f);//等待0.3秒，直到攻击动画播放完成
        monsterHP -= 30;

        if (monsterHP <= 0)
        {
            Debug.Log("Monster Dead");
            Destroy(enemyController.gameObject);
            GameManager.instance.EnterOrExitBattle(false);
            UIManager.Instance.ShowOrHideBattleUI(false);
            GameManager.instance.monsterCount++;
            if(GameManager.instance.monsterCount >= 3)
            {
                GameManager.instance.dialogInfoIndex = 9;//打败三个怪物后，更新对话索引
            }
            yield break;//退出协程
        }
        GameManager.instance.PlaySound(MonsterHurtSound);
        MonsterSpriteRenderer.DOFade(0, 0.2f).OnComplete(() =>//敌人淡出动画完成后的逻辑
        {

            //重置敌人位置和状态
            MonsterTransform.localPosition = MonsterInitPos;
            MonsterSpriteRenderer.color = new Color(1, 1, 1, 1);//重置敌人颜色为不透明
            StartCoroutine(LunaBack());//Luna归位协程
           

        });
 
    }
    public void MonsterAttack()
    {
        StartCoroutine(MonsterATAnimation());
    }

    IEnumerator MonsterATAnimation()
    {
        BattleMonster.SetBool("MoveState", true);
        BattleMonster.SetFloat("MoveVal", 1);

        MonsterTransform.DOLocalMove(LunaInitPos + new Vector3(-1.5f, 0, 0), 0.5f);
        GameManager.instance.PlaySound(MonsterAttackSound);
        yield return new WaitForSeconds(0.5f); // 等移动完成

        
        BattleMonster.CrossFade("Attack", 0);
        BattleLuna.CrossFade("attacked", 0.3f);

        yield return new WaitForSeconds(0.3f); // 等攻击动画

        GameManager.instance.PlaySound(LunaHurtSound);
        LunaSpriteRenderer.DOFade(0, 0.2f);

        yield return new WaitForSeconds(0.2f);
        GameManager.instance.ChangeHealth(-30);
        JudgePlayerHP();

        LunaTransform.localPosition = LunaInitPos;
        LunaSpriteRenderer.color = new Color(1, 1, 1, 1);

        StartCoroutine(MonsterBack());
    }

    IEnumerator MonsterBack()
    {
        yield return new WaitForSeconds(0.5f);
        BattleMonster.SetBool("MoveState", true);
        BattleMonster.SetFloat("MoveVal", -1);
        MonsterTransform.DOLocalMove(MonsterInitPos, 0.5f).OnComplete
        (
            () =>
            {
                BattleMonster.SetBool("MoveState", false);
                UIManager.Instance.ShowOrHideBattleUI(true);
            }
         );
    }


    //Luna防御
    public void LunaDefend()
    {
        StartCoroutine(LunaDenfendLogic());
    }

    IEnumerator LunaDenfendLogic()
    {
        UIManager.Instance.ShowOrHideBattleUI(false);
       
        BattleLuna.SetBool("Defend", true);
        yield return new WaitForSeconds(0.3f);  
        BattleMonster.SetBool("MoveState", true);
        BattleMonster.SetFloat("MoveVal", 1);

        MonsterTransform.DOLocalMove(LunaInitPos + new Vector3(-1f, 0, 0), 0.5f);

        yield return new WaitForSeconds(0.5f); // 等移动完成

        BattleMonster.CrossFade("Attack", 0);
       

        yield return new WaitForSeconds(0.3f); // 等攻击动画

        LunaTransform.DOLocalMove(LunaInitPos + new Vector3(1, 0, 0),0.2f).OnComplete
            (
                () =>
                {
                    LunaTransform.DOLocalMove(LunaInitPos, 0.2f);
                    BattleLuna.SetBool("Defend", false);

                }
            );

        StartCoroutine(MonsterBack());
    }

    public void LunaUseSkill()
    {
        if(GameManager.instance.CanUseSkill(30))
        {
            StartCoroutine(LunaUseSkillLogic());
        }
    }
    IEnumerator LunaUseSkillLogic()
    {
        UIManager.Instance.ShowOrHideBattleUI(false);
        GameManager.instance.ChangeMP(-30);
        BattleLuna.CrossFade("skill", 0);
        yield return new WaitForSeconds(0.5f); // 等技能动画
        GameObject go = Instantiate(SkillEffect, MonsterTransform);
        go.transform.localPosition = Vector3.zero;//技能特效位置调整
        GameManager.instance.PlaySound(LunaAttackSound);
        GameManager.instance.PlaySound(SkillSound);
        yield return new WaitForSeconds(0.5f); // 等特效动画

        monsterHP -= 40;
        if (monsterHP <= 0)
        {
            Debug.Log("Monster Dead");
            Destroy(enemyController.gameObject);
            GameManager.instance.EnterOrExitBattle(false);
            UIManager.Instance.ShowOrHideBattleUI(false);
            GameManager.instance.monsterCount++;
            if (GameManager.instance.monsterCount >= 3)
            {
                GameManager.instance.dialogInfoIndex = 9;//打败三个怪物后，更新对话索引
            }
            yield break;


        }
        GameManager.instance.PlaySound(MonsterHurtSound);
        MonsterSpriteRenderer.DOFade(0.3f, 0.2f).OnComplete(() =>
        {
            //重置敌人位置和状态
            MonsterTransform.localPosition = MonsterInitPos;
            MonsterSpriteRenderer.color = new Color(1, 1, 1, 1);//重置敌人颜色为不透明
            StartCoroutine(MonsterATAnimation());
        });
    }
    public void RecoverHP()
    {
        if (!GameManager.instance.CanUseSkill(30))
        {
           return;
        }
        StartCoroutine(RecoverHPLogic());
    }

    IEnumerator RecoverHPLogic()
    {
        UIManager.Instance.ShowOrHideBattleUI(false);
        GameManager.instance.ChangeMP(-30);
        BattleLuna.CrossFade("heal", 0); 
        GameManager.instance.PlaySound(LunaAttackSound);
        GameManager.instance.PlaySound(HealSound);
        yield return new WaitForSeconds(0.5f); // 等治疗动画
        GameObject go = Instantiate(HealEffect, LunaTransform);
        go.transform.localPosition = Vector3.zero;//治疗特效位置调整
        yield return new WaitForSeconds(0.5f); // 等特效动画
        GameManager.instance.ChangeHealth(40);
        StartCoroutine(MonsterATAnimation());
    }

    private void JudgePlayerHP()
    {
        if(GameManager.instance.Currenthealth <= 0)
            {
                BattleLuna.CrossFade("knockdown", 0);
                GameManager.instance.PlaySound(LunaDieSound);
            LunaSpriteRenderer.DOFade(0, 0.8f).OnComplete(()=>
                {
                    GameManager.instance.EnterOrExitBattle(false);
                    UIManager.Instance.ShowOrHideBattleUI(false);
                });
                Debug.Log("Luna Dead");
               
                
        }
    }
    public void LunaEscape()
    {
        UIManager.Instance.ShowOrHideBattleUI(false);
        LunaTransform.DOLocalMove(LunaInitPos + new Vector3(5f, 0, 0), 0.5f).OnComplete
            (
                () =>
                {
                    GameManager.instance.EnterOrExitBattle(false);
                    UIManager.Instance.ShowOrHideBattleUI(false);
                }
            );
        BattleLuna.SetBool("MoveState", true);
        BattleLuna.SetFloat("MoveVal", 1);

        if (enemyController != null)
        {
            enemyController.ResetBattleState();
        }
    }    
}
