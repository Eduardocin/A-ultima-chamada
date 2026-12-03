using System;
using System.Collections.Generic;
using UltimaChamada.Investigation;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace UltimaChamada.World
{
    // Only runtime references are serialized; authoring resolves paths/pairs in the Editor.
    [DefaultExecutionOrder(-200), DisallowMultipleComponent]
    public sealed class PlazaNarrativePresentation : MonoBehaviour
    {
        [Serializable] public struct SpriteBinding
        {
            public SpriteRenderer renderer;
            public Sprite before;
            public Sprite after;
        }
        [Serializable] public struct TilePair
        {
            public TileBase before;
            public TileBase after;
        }
        [Serializable] public struct TintPair
        {
            public Color before;
            public Color after;
        }

        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private SpriteBinding[] sprites = Array.Empty<SpriteBinding>();
        [SerializeField] private Tilemap[] tilemaps = Array.Empty<Tilemap>();
        [SerializeField] private TilePair[] tiles = Array.Empty<TilePair>();
        [SerializeField] private TintPair[] tints = Array.Empty<TintPair>();
        [SerializeField] private VillageDecorPresentation[] decor = Array.Empty<VillageDecorPresentation>();
        [SerializeField] private FountainWaterEffect[] water = Array.Empty<FountainWaterEffect>();
        private readonly Dictionary<TileBase, TilePair> tilePairs = new Dictionary<TileBase, TilePair>();
        private bool hasPresentation;
        private bool presentedAfter;

        private void OnEnable()
        {
            hasPresentation = false;
            tilePairs.Clear();
            foreach (var pair in tiles)
            {
                if (!pair.before || !pair.after) continue;
                tilePairs[pair.before] = pair;
                tilePairs[pair.after] = pair;
            }
            if (state) state.PresentationChanged += OnMemoryRecovered;
            RefreshPresentation();
        }

        private void OnDisable()
        {
            if (state) state.PresentationChanged -= OnMemoryRecovered;
            hasPresentation = false;
        }

        private void OnMemoryRecovered(MemoryData recovered)
        {
            if (recovered == memory) RefreshPresentation();
        }

        public void RefreshPresentation()
        {
            if (!state || !memory) return;
            bool after = state.IsPresented(memory);
            if (hasPresentation && presentedAfter == after) return;
            foreach (var binding in sprites)
            {
                if (!binding.renderer || !binding.before || !binding.after) continue;
                if (binding.renderer.sprite == binding.before || binding.renderer.sprite == binding.after)
                    binding.renderer.sprite = after ? binding.after : binding.before;
            }
            foreach (var map in tilemaps)
            {
                if (!map) continue;
                foreach (var cell in map.cellBounds.allPositionsWithin)
                {
                    var current = map.GetTile(cell);
                    if (!current || !tilePairs.TryGetValue(current, out var pair)) continue;
                    var target = after ? pair.after : pair.before;
                    if (target == current) continue;
                    var color = map.GetColor(cell);
                    var matrix = map.GetTransformMatrix(cell);
                    var flags = map.GetTileFlags(cell);
                    map.SetTile(cell, target);
                    map.SetTileFlags(cell, TileFlags.None);
                    map.SetColor(cell, ConvertTint(color, after));
                    map.SetTransformMatrix(cell, matrix);
                    map.SetTileFlags(cell, flags);
                }
            }
            foreach (var controller in decor) if (controller) controller.RefreshPresentation();
            foreach (var effect in water) if (effect) effect.RefreshPresentation();
            presentedAfter = after;
            hasPresentation = true;
        }

        private Color ConvertTint(Color color, bool after)
        {
            foreach (var pair in tints)
            {
                if (Near(color, after ? pair.before : pair.after)) return after ? pair.after : pair.before;
            }
            return color;
        }

        private static bool Near(Color a, Color b)
        {
            const float tolerance = .004f;
            return Mathf.Abs(a.r - b.r) < tolerance && Mathf.Abs(a.g - b.g) < tolerance
                && Mathf.Abs(a.b - b.b) < tolerance && Mathf.Abs(a.a - b.a) < tolerance;
        }
    }
}
