namespace cAlgo.Ct.ChartScale
{
    // Pip distance of the invisible top/bottom scale lines above the highs and below the lows.
    public sealed class ChartScaleState
    {
        public ChartScaleState(int top, int bottom)
        {
            Top = top;
            Bottom = bottom;
        }

        public int Top { get; set; }
        public int Bottom { get; set; }
    }
}