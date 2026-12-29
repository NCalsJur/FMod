using FMOD.Studio;
using FMODUnity;
using UnityEngine;

namespace PruebaSonido.Audio
{
    [DisallowMultipleComponent]
    public sealed class EnvironmentEmitters : MonoBehaviour
    {
        public enum Kind { Campfire, Torch, Well, Wind, Plants, Crickets }

        [System.Serializable]
        public sealed class Source
        {
            public Kind kind;
            public Transform anchor;
            public Vector2 offset;
            public Vector3 Position => anchor.position + (Vector3)offset;

            private const float PlantDistance = 1.15f;
            private const float PlantResetDistance = 1.65f;
            private const float CricketDistance = 9f;
            private const float MinCricketInterval = 3f;
            private const float MaxCricketInterval = 7f;

            private EventInstance loop;
            private bool active, nearby;
            private float nextCall;

            public void Begin(System.Random random)
            {
                if (!anchor || !anchor.gameObject.activeInHierarchy) return;
                active = true;
                var events = GameAudio.Events;
                switch (kind)
                {
                    case Kind.Campfire: StartLoop(events.campfire); break;
                    case Kind.Torch: StartLoop(events.torch); break;
                    case Kind.Well: StartLoop(events.well); break;
                    case Kind.Wind: StartLoop(events.wind); break;
                    case Kind.Crickets: nextCall = Time.time + 1f + (float)random.NextDouble(); break;
                }
            }

            private void StartLoop(EventReference sound)
            {
                loop = GameAudio.Start(sound, Position);
                if (loop.isValid() && (kind == Kind.Torch || kind == Kind.Wind))
                    OffsetLoopStart();
            }

            private void OffsetLoopStart()
            {
                // La posición reparte los inicios para que dos antorchas no crepiten al unísono.
                loop.getDescription(out var description);
                description.getLength(out int length);
                if (length <= 0) return;

                float phase = Mathf.Repeat(Position.x * .37f, 1f);
                loop.setTimelinePosition(Mathf.FloorToInt(phase * length));
            }

            public void Tick(Vector2 playerPosition, System.Random random)
            {
                if (!anchor || !anchor.gameObject.activeInHierarchy)
                {
                    if (active) End();
                    return;
                }
                if (!active) Begin(random);
                if (kind == Kind.Plants) UpdatePlant(playerPosition);
                else if (kind == Kind.Crickets) UpdateCrickets(playerPosition, random);
                else if (loop.isValid()) loop.set3DAttributes(RuntimeUtils.To3DAttributes(Position));
            }

            private void UpdatePlant(Vector2 playerPosition)
            {
                // El jugador debe alejarse un poco más para volver a hacer sonar las hojas.
                float distance = Vector2.Distance(playerPosition, Position);
                if (distance > PlantResetDistance) nearby = false;
                if (nearby || distance >= PlantDistance) return;

                nearby = true;
                GameAudio.PlayOneShot(GameAudio.Events.plants, Position);
            }

            private void UpdateCrickets(Vector2 playerPosition, System.Random random)
            {
                if (Time.time < nextCall) return;
                float interval = MinCricketInterval +
                    (MaxCricketInterval - MinCricketInterval) * (float)random.NextDouble();
                nextCall = Time.time + interval;
                if (Vector2.Distance(playerPosition, Position) < CricketDistance)
                    GameAudio.PlayOneShot(GameAudio.Events.crickets, Position);
            }

            public void End()
            {
                active = false;
                GameAudio.Stop(ref loop);
                nearby = false;
            }
        }

        [SerializeField] private Transform player;
        [SerializeField] private Source[] sources;
        private readonly System.Random random = new System.Random();

        private void OnEnable()
        {
            foreach (var source in sources) source.Begin(random);
        }

        private void LateUpdate()
        {
            if (!player)
            {
                enabled = false;
                return;
            }
            foreach (var source in sources) source.Tick(player.position, random);
        }

        private void OnDisable()
        {
            foreach (var source in sources) source.End();
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (sources == null) return;
            foreach (var source in sources)
            {
                if (!source.anchor) continue;
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(source.Position, .18f);
                UnityEditor.Handles.Label(source.Position, source.kind.ToString());
            }
        }
#endif
    }
}
