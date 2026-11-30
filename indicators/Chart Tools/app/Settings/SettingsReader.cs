using System.Collections.Generic;

namespace cAlgo.Ct.Settings
{
    public sealed class SettingsReader
    {
        private readonly Dictionary<string, string> _live;
        private readonly Dictionary<string, string> _init;

        private SettingsReader(Dictionary<string, string> live, Dictionary<string, string> init)
        {
            _live = live;
            _init = init;
        }

        public bool TryGetLive(string key, out string value) => _live.TryGetValue(key, out value);

        // Returns true only when BOTH: (a) the saved [Init] differs from the
        // current dialog value, AND (b) the current dialog value is not the
        // indicator's hardcoded default. Condition (b) prevents a fresh
        // remove+re-add (dialog reset to default) from being mistaken for an
        // intentional Properties-dialog edit, which would otherwise block the
        // saved live settings from loading.
        public bool IsDialogEdit(string key, string currentInit, bool currentIsDefault)
            => _init.Count > 0 && !currentIsDefault && _init.TryGetValue(key, out string saved) && saved != currentInit;

        public static SettingsReader Parse(IEnumerable<string> lines)
        {
            var live = new Dictionary<string, string>();
            var init = new Dictionary<string, string>();
            bool inInit = false;

            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (line.Length == 0) continue;
                if (line == "[Init]") { inInit = true; continue; }

                int eq = line.IndexOf('=');
                if (eq < 1) continue;

                string key = line.Substring(0, eq).Trim();
                string val = line.Substring(eq + 1);
                (inInit ? init : live)[key] = val;
            }

            return new SettingsReader(live, init);
        }
    }
}