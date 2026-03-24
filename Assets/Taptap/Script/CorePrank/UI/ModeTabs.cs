using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ModeTabs : MonoBehaviour
{
    [Header("Tab Story")] 
    public GameObject contentStory;
    public Toggle toggleStory;
    
    [Header("Tab Gallery")] 
    public GameObject contentGallery;
    public Toggle toggleGallery;
    
    const string UI_LAST = "UI_LAST";
    
    const string storyUI = "story";
    const string galleryUI = "gallery";
    // Start is called before the first frame update
    void Start()
    {
        
        toggleStory.onValueChanged.AddListener(OnStoryChanged);
        toggleGallery.onValueChanged.AddListener(OnGalleryChanged);
        
    }

    private void OnEnable()
    {
        var lastUI  = storyUI;
        if (!PlayerPrefs.HasKey(UI_LAST))
        {
            PlayerPrefs.SetString(UI_LAST, lastUI);
        }
        lastUI = PlayerPrefs.GetString(UI_LAST);
        switch (lastUI)
        {
            case storyUI:
                toggleStory.isOn = true;
                OnStoryChanged(true);
                break;
            case galleryUI:
                toggleGallery.isOn = true;
                OnGalleryChanged(true);
                break;
        }
    }

    private void OnGalleryChanged(bool open)
    {
        if (open)
        {
            CloseAllContent();
            contentGallery.gameObject.SetActive(true);
            PlayerPrefs.SetString(UI_LAST, galleryUI);
        }
    }

    private void OnStoryChanged(bool open)
    {
        if (open)
        {
            CloseAllContent();
            contentStory.gameObject.SetActive(true);
            PlayerPrefs.SetString(UI_LAST, storyUI);
        }
    }

    private void CloseAllContent()
    {
        contentStory.SetActive(false);
        contentGallery.SetActive(false);
    }
}
