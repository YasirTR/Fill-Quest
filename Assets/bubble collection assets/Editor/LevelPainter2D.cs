using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class LevelPainter2D : EditorWindow
{
    private GameObject prefab;
    private RectTransform parent;
    private float cellSize = 100f; // UI'da 1 birim = 100 piksel
    private float objSize = 1f;
    private int currentLayer = 0;
    private int maxLayers = 5;
    private float layerGap = 1f;
    private bool paintMode = false;

    [MenuItem("Tools/Level Painter 2D %l")]
    public static void OpenWindow() => GetWindow<LevelPainter2D>("Level Painter 2D");

    private void OnEnable() => SceneView.duringSceneGui += OnSceneGUI;
    private void OnDisable() => SceneView.duringSceneGui -= OnSceneGUI;

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Temel Ayarlar", EditorStyles.boldLabel);

        prefab = (GameObject)EditorGUILayout.ObjectField("Prefab", prefab, typeof(GameObject), false);

        // Parent artık RectTransform
        parent = (RectTransform)EditorGUILayout.ObjectField("Parent (RectTransform)",
            parent, typeof(RectTransform), true);

        cellSize = EditorGUILayout.FloatField("Hücre Boyutu (px)", cellSize);
        objSize = EditorGUILayout.FloatField("Nesne Boyutu", objSize);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Katman Ayarları", EditorStyles.boldLabel);
        maxLayers = EditorGUILayout.IntField("Max Katman", maxLayers);
        layerGap = EditorGUILayout.FloatField("Katman Z Aralığı", layerGap);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Aktif Katman:", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < maxLayers; i++)
        {
            GUI.backgroundColor = i == currentLayer ? Color.green : Color.gray;
            if (GUILayout.Button($"{i}", GUILayout.Width(32), GUILayout.Height(32)))
                currentLayer = i;
        }
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.LabelField(
            $"Katman {currentLayer}  |  Z: {currentLayer * layerGap}",
            EditorStyles.miniLabel);

        EditorGUILayout.Space();
        GUI.backgroundColor = paintMode ? Color.green : Color.white;
        if (GUILayout.Button(
            paintMode ? "■ Çizim Modu AÇIK" : "▶ Çizim Modunu Aç",
            GUILayout.Height(40)))
            paintMode = !paintMode;
        GUI.backgroundColor = Color.white;

        EditorGUILayout.HelpBox(
            "Sol tık: nesne koy\nSağ tık: nesne sil\n" +
            "Shift + sürükle: toplu koy\nCtrl + Scroll: katman değiştir",
            MessageType.Info);

        EditorGUILayout.Space();
        GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
        if (GUILayout.Button($"Katman {currentLayer}'i Temizle"))
            ClearLayer(currentLayer);
        GUI.backgroundColor = Color.white;
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (!paintMode || prefab == null || parent == null) return;

        int controlId = GUIUtility.GetControlID(FocusType.Passive);
        if (Event.current.type == EventType.Layout)
            HandleUtility.AddDefaultControl(controlId);

        // Dünya pozisyonunu UI pozisyonuna çevir
        Vector2 worldPos = GetWorldPosition();
        Vector2 localPos = WorldToLocal(worldPos);
        Vector2 snapped = SnapToGrid(localPos);
        Vector2 snappedWorld = LocalToWorld(snapped);

        // Önizleme kutusunu dünya koordinatında çiz
        float worldCellSize = cellSize / parent.lossyScale.x;
        Handles.color = new Color(0, 1, 0, 0.4f);
        Handles.DrawWireCube(
            new Vector3(snappedWorld.x, snappedWorld.y, 0),
            new Vector3(worldCellSize, worldCellSize, 0));

        HandleInput(snapped);
        HandleScroll(sceneView);
        sceneView.Repaint();
    }

    private Vector2 GetWorldPosition()
    {
        Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
        return new Vector2(ray.origin.x, ray.origin.y);
    }

    // Dünya koordinatını parent'ın local UI koordinatına çevir
    private Vector2 WorldToLocal(Vector2 worldPos)
    {
        Vector3 local = parent.InverseTransformPoint(new Vector3(worldPos.x, worldPos.y, 0));
        return new Vector2(local.x, local.y);
    }

    // Local UI koordinatını dünya koordinatına çevir (önizleme için)
    private Vector2 LocalToWorld(Vector2 localPos)
    {
        Vector3 world = parent.TransformPoint(new Vector3(localPos.x, localPos.y, 0));
        return new Vector2(world.x, world.y);
    }

    private Vector2 SnapToGrid(Vector2 localPos)
    {
        return new Vector2(
            Mathf.Round(localPos.x / cellSize) * cellSize,
            Mathf.Round(localPos.y / cellSize) * cellSize);
    }

    private void HandleInput(Vector2 snappedLocal)
    {
        Event e = Event.current;

        bool isPlace = (e.type == EventType.MouseDown ||
                        (e.type == EventType.MouseDrag && e.shift)) && e.button == 0;
        bool isDelete = e.type == EventType.MouseDown && e.button == 1;

        if (isPlace) { PlaceObject(snappedLocal); e.Use(); }
        if (isDelete) { DeleteObjectAt(snappedLocal); e.Use(); }
    }

    private void HandleScroll(SceneView sceneView)
    {
        Event e = Event.current;
        if (e.type == EventType.ScrollWheel && e.control)
        {
            currentLayer = Mathf.Clamp(
                currentLayer + (e.delta.y > 0 ? -1 : 1),
                0, maxLayers - 1);
            Repaint();
            e.Use();
        }
    }

    private void PlaceObject(Vector2 anchoredPos)
    {
        if (parent == null) { Debug.LogWarning("Parent seçilmedi!"); return; }

        // Aynı yerde aynı katmanda nesne var mı?
        foreach (Transform child in parent)
        {
            RectTransform rt = child.GetComponent<RectTransform>();
            if (rt == null) continue;

            if (Mathf.Abs(rt.anchoredPosition.x - anchoredPos.x) < cellSize * 0.4f &&
                Mathf.Abs(rt.anchoredPosition.y - anchoredPos.y) < cellSize * 0.4f &&
                Mathf.Abs(child.localPosition.z - currentLayer * layerGap) < layerGap * 0.4f)
                return;
        }

        Undo.SetCurrentGroupName("Place Object");
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Undo.RegisterCreatedObjectUndo(obj, "Place Object");

        RectTransform objRt = obj.GetComponent<RectTransform>();
        if (objRt == null)
        {
            Debug.LogWarning("Prefab'da RectTransform yok!");
            DestroyImmediate(obj);
            return;
        }

        obj.transform.SetParent(parent, false);

        // UI pozisyonunu anchoredPosition ile set et
        objRt.anchoredPosition = anchoredPos;
        objRt.localScale = Vector3.one * objSize;

        // Katman için Z
        Vector3 lp = objRt.localPosition;
        objRt.localPosition = new Vector3(lp.x, lp.y, currentLayer * layerGap);

        obj.name = $"{prefab.name}_K{currentLayer}_{(int)anchoredPos.x}_{(int)anchoredPos.y}";
    }

    private void DeleteObjectAt(Vector2 anchoredPos)
    {
        if (parent == null) return;

        foreach (Transform child in parent)
        {
            RectTransform rt = child.GetComponent<RectTransform>();
            if (rt == null) continue;

            if (Mathf.Abs(rt.anchoredPosition.x - anchoredPos.x) < cellSize * 0.4f &&
                Mathf.Abs(rt.anchoredPosition.y - anchoredPos.y) < cellSize * 0.4f &&
                Mathf.Abs(child.localPosition.z - currentLayer * layerGap) < layerGap * 0.4f)
            {
                Undo.DestroyObjectImmediate(child.gameObject);
                return;
            }
        }
    }

    private void ClearLayer(int layer)
    {
        if (parent == null) return;

        float z = layer * layerGap;
        var toDelete = new List<GameObject>();

        foreach (Transform child in parent)
            if (Mathf.Abs(child.localPosition.z - z) < layerGap * 0.4f)
                toDelete.Add(child.gameObject);

        Undo.SetCurrentGroupName($"Katman {layer} Temizle");
        foreach (var obj in toDelete)
            Undo.DestroyObjectImmediate(obj);
    }
}