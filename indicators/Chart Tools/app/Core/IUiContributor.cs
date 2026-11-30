using System.Collections.Generic;

namespace cAlgo.Ct.Core
{
    public interface IUiContributor
    {
        // Called once when the panel is built
        IEnumerable<UiItem> BuildControls();
    }
}