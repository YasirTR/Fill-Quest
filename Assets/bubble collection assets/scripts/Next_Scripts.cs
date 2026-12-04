using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Next_Scripts : MonoBehaviour
{
    public int winned,giftType;
    public Image bar, gift,nextcolorbar,nextcolor,rewardAds;
    public Sprite[] gifts;
    public Sprite freezeSprite,doubleSprite;
    public TextMeshProUGUI winnedT,Text2,ColorText; 
    GameManeger gm;
    public bool win;
    public GameObject button1;
    public Color[] colors;
    AdManager ad;

    public void OnEnable()
    {
        
        if (win)
        {           
            int a = PlayerPrefs.GetInt("colorcount");
            PlayerPrefs.SetInt("lvl3", Random.Range(1, 18));
            
            if (a<colors.Length)
            {
                int gg = PlayerPrefs.GetInt("Freeze");
                int gg2 = PlayerPrefs.GetInt("Double");
                if ( gg==0)
                {                   
                    if (a >= 5)
                    {
                        int xp = PlayerPrefs.GetInt("colorXP");
                        nextcolor.sprite = freezeSprite;
                        nextcolorbar.color = new Color32(140, 140, 255, 255);
                        xp += (100 / (a - 4));
                        if (xp + 10 >= 100)
                        {
                            ColorText.text = "New Obstacle: %100";
                            nextcolorbar.fillAmount = 1;
                            xp -= 100;
                            PlayerPrefs.SetInt("Freeze", 1);
                        }
                        else
                        {
                            ColorText.text = "New Obstacle: %" + xp;
                            nextcolorbar.fillAmount = (float)xp / 100;
                        }
                        PlayerPrefs.SetInt("colorXP", xp);
                    }
                    else
                    {
                        int xp = PlayerPrefs.GetInt("colorXP");
                        nextcolor.color = colors[a];
                        nextcolorbar.color = colors[a];
                        xp += (100 / (a - 3));
                        if (xp + 10 >= 100)
                        {
                            ColorText.text = "Next color: %100";
                            nextcolorbar.fillAmount = 1;
                            xp -= 100;
                            PlayerPrefs.SetInt("colorcount", a + 1);
                        }
                        else
                        {
                            ColorText.text = "Next color: %" + xp;
                            nextcolorbar.fillAmount = (float)xp / 100;
                        }
                        PlayerPrefs.SetInt("colorXP", xp);
                    }

                }
                else if ( gg2 == 0)
                {                 
                    if (a >= 10)
                    {
                        int xp = PlayerPrefs.GetInt("colorXP");
                        nextcolor.sprite = doubleSprite;
                        nextcolorbar.color = new Color32(140, 140, 255, 255);
                        xp += (100 / (a - 4));
                        if (xp + 10 >= 100)
                        {
                            ColorText.text = "New Obstacle: %100";
                            nextcolorbar.fillAmount = 1;
                            xp -= 100;
                            PlayerPrefs.SetInt("Double", 1);
                        }
                        else
                        {
                            ColorText.text = "New Obstacle: %" + xp;
                            nextcolorbar.fillAmount = (float)xp / 100;
                        }
                        PlayerPrefs.SetInt("colorXP", xp);
                    }
                    else
                    {
                        int xp = PlayerPrefs.GetInt("colorXP");
                        nextcolor.color = colors[a];
                        nextcolorbar.color = colors[a];
                        xp += (100 / (a - 4));
                        if (xp + 10 >= 100)
                        {
                            ColorText.text = "Next color: %100";
                            nextcolorbar.fillAmount = 1;
                            xp -= 100;
                            PlayerPrefs.SetInt("colorcount", a + 1);
                        }
                        else
                        {
                            ColorText.text = "Next color: %" + xp;
                            nextcolorbar.fillAmount = (float)xp / 100;
                        }
                        PlayerPrefs.SetInt("colorXP", xp);
                    }


                }
                else
                {
                    int xp = PlayerPrefs.GetInt("colorXP");
                    nextcolor.color = colors[a];
                    nextcolorbar.color = colors[a];
                    xp += (100 / (a - 4));
                    if (xp + 10 >= 100)
                    {
                        ColorText.text = "Next color: %100";
                        nextcolorbar.fillAmount = 1;
                        xp -= 100;
                        PlayerPrefs.SetInt("colorcount", a + 1);
                    }
                    else
                    {
                        ColorText.text = "Next color: %" + xp;
                        nextcolorbar.fillAmount = (float)xp / 100;
                    }
                    PlayerPrefs.SetInt("colorXP", xp);

                }
                     
            }                                  
            gm = GameObject.Find("Main Camera (1)").GetComponent<GameManeger>();
            winned = PlayerPrefs.GetInt("gift");
            giftType = PlayerPrefs.GetInt("giftType");
            winned++;
            winnedT.text = "For Next Gift: " + winned + " / 5";
            bar.fillAmount = (float)winned / 5;
            gm.setmoney(-10);
            ad = gm.gameObject.GetComponent<AdManager>();
            ad.RequestBanner();
            gift.sprite = gifts[giftType];
            Debug.Log(giftType);
            if (winned >= 5)
            {
                winned -= 5;
                if (giftType == 0)
                {
                    PlayerPrefs.SetInt("tips", gm.tips + 1);
                }
                if (giftType == 1)
                {
                    PlayerPrefs.SetInt("newtups", gm.newtups + 1);
                }
                if (giftType == 2)
                {
                    gm.setmoney(-50);
                }
                if (giftType==3)
                {
                    PlayerPrefs.SetInt("undo", gm.undo+2);
                }
                int ran = Random.Range(0, 12);
                if (ran == 1)
                {
                    PlayerPrefs.SetInt("giftType", 0);
                }
                else if (ran == 2)
                {
                    PlayerPrefs.SetInt("giftType", 1);
                }
                else if(ran== 3 || ran == 4)
                {
                    PlayerPrefs.SetInt("giftType", 3);
                }
                else
                {
                    PlayerPrefs.SetInt("giftType", 2);
                }


            }
            PlayerPrefs.SetInt("gift", winned);
        }
        else
        {
            button1.SetActive(false);
            Text2.text = "You Didn't win level";
        }                            
    }
  
}
