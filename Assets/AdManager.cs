using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;

public class AdManager : MonoBehaviour
{
    private string gameId = "3170502";
    string bannerId = "BannerAd";
    string videoId = "video";

    void Start()
    {
        Advertisement.Initialize(gameId,false);
        ShowBannerAd();
    }

    public void ShowBannerAd()
    {
        StartCoroutine(ShowBannerWhenReady());
    }
    IEnumerator ShowBannerWhenReady()
    {
        while (!Advertisement.IsReady(videoId))
        {
            yield return new WaitForSeconds(0.5f);
        }
        Advertisement.Show(videoId);
        
    }
}
