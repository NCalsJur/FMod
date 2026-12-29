using FMODUnity;
using UnityEngine;

namespace PruebaSonido.Audio
{
    // Guardamos el porcentaje elegido incluso si un snapshot atenúa el bus.
    public static class AudioLevels
    {
        public const int MaxPercent = 100;
        public enum Channel { General, Music, Ambience, FX }

        public static string Path(Channel channel)
        {
            switch (channel)
            {
                case Channel.General: return GameAudio.MasterBus;
                case Channel.Music: return GameAudio.MusicBus;
                case Channel.Ambience: return GameAudio.AmbienceBus;
                case Channel.FX: return GameAudio.EffectsBus;
                default: throw new System.ArgumentOutOfRangeException(nameof(channel));
            }
        }

        private static string Key(Channel channel) => "PruebaSonido.Volume." + channel;

        public static int Load(Channel channel)
        {
            return Apply(channel, PlayerPrefs.GetInt(Key(channel), MaxPercent));
        }

        public static void Set(Channel channel, int percent)
        {
            percent = Apply(channel, percent);
            PlayerPrefs.SetInt(Key(channel), percent);
        }

        public static void Save() => PlayerPrefs.Save();

        private static int Apply(Channel channel, int percent)
        {
            percent = Mathf.Clamp(percent, 0, MaxPercent);
            var result = RuntimeManager.GetBus(Path(channel)).setVolume(percent / (float)MaxPercent);
            if (result != FMOD.RESULT.OK)
                Debug.LogError($"Could not set volume for {channel}: {result}");
            return percent;
        }
    }
}
