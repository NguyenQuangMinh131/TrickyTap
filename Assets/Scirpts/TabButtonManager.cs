using UnityEngine;

public class TabButtonManager : MonoBehaviour
{
    [SerializeField] GameObject[] texts; 

    public void ShowText(int index)
    {
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].SetActive(i == index);
        }
    }
}
