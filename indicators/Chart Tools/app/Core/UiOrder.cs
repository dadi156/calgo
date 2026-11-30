namespace cAlgo.Ct.Core
{
    // Order of the toggle buttons in the panel (left → right).
    // The items of each toggle open in a floating row above/below the panel (accordion).
    // The master button is always last, managed by the panel.
    public static class UiOrder
    {
        public const int Spread = 10;
        public const int ChartScale = 20;
        public const int PeriodType = 30;
        public const int TimeframeToggle = 40;
        public const int ChartTypeToggle = 51;
        public const int FavoriteToggle = 61;
        public const int ZoomToggle = 71;
    }
}