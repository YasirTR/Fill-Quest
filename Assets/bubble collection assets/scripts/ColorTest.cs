using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ColorTest : MonoBehaviour
{
    // Start is called before the first frame update
    Color renk;

   
    void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            switch (i+1)
            {
                case 1:
                    renk = new Color32(255, 40, 60, 255);
                    break;
                case 2:
                    renk = new Color32(0, 128, 128, 255);
                    break;
                case 3:

                    renk = new Color32(255, 225, 55, 255);
                    break;
                case 4:
                    renk = new Color32(185, 70, 210, 255);
                    break;
                case 5:
                    renk = new Color32(200, 255, 70, 255);
                    break;
                case 6:
                    renk = new Color32(10, 10, 155, 255);
                    break;
                case 7:
                    renk = new Color32(245, 130, 48, 255);
                    break;
                case 8:
                    renk = new Color32(65, 105, 225, 255);
                    break;
                case 9:
                    renk = new Color32(128, 0, 0, 255);
                    break;
                case 10:
                    renk = new Color32(75, 75, 75, 255);
                    break;
                case 11:
                    renk = new Color32(250, 190, 212, 255);
                    break;
                case 12:
                    renk = new Color32(0, 100, 0, 255);
                    break;
                case 13:
                    renk = new Color32(255, 245, 245, 255);
                    break;
                case 14:
                    renk = new Color32(100, 0, 150, 255);
                    break;
                case 15:
                    renk = new Color32(0, 255, 255, 255);
                    break;
                case 16:
                    renk = new Color32(128, 128, 128, 255);
                    break;
                case 17:
                    renk = new Color32(227, 11, 93, 255);
                    break;
                case 18:
                    renk = new Color32(128, 128, 0, 255);
                    break;
                case 19:
                    renk = new Color32(220, 190, 255, 255);
                    break;
                case 20:
                    renk = new Color32(170, 110, 40, 255);


                    break;

                default:

                    renk = Color.red;
                    transform.GetChild(i    ).GetComponent<Image>().color = renk;
                    break;
            }
            transform.GetChild(i).GetComponent<Image>().color = renk;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void button1()
    {
       

    }
}
