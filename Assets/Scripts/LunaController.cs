using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEngine;

public class LunaController : MonoBehaviour
{
    private Rigidbody2D rigidbody2d;
    public float movespeed;
    //private int maxhealth = 5;
    //private int currenthealth;

    //将maxhealth和currenthealth设置为属性
    //在外只能对其访问而不能更改
    //public int Currenthealth { get { return currenthealth; } }
    //public int Maxhealth { get { return maxhealth; } }

    /*//添加一个Animator组件的引用
    //在Unity编辑器中将Luna的Animator组件拖到这个字段上
    //跟Rigidbody2D组件的引用方法不同，Animator是在外部添加的组件，而不是在代码中通过GetComponent获取的组件
     public Animator animator;
    */
    private Animator animator;
    private Vector2 lookDirection = new Vector2(1, 0);//默认朝右

    private float moveValue = 0f;
    private Vector2 move;

    public AudioSource moveAudioSource;
    public AudioClip moveClip;
    // Start is called before the first frame update
    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        //currenthealth = 3;
       
        Application.targetFrameRate = 60;
        animator = GetComponentInChildren<Animator>();

        Debug.Log("Animator object: " + animator.gameObject.name);
        Debug.Log("Controller: " + animator.runtimeAnimatorController);
        if (animator == null)
        {
            Debug.LogError("Animator component not found on " + gameObject.name);
            return;
        }
        Debug.Log(animator);

        
        //animator.Update(0f);//重置动画状态并立即更新动画，以确保动画状态正确显示

        //float fillPercent = (float)currenthealth / maxhealth;//当前血量占最大血量的百分比
        //UIManager.Instance.SetHPval(fillPercent);//调用UIManager的SetHPval方法来更新血量显示
    }

    // Update is called once per frame
    void Update()
    {
        bool isMoving = !Mathf.Approximately(move.x, 0) || !Mathf.Approximately(move.y, 0);

        if (isMoving)
        {
            if (!moveAudioSource.isPlaying)
            {
                moveAudioSource.clip = moveClip;
                moveAudioSource.loop = true;
                moveAudioSource.Play();
            }
        }
        else
        {
            if (moveAudioSource.isPlaying)
            {
                moveAudioSource.Stop();
            }
        }

        if (!GameManager.instance.canControl) return;
        //玩家输入监听
        float horizontal = Input.GetAxisRaw("Horizontal"); //获取玩家水平轴向输入值
        float vertical = Input.GetAxisRaw("Vertical");     //获取玩家垂直轴向输入值
        move = new Vector2(horizontal, vertical);
        animator.SetFloat("MoveValue", 0);
       
        //如果玩家有输入（水平或垂直轴向输入值不为0），则更新lookDirection
        if (!Mathf.Approximately(move.x,0)||!Mathf.Approximately(move.y,0))
        {
            lookDirection.Set(move.x, move.y);
            lookDirection.Normalize();//将lookDirection向量的长度归一化为1，保持其方向不变
            moveValue = 1;
            animator.SetFloat("MoveValue", 1);
            if(Input.GetKey(KeyCode.LeftShift))
             {
            moveValue = 2f;
            animator.SetFloat("MoveValue", 2);
                 }
        }
        //动画的控制
        animator.SetFloat("WalkX", lookDirection.x);
        animator.SetFloat("WalkY", lookDirection.y);
       
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Talk();
        }
    }

    //区分于Update函数，FixUpdate是每秒固定运行一定的次数，而不是按照帧数，物理
    //系统常用FixUpdate函数，以防速度随帧率变化而变化
    private void FixedUpdate()
    {

        Vector2 position = transform.position;//属性
        //position.x = position.x + moveValue * movespeed * horizontal * Time.deltaTime;//*Time.deltaTime是每秒进行一次的意思
        //position.y = position.y + moveValue * movespeed * vertical * Time.deltaTime;
        position=position+ moveValue * movespeed * move * Time.fixedDeltaTime;
        //transform.position = position;
        //改为直接使用刚体组件来移动
        rigidbody2d.MovePosition(position);
    }

    //public void ChangeHealth(int amount)
    //{
    //    currenthealth = Mathf.Clamp(currenthealth + amount, 0, maxhealth);//0到5(maxhealth)范围内
    //    Debug.Log(currenthealth + "/" + maxhealth);

    //    float fillPercent = (float)currenthealth / maxhealth;//当前血量占最大血量的百分比
    //    UIManager.Instance.SetHPval(fillPercent);//调用UIManager的SetHPval方法来更新血量显示
    //}

    //private int GetlunaHP()
    //{
    //    return currenthealth;
    //}
    public void Climb(bool start)
    {
        animator.SetBool("Climb", start);
    }
    public void Jump(bool start)
    {
        animator.SetBool("Jump", start);
    }

    public void Talk()
    {

        Collider2D collider = Physics2D.OverlapCircle(transform.position,
            0.5f, LayerMask.GetMask("NPC"));//在Luna周围0.5范围内检测是否有NPC
        if (collider != null)
        {
            if(collider.name== "Nala")
            {
                GameManager.instance.canControl = false;//进入对话时禁止玩家控制角色
                collider.GetComponent<NPCDialog>().DisplayDialog();//调用NPC的DisplayDialog方法来显示对话
            }
            else if(collider.name=="Dog"&&!GameManager.instance.hasPetDog&&GameManager.instance.dialogInfoIndex==2)
            {
                PetTheDog();
                GameManager.instance.canControl = false;
                collider.GetComponent<Dog>().BeHappy();
            }


        }
    }
    private void PetTheDog()
    {
        animator.CrossFade("PetDog", 0);
        transform.position = new Vector3(-0.66f, -7.56f, 0);
       
    }
   
}
