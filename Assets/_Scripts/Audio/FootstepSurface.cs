using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace PruebaSonido.Audio
{
    // Values match the labels of FloorChange in event:/Steps.
    public enum FloorMaterial { Dirt = 0, Grass = 1, Stone = 2, Wood = 3 }

    [DisallowMultipleComponent, RequireComponent(typeof(Collider2D))]
    public sealed class FootstepSurface : MonoBehaviour
    {
        [Serializable]
        private struct Region
        {
            public RectInt cells;
            public FloorMaterial material;
        }

        [SerializeField] private FloorMaterial material;
        [Tooltip("Optional overrides in local Tilemap cells. The first matching region wins.")]
        [SerializeField] private Region[] regions = Array.Empty<Region>();
        private Tilemap map;

        private void Awake() => map = GetComponent<Tilemap>();

        public FloorMaterial At(Vector2 point, Vector2 normal)
        {
            if (!map) return material;

            // Sample just inside the supporting tile, not the empty cell above its top edge.
            Vector2Int cell = (Vector2Int)map.WorldToCell(point - normal * 0.02f);
            foreach (var region in regions)
                if (region.cells.Contains(cell)) return region.material;
            return material;
        }
    }
}
