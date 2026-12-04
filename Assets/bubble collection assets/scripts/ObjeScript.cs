using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjeScript : MonoBehaviour
{
    public enum TypeF
    {
        none,
        Freeze,
        doubleColor,

    }
    public int number, objcolor,objcolor2,isactive,seviye,colChild,freezeControl;
    public GameManeger gm;
    public Color renk,renk2;
    public int[] colordatabase;
    public List<ObjeScript> backs,freezeBack;
    public bool isok,bb,scaleanim;
    public Button buttonn;
    public Spawner spawner;
    public Image ima;
    public TypeF objType;
    public GameObject freezeSelector;

    private void Awake()
    {
        if (gm == null)
        {
            gm = FindFirstObjectByType<GameManeger>();
        }
        if (spawner == null)
        {
            spawner = FindFirstObjectByType<Spawner>();
        }
    }
    void Start()
    {
        if (objType == TypeF.Freeze)
        {
            freezeSelector.SetActive(true);

        }
      
      
        gm.alive++;

        if (transform.GetChild(colChild).GetComponent<Image>().sprite.name == "drop 10")
        {
            transform.GetChild(colChild - 1).gameObject.SetActive(true);
        }
        else
        {
            transform.GetChild(colChild - 1).gameObject.SetActive(false);
        }
        // gameObject.name = gameObject.GetComponent<Image>().color.ToString();
        if (objType != TypeF.doubleColor)
        {
            switch (objcolor)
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
                  
                    break;
            }
            transform.GetChild(colChild).GetChild(0).gameObject.SetActive(false);
            transform.GetChild(colChild).GetComponent<Image>().color = renk;
            transform.GetComponent<Image>().color = renk;
        }
        else
        {
            switch (objcolor)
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

                    break;
            }
            switch (objcolor2)
            {
                case 1:
                    renk2 = new Color32(255, 40, 60, 255);
                    break;
                case 2:
                    renk2 = new Color32(0, 128, 128, 255);
                    break;
                case 3:

                    renk2 = new Color32(255, 225, 55, 255);
                    break;
                case 4:
                    renk2 = new Color32(185, 70, 210, 255);
                    break;
                case 5:
                    renk2 = new Color32(200, 255, 70, 255);
                    break;
                case 6:
                    renk2 = new Color32(10, 10, 155, 255);
                    break;
                case 7:
                    renk2 = new Color32(245, 130, 48, 255);
                    break;
                case 8:
                    renk2 = new Color32(65, 105, 225, 255);
                    break;
                case 9:
                    renk2 = new Color32(128, 0, 0, 255);
                    break;
                case 10:
                    renk2 = new Color32(75, 75, 75, 255);
                    break;
                case 11:
                    renk2 = new Color32(250, 190, 212, 255);
                    break;
                case 12:
                    renk2 = new Color32(0, 100, 0, 255);
                    break;
                case 13:
                    renk2 = new Color32(255, 245, 245, 255);
                    break;
                case 14:
                    renk2 = new Color32(100, 0, 150, 255);
                    break;
                case 15:
                    renk2 = new Color32(0, 255, 255, 255);
                    break;
                case 16:
                    renk2 = new Color32(128, 128, 128, 255);
                    break;
                case 17:
                    renk2 = new Color32(227, 11, 93, 255);
                    break;
                case 18:
                    renk2 = new Color32(128, 128, 0, 255);
                    break;
                case 19:
                    renk2 = new Color32(220, 190, 255, 255);
                    break;
                case 20:
                    renk2 = new Color32(170, 110, 40, 255);


                    break;

                default:

                    renk2 = Color.red;

                    break;
            }
            transform.GetChild(colChild).GetChild(0).gameObject.SetActive(true);
            transform.GetChild(colChild).GetChild(0).GetComponent<Image>().color = Color.white;
            renk.a = 0.75f;
            renk2.a = 0.75f;
            transform.GetChild(colChild).GetChild(0).GetChild(0).GetComponent<Image>().color = renk;
            transform.GetChild(colChild).GetChild(0).GetChild(1).GetComponent<Image>().color = renk2;
        }

        StartCoroutine(waitc2());
    }

    IEnumerator waitc2()
    {
        yield return new WaitForFixedUpdate();
        c2();
        if (freezeControl <= 0)
        {
            freezeSelector.SetActive(false);
            if (objType != TypeF.doubleColor)
            {
                objType = TypeF.none;
            }
        }
        if (objType!= TypeF.Freeze)
        {
            freezeControl = 0;
        }
       
       
    }

    public IEnumerator ScaleAnimTimed(float duration)
    {
        Vector3 startScale = freezeSelector.transform.localScale;
        Vector3 endScale = Vector3.zero;
        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            freezeSelector.transform.localScale = Vector3.Lerp(startScale, endScale, t);

            timeElapsed += Time.deltaTime;

            yield return null;
        }

        freezeSelector.transform.localScale = endScale;
        freezeSelector.SetActive(false);
    }

    public bool check()
    {
        if (objType == TypeF.doubleColor)
        {
            if (objcolor==objcolor2)
            {
                Debug.Log("yazaca��n kodun a...");
            }
            if (isactive <= 0 && gameObject.activeSelf && freezeControl<=0)
            {
                bool a = false;
               
                for (int i = 0; i < gm.colors.Length; i++)
                {
                    if (gm.colors[i].y == 0 || objcolor == gm.colors[i].y)
                    {
                        for (int j = 0; j < gm.colors.Length; j++)
                        {
                            if (gm.colors[j].y == 0 || objcolor2 == gm.colors[j].y)
                            {
                                a = true;
                                break;
                            }
                            
                        }
                        if (a)
                        {
                            break;
                        }
                    }
                }
              
                return a;
            }
            else
            {
               
                return false;
            }
        }
        else
        {
            if (isactive <= 0 && gameObject.activeSelf && freezeControl<=0)
            {
                bool a = false;
                for (int i = 0; i < gm.colors.Length; i++)
                {
                    if (gm.colors[i].y == 0 || objcolor == gm.colors[i].y)
                    {
                        a = true;
                    }
                   
                }
                
                return a;
            }
            else
            {
                return false;
            }
        }
            
    }
    public void c2()
    {
        if (isactive > 0)
        {
            Color32 baseColor = renk;
            if (isactive >= 2)
            {
                ima.color = new Color32(baseColor.r, baseColor.g, baseColor.b, 75);
            }
            else if (isactive >= 1)
            {
                if (objType == TypeF.doubleColor)
                {
                    ima.color = Color.white;
                }
                else
                {
                    ima.color = new Color32(baseColor.r, baseColor.g, baseColor.b, 150);
                }
            }
        }
        else
        {
            ima.color = renk;
        }
    }
    
    public void a()
    {
        if (isactive<=0 && freezeControl<=0)
        {
            gm.sound.Play();
            GameObject efect = gm.ParticalS.getPool(renk);
            efect.transform.position = transform.position;
            gm.addcolor(number,objcolor,objcolor2, renk,renk2, gameObject,objType);
            spawner.check();
            if (!check())
            {
                gm.PlayShake(GetComponent<RectTransform>());
            }
        }
        else
        {
            gm.PlayShake(GetComponent<RectTransform>());
        }

    }
    public void FreezeEfect()
    {



        /*
        GameObject efect = gm.ParticalS.getPool2(new Color32(110,110,255,255));
        efect.transform.position = transform.position;
        Debug.Log("efect aktif");
        */
    }
    public void deinscrae()
    {
        for (int i = 0; i < backs.Count; i++)
        {
            if (backs[i] != null)
            {
                backs[i].isactive--;
            }
        }
        for (int i = freezeBack.Count - 1; i >= 0; i--)
        {
            if (freezeBack[i] == null)
            {
                freezeBack.RemoveAt(i);
                continue;
            }
            if (freezeBack[i].seviye == seviye)
            {
                if (freezeBack[i].objType == TypeF.Freeze)
                {
                    freezeBack[i].freezeControl--;
                    if (freezeBack[i].freezeControl <= 0)
                    {
                        freezeBack[i].objType = TypeF.none;
                        freezeBack[i].StartCoroutine(freezeBack[i].ScaleAnimTimed(0.5f));
                    }
                }
            }
        }
    }

    public void RestoreOnUndo()
    {
        for (int i = 0; i < backs.Count; i++)
        {
            if (backs[i] != null)
            {
                backs[i].isactive++;
            }
        }
        for (int i = 0; i < freezeBack.Count; i++)
        {
            if (freezeBack[i] != null && freezeBack[i].seviye == seviye && freezeBack[i].gameObject.activeSelf)
            {
                freezeBack[i].freezeControl++;
                freezeBack[i].objType = TypeF.Freeze;
                if (freezeBack[i].freezeSelector != null)
                {
                    freezeBack[i].StopAllCoroutines();
                    freezeBack[i].freezeSelector.SetActive(true);
                    freezeBack[i].freezeSelector.transform.localScale = Vector3.one;
                }
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("bubble"))
        {
            if (collision.GetComponent<ObjeScript>().seviye<seviye)
            {
                backs.Add(collision.GetComponent<ObjeScript>());
                collision.GetComponent<ObjeScript>().isactive++;
            }
          
        }

        if (collision.CompareTag("FreezeSelector"))
        {
           
            if(collision.transform.parent.parent.GetComponent<ObjeScript>().seviye == seviye)
            {
                if (objType == TypeF.Freeze)
                {
                    objType = TypeF.none;
                }
                else
                {
                    collision.transform.parent.parent.GetComponent<ObjeScript>().freezeControl++;
                    freezeBack.Add(collision.transform.parent.parent.GetComponent<ObjeScript>());
                }
                

            }

        }
    }
}
