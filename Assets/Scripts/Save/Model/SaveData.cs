using System;

namespace Save.Model
{
    [Serializable]
    public class SaveData
    {
        public int Stage = 0;
        public string Localize = "EN";
        public string IsCleared = "False";
        public string IsUnlocking = "False";
        public float Master = 0.3f;
        public float SE = 0.3f;
        public float BGM = 0.3f;
    }
}