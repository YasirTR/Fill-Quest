using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI lvl3text, lvl2text, EnergyT, energyTimeT;
    public GameObject background;
    public AudioSource music, sound;
    public Slider musics, sounds;
    bool sli;
    public int Energy, energyTimeMin, energyTimesec;
    public Back_Ground_script marmetS;
    //AdManager admanager;
    //long energynee;
    void Start()
    {
        Energy = PlayerPrefs.GetInt("energy");
        if (Energy==0)
        {
            if (PlayerPrefs.GetInt("energy1") == 0)
            {
                PlayerPrefs.SetInt("energy1", 1);
                Energy = 20;
                energyTimeT.gameObject.SetActive(false);
                PlayerPrefs.SetInt("energy", 20);
               
            }
        }
        EnergyT.text = Energy.ToString();


        if (Energy>=20)
        {
            energyTimeT.gameObject.SetActive(false);
            energyTimesec = 0;
            energyTimeMin = 10;
          
        }
        else
        {
            string dateStr = PlayerPrefs.GetString("date", "");
            if (long.TryParse(dateStr, out long temp))
            {
                DateTime lastExitTime = DateTime.FromBinary(temp);
                TimeSpan timePassed = DateTime.Now - lastExitTime;
                //int heartsToAdd = (int)(timePassed.TotalSeconds / 10);
                energyTimesec = (int)timePassed.TotalSeconds;

                if (energyTimesec >= 12000 - (Energy * 600))
                {
                    Energy = 20;
                    energyTimeT.gameObject.SetActive(false);
                    energyTimesec = 0;
                    energyTimeMin = 10;
                }
                else
                {
                    do
                    {
                        if (energyTimesec >= 59)
                        {
                            energyTimesec -= 59;
                            energyTimeMin--;
                        }
                        if (energyTimeMin <= 0)
                        {
                            if (Energy < 20)
                            {
                                energyTimeMin = 9;
                                Energy++;
                            }
                            else
                            {
                                Energy++;
                                energyTimeT.gameObject.SetActive(false);
                            }
                        }
                    }
                    while (energyTimesec >= 59);
                }
            }
            else
            {
                energyTimeMin = 9;
                energyTimesec = 59;
                PlayerPrefs.SetString("date", DateTime.Now.ToBinary().ToString());
            }
        }
        energyTimeT.text = (energyTimeMin + ":" + energyTimesec);
        EnergyT.text = Energy.ToString();
        StartCoroutine(timeWait());
        sound.volume = PlayerPrefs.GetFloat("sound");
        sounds.value = PlayerPrefs.GetFloat("sound");
        musics.value = PlayerPrefs.GetFloat("music");

        music = GameObject.Find("music").GetComponent<AudioSource>();
        sound = GameObject.Find("sound").GetComponent<AudioSource>();

        int a = GameObject.FindGameObjectsWithTag("onload").Length;
        if (a >= 1)
        {
            if (a == 2)
            {
                Destroy(obj: GameObject.FindGameObjectsWithTag("onload")[1].gameObject);
            }
            else if (a > 1)
            {
                GameObject[] b = GameObject.FindGameObjectsWithTag("onload");
                for (int i = 1; i < b.Length; i++)
                {
                    Destroy(obj: GameObject.FindGameObjectsWithTag("onload")[i].gameObject);
                }
            }

        }
        if (PlayerPrefs.GetInt("start") == 0)
        {
            PlayerPrefs.SetInt("start", 1);
            PlayerPrefs.SetFloat("music", 0.5f);
            PlayerPrefs.SetFloat("sound", 0.5f);
            PlayerPrefs.SetInt("drop", 0);
            PlayerPrefs.SetInt("0b", 2);
            PlayerPrefs.SetInt("0t", 2);
            PlayerPrefs.SetInt("0d", 2);
        }


        lvl3text.text = "---------- Level: " + PlayerPrefs.GetInt("lvl.3") + " ----------";
        //lvl2text.text = "Play 2 tups :" + PlayerPrefs.GetInt("lvl.2").ToString();


    }
    public void OpenEmailClient()
    {
        string email = "yasirsakall123@Gmail.com";
        string subject = UnityWebRequest.EscapeURL("Feed Back");
        string body = UnityWebRequest.EscapeURL("Hi,I think you can add...");
        string mailto = $"mailto:{email}?subject={subject}&body={body}";

        Application.OpenURL(mailto);
    }
    public void musicvolume()
    {
        music.volume = musics.value;
        PlayerPrefs.SetFloat("music", musics.value);
    }
    public void soundvolume()
    {
        sound.volume = sounds.value;
        sli = true;

    }

    // Update is called once per frame
    void Update()
    {
        if (sli)
        {

            if (Input.GetMouseButtonUp(0))
            {
                PlayerPrefs.SetFloat("sound", sounds.value);
                sli = false;
                sound.Play();
            }
        }
       


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PlayerPrefs.SetString("date", DateTime.Now.ToBinary().ToString());
            PlayerPrefs.SetInt("energy", Energy);
            PlayerPrefs.Save();
            Application.Quit();
        }
    }


    public void addEnergy()
    {
        Energy += 10;
        PlayerPrefs.SetInt("energy", Energy);
    }
    IEnumerator timeWait()
    {
        yield return new WaitForSeconds(1);
        if (Energy >= 20)
        {
            energyTimeT.gameObject.SetActive(false);
        }
        else
        {
            energyTimesec--;
            if (energyTimesec <= 0)
            {
                energyTimesec = 59;
                energyTimeMin--;
            }
            if (energyTimeMin <= 0)
            {
                if (Energy < 20)
                {
                    energyTimeMin = 9;
                    Energy++;
                    PlayerPrefs.SetInt("energy", Energy);
                }
                else
                {
                    Energy = 20;
                    energyTimeT.gameObject.SetActive(false);
                }
            }
        }
       
        energyTimeT.text = (energyTimeMin + ":" + energyTimesec);
        EnergyT.text = Energy.ToString();
       
        StartCoroutine(timeWait());
    }
    public void load(int b)
    {
        PlayerPrefs.SetString("date", DateTime.Now.ToBinary().ToString());
        if (b == 0 && Energy>0)
        {
            Energy--;
            PlayerPrefs.SetInt("energy", Energy);
            int a = PlayerPrefs.GetInt("lvl3");
          
            if (a <= 0)
            {
                a = 1;
            }

            SceneManager.LoadScene(a);
        }
        

    }
}
