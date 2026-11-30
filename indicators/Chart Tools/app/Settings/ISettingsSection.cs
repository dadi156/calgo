namespace cAlgo.Ct.Settings
{
    public interface ISettingsSection
    {
        // Writes each key with its live value (and its init value where the key has one).
        void Save(SettingsWriter writer);

        // Applies the stored live values to the section's state.
        void Load(SettingsReader reader);
    }
}