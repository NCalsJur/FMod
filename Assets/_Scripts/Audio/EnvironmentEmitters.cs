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
                // Repeated torches and gusts should not play in lockstep.
                if (loop.isValid() && (kind == Kind.Torch || kind == Kind.Wind))
                {
                    loop.getDescription(out var description);
                    description.getLength(out int length);
                    if (length > 0) loop.setTimelinePosition(Mathf.FloorToInt(Mathf.Repeat(Position.x * .37f, 1f) * length));
                }
            }

            public void Tick(Vector2 playerPosition, System.Random random)
            {
                if (!anchor || !anchor.gameObject.activeInHierarchy)
                {
                    if (active) End();
                    return;
                }
                if (!active) Begin(random);
                if (kind == Kind.Plants)
                {
                    float distance = Vector2.Distance(playerPosition, Position);
                    if (!nearby && distance < 1.15f)
                    {
                        nearby = true;
                        GameAudio.PlayOneShot(GameAudio.Events.plants, Position);
                    }
                    else if (distance > 1.65f) nearby = false;
                }
                else if (kind == Kind.Crickets)
                {
                    if (Time.time >= nextCall)
                    {
                        nextCall = Time.time + 3f + 4f * (float)random.NextDouble();
                        if (Vector2.Distance(playerPosition, Position) < 9f)
                            GameAudio.PlayOneShot(GameAudio.Events.crickets, Position);
                    }
                }
                else if (loop.isValid()) loop.set3DAttributes(RuntimeUtils.To3DAttributes(Position));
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
