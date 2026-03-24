using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class HPBarUI : MonoBehaviour
{
    public TapTap.BoardController board;
    public Slider slider;                 // min=0, max=1
    public TextMeshProUGUI label;         // optional: "HP: x/y"
    public Animator anim;                 // optional: để giật khi mất máu
    public List<Image> imgHearts;

    void Awake(){
        if (board) board.OnHPChanged += HandleHP;
    }
    void OnDestroy(){
        if (board) board.OnHPChanged -= HandleHP;
    }
    void Start(){
        if (board) HandleHP(board.CurrentHP, board.MaxHP);
    }

    void HandleHP(int hp, int max)
    {
        float v = max > 0 ? (float)hp / max : 0f;
        for (var i = 0; i < imgHearts.Count; i++)
        {
            imgHearts[i].gameObject.SetActive(i < hp);
        }
    }
}