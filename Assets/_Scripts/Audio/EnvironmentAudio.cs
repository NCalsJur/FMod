using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace PruebaSonido.Audio
{
    // Order matches the labels of Zone and the automation points of MusicZone.
    public enum SoundZone { Inicio, Bosque, Cementerio, Mercado, Plantacion, Pozo }

    [DisallowMultipleComponent]
    public sealed class EnvironmentAudio : MonoBehaviour
    {
        [System.Serializable]
        public struct Area
        {
            public SoundZone zone;
            public Rect bounds;
        }

        [SerializeField] private Transform player;
        [Tooltip("World XY. First matching area wins. Unmarked space belongs to Inicio.")]
        [SerializeField] private Area[] areas;
        [SerializeField] private Rect caveBounds;
        private EventInstance ambience, music, cave;
        private SoundZone current;
        private bool inside;

        public SoundZone ZoneAt(Vector2 point)
        {
            foreach (var area in areas)
                if (area.bounds.Contains(point)) return area.zone;

            return SoundZone.Inicio;
        }

        public bool InCave(Vector2 point) => caveBounds.Contains(point);

        private void OnEnable()
        {
            if (!player)
            {
                Debug.LogError("EnvironmentAudio needs the player transform.", this);
                enabled = false;
                return;
            }

            var position = player.position;
            current = ZoneAt(position);
            // Set the initial mix immediately, including when spawning away from Inicio.
            ambience = GameAudio.Start(GameAudio.Events.zoneAmbience, position, "Zone", (int)current);
            music = GameAudio.Start(GameAudio.Events.dynamicMusic, position, "MusicZone", (int)current);
            UpdateCave(position);
        }

        private void LateUpdate()
        {
            if (!player)
            {
                enabled = false;
                return;
            }

            var position = player.position;
            if (ambience.isValid()) ambience.set3DAttributes(RuntimeUtils.To3DAttributes(position));
            var next = ZoneAt(position);
            if (next != current)
            {
                current = next;
                if (ambience.isValid()) ambience.setParameterByName("Zone", (int)next);
                // Keep the same transport and let Studio's Seek modulator interpolate the mix.
                if (music.isValid()) music.setParameterByName("MusicZone", (int)next, false);
            }
            UpdateCave(position);
        }

        private void UpdateCave(Vector2 position)
        {
            bool now = InCave(position);
            if (now == inside) return;
            inside = now;
            if (inside) cave = GameAudio.Start(GameAudio.Events.cave);
            else GameAudio.Stop(ref cave);
        }

        private void OnDisable()
        {
            GameAudio.Stop(ref cave);
            GameAudio.Stop(ref music);
            GameAudio.Stop(ref ambience);
            inside = false;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (areas == null) return;
            foreach (var area in areas)
            {
                Gizmos.color = Color.HSVToRGB((int)area.zone / 6f, .8f, 1f);
                Gizmos.DrawWireCube(area.bounds.center, area.bounds.size);
                UnityEditor.Handles.Label(area.bounds.center, area.zone.ToString());
            }
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(caveBounds.center, caveBounds.size);
            UnityEditor.Handles.Label(caveBounds.min, "Cave");
        }
#endif
    }
}
