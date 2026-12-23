using UnityEngine;

namespace NoMansSector
{
    public enum SteeringMode { Tank, Arcade }
    public enum TimeMode { Day, Night, AutoCycle }
    public static class SettingsManager
    {
        public static int WorldSeed { get => PlayerPrefs.GetInt("NMS.Seed", 481516); set { PlayerPrefs.SetInt("NMS.Seed", value); PlayerPrefs.Save(); } }
        public static int AICount => PlayerPrefs.GetInt("NMS.AI", 6);
        public static float MasterVolume => PlayerPrefs.GetFloat("NMS.Volume", .7f);
        public static SteeringMode Steering => (SteeringMode)PlayerPrefs.GetInt("NMS.Steering", 0);
        public static Color PlayerColor => new Color(.12f,.48f,.95f);
    }
}
