// Assets/_Prank/Runtime/BoosterIds.cs
namespace TapTap {
    public static class BoosterIds {
        public const string Hint      = "booster_hint";
        public const string Bomb      = "booster_bomb";
        public const string AutoSolve = "booster_autosolve";

        public static string Of(BoardController.BoosterType t) => t switch {
            BoardController.BoosterType.Hint      => Hint,
            BoardController.BoosterType.Bomb      => Bomb,
            BoardController.BoosterType.AutoSolve => AutoSolve,
            _ => null
        };
    }
}