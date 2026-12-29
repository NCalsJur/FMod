using FMOD;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace PruebaSonido.Audio
{
    public static class GameAudio
    {
        public const string MasterBus = "bus:/";
        public const string MusicBus = "bus:/Music";
        public const string AmbienceBus = "bus:/Ambience";
        public const string EffectsBus = "bus:/FX";

        private static AudioCatalog catalog;

        public static AudioCatalog Events
        {
            get
            {
                if (!catalog) catalog = Resources.Load<AudioCatalog>("AudioCatalog");
                return catalog;
            }
        }

        // RuntimeManager ya carga los bancos al arrancar. Aquí solo comprobamos la configuración.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CheckConfiguration()
        {
            if (!Events) Debug.LogError("Missing Resources/AudioCatalog.asset");
            foreach (var name in new[] { "Master", "Master.strings", "Gameplay", "Environment", "Music" })
            {
                if (!RuntimeManager.HasBankLoaded(name))
                    Debug.LogError($"FMOD bank not loaded: {name}. Check the bank source and automatic loading.");
            }
        }

        // Al liberar un efecto breve, FMOD deja que suene hasta el final.
        public static void PlayOneShot(EventReference sound, Vector3 position,
            string parameter = null, float value = 0f)
        {
            var instance = Start(sound, position, parameter, value);
            if (instance.isValid()) instance.release();
        }

        public static void PlayFootstep(Vector3 position, FloorMaterial material, bool running)
        {
            var instance = CreateAndStart(Events.steps, position, "FloorChange", (int)material,
                "Speed", running ? 1f : 0f);
            if (instance.isValid()) instance.release();
        }

        // Para bucles y snapshots guardamos la instancia hasta llamar a Stop.
        public static EventInstance Start(EventReference sound, Vector3 position = default,
            string parameter = null, float value = 0f)
        {
            return CreateAndStart(sound, position, parameter, value);
        }

        private static EventInstance CreateAndStart(EventReference sound, Vector3 position,
            string parameter, float value, string secondParameter = null, float secondValue = 0f)
        {
            if (sound.Guid.IsNull)
            {
                Debug.LogError("Unassigned FMOD event in AudioCatalog.");
                return default;
            }

            EventInstance instance;
            try
            {
                instance = RuntimeManager.CreateInstance(sound);
            }
            catch (EventNotFoundException error)
            {
                Debug.LogError(error.Message);
                return default;
            }

            var result = instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));
            if (result == RESULT.OK && !string.IsNullOrEmpty(parameter))
                result = instance.setParameterByName(parameter, value, true);
            if (result == RESULT.OK && !string.IsNullOrEmpty(secondParameter))
                result = instance.setParameterByName(secondParameter, secondValue, true);
            if (result == RESULT.OK) result = instance.start();
            if (result == RESULT.OK) return instance;

            if (instance.isValid()) instance.release();
            Debug.LogError($"Failed to start FMOD event {sound} ({parameter}): {result}");
            return default;
        }

        public static void Stop(ref EventInstance instance, bool fade = true)
        {
            if (!instance.isValid()) return;
            instance.stop(fade ? FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
            instance.release();
            instance.clearHandle();
        }
    }
}
