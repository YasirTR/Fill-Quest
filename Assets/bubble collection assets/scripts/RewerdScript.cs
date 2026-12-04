using GoogleMobileAds.Api;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds;

public class RewerdScript : MonoBehaviour
{
    public int type,speed;
    public Sprite[] sprites;
    public Image image;
    GameManeger gm;
    public Vector2 pos;
    public Button bu;
    void Start()
    {
        pos = transform.position;
        gm=GameObject.Find("Main Camera (1)").GetComponent<GameManeger>();

        type = Random.Range(0, 3);
        image.sprite = sprites[type];
    }
    public void HandleUserEarnedReward(object sender, Reward args)
    {
        Debug.Log("Kullanıcı ödül kazandı: " + args.Amount);

        // Ödül verme işlemi burada yapılır
        
        givereward();
       
    }
   
    public void givereward()
    {
        Debug.Log(type);
        switch (type)
        {
            case 0:
                gm.setmoney(-500);
                break;
            case 1:
                gm.tips+=5;            
                gm.setmoney(0);

                break;
            case 2:
                gm.newtups+=5;
                gm.setmoney(0);
                break;
            default:
                break;
                

        }
           bu.enabled= false;
    }

   
}
