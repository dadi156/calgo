namespace cAlgo.Indicators
{
    public enum VwapResetPeriod
    {
        AnchorPoint,
        Daily,
        Weekly,
        Month1,
        Month3,
        Month6,
        Year1,
        Year3,
        Year5,
        Year10,
        AsianSession,
        LondonSession,
        NewYorkSession,
        Hour1,
        Hour2,
        Hour3,
        Hour4,
        Hour6,
        Hour8,
        Hour12
    }

    public enum AnchorMode
    {
        Single,
        Dual
    }

    public enum SourcePrice
    {
        Close,
        Open,
        High,
        Low,
        Median,
        Typical,
        Weighted
    }

    public enum VwapBandType
    {
        HighLowRange,
        FibonacciPivot,
        StandardDeviation
    }

    public enum BandVisibility
    {
        Default,
        UpperBand,
        LowerBand,
        None
    }
}
