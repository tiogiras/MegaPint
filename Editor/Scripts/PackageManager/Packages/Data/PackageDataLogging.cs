#if UNITY_EDITOR

namespace MegaPint.Editor.Scripts.PackageManager.Packages.Data
{

/// <summary> Data for the Logging package </summary>
internal static class PackageDataLogging
{
    #region Public Methods

    /// <summary> Get the data for this package </summary>
    /// <returns> Corresponding <see cref="PackageData" /> </returns>
    public static PackageData Get()
    {
        return new PackageData
        {
            key = PackageKey.Logging,
            reqMpVersion = "1.3.5 or higher",
            version = "1.0.0",
            unityVersion = "6000.6.7f1",
            lastUpdate = "23.11.2026",
            name = "com.tiogiras.megapint-logging",
            displayName = "Logging",
            description = "So you want to log some stuff?\n\nThis package provides a few simple tools to make logging in Unity quick and easy.",
            repository = "https://github.com/tiogiras/MegaPint-Logging.git"
        };
    }

    #endregion
}

}
#endif
