using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.UI;

public class LevelPainter2DUI : EditorWindow
{
    private GameObject prefab;
    private RectTransform parentRect;
    private float cellSize = 100f;
    private float objSize = 1f; // Scale çarpanı olarak kalması için 1f yaptım
    private int currentLayer = 0;
    private int maxLayers = 5;
    private float layerGap = 0.1f;
    private bool paintMode = false;

    private Vector2 gridOffset = Vector2.zero;
    private int gridCols = 10;
    private int gridRows = 10;

    private Vector3 pos1, pos2;

    [MenuItem("Tools/Level Painter UI %U")]
    public static void OpenWindow() => GetWindow<LevelPainter2DUI>("Level Painter UI");

    private void OnEnable() => SceneView.duringSceneGui += OnSceneGUI;
    private void OnDisable() => SceneView.duringSceneGui -= OnSceneGUI;

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Temel Ayarlar", EditorStyles.boldLabel);
        prefab = (GameObject)EditorGUILayout.ObjectField("UI Prefab (Image)", prefab, typeof(GameObject), false);
        parentRect = (RectTransform)EditorGUILayout.ObjectField("Parent (Canvas/Panel)", parentRect, typeof(RectTransform), true);

        if (parentRect != null)
        {
            GUI.contentColor = Color.green;
            EditorGUILayout.LabelField($"➔ Parent Altındaki Toplam Nesne: {parentRect.childCount}", EditorStyles.boldLabel);
            GUI.contentColor = Color.white;
        }
        else
        {
            EditorGUILayout.LabelField("➔ Parent Altındaki Toplam Nesne: 0 (Parent Seçilmedi)", EditorStyles.miniLabel);
        }

