using System.Collections.Generic;
using UnityEngine;

public class RoadManager : MonoBehaviour
{
    public GameObject roadTilePrefab;
    public GameObject obstaclePrefab;
    public GameObject starPrefab;

    public Transform playerTransform;
    private float spawnZ = 0f;         // Vị trí trục Z tiếp theo để sinh đường
    private float tileLength = 30f;    // Độ dài của 1 đoạn đường 
    private int numberOfTiles = 4;     // Số đoạn đường tối đa xuất hiện cùng lúc trên màn hình

    // Danh sách lưu các đoạn đường đang chạy để xóa/tái chế khi đi qua
    private List<GameObject> activeTiles = new List<GameObject>();
    private int obstacleCounter = 0;

    void Start()
    {
        // Khởi tạo 4 đoạn đường đầu tiên lúc vào game
        for (int i = 0; i < numberOfTiles; i++)
        {
            // Đoạn đầu tiên trống để người chơi chuẩn bị, các đoạn sau mới rải vật phẩm
            SpawnTile(i == 0 ? false : true);
        }
    }

    void Update()
    {
        // Nếu Player lăn qua đoạn đường cũ, tự động sinh đoạn mới phía trước và xóa đoạn cũ phía sau
        if (playerTransform.position.z - 35f > (spawnZ - numberOfTiles * tileLength))
        {
            SpawnTile(true);  // Sinh đoạn đường mới có vật phẩm
            DeleteOldTile();  // Xóa đoạn đường phía sau lưng
        }
    }

    // Xử lý sinh đường và rải ngẫu nhiên vật phẩm lên 3 làn
    void SpawnTile(bool spawnItems)
    {
        // Tạo đoạn đường mới nối đuôi nhau trên trục
        GameObject tile = Instantiate(roadTilePrefab, Vector3.forward * spawnZ, Quaternion.identity);
        activeTiles.Add(tile);

        // Nếu đoạn đường đó cho phép rải vật phẩm
        if (spawnItems)
        {
            SpawnItemsOnTile(spawnZ);
        }

        spawnZ += tileLength; // Tăng vị trí Z lên để đoạn sau nối tiếp vào
    }

    void SpawnItemsOnTile(float currentTileZ)
    {
        // Mỗi lần sinh đường, tăng biến đếm Obstacle lên 1
        obstacleCounter++;

        // Tạo danh sách 3 làn đường an toàn
        List<float> availableLanes = new List<float> { -2f, 0f, 2f };

        // CHỌN LÀN CHO OBSTACLE 
        int obstacleLaneIndex = Random.Range(0, availableLanes.Count);
        float obstacleX = availableLanes[obstacleLaneIndex];
        availableLanes.RemoveAt(obstacleLaneIndex); // Xóa làn đã chọn để Star không trùng X

        if (obstacleCounter >= 5)
        {
            float exactZ = currentTileZ;

            // Tạo Obstacle tại vị trí exactZ
            Vector3 obstaclePos = new Vector3(obstacleX, 0.6f, exactZ);
            GameObject obs = Instantiate(obstaclePrefab, obstaclePos, Quaternion.identity);
            obs.transform.SetParent(activeTiles[activeTiles.Count - 1].transform);

            // Chọn ngẫu nhiên 1 trong 2 làn còn lại cho Star
            int starLaneIndex = Random.Range(0, availableLanes.Count);
            float starX = availableLanes[starLaneIndex];

            // Tạo Star (Vàng) tại CÙNG vị trí exactZ tuyệt đối
            Vector3 starPos = new Vector3(starX, 0.6f, exactZ);
            GameObject star = Instantiate(starPrefab, starPos, Quaternion.identity);
            star.transform.SetParent(activeTiles[activeTiles.Count - 1].transform);

            // Reset biến đếm chu kỳ về 0
            obstacleCounter = 0;
        }
        else
        {
            // Các khối đỏ lẻ loi thì cho phép lệch Z một chút để người chơi không bị nhàm chán
            float randomZ = currentTileZ + Random.Range(-5f, 5f);

            Vector3 obstaclePos = new Vector3(obstacleX, 0.6f, randomZ);
            GameObject obs = Instantiate(obstaclePrefab, obstaclePos, Quaternion.identity);
            obs.transform.SetParent(activeTiles[activeTiles.Count - 1].transform);
        }
    }
    void DeleteOldTile()
    {
        Destroy(activeTiles[0]); // Hủy đối tượng đoạn đường cũ nhất
        activeTiles.RemoveAt(0); // Xóa khỏi danh sách quản lý
    }
}