using GoogleMobileAds.Api;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
public class GameManeger : MonoBehaviour
{
    //x quantity y color
    public GameObject moneyAndAbality;
    public Vector2[] colors;
    public Image[] tubs;
    bool e, sli,sli2,moneyanim,erasing,colorAnim,levelCompleted;
    public Color[] col;
    public GameObject bubble, trans,panel2, panel, revesebutton, background, drop;
    public bool isGuideScene;
    public int alive, l, num,colcounts;
    public List<ObjeScript> destroyedobj;
    public List<int> destroyedobjcolor, destroyedobjcolor2;
    public AudioSource music, sound;
    public Slider musics, sounds;
    public Spawner spawner;
    public bool is4tups;
    public int money,newtups,tips, isreloaded,undo,energy;
    float ma;
    public TextMeshProUGUI moneyT, newtubsT, tipsT,undoT;
    public Image money1,colorR, colorG,colorB;
    public List<int> showbubble;
    public float fivegold;
    public  Next_Scripts NS;
    public ParticalSystemScript ParticalS;
    public TextMeshProUGUI collectingColorRT, collectingColorGT, collectingColorBT;
    public int level, colorCount,collectedColorR, collectedColorG, collectedColorB;
    [SerializeReference]Color renk1;
    private void Awake()
    {
        colorAnim = true;
        settubs();
        if (isGuideScene)
        { 
        
        }
        else
        {
            moneyAndAbality = GameObject.Find("money and ability");
            tipsT = moneyAndAbality.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();
            newtubsT = moneyAndAbality.transform.GetChild(1).GetChild(0).GetComponent<TextMeshProUGUI>();
            moneyT = moneyAndAbality.transform.GetChild(2).GetChild(0).GetComponent<TextMeshProUGUI>();
            money1 = moneyAndAbality.transform.GetChild(2).GetComponent<Image>();
            colorR = moneyAndAbality.transform.GetChild(3).GetChild(0).GetComponent<Image>();
            colorG = moneyAndAbality.transform.GetChild(3).GetChild(1).GetComponent<Image>();
            colorB = moneyAndAbality.transform.GetChild(3).GetChild(2).GetComponent<Image>();
            collectingColorRT = colorR.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            collectingColorGT = colorG.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            collectingColorBT = colorB.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

            tipsT.transform.parent.GetComponent<Button>().onClick.AddListener(() => check2());
            newtubsT.transform.parent.GetComponent<Button>().onClick.AddListener(() => addnewtups());
            GameObject againObj = GameObject.FindGameObjectWithTag("again");
            if (againObj == null && panel != null)
            {
                foreach (Transform t in panel.GetComponentsInChildren<Transform>(true))
                {
                    if (t.CompareTag("again"))
                    {
                        againObj = t.gameObject;
                        break;
                    }
                }
            }
            if (againObj != null)
            {
                againObj.GetComponent<Button>().onClick.AddListener(() => loadscene(2));
            }
            if (panel != null)
            {
                panel.SetActive(false);
            }
            else
            {
                GameObject settingsObj = GameObject.Find("settings");
                if (settingsObj != null)
                {
                    settingsObj.SetActive(false);
                }
            }
            ParticalS =gameObject.GetComponent<ParticalSystemScript>();
            collectedColorR = PlayerPrefs.GetInt("colorR");
            collectedColorG = PlayerPrefs.GetInt("colorG");
            collectedColorB = PlayerPrefs.GetInt("colorB");
            colorR.sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
            colorG.sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
            colorB.sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
            collectingColorRT.text = collectedColorR.ToString();
            collectingColorGT.text = collectedColorG.ToString();
            collectingColorBT.text = collectedColorB.ToString();
            energy = PlayerPrefs.GetInt("energy");
            colcounts = PlayerPrefs.GetInt("colCount");
            drop = Resources.Load<GameObject>("obje");
            drop.transform.GetChild(2).GetComponent<Image>().sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
            drop.transform.GetChild(2).GetChild(0).GetComponent<Image>().sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
            if (PlayerPrefs.GetInt("drop") == 10)
            {
                drop.transform.GetChild(1).gameObject.SetActive(true);
            }
            else
            {
                drop.transform.GetChild(1).gameObject.SetActive(false);
            }
            GameObject[] dd = GameObject.FindGameObjectsWithTag("drop");
            for (int i = 0; i < dd.Length; i++)
            {
                dd[i].GetComponent<Image>().sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));

            }
            isreloaded = PlayerPrefs.GetInt("reloaded");
            if (isreloaded > 0)
            {
                panel.transform.GetChild(4).GetChild(0).gameObject.SetActive(true);
            }
            else
            {
                panel.transform.GetChild(4).GetChild(0).gameObject.SetActive(false);
            }

        }
        StartCoroutine(Start2());
       
        
       
    }
    public void setmoney(int n)
    {
        if (n!=0)
        {
            money -= n;

            float m = money;
            if (money > 999999)
            {
                m /= 1000000;
                moneyT.text = m + "M";
            }
            else if (money > 999)
            {

                m /= 1000;
                moneyT.text = (m + "K").ToString();
            }
            else
            {
                moneyT.text = money.ToString();
            }
            moneyT.transform.parent.gameObject.SetActive(true);

            ma = 255;
            moneyanim = true;
            PlayerPrefs.SetInt("money", money);
        }
        else
        {
            
            tipsT.text= tips.ToString();
            newtubsT.text = newtups.ToString();
            undoT.text=undo.ToString();
            PlayerPrefs.SetInt("newtups", newtups);
            PlayerPrefs.SetInt("tips", tips);
            PlayerPrefs.SetInt("undo", undo);

        }

    }

    void Start()
    {
        StartCoroutine(waitforcheach());
        money1.fillAmount = 0;
       
        if (!isGuideScene)
        {
            newtups = PlayerPrefs.GetInt("newtups");
            money = PlayerPrefs.GetInt("money");
            tips = PlayerPrefs.GetInt("tips");
            undo = PlayerPrefs.GetInt("undo");

            newtubsT.text = newtups.ToString();
            tipsT.text = tips.ToString();
            undoT.text = undo.ToString();
            music = GameObject.Find("music").GetComponent<AudioSource>();
            sound = GameObject.Find("sound").GetComponent<AudioSource>();
            float mV= PlayerPrefs.GetFloat("music"); 
            float sV= PlayerPrefs.GetFloat("sound");
            music.volume = mV;
            sound.volume = sV;
            sounds.value = sV;
            musics.value = mV;
            GameObject b = tubs[0].transform.parent.parent.gameObject;
            for (int i = 0; i < tubs.Length; i++)
            {
                b.transform.GetChild(i).GetChild(0).GetComponent<Image>().sprite = Resources.Load<Sprite>("tub " + PlayerPrefs.GetInt("tub") + " fill");
                b.transform.GetChild(i).GetComponent<Image>().sprite = Resources.Load<Sprite>("tub " + PlayerPrefs.GetInt("tub"));


            }
            background.GetComponent<Image>().sprite = Resources.Load<Sprite>(PlayerPrefs.GetInt("background").ToString());
        }
        setmoney(0);
    }
    bool _canPlay;
    public void PlayShake(RectTransform rectTransform)
    {
        Debug.Log("shake");
        // EĞER devam eden bir sallanma varsa, objeyi anında orijinal merkezine geri ışınla/tamamla
        rectTransform.DOComplete();

        // Güvenlik için öldür
        rectTransform.DOKill(true);

        // Artık objenin gerçek merkez noktasında olduğundan %100 eminiz
        float startX = rectTransform.anchoredPosition.x;
        float startY = rectTransform.anchoredPosition.y;

        float offset = 15f; // Ne kadar uzağa gideceği (Piksel)
        float duration = 0.2f; // Toplam süre

        // Sequence (Zaman çizelgesi) oluştur
        Sequence shakeSequence = DOTween.Sequence();
        // 1. Önce sola git (-15 piksel)
        if (rectTransform.localEulerAngles.z == 0 || rectTransform.localEulerAngles.z == 180 || rectTransform.localEulerAngles.z == -180 || rectTransform.localEulerAngles.z == 360)
        {
            shakeSequence.Append(rectTransform.DOAnchorPosX(startX - offset, duration / 4f).SetEase(Ease.OutSine));

            // 2. Sonra hızla tam zıttına, sağa git (+15 piksel)
            shakeSequence.Append(rectTransform.DOAnchorPosX(startX + offset, duration / 2f).SetEase(Ease.InOutSine));

            // 3. Son olarak tam merkeze (orijinal konuma) yumuşakça geri dön
            shakeSequence.Append(rectTransform.DOAnchorPosX(startX, duration / 4f).SetEase(Ease.InSine));
        }
        else if (rectTransform.localEulerAngles.z == 90 || rectTransform.localEulerAngles.z == -90 || rectTransform.localEulerAngles.z == 270 || rectTransform.localEulerAngles.z == -270)
        {
            shakeSequence.Append(rectTransform.DOAnchorPosY(startY - offset, duration / 4f).SetEase(Ease.OutSine));

            // 2. Sonra hızla tam zıttına, sağa git (+15 piksel)
            shakeSequence.Append(rectTransform.DOAnchorPosY(startY + offset, duration / 2f).SetEase(Ease.InOutSine));

            // 3. Son olarak tam merkeze (orijinal konuma) yumuşakça geri dön
            shakeSequence.Append(rectTransform.DOAnchorPosY(startY, duration / 4f).SetEase(Ease.InSine));
        }
        else
        {
            shakeSequence.Append(rectTransform.DOAnchorPosX(startX - offset, duration / 4f).SetEase(Ease.OutSine));

            // 2. Sonra hızla tam zıttına, sağa git (+15 piksel)
            shakeSequence.Append(rectTransform.DOAnchorPosX(startX + offset, duration / 2f).SetEase(Ease.InOutSine));

            // 3. Son olarak tam merkeze (orijinal konuma) yumuşakça geri dön
            shakeSequence.Append(rectTransform.DOAnchorPosX(startX, duration / 4f).SetEase(Ease.InSine));
        }
       
            
        
    }
    IEnumerator Start2()
    {
        yield return new WaitForSeconds(.5f);
        foreach (var item in spawner.objs)
        {
            Destroy(item.gameObject.GetComponent<Rigidbody2D>());
            Destroy(item.gameObject.GetComponent<BoxCollider2D>());
        }
    }
    IEnumerator waitforcheach()
    {
        yield return new WaitForSeconds(0.4f);
        bool isAnyColorZero = false;
        bool isColorMatchAndValid = false;
        isAnyColorZero = colors.Any(c => Mathf.Approximately(c.y, 0f));

        if (isAnyColorZero)
        {
            _canPlay = true;
            StartCoroutine(waitforcheach());
            yield break;
        }
        else
        {           
            for (int i = 0; i < colors.Length; i++)
            {
                if (!isColorMatchAndValid)
                {
                    float arananRenk = colors[i].y;
                    
                    isColorMatchAndValid = spawner.objs
                         .Any(obj =>
                             Mathf.Approximately(obj.objcolor, arananRenk) && // 2. Rengi bizimkinin y'sine eşit mi?
                             obj.check() // 3. VE check fonksiyonu true mu?                                 
                         );

                }

            }
            if (isColorMatchAndValid)
            {                
                _canPlay = true;
                StartCoroutine(waitforcheach());
                yield break;
            }
            
          
        }
        if (!isAnyColorZero && !isColorMatchAndValid)
        {
            _canPlay = false;
            StartCoroutine(waitforcheach());
            
           
            Invoke("OpenDeadPanel", 1f);
            yield break;
        }
        


    }
    void OpenDeadPanel()
    {
       
        if (!_canPlay)
        {
            NS.win = false;
            panel2.SetActive(true);
            Debug.Log(gameObject.name + " durdurdum:");
        }
        
     
    }
    IEnumerator eraseshowingbubble()
    {
      
        yield return new WaitForSeconds(5);
        if (showbubble.Count>0)
        {
            spawner.objs[showbubble[0]].gameObject.transform.GetChild(0).GetComponent<Image>().color = Color.black;
            showbubble.RemoveAt(0);                      
        }
        if (showbubble.Count>0)
        {
            StartCoroutine(eraseshowingbubble());

        }
        else
        {
            erasing = false;
        }
    }
  
    //tip özelliği
    public void check2()
    {
        bool va = false;

        /*
         * 
         * 
         */
        if (tips>0)
        {            
            for (int i = 0; i < spawner.objs.Count; i++)
            {
                if (showbubble.Count<=0)
                {
                    if (spawner.objs[i].check() == true)
                    {
                        spawner.objs[i].gameObject.transform.GetChild(0).GetComponent<Image>().color = Color.red;
                        tips--;
                        PlayerPrefs.SetInt("tips", tips);
                        tipsT.text = tips.ToString();
                        showbubble.Add(i);
                        if (!erasing)
                        {
                            StartCoroutine(eraseshowingbubble());
                            erasing = true;
                        }                        
                        break;
                    }
                }
                else if(showbubble.Count<=3)
                {
                    if (!erasing)
                    {
                        StartCoroutine(eraseshowingbubble());
                        erasing = true;
                    }
                    for (int f = 0; f < showbubble.Count; f++)
                    {
                        if (showbubble[f] != i)
                        {
                            if (spawner.objs[i].check() == true)
                            {
                                spawner.objs[i].gameObject.transform.GetChild(0).GetComponent<Image>().color = Color.red;
                                tips--;
                                PlayerPrefs.SetInt("tips", tips);
                                tipsT.text = tips.ToString();
                                showbubble.Add(i);
                                va = true;
                                break;
                            }                            
                        }
                        else
                        {
                            i++;
                        }                     
                    }
                    if (va)
                    {
                        break;
                    }                    
                }                
            }
        }
        else if(money >= 250)
        {
            for (int i = 0; i < spawner.objs.Count; i++)
            {
                if (showbubble.Count <= 0)
                {
                    if (spawner.objs[i].check() == true)
                    {
                        spawner.objs[i].gameObject.transform.GetChild(0).GetComponent<Image>().color = Color.red;
                        setmoney(250);
                        PlayerPrefs.SetInt("tips", tips);
                        tipsT.text = tips.ToString();
                        showbubble.Add(i);
                        if (!erasing)
                        {
                            StartCoroutine(eraseshowingbubble());
                            erasing = true;
                        }
                        break;
                    }
                }
                else if (showbubble.Count <= 3)
                {
                    if (!erasing)
                    {
                        StartCoroutine(eraseshowingbubble());
                        erasing = true;
                    }
                    for (int f = 0; f < showbubble.Count; f++)
                    {
                        if (showbubble[f] != i)
                        {
                            if (spawner.objs[i].check() == true)
                            {
                                spawner.objs[i].gameObject.transform.GetChild(0).GetComponent<Image>().color = Color.red;
                                setmoney(250);
                                PlayerPrefs.SetInt("tips", tips);
                                tipsT.text = tips.ToString();
                                showbubble.Add(i);
                                va = true;
                                break;
                            }
                        }
                        else
                        {
                            i++;
                        }
                    }
                    if (va)
                    {
                        break;
                    }
                }
            }
        }
    }
    public void addnewtups()
    {      
        if (colors.Length <= 3)
        {
            if (newtups > 0)
            {
                Vector2[] a = new Vector2[] { new Vector2(colors[0].x, colors[0].y), new Vector2(colors[1].x, colors[1].y), new Vector2(colors[2].x, colors[2].y), new Vector2(0, 0) };
                colors = a;
                tubs[3].transform.parent.gameObject.SetActive(true);
                tubs[0].transform.parent.parent.GetComponent<HorizontalLayoutGroup>().spacing = -100;
                newtups--;
                PlayerPrefs.SetInt("newtups", newtups);
                newtubsT.text = newtups.ToString();
                is4tups = true;
            }
            else if (money >= 750)
            {
                Vector2[] a = new Vector2[] { new Vector2(colors[0].x, colors[0].y), new Vector2(colors[1].x, colors[1].y), new Vector2(colors[2].x, colors[2].y), new Vector2(0, 0) };
                colors = a;
                tubs[3].transform.parent.gameObject.SetActive(true);
                tubs[0].transform.parent.parent.GetComponent<HorizontalLayoutGroup>().spacing = -100;
                setmoney(750);
                is4tups = true;
            }
        }

    }
    public void musicvolume()
    {
        music.volume = musics.value;
        sli2 = true;

    }
    public void soundvolume()
    {
        sound.volume = sounds.value;
        sli = true;

    }
    public void OpenEmailClient()
    {
        string email = "yasirsakall123@Gmail.com";
        string subject = UnityWebRequest.EscapeURL("Destek Talebi");
        string body = UnityWebRequest.EscapeURL("Merhaba, oyunla ilgili bir sorum var...");
        string mailto = $"mailto:{email}?subject={subject}&body={body}";

        Application.OpenURL(mailto);
    }
  
    public void loadscene(int a)
    {
        if (a == 2)
        {
            if (energy>0)
            {
                energy--;
                PlayerPrefs.SetInt("reloaded", 1);
                l = PlayerPrefs.GetInt("lvl.3");
                PlayerPrefs.SetInt("lvl.3", l + 1);
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                PlayerPrefs.SetInt("energy", energy);
            }
           
            
        }
        else if (a == 3)
        {
            if (energy > 0)
            {
                energy--;
                l = Random.Range(1, 37);
                PlayerPrefs.SetInt("lvl.3", l);
                SceneManager.LoadScene(l);
                PlayerPrefs.SetInt("reloaded", 0);
                PlayerPrefs.SetInt("energy", energy);

            }
           
        }
        else if (a == 4)
        {
           
            a = Random.Range(8, 14);
            SceneManager.LoadScene(a);
            PlayerPrefs.SetInt("reloaded", 1);
        }
        else if (a == 5)
        {
            SceneManager.LoadScene(0);

        }
        else if (a == 6)
        {
            panel.SetActive(false);
            panel.transform.GetChild(2).gameObject.SetActive(true);
        }

    }

    public void reverse()
    {
        if (destroyedobj.Count > 0 && undo > 0)
        {
            ObjeScript restoredObj = destroyedobj[destroyedobj.Count - 1];
            if (restoredObj.objType == ObjeScript.TypeF.doubleColor)
            {
                bool undone = false;
                for (int i = 0; i < colors.Length && !undone; i++)
                {
                    if (colors[i].y == destroyedobjcolor[destroyedobj.Count - 1])
                    {
                        for (int j = 0; j < colors.Length; j++)
                        {
                            if (i != j && colors[j].y == destroyedobjcolor2[destroyedobj.Count - 1])
                            {
                                colors[i].x--;
                                colors[j].x--;
                                restoredObj.gameObject.SetActive(true);
                                restoredObj.RestoreOnUndo();
                                destroyedobjcolor.RemoveAt(destroyedobj.Count - 1);
                                destroyedobjcolor2.RemoveAt(destroyedobjcolor2.Count - 1);
                                destroyedobj.RemoveAt(destroyedobj.Count - 1);
                                alive++;
                                undo--;
                                undoT.text = undo.ToString();
                                PlayerPrefs.SetInt("undo", undo);
                                if (colors[i].x <= 0)
                                {
                                    colors[i].x = 0;
                                    colors[i].y = 0;
                                }
                                if (colors[j].x <= 0)
                                {
                                    colors[j].x = 0;
                                    colors[j].y = 0;
                                }
                                StartCoroutine(FillTubAnim(i));
                                StartCoroutine(FillTubAnim(j));
                                undone = true;
                                break;
                            }
                        }
                    }
                }
                if (undone)
                {
                    Invoke("aa", 0.05f);
                }
            }
            else
            {
                for (int i = 0; i < colors.Length; i++)
                {
                    if (colors[i].y == destroyedobjcolor[destroyedobj.Count - 1])
                    {
                        colors[i].x--;
                        restoredObj.gameObject.SetActive(true);
                        restoredObj.RestoreOnUndo();
                        destroyedobjcolor.RemoveAt(destroyedobj.Count - 1);
                        destroyedobjcolor2.RemoveAt(destroyedobjcolor2.Count - 1);
                        destroyedobj.RemoveAt(destroyedobj.Count - 1);
                        alive++;
                        undo--;
                        undoT.text = undo.ToString();
                        PlayerPrefs.SetInt("undo", undo);
                        if (colors[i].x <= 0)
                        {
                            colors[i].x = 0;
                            colors[i].y = 0;
                        }
                        StartCoroutine(FillTubAnim(i));
                        break;
                    }
                }
                Invoke("aa", 0.05f);
            }
        }
        settubs();
        if (panel2.activeSelf)
        {
            panel2.SetActive(false);
            levelCompleted = false;
        }
    }
    void aa()
    {
        spawner.check();
    }
    public void addtolist(int obje,float color, float color2, ObjeScript.TypeF objetype)
    {
        if (!isGuideScene)
        {
            if (destroyedobj.Count < 3)
            {
                destroyedobj.Add(spawner.objs[obje]);
                destroyedobjcolor.Add((int)color);
                destroyedobjcolor2.Add((int)color2);
            }
            else
            {
                for (int i = 0; i < destroyedobj.Count; i++)
                {
                    if (i < destroyedobj.Count - 1)
                    {
                        destroyedobj[i] = destroyedobj[i + 1];
                        destroyedobjcolor[i] = destroyedobjcolor[i + 1];
                        destroyedobjcolor2[i] = destroyedobjcolor2[i + 1];

                    }

                }
                destroyedobj[destroyedobj.Count - 1] = spawner.objs[obje];
                destroyedobjcolor[destroyedobjcolor.Count - 1] = (int)color;
                destroyedobjcolor2[destroyedobjcolor2.Count - 1] = (int)color2;
            }
        }
       
        

    }
    // Update is called once per frame
    public void stop()
    {

        panel.SetActive(true);
        panel.transform.GetChild(2).gameObject.SetActive(false);
    }
    void Update()
    {
        if (moneyanim)
        {
            if (ma > 1)
            {
                ma -= Time.deltaTime * 125;
            }
            else
            {
                ma = 0;
                moneyanim = false;
            }

            money1.fillAmount = ma / 255;
            // money2.color = new Color32(255, 255, 255, (byte)ma);
            moneyT.color = new Color32(0, 0, 0, (byte)ma);
        }
        if (colorAnim)
        {
            renk1.a -= Time.deltaTime/2 ;
            colorR.color = new Color32(255, 0, 0, (byte)(renk1.a * 255));
            colorG.color = new Color32(0, 255, 0, (byte)(renk1.a * 255));
            colorB.color = new Color32(0, 0, 255, (byte)(renk1.a * 255));
            collectingColorRT.color = new Color32(255,255,255,(byte)(renk1.a*255)) ;
            collectingColorGT.color = new Color32(255, 255, 255, (byte)(renk1.a*255)) ;
            collectingColorBT.color = new Color32(255, 255, 255, (byte)(renk1.a*255)) ;
            if (renk1.a<=0.001f)
            {
                colorAnim = false;
            }

        }
        if (sli)
        {

            if (Input.GetMouseButtonUp(0))
            {
                sli = false;
                PlayerPrefs.SetFloat("sound", sound.volume);
                sound.Play();
            }
        }
        if (sli2)
        {
            if (Input.GetMouseButtonUp(0))
            {
                sli2 = false;
                PlayerPrefs.SetFloat("music", music.volume);
            }
        }
        if (destroyedobj.Count <= 0)
        {
            revesebutton.GetComponent<Button>().interactable = false;
        }
        else
        {
            revesebutton.GetComponent<Button>().interactable = true;

        }
        if (alive <= 0 && !isGuideScene && !levelCompleted)
        {
            levelCompleted = true;
            if (NS != null)
            {
                NS.win = true;
            }
            panel2.SetActive(true);
        }
      
        if (Input.GetKeyDown(KeyCode.Escape))
        {

            panel.SetActive(true);
        }

    }
    public void settubs()
    {
        int coun = 3;
        if (is4tups)
        {
            coun = 4;
        }
        for (int i = 0; i < coun; i++)
        {
            tubs[i].color = col[i];
            if (colors[i].y == 0)
            {
                tubs[i].fillAmount = 0;
                colors[i].x = 0;
            }
           
        }        

    }
    public IEnumerator FillTubAnim(int index)
    {
        float targetFill = colors[index].x / colcounts;

        
        Image currentTub = tubs[index];
        Transform tubTransform = currentTub.transform.parent;

        yield return currentTub.DOFillAmount(targetFill, 0.15f).SetEase(Ease.OutQuad).WaitForCompletion();

        // 2. TÜP DOLDUYSA (PATLAMA VE SIFIRLANMA EFEKTİ)
        if (colors[index].x >= colcounts)
        {
            
            Sequence explosionSeq = DOTween.Sequence();

            // AŞAMA 1: Şişme (Anticipation) - Tüp 0.15 saniyede yaylanarak %20 büyür
            explosionSeq.Append(tubTransform.DOScale(new Vector3(.85f, .75f, 1f), 0.2f).SetEase(Ease.OutBack));

            // AŞAMA 2: Patlama (Climax) - Hızla orijinal boyuta darbe alarak döner
            explosionSeq.Append(tubTransform.DOScale(new Vector3(.5f, .5f, 1f), 0.12f).SetEase(Ease.OutBack));

            // Bu şişme-inme animasyonunun bitmesini bekliyoruz
            yield return explosionSeq.WaitForCompletion();

            // AŞAMA 3: Partikül Efekti ve Mantıksal İşlemler (Senin kodunla birebir aynı)
            ParticleSystem ps = tubTransform.GetChild(0).GetChild(0).GetChild(0).GetComponent<ParticleSystem>();
            var main = ps.main;
            main.startColor = col[index];
            ps.Stop();
            ps.Play();

            AddCollectinColor((int)colors[index].y);

            // AŞAMA 4: Değerleri ve UI'ı Sıfırla
            colors[index].x = 0;
            colors[index].y = 0;
            currentTub.fillAmount = 0;
        }

        // Tüm işlemler ve animasyonlar bittikten sonra state'i güncelle
        settubs();
    }
    public void AddCollectinColor(int color)
    {

        switch(color)
        {
            case 1:
                collectedColorR++;
                collectingColorRT.text = collectedColorR.ToString();
                PlayerPrefs.SetInt("colorR", collectedColorR);
                colorAnim = true;
                renk1.a = 1f;

                break;

            case 2:
                collectedColorG++;
                collectedColorB++;
                collectingColorGT.text = collectedColorG.ToString();
                collectingColorBT.text = collectedColorB.ToString();
                PlayerPrefs.SetInt("colorG", collectedColorG);
                PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 3:
                collectedColorR++;
                collectedColorG++;
                collectingColorRT.text = collectedColorR.ToString();
                collectingColorGT.text = collectedColorG.ToString();
                PlayerPrefs.SetInt("colorR", collectedColorR);
                PlayerPrefs.SetInt("colorG", collectedColorG);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 4:
                collectedColorR++;
                collectedColorB++;
                collectingColorRT.text = collectedColorR.ToString();
                collectingColorBT.text = collectedColorB.ToString();
                PlayerPrefs.SetInt("colorB", collectedColorB);
                PlayerPrefs.SetInt("colorR", collectedColorR);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 5:
                collectedColorG++;
                collectingColorGT.text = collectedColorG.ToString();
                PlayerPrefs.SetInt("colorG", collectedColorG);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 6:
                collectedColorB++;                
                collectingColorBT.text = collectedColorB.ToString();
                PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 7:
                collectedColorR++;
                collectedColorG++;
                collectingColorGT.text = collectedColorG.ToString();
                collectingColorRT.text = collectedColorR.ToString();
                PlayerPrefs.SetInt("colorG", collectedColorG);
                PlayerPrefs.SetInt("colorR", collectedColorR);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 8:
                collectedColorB++;
                collectingColorBT.text = collectedColorB.ToString();
                PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 9:
                collectedColorR++;
                collectingColorRT.text = collectedColorR.ToString();
                PlayerPrefs.SetInt("colorR", collectedColorR);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 10:
                //collectedColorB++;
               // collectingColorBT.text = collectedColorB.ToString();
               // PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 11:
                collectedColorR++;
                collectedColorG++;
                collectedColorB++;
                collectingColorRT.text = collectedColorR.ToString();
                collectingColorGT.text = collectedColorG.ToString();
                collectingColorBT.text = collectedColorB.ToString();
                PlayerPrefs.SetInt("colorR", collectedColorR);
                PlayerPrefs.SetInt("colorG", collectedColorG);
                PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 12:
                collectedColorG++;
                collectingColorGT.text = collectedColorG.ToString();
                PlayerPrefs.SetInt("colorG", collectedColorG);
                colorAnim = true;
                renk1.a = 1f;
                break;

            case 13:
                collectedColorR++;
                collectedColorG++;
                collectedColorB++;
                collectingColorRT.text = collectedColorR.ToString();
                collectingColorGT.text = collectedColorG.ToString();
                collectingColorBT.text = collectedColorB.ToString();
                PlayerPrefs.SetInt("colorR", collectedColorR);
                PlayerPrefs.SetInt("colorG", collectedColorG);
                PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 14:
                collectedColorR++;
                collectedColorB++;
                collectingColorRT.text = collectedColorR.ToString();
                collectingColorBT.text = collectedColorB.ToString();
                PlayerPrefs.SetInt("colorR", collectedColorR);
                PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 15:
                collectedColorB++;                
                collectingColorBT.text = collectedColorB.ToString();
                PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;

            case 17:
                //collectedColorR++;
                //collectingColorRT.text = collectedColorR.ToString();
                //PlayerPrefs.SetInt("colorR", collectedColorR);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 18:
                collectedColorG++;
                collectingColorGT.text = collectedColorG.ToString();
                PlayerPrefs.SetInt("colorG", collectedColorG);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 19:
                collectedColorB++;
                collectedColorR++;
                collectingColorBT.text = collectedColorB.ToString();
                collectingColorRT.text = collectedColorR.ToString();
                PlayerPrefs.SetInt("colorR", collectedColorR);
                PlayerPrefs.SetInt("colorB", collectedColorB);
                colorAnim = true;
                renk1.a = 1f;
                break;
            case 20:
                collectedColorR++;
                collectingColorRT.text = collectedColorR.ToString();
                PlayerPrefs.SetInt("colorR", collectedColorR);
                colorAnim = true;
                renk1.a = 1f;
                break;
        }
      
    }

    public void addcolor(int number,int color,int color2, Color renk, Color renk2, GameObject obj,ObjeScript.TypeF typeF)
    {
        e = false;
        int count = 0;
        count = colors.Length;
        if (typeF == ObjeScript.TypeF.doubleColor)
        {
            bool isOneOk = false;
            bool isTwoOk = false;
            bool isCleared = false;
            int indexI = 0;
            renk.a = 1;
            renk2.a = 1;            
            bool e2 = false;
            for (int i = 0; i < count; i++)
            {
                if (colors[i].y == color)
                {
                    isOneOk = true;
                    indexI = i;
                    e = true;
                    break;
                }
            }
            if (!e)
            {
                for (int i = 0; i < colors.Length; i++)
                {
                    if (colors[i].y == 0)
                    {
                        isOneOk = true;
                        indexI = i;
                        e = true;
                        break;


                    }

                }
            }
            if (isOneOk)
            {
                for (int i = 0; i < count; i++)
                {
                    if (i != indexI)
                    {
                        if (colors[i].y == color2)
                        {
                            isTwoOk = true;
                            if (1 + colors[i].x >= colcounts)
                            {
                                colors[i].x++;
                                isCleared = true;
                                bubble.transform.position = obj.transform.position;
                                bubble.GetComponent<Efect>().tups = tubs[i].gameObject;
                                bubble.GetComponent<Image>().color = renk2;
                                bubble.SetActive(true);
                                destroyedobj.Clear();
                                destroyedobjcolor.Clear();
                                destroyedobjcolor2.Clear();
                                e2 = true;
                                tubs[i].transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
                                fivegold++;
                                money1.fillAmount = fivegold / 5;
                                if (fivegold >= 5)
                                {
                                    fivegold = 0;
                                    setmoney(-1);

                                }
                                StartCoroutine(FillTubAnim(i));
                                settubs();
                                break;
                            }
                            else
                            {
                                bubble.transform.position = obj.transform.position;
                                bubble.GetComponent<Efect>().tups = tubs[i].gameObject;
                                bubble.GetComponent<Image>().color = renk2;
                                bubble.SetActive(true);
                                colors[i].y = color2;
                                colors[i].x += 1;
                                col[i] = renk2;
                                e2 = true;
                                StartCoroutine(FillTubAnim(i));
                                settubs();
                                break;

                            }
                        }
                    }
                  
                }
                if (!e2)
                {
                    for (int i = 0; i < colors.Length; i++)
                    {
                        if (colors[i].y == 0 && i!=indexI)
                        {
                            bubble.transform.position = obj.transform.position;
                            bubble.GetComponent<Efect>().tups = tubs[i].gameObject;
                            bubble.GetComponent<Image>().color = renk2;
                            bubble.SetActive(true);
                            colors[i].y = color2;
                            colors[i].x += 1;
                            col[i] = renk2;
                            e2 = true;
                            isTwoOk = true;
                            StartCoroutine(FillTubAnim(i));
                            settubs();

                            break;


                        }

                    }
                }
            }
            if (isOneOk && isTwoOk)
            {
                if (1 + colors[indexI].x >= colcounts)
                {
                    obj.SetActive(false);
                    colors[indexI].x++;
                    bubble.transform.position = obj.transform.position;
                    bubble.GetComponent<Efect>().tups = tubs[indexI].gameObject;
                    bubble.GetComponent<Image>().color = renk;
                    bubble.SetActive(true);
                    alive--;
                    destroyedobj.Clear();
                    destroyedobjcolor.Clear();
                    destroyedobjcolor2.Clear();
                    
                    e= true;
                    obj.GetComponent<ObjeScript>().deinscrae();
                    tubs[indexI].transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
                    fivegold++;
                    money1.fillAmount = fivegold / 5;
                    if (fivegold >= 5)
                    {
                        fivegold = 0;
                        setmoney(-1);
                    }
                    StartCoroutine(FillTubAnim(indexI));
                    settubs();
                }
                else
                {
                   
                    obj.SetActive(false);
                    bubble.transform.position = obj.transform.position;
                    bubble.GetComponent<Efect>().tups = tubs[indexI].gameObject;
                    bubble.GetComponent<Image>().color = renk;
                    bubble.SetActive(true);
                    alive--;


                    colors[indexI].y = color;
                    colors[indexI].x += 1;
                    col[indexI] = renk;
                    e = true;
                    StartCoroutine(FillTubAnim(indexI));
                    settubs();

                    if (!isCleared)
                    {
                        addtolist(number, color, color2, typeF);
                    }
                    obj.GetComponent<ObjeScript>().deinscrae();

                }
            }
        }
        else
        {
            for (int i = 0; i < count; i++)
            {
                if (colors[i].y == color)
                {
                    if (1 + colors[i].x == colcounts)
                    {
                        obj.SetActive(false);
                        colors[i].x++;
                        bubble.transform.position = obj.transform.position;
                        bubble.GetComponent<Efect>().tups = tubs[i].gameObject;
                        bubble.GetComponent<Image>().color = renk;
                        bubble.SetActive(true);
                        alive--;
                        destroyedobj.Clear();
                        destroyedobjcolor.Clear();
                        destroyedobjcolor2.Clear();
                       
                        e = true;
                        obj.GetComponent<ObjeScript>().deinscrae();
                        tubs[i].transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
                        fivegold++;
                        money1.fillAmount = fivegold / 5;
                        if (fivegold >= 5)
                        {
                            fivegold = 0;
                            setmoney(-1);

                        }
                        StartCoroutine(FillTubAnim(i));
                        settubs();
                        
                        // addtolist(obj, color);
                        break;
                    }
                    else if(1 + colors[i].x < colcounts)
                    {
                        obj.SetActive(false);
                        bubble.transform.position = obj.transform.position;
                        bubble.GetComponent<Efect>().tups = tubs[i].gameObject;
                        bubble.GetComponent<Image>().color = renk;
                        bubble.SetActive(true);
                        alive--;
                        
                        colors[i].y = color;
                        colors[i].x += 1;
                        col[i] = renk;
                        e = true;
                        StartCoroutine(FillTubAnim(i));
                        settubs();                      
                        addtolist(number, color, color2, typeF);
                        obj.GetComponent<ObjeScript>().deinscrae();
                        break;

                    }
                }


            }
            if (!e)
            {
                for (int i = 0; i < colors.Length; i++)
                {
                    if (colors[i].y == 0)
                    {
                        obj.SetActive(false);
                        bubble.transform.position = obj.transform.position;
                        bubble.GetComponent<Efect>().tups = tubs[i].gameObject;
                        bubble.GetComponent<Image>().color = renk;
                        bubble.SetActive(true);
                        alive--;
                        
                        colors[i].y = color;
                        colors[i].x += 1;
                        col[i] = renk;
                        e = true;
                        StartCoroutine(FillTubAnim(i));
                        settubs();
                       
                        obj.GetComponent<ObjeScript>().deinscrae();
                        addtolist(number, color,color2,typeF);

                        break;


                    }

                }
            }
        }

        



    }
}
