using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class AdManager : MonoBehaviour
{
    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;
    public RewerdScript rs;
    public MainMenu mainMenu;
    public bool Main;
    void Start()
    {
        // Reklam SDK’sını başlat
        MobileAds.Initialize(initStatus =>
        {
            //Debug.Log("Google Mobile Ads initialized");

            RequestInterstitial();
            RequestRewarded();
        });
    }

    #region Banner
    public void RequestBanner()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-7946309071250998/6935568969";
#elif UNITY_IPHONE
        string adUnitId = "ca-app-pub-3940256099942544/2934735716"; // TEST Banner
#else
        string adUnitId = "unexpected_platform";
#endif

        // Örn: 100 px sağa, 400 px yukarıda göster
        bannerView = new BannerView(adUnitId, AdSize.Banner,AdPosition.Bottom);

        AdRequest request = new AdRequest();
        bannerView.LoadAd(request);
    }
    #endregion

    #region Interstitial
    private void RequestInterstitial()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-7946309071250998/5394244828"; 
#elif UNITY_IPHONE
        string adUnitId = "ca-app-pub-3940256099942544/4411468910"; // TEST Interstitial
#else
        string adUnitId = "unexpected_platform";
#endif

        var adRequest = new AdRequest();
        InterstitialAd.Load(adUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                Debug.LogError("Interstitial load failed: " + error.GetMessage());
                return;
            }
            interstitialAd = ad;
           // Debug.Log("Interstitial loaded");
        });
    }

    public void ShowInterstitial()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial not ready");
        }
    }
    #endregion

    #region Rewarded
    private void RequestRewarded()
    {
#if UNITY_ANDROID
        string adUnitId = "ca-app-pub-7946309071250998/1930654298"; 
#elif UNITY_IPHONE
        string adUnitId = "ca-app-pub-3940256099942544/1712485313"; // TEST Rewarded
#else
        string adUnitId = "unexpected_platform";
#endif

        var adRequest = new AdRequest();
        RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null)
            {
                Debug.LogError("Rewarded load failed: " + error.GetMessage());
                return;
            }
            rewardedAd = ad;
            Debug.Log("Rewarded loaded");
        });
    }

    public void ShowRewarded()
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log($"Kullanıcı ödül kazandı: {reward.Amount} {reward.Type}");
                // Burada oyuncuya ödülünü verebilirsin (örn: coin += 100)
                if (Main)
                {
                    mainMenu.addEnergy();
                }
                else
                {
                    rs.givereward();
                }
                   
            });
        }
        else
        {
            Debug.Log("Rewarded not ready");
        }
    }
    #endregion
}
