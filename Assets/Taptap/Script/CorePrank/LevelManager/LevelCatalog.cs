// Assets/_Levels/Runtime/LevelCatalog.cs
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName="Levels/LevelCatalog")]
public class LevelCatalog : ScriptableObject {
    public List<LevelDef> levels;

    public int IndexOf(string levelId) => levels.FindIndex(x => x.levelId == levelId);
    public LevelDef GetByOrder(int order) => levels.Find(l => l.order == order);
    public LevelDef GetByIndex(int idx) => (idx >=0 && idx < levels.Count) ? levels[idx] : null;
}