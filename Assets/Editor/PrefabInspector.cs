
using UnityEngine;
using UnityEditor;

public class PrefabInspector
{
    [MenuItem("Tools/Prefab/Print Components")]
    static void PrintComponents()
    {
        GameObject prefab = Selection.activeObject as GameObject;

        if (prefab == null)
        {
            Debug.LogError("Сначала выбери Prefab в окне Project!");
            return;
        }

        var transforms = prefab.GetComponentsInChildren<Transform>(true);

        foreach (var t in transforms)
        {
            string indent = new string(' ', PrefabExtensions.GetDepth(t) * 2);
            Debug.Log(indent + t.name, t.gameObject);

            foreach (var c in t.GetComponents<Component>())
            {
                Debug.Log(indent + "  - " +
                    (c == null ? "Missing Script" : c.GetType().Name));
            }
        }
    }
}

public static class PrefabExtensions
{
    public static int GetDepth(Transform t)
    {
        int depth = 0;

        while (t.parent != null)
        {
            depth++;
            t = t.parent;
        }

        return depth;
    }
}
