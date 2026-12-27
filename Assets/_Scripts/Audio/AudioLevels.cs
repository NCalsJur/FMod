using FMODUnity;
using UnityEngine;

namespace PruebaSonido.Audio
{
    // Save the user's gain, never the temporary mix produced by snapshots.
    public static class AudioLevels
    {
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
            int value = Mathf.Clamp(PlayerPrefs.GetInt(Key(channel), 100), 0, 100);
            Apply(channel, value);
            return value;
        }

        public static void Set(Channel channel, int percent)
        {
            percent = Mathf.Clamp(percent, 0, 100);
            Apply(channel, percent);
            PlayerPrefs.SetInt(Key(channel), percent);
        }

        private static void Apply(Channel channel, int percent)
        {
            var result = RuntimeManager.GetBus(Path(channel)).setVolume(percent * .01f);
            if (result != FMOD.RESULT.OK)
                Debug.LogError($"Could not set volume for {channel}: {result}");
        }
    }
}
