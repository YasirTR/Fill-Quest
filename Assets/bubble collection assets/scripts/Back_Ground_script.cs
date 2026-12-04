using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Back_Ground_script : MonoBehaviour
{
    public int number, money;
    public GameObject background,tubobj;
    public Button button1;
    public GameObject[] panels;
    public TextMeshProUGUI moneyT,tipsT,TupsT,undoT,EnergyT;


    void Start()
    {
        //EventSystem.current.SetSelectedGameObject(button1.gameObject);
        //background = GameObject.Find("Panel");
        //background.GetComponent<Image>().sprite = Resources.Load<Sprite>(PlayerPrefs.GetInt("background").ToString());
        
        money = PlayerPrefs.GetInt("money");
        setmoney(0);
        buyhint(-1);
        number = PlayerPrefs.GetInt("background");
        check(0);
        number = PlayerPrefs.GetInt("tub");
        check(1);
        number = PlayerPrefs.GetInt("drop");
        check(2);
        number = 0;


    }
    public void ChechButtons()
    {

    }
    public void setcheck(int i)
    {
        check(i);
    }

    public void check(int i)
    {

        for (int j = 0; j < panels[i].transform.childCount; j++)
        {
            if (i == 0)
            {
                if (PlayerPrefs.GetInt(j + "b") >= 2)
                {

                    panels[i].transform.GetChild(j).GetChild(1).GetChild(1).gameObject.SetActive(true);
                    panels[i].transform.GetChild(j).GetChild(1).GetChild(0).gameObject.SetActive(false);

                    if (j != number)
                    {
                        panels[i].transform.GetChild(j).GetChild(1).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Purchased";
                    }
                    else
                    {
                        panels[i].transform.GetChild(j).GetChild(1).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Selected";

                    }
                }
            }
            if (i == 1)
            {
                if (PlayerPrefs.GetInt(j + "t") >= 2)
                {
                    panels[i].transform.GetChild(j).GetChild(2).GetChild(1).gameObject.SetActive(true);
                    panels[i].transform.GetChild(j).GetChild(2).GetChild(0).gameObject.SetActive(false);
                }
                if (j != number)
                {
                    panels[i].transform.GetChild(j).GetChild(2).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Purchased";
                }
                else
                {
                    panels[i].transform.GetChild(j).GetChild(2).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Selected";

                }
            }
            if (i == 2)
            {
                if (PlayerPrefs.GetInt(j + "d") >= 2)
                {
               
                    panels[i].transform.GetChild(j).GetChild(2).GetChild(1).gameObject.SetActive(true);
                    panels[i].transform.GetChild(j).GetChild(2).GetChild(0).gameObject.SetActive(false);
                    
                    
                }
                if (j != number)
                {
                    panels[i].transform.GetChild(j).GetChild(2).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Purchased";
                }
                else
                {
                    panels[i].transform.GetChild(j).GetChild(2).GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>().text = "Selected";

                }
            }

        }


    }

    public void setmoney(int  value)
    {
        money -= value;
        float m = money;

        if (money > 999999)
        {
            m /= 1000000;
            moneyT.text = m.ToString("F1") + "M";
        }
        else if (money > 999)
        {

            m /= 1000;
            moneyT.text = (m.ToString("F1") + "K");
        }
        else
        {
            moneyT.text = money.ToString();
        }
        PlayerPrefs.SetInt("money", money);
    }
    public void buytub(int value)
    {
     
        if (PlayerPrefs.GetInt(number + "t") == 2)
        {
            PlayerPrefs.SetInt("tub", number);
        }
        else if (money >= value)
        {
           
            PlayerPrefs.SetInt("tub", number);           
            PlayerPrefs.SetInt(number + "t", 2);
            setmoney(value);
        }
        check(1);
    }
    
    public void selectdrop(int value)
    {       
        if (PlayerPrefs.GetInt(number + "d") == 2)
        {
            check(2);
            PlayerPrefs.SetInt("drop", number);
        }
        else if (money >= value)
        {            
            PlayerPrefs.SetInt("drop", number);
            PlayerPrefs.SetInt(number + "d", 2);
            setmoney(value);
            check(2);
            
        }
        

        Debug.Log("asasdasdasdasddasdda");
    }
    public void selectbackground(int value)
    {       
        if (PlayerPrefs.GetInt(number+"b")==2)
        {          
            PlayerPrefs.SetInt("background", number);
            check(0);
            //background.GetComponent<Image>().sprite = Resources.Load<Sprite>(number.ToString());
        }
        else if (money>=value)
        {                       
            PlayerPrefs.SetInt("background", number);
           // background.GetComponent<Image>().sprite = Resources.Load<Sprite>(number.ToString());
            PlayerPrefs.SetInt(number + "b", 2);
            setmoney(value);
            check(0);
        }

    }
    public void setnumber(int a )
    {
        number = a;
    }
    public void addmoney()
    {
        int money = PlayerPrefs.GetInt("money");

        PlayerPrefs.SetInt("money",100+money);
        Debug.Log(money);

    }

    public void buyhint(int i)
    {      
        if(i==-1)
        {
            int tip = PlayerPrefs.GetInt("tips");
            int addnew = PlayerPrefs.GetInt("newtups");
            int undo = PlayerPrefs.GetInt("undo");
            int energy = PlayerPrefs.GetInt("energy");

            tipsT.text = tip.ToString();
            TupsT.text = addnew.ToString();
            undoT.text = undo.ToString();
            EnergyT.text = energy.ToString();
        }
        switch (i)
        {


            case 0:
                if (money >= 25)
                {
                    int tip = PlayerPrefs.GetInt("tips");

                    setmoney(25);

                    PlayerPrefs.SetInt("tips", tip + 1);
                    tip++;
                    tipsT.text = tip.ToString();

                }
                break;
            case 1:
                if (money >= 110)
                {
                    int tip = PlayerPrefs.GetInt("tips");

                    setmoney(110);

                    PlayerPrefs.SetInt("tips", tip + 5);
                    tip += 5;
                    tipsT.text = tip.ToString();
                }
                break;
            case 2:
                if (money >= 200)
                {
                    int tip = PlayerPrefs.GetInt("tips");

                    setmoney(200);

                    PlayerPrefs.SetInt("tips", tip + 10);
                    tip += 10;
                    tipsT.text = tip.ToString();
                }
                break;

            case 3:
                if (money >= 500)
                {
                    int addnew = PlayerPrefs.GetInt("newtups");

                    setmoney(500);

                    PlayerPrefs.SetInt("newtups", addnew + 1);
                    addnew++;
                    TupsT.text = addnew.ToString();

                }
                break;
            case 4:
                if (money >= 2250)
                {
                    setmoney(2250);
                    int addnew = PlayerPrefs.GetInt("newtups");
                    PlayerPrefs.SetInt("newtups", addnew + 5);
                    addnew += 5;
                    TupsT.text = addnew.ToString();
                }
                break;
            case 5:
                if (money >= 4000)
                {
                    int addnew = PlayerPrefs.GetInt("newtups");

                    setmoney(4000);

                    PlayerPrefs.SetInt("newtups", addnew + 10);
                    addnew++;
                    TupsT.text = addnew.ToString();
                }
                break;
            case 6:
                if (money >= 50)
                {
                    int undo = PlayerPrefs.GetInt("undo");

                    setmoney(50);

                    PlayerPrefs.SetInt("undo", undo + 1);
                    undo++;
                    undoT.text = undo.ToString();
                }
                break;
            case 7:
                if (money >= 225)
                {
                    int undo = PlayerPrefs.GetInt("undo");
                    setmoney(225);

                    PlayerPrefs.SetInt("undo", undo + 5);
                    undo += 5;
                    undoT.text = undo.ToString();
                }
                break;
            case 8:
                if (money >= 450)
                {
                    int undo = PlayerPrefs.GetInt("undo");
                    setmoney(450);

                    PlayerPrefs.SetInt("undo", undo + 10);
                    undo += 10;
                    undoT.text = undo.ToString();
                }
                break;
            case 9:
                if (money >= 250)
                {
                    int energy = PlayerPrefs.GetInt("energy");
                    if (energy<15)
                    {
                        setmoney(250);
                        PlayerPrefs.SetInt("energy", energy + 10);
                        energy = 20;
                        EnergyT.text = energy.ToString();
                    }
                   
                }
                break;
            case 10:
                
                if (money >= 400)
                {
                    int energy = PlayerPrefs.GetInt("energy");
                    if (energy < 10)
                    {
                        setmoney(400);
                        PlayerPrefs.SetInt("energy", energy + 20);
                        energy = 20;
                        EnergyT.text = energy.ToString();
                    }
                   
                }
                break;
            default:
                break;

        }
      
       
    }
    public void goback()
    {

        SceneManager.LoadScene(0);
    }
}
