using System.Collections;
using System.Collections.Generic;
using TapTap;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryUI : MonoBehaviour
{
    public TMP_Text levelText;
    public Button nextButton;
    public Button homeButton;
    // Start is called before the first frame update
    private LevelDef curLevel;
    public string levelSelectScene = "HomeScene";

    void Start()
    {
        nextButton.onClick.AddListener(NextLevel);
        homeButton.onClick.AddListener(GoToHome);
    }

    private void NextLevel()
    {
        if(curLevel == null) return;
        // Lấy số thứ tự level từ biến "order"
        int currentLevelNumber = curLevel.order; 

        // Gọi hàm logic mới, truyền vào level hiện tại
        AdManager.Instance.TryShowInterstitial( () => 
        {
            LevelManager.I.LoadNextLevel();
        }, currentLevelNumber);
    }

    private void GoToHome()
    {
        int currentLevelNumber = curLevel.order; 

        // Gọi hàm logic mới, truyền vào level hiện tại
        AdManager.Instance.TryShowInterstitial( () =>
        {
            SceneManager.LoadScene(levelSelectScene, LoadSceneMode.Single);
        }, currentLevelNumber);
    }

    // Update is called once per frame
    public void UpdateUI(LevelDef levelDef)
    {
        curLevel = levelDef;
        levelText.text = levelDef.displayName.ToString();
        if (DemoHintPaymentProvider.I != null)
            DemoHintPaymentProvider.I.AddGold(50);
    }
}
