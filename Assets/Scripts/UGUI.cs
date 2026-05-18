using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UGUI : MonoBehaviour
{
    public Text t;
    public Image img;
   
    // Start is called before the first frame update
    void Start()
    {
        t.text = "Hello World!";
        img.color = Color.red;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