        cellSize = EditorGUILayout.FloatField("Hücre Boyutu (Piksel/Unit)", cellSize);
        objSize = EditorGUILayout.FloatField("Nesne Boyutu (Scale Çarpanı)", objSize);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Grid Ayarları", EditorStyles.boldLabel);
        gridCols = EditorGUILayout.IntField("Sütun Sayısı", gridCols);
        gridRows = EditorGUILayout.IntField("Satır Sayısı", gridRows);
        gridOffset = EditorGUILayout.Vector2Field("Grid Başlangıç Noktası", gridOffset);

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
            {
                currentLayer = i;
                UpdateLayerAlpha(); // Sadece butona basıldığında tetiklenir (Performans için)
            }
        }
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField($"Katman {currentLayer}  |  Z: {currentLayer * layerGap}", EditorStyles.miniLabel);
        EditorGUILayout.Space();

        GUI.backgroundColor = paintMode ? Color.green : Color.white;
        if (GUILayout.Button(paintMode ? "■ Çizim Modu AÇIK" : "▶ Çizim Modunu Aç", GUILayout.Height(40)))
            paintMode = !paintMode;
        GUI.backgroundColor = Color.white;

        EditorGUILayout.HelpBox("Sol tık: nesne koy\nSağ tık: nesne sil\nShift + Sol Tık: Çizgi Başlangıcı (Pos1)\nCtrl + Sol Tık: Çizgi Bitişi ve Çiz (Pos2)\nShift + Sürükle: Toplu fırça ile koy\nCtrl + Scroll: katman değiştir", MessageType.Info);
        EditorGUILayout.Space();

        GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
        if (GUILayout.Button($"Katman {currentLayer}'i Temizle"))
            ClearLayer(currentLayer);
        GUI.backgroundColor = Color.white;

        GUI.backgroundColor = new Color(0.4f, 0.8f, 1f);
        if (GUILayout.Button("Tüm Nesnelerin Alphasını Düzenle (255)", GUILayout.Height(25)))
        {
            ResetAllAlphas();
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.Space(5);

        // Koyu kırmızı renkli tamamen silme butonu
        GUI.backgroundColor = new Color(0.8f, 0.1f, 0.1f);
        if (GUILayout.Button("TÜM Nesneleri Sil (Sahneyi Sıfırla)", GUILayout.Height(30)))
        {
            ClearAllObjects();
        }
        GUI.backgroundColor = Color.white;
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        DrawGrid();

        if (!paintMode || prefab == null || parentRect == null) return;

        int controlId = GUIUtility.GetControlID(FocusType.Passive);
        if (Event.current.type == EventType.Layout)
            HandleUtility.AddDefaultControl(controlId);

        float targetZ = currentLayer * layerGap;
        Vector3 worldPos = GetWorldPositionOnPlane(targetZ);
        Vector3 snappedPos = SnapToGrid(worldPos);

        DrawPreview(snappedPos, targetZ);

        // Çizgi modunda başlangıç noktası seçildiyse görsel bir hat çizerek kolaylık sağlayalım
        if (pos1 != Vector3.zero)
        {
            Handles.color = Color.yellow;
            Handles.DrawLine(pos1, snappedPos);
        }

        Handles.Label(new Vector3(snappedPos.x, snappedPos.y + (cellSize * 0.6f), targetZ), $"K:{currentLayer}", EditorStyles.miniLabel);

        HandleInput(snappedPos, targetZ);
        HandleScroll();

        sceneView.Repaint();
    }

    private Vector3 GetWorldPositionOnPlane(float zDepth)
    {
        Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
        Plane plane = new Plane(Vector3.forward, new Vector3(0, 0, zDepth));

        if (plane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }
        return ray.origin;
    }

    private Vector3 SnapToGrid(Vector3 pos)
    {
        float x = Mathf.Round((pos.x - gridOffset.x) / cellSize) * cellSize + gridOffset.x;
        float y = Mathf.Round((pos.y - gridOffset.y) / cellSize) * cellSize + gridOffset.y;
        return new Vector3(x, y, pos.z);
    }

    private void DrawGrid()
    {
        Handles.color = new Color(1, 1, 1, 0.1f);
        float totalW = gridCols * cellSize;
        float totalH = gridRows * cellSize;

        for (int c = 0; c <= gridCols; c++)
        {
            float x = gridOffset.x + c * cellSize;
            Handles.DrawLine(new Vector3(x, gridOffset.y, 0), new Vector3(x, gridOffset.y + totalH, 0));
        }

        for (int r = 0; r <= gridRows; r++)
        {
            float y = gridOffset.y + r * cellSize;
            Handles.DrawLine(new Vector3(gridOffset.x, y, 0), new Vector3(gridOffset.x + totalW, y, 0));
        }

        Handles.color = new Color(0.5f, 1f, 0.5f, 0.4f);
        Handles.DrawWireDisc(new Vector3(gridOffset.x + totalW / 2f, gridOffset.y + totalH / 2f, 0), Vector3.forward, cellSize * 0.1f);
    }

    private void DrawPreview(Vector3 pos, float targetZ)
    {
        bool inGrid = pos.x >= gridOffset.x - cellSize * 0.1f && pos.x <= gridOffset.x + gridCols * cellSize + cellSize * 0.1f &&
                      pos.y >= gridOffset.y - cellSize * 0.1f && pos.y <= gridOffset.y + gridRows * cellSize + cellSize * 0.1f;

        Handles.color = inGrid ? new Color(0, 1, 0, 0.35f) : new Color(1, 0, 0, 0.35f);
        Handles.DrawWireCube(new Vector3(pos.x, pos.y, targetZ), new Vector3(cellSize, cellSize, 0));
    }

    private void HandleInput(Vector3 pos, float targetZ)
    {
        Event e = Event.current;

        // Giriş mantıklarındaki çakışmaları engellemek için temiz ayırım yapıyoruz
        bool isLineStart = e.type == EventType.MouseDown && e.shift && e.button == 0;
        bool isLineEnd = e.type == EventType.MouseDown && e.control && e.button == 0;
        bool isPlace = ((e.type == EventType.MouseDown && !e.shift && !e.control) || (e.type == EventType.MouseDrag && e.shift)) && e.button == 0;
        bool isDelete = (e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 1;

        if (isLineStart) { HandleShiftClick(pos, targetZ); e.Use(); }
        else if (isLineEnd) { SetLine(pos, targetZ); e.Use(); }
        else if (isPlace) { PlaceObject(pos, targetZ); e.Use(); }
        else if (isDelete) { DeleteObjectAt(pos, targetZ); e.Use(); }
    }

    private void HandleScroll()
    {
        Event e = Event.current;
        if (e.type == EventType.ScrollWheel && e.control)
        {
            currentLayer = Mathf.Clamp(currentLayer + (e.delta.y > 0 ? -1 : 1), 0, maxLayers - 1);
            e.Use();
            UpdateLayerAlpha();
        }
    }

    private void SetLine(Vector3 pos, float targetZ)
    {
        pos2 = pos;
        float minX = Mathf.Min(pos1.x, pos2.x);
        float maxX = Mathf.Max(pos1.x, pos2.x);
        float minY = Mathf.Min(pos1.y, pos2.y);
        float maxY = Mathf.Max(pos1.y, pos2.y);

        int maxIterations = 1000;
        int count = 0;

        for (float y = minY; y <= maxY + cellSize * 0.1f; y += cellSize)
        {
            for (float x = minX; x <= maxX + cellSize * 0.1f; x += cellSize)
            {
                if (count++ > maxIterations)
                {
                    Debug.LogError("SetLine sonsuz döngüye girdi, durduruluyor.");
                    break;
                }

                Vector3 point = SnapToGrid(new Vector3(x, y, targetZ));
                PlaceObject(point, targetZ);
            }
        }

        pos1 = Vector3.zero; // Çizgi bittiği için sıfırlayalım
        Debug.Log($"SetLine tamamlandı, toplam {count} nokta kontrol edildi.");
    }

    private void HandleShiftClick(Vector3 pos, float targetz)
    {
        pos1 = pos;
        Debug.Log("Çizgi başlangıç noktası (Pos1) seçildi: " + pos1);
    }

    private void PlaceObject(Vector3 pos, float targetZ)
    {
        if (parentRect == null || prefab == null) return;

        // Süslü parantez (Syntax) hatası düzeltildi
        foreach (RectTransform child in parentRect)
        {
            if (Mathf.Abs(child.position.x - pos.x) < cellSize * 0.1f &&
                Mathf.Abs(child.position.y - pos.y) < cellSize * 0.1f &&
                Mathf.Abs(child.localPosition.z - targetZ) < layerGap * 0.1f)
            {
                return; // Çakışma varsa yerleştirmeden çık
            }
        }

        Undo.SetCurrentGroupName("Place UI Object");
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        Undo.RegisterCreatedObjectUndo(obj, "Place UI Object");

        // ObjeScript için güvenli null kontrolü eklendi
        var objeScript = obj.GetComponent<ObjeScript>();
        if (objeScript != null)
        {
            objeScript.seviye = currentLayer;
        }

        RectTransform rt = obj.GetComponent<RectTransform>();
        if (rt == null)
        {
            Debug.LogWarning("Seçilen prefab bir UI nesnesi değil!");
            Undo.DestroyObjectImmediate(obj);
            return;
        }

        rt.SetParent(parentRect, false);
        rt.position = new Vector3(pos.x, pos.y, rt.position.z);

        Vector3 localP = rt.localPosition;
        localP.z = targetZ;
        rt.localPosition = localP;

        rt.localScale = Vector3.one * objSize;
        obj.name = $"{prefab.name}_K{currentLayer}_{Mathf.RoundToInt(pos.x)}_{Mathf.RoundToInt(pos.y)}";

        UpdateLayerAlpha(); // Yeni nesne eklendiğinde alphaları senkronize et
        Repaint();
    }

    private void DeleteObjectAt(Vector3 pos, float targetZ)
    {
        if (parentRect == null) return;

        foreach (RectTransform child in parentRect)
        {
            if (Mathf.Abs(child.position.x - pos.x) < cellSize * 0.1f &&
                Mathf.Abs(child.position.y - pos.y) < cellSize * 0.1f &&
                Mathf.Abs(child.localPosition.z - targetZ) < layerGap * 0.1f)
            {
                Undo.DestroyObjectImmediate(child.gameObject);
                Repaint();
                return;
            }
        }
    }

    private void ClearLayer(int layer)
    {
        if (parentRect == null) return;

        float targetZ = layer * layerGap;
        var toDelete = new List<GameObject>();

        foreach (RectTransform child in parentRect)
        {
            if (Mathf.Abs(child.localPosition.z - targetZ) < layerGap * 0.1f)
                toDelete.Add(child.gameObject);
        }

        Undo.SetCurrentGroupName($"Katman {layer} Temizle");
        foreach (var obj in toDelete)
            Undo.DestroyObjectImmediate(obj);

        Repaint();
    }

    private void UpdateLayerAlpha()
    {
        if (parentRect == null) return;

        foreach (Transform child in parentRect)
        {
            int childLayer = Mathf.RoundToInt(child.localPosition.z / layerGap);
            bool isActive = childLayer == currentLayer;

            Image img = child.GetComponent<Image>();
            if (img != null)
            {
                Color c = img.color;
                c.a = isActive ? 1f : 0.3f;
                img.color = c;
            }

            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color c = sr.color;
                c.a = isActive ? 1f : 0.3f;
                sr.color = c;
            }
        }
    }

    private void ResetAllAlphas()
    {
        if (parentRect == null) return;

        Undo.SetCurrentGroupName("Tüm Alphaları Sıfırla");

        int updatedCount = 0;
        foreach (RectTransform child in parentRect)
        {
            Image img = child.GetComponent<Image>();
            if (img != null)
            {
                Undo.RecordObject(img, "Alpha Düzenle");
                Color c = img.color;
                c.a = 1.0f;
                img.color = c;
                EditorUtility.SetDirty(img);
                updatedCount++;
            }
        }
        Debug.Log($"Parent altındaki {updatedCount} adet nesnenin alphası 255 yapıldı.");
    }

    private void ClearAllObjects()
    {
        if (parentRect == null)
        {
            Debug.LogWarning("Temizleme işlemi için önce bir Parent nesnesi seçmelisiniz.");
            return;
        }

        // Yanlışlıkla basılmasını önlemek için onay penceresi açar
        if (!EditorUtility.DisplayDialog("Tüm Bölümü Sil", "Parent altındaki TÜM nesneler silinecek. Bu işlem geri alınabilir (Ctrl+Z). Emin misiniz?", "Evet, Hepsini Sil", "Hayır, İptal Et"))
        {
            return; // Hayır denirse işlemi iptal et
        }

        Undo.SetCurrentGroupName("Tüm Sahneyi Temizle");

        var toDelete = new List<GameObject>();

        // Parent altındaki tüm child nesneleri listeye topla
        foreach (RectTransform child in parentRect)
        {
            toDelete.Add(child.gameObject);
        }

        // Hepsini güvenli bir şekilde sil
        foreach (var obj in toDelete)
        {
            Undo.DestroyObjectImmediate(obj);
        }

        Repaint(); // Editör arayüzündeki sayacı güncelle
        Debug.Log($"Temizleme Tamamlandı: Toplam {toDelete.Count} nesne silindi.");
    }
}