using UnityEngine;
using System.Collections.Generic;
public class SeedsManager : MonoBehaviour
{
    public static SeedsManager Instance;

    [Header("Seed type list")]
    public GameObject[] seedPrefabs; // Kéo 3 loại hạt giống vào đây

    [Header("Spawn config")]
    public float minSpawnDelay = 5f; // Thời gian chờ tối thiểu
    public float maxSpawnDelay = 15f; // Thời gian chờ tối đa
    public int maxSeedsOnMap = 10;    // Giới hạn số hạt trên map để tránh lag
    private List<TreeSpawning> allTrees = new List<TreeSpawning>(); // mảng chứa tất cả cây tìm thấy qua TreeSpawn
    private int currentSeedsCount = 0;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giữ Manager tồn tại khi chuyển Scene
        }
        else { Destroy(gameObject); }
    }

    private void Start()
    {
        // Tự động tìm tất cả các cây đã gắn script TreeSpawning
        TreeSpawning[] foundTrees = Object.FindObjectsByType<TreeSpawning>(FindObjectsSortMode.None);
        allTrees.AddRange(foundTrees);

        Debug.Log($"[Manager] Đã kết nối với {allTrees.Count} cây.");

        // Bắt đầu chu kỳ spawn đầu tiên
        ScheduleNextSpawn();
    }

    void ScheduleNextSpawn()
    {
        float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
        Invoke("ExecuteSpawn", delay);
    }

    void ExecuteSpawn()
    {
        if (allTrees.Count > 0 && currentSeedsCount < maxSeedsOnMap)
        {
            // 1. Chọn 1 cây ngẫu nhiên
            int randomTreeIndex = Random.Range(0, allTrees.Count);

            // 2. Chọn 1 loại hạt ngẫu nhiên
            int randomSeedIndex = Random.Range(0, seedPrefabs.Length);

            // 3. Ra lệnh cho cây đó spawn hạt
            allTrees[randomTreeIndex].SpawnSeed(seedPrefabs[randomSeedIndex]);
            currentSeedsCount++;
        }

        // Tiếp tục hẹn giờ cho lần sau
        ScheduleNextSpawn();
    }

    // Hàm này để các hạt giống gọi khi bị Player nhặt mất
    public void OnSeedPickedUp()
    {
        currentSeedsCount--;
    }
}