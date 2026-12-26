using FMODUnity;
using UnityEngine;

namespace PruebaSonido.Audio
{
    // One Inspector-editable asset. EventReference serializes the GUID into the player.
    public sealed class AudioCatalog : ScriptableObject
    {
        [Header("Characters")]
        public EventReference playerActions;
        public EventReference steps;
        public EventReference enemyActions;

        [Header("Interactables")]
        public EventReference pickupCoin;
        public EventReference chest;

        [Header("Environment")]
        public EventReference zoneAmbience;
        public EventReference campfire;
        public EventReference torch;
        public EventReference well;
        public EventReference wind;
        public EventReference plants;
        public EventReference crickets;

        [Header("Music and interface")]
        public EventReference dynamicMusic;
        public EventReference openMenu;
        public EventReference closeMenu;

        [Header("Snapshots")]
        public EventReference cave;
        public EventReference pause;
    }
}
