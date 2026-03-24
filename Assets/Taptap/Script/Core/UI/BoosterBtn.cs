using System;
using System.Collections;
using System.Collections.Generic;
using TapTap;
using TMPro;
using UnityEngine;

public class BoosterBtn : MonoBehaviour
{
    public BoardController boardController;

    public TMP_Text boosterQty;

    public BoardController.BoosterType boosterType;
    // Start is called before the first frame update
    void Start()
    {
        UpdateUI(boosterType);
    }

    private void OnEnable()
    {
        boardController.OnBoosterGranted += UpdateUI;
        boardController.OnBoosterUse += UpdateUI;
    }

    private void OnDisable()
    {
        boardController.OnBoosterGranted -= UpdateUI;
        boardController.OnBoosterUse -= UpdateUI;
    }

    public void UpdateUI(BoardController.BoosterType bType)
    {
        /*if(bType != boosterType) return;
        switch (bType)
        {
            case BoardController.BoosterType.Hint:
                boosterQty.text = boardController.boosterHint.ToString();
                break;
            case BoardController.BoosterType.Bomb:
                boosterQty.text = boardController.boosterBomb.ToString();
                break;
            case BoardController.BoosterType.AutoSolve:
                boosterQty.text = boardController.boosterAutoSolve.ToString();
                break;
        }*/
    }
}
