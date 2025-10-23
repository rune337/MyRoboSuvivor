using UnityEngine;
using UnityEngine.UI; // ImageやRaw Imageを使うため
using System.Collections.Generic;

public class Map : MonoBehaviour
{
    [Header("ミニマップUI要素")]
    public RawImage mapImage;           // ミニマップ背景 (RawImage推奨、RenderTextureを直接表示できる)
    public RectTransform playerMarker;  // プレイヤーマーカー
    public Transform player;            // プレイヤー本体

    [Header("ゲート設定")]
    public string gateTag = "Gate"; // ゲートに付けたタグ
    public GameObject gateMarkerPrefab; // ゲートマーカーのプレハブ

    [Header("ミニマップカメラ設定")]
    public Camera minimapCamera;        // ステップ1で作成したミニマップ用カメラ

    private List<RectTransform> gateMarkers = new List<RectTransform>();
    private List<Transform> gates = new List<Transform>();

    // ワールド座標の範囲（ミニマップカメラの表示範囲と同期させる）
    private Vector2 worldMin;
    private Vector2 worldMax;

    void Start()
    {
        if (minimapCamera == null)
        {
            Debug.LogError("Minimap Camera is not assigned! Mini-map will not function correctly.");
            enabled = false; // スクリプトを無効化
            return;
        }
        if (mapImage == null)
        {
            Debug.LogError("Map Image (RawImage) is not assigned! Mini-map will not function correctly.");
            enabled = false;
            return;
        }

        // シーン上の全ゲートを取得
        GameObject[] gateObjects = GameObject.FindGameObjectsWithTag(gateTag);
        foreach (GameObject gateObj in gateObjects)
        {
            gates.Add(gateObj.transform);

            // ミニマップ用マーカーを生成
            GameObject markerObj = Instantiate(gateMarkerPrefab, mapImage.rectTransform); // RawImageのrectTransformを親にする
            gateMarkers.Add(markerObj.GetComponent<RectTransform>());
        }

        // ミニマップカメラの表示範囲に基づいてworldMin/worldMaxを設定
        UpdateWorldBoundsFromCamera();
    }

    void Update()
    {
        // プレイヤー位置
        if (player != null)
        {
            playerMarker.anchoredPosition = GetMarkerPosition(player.position);
        }

        // 各ゲートマーカー更新
        for (int i = 0; i < gates.Count; i++)
        {
            if (i >= gateMarkers.Count) break;
            if (gates[i] != null)
            {
                gateMarkers[i].anchoredPosition = GetMarkerPosition(gates[i].position);
            }
        }
    }

    // ミニマップカメラのOrthographic Sizeと位置に基づいてワールド範囲を計算
    void UpdateWorldBoundsFromCamera()
    {
        if (minimapCamera == null || !minimapCamera.orthographic) return;

        float orthoSize = minimapCamera.orthographicSize;
        Vector3 camPos = minimapCamera.transform.position;

        // X軸の範囲
        worldMin.x = camPos.x - orthoSize * minimapCamera.aspect; // アスペクト比を考慮
        worldMax.x = camPos.x + orthoSize * minimapCamera.aspect;

        // Z軸の範囲 (ミニマップのY座標に対応)
        worldMin.y = camPos.z - orthoSize;
        worldMax.y = camPos.z + orthoSize;

        // Debug.Logで確認
        Debug.Log($"Minimap Camera Bounds: worldMin: {worldMin}, worldMax: {worldMax}");
    }

    // ワールド座標 → マップ座標に変換
    Vector2 GetMarkerPosition(Vector3 worldPos)
    {
        // 正規化された座標 (0.0f ~ 1.0f)
        float normalizedX = Mathf.InverseLerp(worldMin.x, worldMax.x, worldPos.x);
        float normalizedY = Mathf.InverseLerp(worldMin.y, worldMax.y, worldPos.z); // ワールドのZがミニマップのY

        // mapImageのサイズ (RawImageのRectTransformから取得)
        Vector2 mapSize = mapImage.rectTransform.rect.size;

        // マップ上の座標に変換 (mapImageのピボットが中央(0.5,0.5)である前提)
        float posX = (normalizedX - 0.5f) * mapSize.x;
        float posY = (normalizedY - 0.5f) * mapSize.y;

        // マーカーがマップの枠内に収まるようにクランプ（任意だが安全のため）
        posX = Mathf.Clamp(posX, -mapSize.x / 2, mapSize.x / 2);
        posY = Mathf.Clamp(posY, -mapSize.y / 2, mapSize.y / 2);

        return new Vector2(posX, posY);
    }
}