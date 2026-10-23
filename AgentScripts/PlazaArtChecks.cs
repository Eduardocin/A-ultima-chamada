using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Independent acceptance checks for the saved authoring result, not runtime gameplay.
public static class PlazaArtChecks
{
    public static string CheckTreePair()
    {
        var before = GameObject.Find("Plaza/Environment/BeforeObjects/CherryTreeBefore");
        var after = GameObject.Find("Plaza/Environment/AfterObjects/CherryTreeAfter");
        if (!before || !after) throw new InvalidOperationException("Missing treated tree pair");
        var a = before.GetComponent<SpriteRenderer>();
        var b = after.GetComponent<SpriteRenderer>();
        if (!a || !b || !a.sprite || !b.sprite) throw new InvalidOperationException("Missing tree sprites");
        if (before.transform.localScale != Vector3.one || after.transform.localScale != Vector3.one)
            throw new InvalidOperationException("Trees must retain uniform authoring scale");
        if (before.transform.localPosition != after.transform.localPosition ||
            Mathf.Abs(a.bounds.min.y - b.bounds.min.y) > 0.01f || Mathf.Abs(a.bounds.size.y - b.bounds.size.y) > 0.01f)
            throw new InvalidOperationException("Tree footprint or scale differs between states");
        if (before.GetComponentsInChildren<Collider2D>().Length != 0 || after.GetComponentsInChildren<Collider2D>().Length != 0)
            throw new InvalidOperationException("Static art extension must not introduce gameplay collision");
        return "PASS: paired treated trees, aligned bases, consistent scale, no added gameplay colliders";
    }

    public static string CheckPresentation()
    {
        var all = SceneManager.GetActiveScene().GetRootGameObjects()
            .SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToArray();
        var markers = all.Where(t => t.name == "ScaleReference_1m").ToArray();
        if (markers.Length != 2) throw new InvalidOperationException("Expected two character references");
        foreach (var marker in markers)
        {
            var parts = marker.GetComponentsInChildren<MeshRenderer>();
            if (parts.Length < 4) throw new InvalidOperationException("Reference must depict head, torso and separate legs, not a ruler");
            var bounds = parts[0].bounds;
            foreach (var part in parts) bounds.Encapsulate(part.bounds);
            if (Mathf.Abs(bounds.size.y - 1f) > 0.001f) throw new InvalidOperationException("Character reference is not one unit high");
            if (marker.GetComponentsInChildren<Collider>().Length != 0) throw new InvalidOperationException("Visual reference must have no physics");
        }
        var camera = Camera.main;
        foreach (var sr in all.Select(t => t.GetComponent<SpriteRenderer>()).Where(s => s != null))
        {
            var min = camera.WorldToViewportPoint(sr.bounds.min);
            var max = camera.WorldToViewportPoint(sr.bounds.max);
            if (min.x < 0.01f || max.x > 0.99f || min.y < 0.01f || max.y > 0.99f)
                throw new InvalidOperationException("Sprite clipped at current Game View aspect: " + sr.name);
        }
        return "PASS: two one-unit character silhouettes, no reference colliders; all sprite bounds inside camera viewport";
    }
}
