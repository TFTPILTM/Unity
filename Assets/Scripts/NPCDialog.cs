using DG.Tweening.Core.Easing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialog : MonoBehaviour
{
    // 对话结构体
    public struct dialog
    {
        public string name;
        public string content;
    }

    private List<dialog[]> dialogInfo;
    private int ContentIndex;
    private int currentPlayingIndex = -1;

    public Animator animator;

    private void Start()
    {
        dialogInfo = new List<dialog[]>()
        {
            // 1
            new dialog[]
            {
                new dialog
                {
                    name = "Luna",
                    content = "(,,·V·)丿''hello，我是Luna，你可以用上下左右控制我移动，空格键与NPC进行对话，战斗中需要简单点击按钮执行相应行为"
                },
            },

            // 2
            new dialog[]
            {
                new dialog{name="Nala",content="好久不见了，小猫咪(○｀ 3′○)，Luna~"},
                new dialog{name="Luna",content="(,,·V·)丿''Nala好久不见了，你还是这么有活力呢"},
                new dialog{name="Nala",content="还好吧~"},
                new dialog{name="Nala",content="我的小狗一直在叫，这样我会忙不过来，你能帮我安抚一下它吗？"},
                new dialog{name="Luna",content="啊？我能做些什么吗？"},
                new dialog{name="Nala",content="o(*￣▽￣*)o摸摸它就好啦~"},
                new dialog{name="Nala",content="别看它这么凶，其实它只是想引起你的注意哦~"},
                new dialog{name="Luna",content="可是。。。"},
                new dialog{name="Luna",content="我是个猫女郎啊！"},
                new dialog{name="Nala",content="哈哈哈，没关系的啦~它不会咬你哒"},
            },

            // 3
            new dialog[]
            {
                new dialog{name="Nala",content="它还在叫呢！"},
            },

            new dialog[]
            {
                new dialog{name="Nala",content="感谢你啦，你还是这么可靠呢！"},
                new dialog{name="Luna",content="(,,·V·)丿''不客气啦~"},
            },

            // 4
            new dialog[]
            {
                new dialog{name="Nala",content="我送货的时候丢失了几根蜡烛，你能帮我找回来吗？"},
                new dialog{name="Luna",content="好的，我会帮你找回来的！有多少根蜡烛呢？"},
                new dialog{name="Nala",content="总共有三根蜡烛，麻烦你啦！"},
                new dialog{name="Luna",content="没问题，我会尽快帮你找回来的！"},
            },

            // 5
            new dialog[]
            {
                new dialog{name="Nala",content="我的蜡烛还没找齐呢＞︿＜"},
            },

            // 6
            new dialog[]
            {
                new dialog{name="Nala",content="太好了！谢谢你帮我找回了蜡烛！"},
                new dialog{name="Luna",content="不客气啦~"},
            },

            // 7
            new dialog[]
            {
                new dialog{name="Nala",content="这地方有好多怪物呢，我都不敢到处逛了"},
                new dialog{name="Luna",content="我会帮你解决掉他们的！"},
                new dialog{name="Nala",content="你真是个勇敢的冒险者！"},
                new dialog{name="Luna",content="哈哈哈，我只是尽力而为而已！"},
            },

            // 8
            new dialog[]
            {
                new dialog{name="Nala",content="怪物还在附近徘徊呢！"},
            },

            // 9
            new dialog[]
            {
                new dialog{name="Nala",content="谢谢你帮我打败了那些怪物！"},
                new dialog{name="Luna",content="不客气啦~"},
            },
            new dialog[]
            {
                new dialog{name="Nala",content="真是辛苦你啦，咱们下次再见！"},
                new dialog{name="Luna",content="好的，下次见！(✿◕‿◕✿)"},
            }

        };

        GameManager.instance.dialogInfoIndex = 0;
        ContentIndex = 0;
    }

    public void DisplayFirstDialog()
    {
        dialog[] firstDialog = dialogInfo[0];

        UIManager.Instance.ShowDialog(
            firstDialog[0].name,
            firstDialog[0].content
        );

        GameManager.instance.canControl = false;
    }

    public void DisplayDialog()
    {
        if (GameManager.instance.dialogInfoIndex > 10)
        {
            EndDialog();
            return;
        }

        Debug.Log("Clicked");
        animator.SetTrigger("Talk");

        //if (ContentIndex >= dialogInfo[GameManager.instance.dialogInfoIndex].Length)
        //{
        //    if (GameManager.instance.dialogInfoIndex == 2 && !GameManager.instance.hasPetDog)
        //    {
        //        return;
        //    }
        //    else if (GameManager.instance.dialogInfoIndex == 4 && GameManager.instance.candleCount < 3)
        //    {
        //    }
        //    else if (GameManager.instance.dialogInfoIndex == 7 && GameManager.instance.candleCount < 3)
        //    {
        //    }
        //}
        if (GameManager.instance.dialogInfoIndex >= dialogInfo.Count)
        {
            if (GameManager.instance.dialogInfoIndex >= dialogInfo.Count)
            {
                EndDialog();   // ❗不能直接 return
                return;
            }
        }

        Debug.Log("Clicked");

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetTrigger("Talk");
        }

        UIManager.Instance.ShowOrHideTalkUI(true);

        int mainIndex = GameManager.instance.dialogInfoIndex;
        int realIndex = mainIndex;
        bool isHintDialog = false;

        // ✅ ⭐ 只有“已经进入任务阶段”才允许提示

        // 狗
        if (mainIndex == 2 && !GameManager.instance.hasPetDog)
        {
            realIndex = 2;
            isHintDialog = true;
        }

        // 蜡烛
        else if (mainIndex > 4 && mainIndex <= 6 && GameManager.instance.candleCount < 3)
        {
            realIndex = 5;
            isHintDialog = true;
        }

        //怪物（必须已经接过任务）
        else if (mainIndex > 7 && mainIndex <= 9 && GameManager.instance.monsterCount < 3)
        {
            realIndex = 8;
            isHintDialog = true;
        }

        //关键：切换对话时才重置
        if (currentPlayingIndex != realIndex)
        {
            currentPlayingIndex = realIndex;
            ContentIndex = 0;
        }

        dialog[] currentDialog = dialogInfo[realIndex];

        // ✅ 播放
        if (ContentIndex < currentDialog.Length)
        {
            UIManager.Instance.ShowDialog(
                currentDialog[ContentIndex].name,
                currentDialog[ContentIndex].content
            );

            ContentIndex++;
            GameManager.instance.canControl = false;
        }
        else
        {
            // 播完
            ContentIndex = 0;
            currentPlayingIndex = -1;

            // 只有主线推进
            if (!isHintDialog)
            {
                GameManager.instance.dialogInfoIndex++;
            }
            EndDialog();
            GameManager.instance.canControl = true;
            UIManager.Instance.ShowOrHideTalkUI(false);
        }



        //    if (GameManager.instance.dialogInfoIndex < dialogInfo.Count)
        //    {
        //        dialog[] currentDialog = dialogInfo[GameManager.instance.dialogInfoIndex];

        //        if (ContentIndex < currentDialog.Length)
        //        {
        //            UIManager.Instance.ShowDialog(
        //                currentDialog[ContentIndex].name,
        //                currentDialog[ContentIndex].content
        //            );

        //            ContentIndex++;
        //            GameManager.instance.canControl = false;
        //        }
        //        else
        //        {
        //            GameManager.instance.dialogInfoIndex++;
        //            ContentIndex = 0;
        //            GameManager.instance.canControl = true;
        //            UIManager.Instance.ShowOrHideTalkUI(false);
        //        }
        //    }

    }
    private void EndDialog()
    {
        ContentIndex = 0;
        currentPlayingIndex = -1;

        GameManager.instance.canControl = true;
        UIManager.Instance.ShowOrHideTalkUI(false);
    }
}