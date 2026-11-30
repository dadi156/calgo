using cAlgo.API;

namespace cAlgo.Ct.Core
{
    public sealed class UiItem
    {
        public UiItem(int order, ControlBase control)
        {
            Order = order;
            Control = control;
        }

        public int Order { get; }
        public ControlBase Control { get; }
    }
}