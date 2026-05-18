using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    //轴向控制
    public bool vertical;
    public float speed = 3f;
    //方向控制
    //1为正向，-1为反向
    private int direction = 1;
    //方向改变时间间隔
    public float changeTime = 3.0f;
    //计时器
    private float timer;
    //动画控制器，刚体引用，用于控制敌人动画和物理行为
    private Animator animator;
    public Rigidbody2D rigidbody2d;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        timer = changeTime;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        timer-=Time.deltaTime;
        if(timer<=0)//如果计时器小于等于0，改变方向并重置计时器
        {
            direction = -direction;
            timer = changeTime;//重置计时器,以便下次改变方向
        }


    }

    private void FixedUpdate()
    {
        Vector3 pos = rigidbody2d.position;
        if(vertical)//如果是垂直移动
        {
            pos.y += Time.fixedDeltaTime * speed * direction;
            animator.SetFloat("LookX", 0);
            animator.SetFloat("LookY", direction);
        }
        else//如果是水平移动 
        {
            pos.x += Time.fixedDeltaTime * speed * direction;
            animator.SetFloat("LookX", direction);
            animator.SetFloat("LookY", 0);
        }
        rigidbody2d.MovePosition(pos);
    }
    private bool inBattle = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Luna") && !inBattle)
        {
            // 如果 Instance 为空，手动找一次，防止脚本启动顺序导致的报错
            if (BattleController.Instance == null)
            {
                BattleController.Instance = FindObjectOfType<BattleController>();
            }

            // 再次检查确认是否找到了
            if (BattleController.Instance != null)
            {
                inBattle = true;
                BattleController.Instance.SetupBattle(this); // 通过单例初始化战斗

                GameManager.instance.EnterOrExitBattle(true);
                UIManager.Instance.ShowOrHideBattleUI(true);
            }
            else
            {
                Debug.LogError("场景中没有找到 BattleController 物体，请检查层级面板！");
            }
        }
    }
    public void ResetBattleState()
    {
        inBattle = false;
    }
}
