namespace Atlas
{
    /// <summary>
    ///     Kept so existing call sites compile. The font atlas is owned by GameHelper itself
    ///     (GameHelper.Utils.UniversalFont); this plugin no longer swaps the overlay font.
    /// </summary>
    internal static class UniversalFont
    {
        public static void Apply(string dllDirectory)
        {
        }

        public static void Restore()
        {
        }
    }
}
