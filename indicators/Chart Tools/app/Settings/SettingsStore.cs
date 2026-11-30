using System.Collections.Generic;

namespace cAlgo.Ct.Settings
{
    public sealed class SettingsStore
    {
        private readonly string _filePath;
        private readonly List<ISettingsSection> _sections = new List<ISettingsSection>();

        // File name kept as before, so settings saved by earlier versions are still read
        public SettingsStore(string symbolName, int instanceId)
        {
            _filePath = $"ChartScale_{symbolName}_{instanceId}.txt";
        }

        public bool FileExists => System.IO.File.Exists(_filePath);

        // Registration order = line order in the file
        public void Add(ISettingsSection section)
        {
            _sections.Add(section);
        }

        public void Save()
        {
            var writer = new SettingsWriter();
            for (int i = 0; i < _sections.Count; i++)
                _sections[i].Save(writer);

            try
            {
                string tempPath = _filePath + ".tmp";
                System.IO.File.WriteAllText(tempPath, writer.Build());
                if (System.IO.File.Exists(_filePath))
                    System.IO.File.Delete(_filePath);
                System.IO.File.Move(tempPath, _filePath);
            }
            catch { }
        }

        public void Load()
        {
            try
            {
                if (!FileExists) return;

                var reader = SettingsReader.Parse(System.IO.File.ReadAllLines(_filePath));
                for (int i = 0; i < _sections.Count; i++)
                    _sections[i].Load(reader);
            }
            catch { }
        }
    }
}