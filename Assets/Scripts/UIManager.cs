using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }//单例模式，确保UIManager在游戏中只有一个实例，并且可以通过UIManager.Instance访问它
    

    public Image HPMaskImage;//血量遮罩图片
    public Image MPMaskImage;//魔法遮罩图片
    public float OringinalHPWidth;//原始血量遮罩图片的宽度
    public float OringinalMPWidth;
    public GameObject BattlePanelGo;
    public GameObject TalkPanelGo;
    public Image CharacterImage;
    public List<Sprite> CharacterSprite;

    public Text contentText;
    public Text nameText;


    private void Awake()//在Awake方法中实现单例模式
    {
        if (Instance == null)
        {
            Instance = this;//如果Instance为null，说明这是第一个UIManager实例，将其赋值给Instance
            DontDestroyOnLoad(gameObject);//确保UIManager在场景切换时不会被销毁
            
        }
        else
        {
            Destroy(gameObject);//如果Instance不为null，说明已经有一个UIManager实例存在，销毁当前的游戏对象，确保只有一个UIManager实例
        }
        OringinalHPWidth = HPMaskImage.rectTransform.rect.width;//获取原始血量遮罩图片的宽度
        OringinalMPWidth = MPMaskImage.rectTransform.rect.width;//获取原始魔法遮罩图片的宽度
        
        SetHPval(0.75f);
        SetMPval(0.75f);


    }

    public void SetHPval(float fillPercent)
    {
        HPMaskImage.rectTransform.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal, fillPercent*OringinalHPWidth);
    }
    public void SetMPval(float fillPercent)
    {
        MPMaskImage.rectTransform.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal, fillPercent * OringinalMPWidth);
    }
    
    public void ShowOrHideBattleUI(bool show)
    {
        BattlePanelGo.SetActive(show);
    }

        public void ShowDialog(string name,string content)
        {
           if (content == null)
           {   
              TalkPanelGo.SetActive(false);
           }
           
            else
            {

                TalkPanelGo.SetActive(true);

            if(name != null)
            { 
                if (name == "Luna")
                {
                    CharacterImage.sprite = CharacterSprite[0];
                }
                else if (name == "Nala")
                {
                    CharacterImage.sprite = CharacterSprite[1];
                }
                CharacterImage.SetNativeSize();
             }
             contentText.text = content;
             nameText.text = name;
        }
        }

       public void ShowOrHideTalkUI(bool show)
       {
           TalkPanelGo.SetActive(show);
    }
}
