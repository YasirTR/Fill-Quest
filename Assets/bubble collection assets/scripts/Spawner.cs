
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public int spawncount, colCount, number;
    public List<int> colors, doublelist;
    public int colorcount, isFreeze, isDouble;
    public GameObject b;
    public List<ObjeScript> objs;
    public bool isGuide, IsFour, IsFive;
    private void Awake()
    {


        if (isGuide)
        {
            colorcount = 3;

        }
        else
        {
            colorcount = PlayerPrefs.GetInt("colorcount");
            int r = Random.Range(0, 20);
            isDouble = PlayerPrefs.GetInt("Double");
            if (IsFive && IsFour)
            {

                if (r < colorcount / 2.5f)
                {

                    colCount = Random.Range(4, 6);
                }
                else
                {
                    colCount = 3;
                }
            }
            else
            {
                if (r < colorcount / 2)
                {
                    if (IsFour)
                    {
                        colCount = 4;
                    }
                    if (IsFive)
                    {
                        colCount = 5;
                    }
                }
                else { colCount = 3; }
            }

            isFreeze = PlayerPrefs.GetInt("Freeze");
            isDouble = PlayerPrefs.GetInt("Double");
            if (colorcount < 3)
            {
                PlayerPrefs.SetInt("colorcount", 4);
                colorcount = 4;
            }
            objs = new List<ObjeScript>(b.GetComponentsInChildren<ObjeScript>());
            if (colCount <= 0)
            {
                colCount = 3;
                Debug.Log("spawner hata");
            }
            else
            {
                PlayerPrefs.SetInt("colCount", colCount);
            }
            for (int i = 0; i < spawncount; i += colCount)
            {
                int aa = Random.Range(1, colorcount);
                for (int j = 0; j < colCount; j++)
                {
                    colors.Add(aa);

                }
                if (isDouble == 1)
                {
                    int doub = Random.Range(0, 30);
                    if (doub < 3)
                    {
                        int re = Random.Range(1, colorcount);
                        for (int j = 0; j < colCount; j++)
                        {
                            doublelist.Add(re);
                        }


                    }
                }

            }
            
            int a = 0;
            for (int i = 0; i < spawncount; i++)
            {
                a = Random.Range(0, colors.Count);
                int b = colors[a];
                objs[i].objcolor = b;
                objs[i].number = i;
                bool isfreezed;
                if (isFreeze == 1)
                {
                    int ran = Random.Range(0, 30);


                    if (ran < 3)
                    {
                        objs[i].objType = ObjeScript.TypeF.Freeze;
                        isfreezed = true;
                    }

                }


                colors.Remove(colors[a]);

            }

            if (doublelist.Count > 0)
            {
                for (int i = 0; i < objs.Count; i++)
                {
                    ObjeScript ob = objs[Random.Range(0, objs.Count)];
                    for (int j = 0; j < doublelist.Count; j++)
                    {
                        if (doublelist.Count > 0)
                        {
                            if (ob.objcolor != doublelist[j] && ob.objType != ObjeScript.TypeF.doubleColor)
                            {
                                ob.objcolor2 = doublelist[j];
                                ob.objType = ObjeScript.TypeF.doubleColor;
                                doublelist.RemoveAt(j);
                            }
                        }
                    }

                }
            }


        }
    }


    public void check()
    {
        for (int i = 0; i < objs.Count; i++)
        {
            if (objs[i].gameObject.activeSelf)
            {
                objs[i].c2();
            }
        }
    }

}
