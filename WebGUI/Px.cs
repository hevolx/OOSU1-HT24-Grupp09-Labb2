namespace WebGUI
{
    /// <summary>
    /// Placerar kontroller med samma Location och Size som i WinForms-designern.
    /// </summary>
    public static class Px
    {
        public static string At(int x, int y)
        {
            return $"left:{x}px;top:{y}px;";
        }

        public static string At(int x, int y, int width, int height)
        {
            return $"left:{x}px;top:{y}px;width:{width}px;height:{height}px;";
        }
    }
}
