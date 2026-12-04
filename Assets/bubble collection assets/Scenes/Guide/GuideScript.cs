using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GuideScript : MonoBehaviour
{
    public GameObject[] drops, otherPanels;
    public GameObject panel;
    public TextMeshProUGUI Textt;
    public string[] guideString;
    public int number, alive;
    public int[] alivee;
    public Spawner spawner;

    bool click;

    void Start()
    {
        
        panel.SetActive(true);
        Textt.text = guideString[number];
        drops[number].gameObject.SetActive(false);
        drops[number].gameObject.SetActive(true);
        alive = alivee[number];
    }
    public void Clicked()
    {
        alive--;
        
    }
    
    // Update is called once per frame
    void Update()
    {
        if (alive <= 0 && !click)
        {
            next();

        }
    }

    public void next()
    {
        number++;
        if (number<2)
        {
            
            panel.SetActive(true);
            Textt.text = guideString[number];
            drops[number - 1].gameObject.SetActive(false);
            drops[number].gameObject.SetActive(true);
            alive = alivee[number];
            spawner.objs = new List<ObjeScript>(drops[number].transform.GetComponentsInChildren<ObjeScript>());
            click = false;
        }
        else if(number<6)
        {
            alive +=1;
            //otherPanels[number-1].SetActive(false);
            otherPanels[number].SetActive(true);
            click = false;
        }
        else
        {
            
            int l = PlayerPrefs.GetInt("lvl.2");
            PlayerPrefs.SetInt("lvl.2", l + 1);
            int a = Random.Range(8, 14);
            SceneManager.LoadScene(a);
            PlayerPrefs.SetInt("reloaded", 1);
        }
       
    }
    public void finishGuide()
    {


    }
    
}
