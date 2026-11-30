using cAlgo.API;

namespace cAlgo.Ct.BidAsk
{
    public class BidAskState
    {
        // Configuration properties
        public bool IsEnabled { get; set; }
        public Color AskColor { get; set; }
        public Color BidColor { get; set; }

        public BidAskState()
        {
            IsEnabled = true;
            AskColor = Color.FromHex("FF00843B");
            BidColor = Color.FromHex("FFF15923");
        }
    }
}