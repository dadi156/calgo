using System.Text;

namespace cAlgo.Ct.Settings
{
    // Collects "key=value" lines: live values first, then an [Init] block with the init sentinels.
    public sealed class SettingsWriter
    {
        private readonly StringBuilder _live = new StringBuilder();
        private readonly StringBuilder _init = new StringBuilder();

        // Key with a live value and an init sentinel
        public void Write(string key, string liveValue, string initValue)
        {
            _live.AppendLine($"{key}={liveValue}");
            _init.AppendLine($"{key}={initValue}");
        }

        // Key with a live value only (no Properties dialog counterpart)
        public void Write(string key, string liveValue)
        {
            _live.AppendLine($"{key}={liveValue}");
        }

        public string Build()
        {
            return new StringBuilder()
                .Append(_live)
                .AppendLine("[Init]")
                .Append(_init)
                .ToString();
        }
    }
}