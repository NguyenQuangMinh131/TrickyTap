// Assets/_Levels/Runtime/LevelSelectController.cs
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectController : MonoBehaviour
{
    public LevelCatalog catalog;
    public Transform contentRoot;      // GridLayoutGroup/VerticalLayoutGroup
    public LevelItemView itemPrefab;   // script bên dưới

    void Start(){
        Build();
    }

    public void Build(){
        // clear
        for (int i = contentRoot.childCount-1; i >= 0; i--)
            Destroy(contentRoot.GetChild(i).gameObject);

        // sort theo order
        catalog.levels.Sort((a,b)=> a.order.CompareTo(b.order));

        foreach (var def in catalog.levels){
            var item = Instantiate(itemPrefab, contentRoot);
            bool unlocked = LevelManager.I.IsUnlocked(def);
            
            item.Bind(def, unlocked, () => {
                if (unlocked) LevelManager.I.PlayLevel(def);
                else Debug.Log("Locked!");
            });
        }
    }
}