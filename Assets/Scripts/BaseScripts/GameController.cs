using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.U2D;

public class GameController : MonoBehaviour
{
    public SpawnerController spawner;
    public LevelLoader biomeLoader;
    public SpriteShapeController floor;
    Dictionary<Vector2Int, SpriteShapeController> floorTiles;

    EnemyData[] enemies;
    WavesJsonList waves;
    WavesJson currentWave;

    int id, waveNum, countDefeatedEnemies, numberForNextWave;
    string level;

    Vector2Int playerChunck;
    [SerializeField] GameObject Player, DefeatScreen;

    void Start()
    {
        level = StaticLevelInfo.name;
        id = StaticLevelInfo.id;
        
                //Loading current level's data
        string path = Path.Combine(Application.streamingAssetsPath, "Waves" + id.ToString() + ".json");
        if (File.Exists(path))
            waves = JsonUtility.FromJson<WavesJsonList>(File.ReadAllText(path));
        else
            Debug.Log("Waves.json file doesn't exist");

        waveNum = -1;
        countDefeatedEnemies = 0;
        
        enemies = biomeLoader.GetEnemies(level);

        floor.spriteShape = (SpriteShape)Resources.Load(level + "SpriteShape");
        floorTiles = new Dictionary<Vector2Int, SpriteShapeController>();

        Player = GameObject.FindWithTag("Player");
        playerChunck = new Vector2Int(0, 0);
        Player.GetComponent<PlayerClass>().OnPlayerDead += PlayerDefeated;

        UpdateFloor(playerChunck);

        StartNextWave();
    }

    public void EnemyDefeated(GameObject enemy = null, bool destroyedByPlayer = true)
    {
        if (enemy is not null)
        {
            spawner.DeleteEnemy(enemy);
            if (destroyedByPlayer && ++countDefeatedEnemies == numberForNextWave)
                StartNextWave();
        }
    }

    public void PlayerDefeated()
    {
        Time.timeScale = 0f;
        DefeatScreen.SetActive(true);
    }

    public void StartNextWave()
    {
        currentWave = waves.GetWave(++waveNum);
        numberForNextWave = countDefeatedEnemies + currentWave.enemiesNumber;

        int n = 0;
        EnemyData[] newEnemyList = new EnemyData[currentWave.enemies.Length];

        foreach (string name in currentWave.enemies)
            foreach (EnemyData data in enemies)
                if (data.name == name)
                {
                    newEnemyList[n++] = data;
                    if (name.Substring(0, 4) == "Boss")
                        spawner.SpawnBoss(data);
                    break;
                }
        
        spawner.ChangeEnemyList(newEnemyList, currentWave.enemiesSpawnTime, currentWave.maxEnemiesAmount);

        PlayerStatsController.SavePlayerStats(Player.GetComponent<PlayerClass>());
    }

    void FixedUpdate()
    {
        Vector2Int newChunck = new Vector2Int(Mathf.RoundToInt(Player.transform.position.x / 100), Mathf.RoundToInt(Player.transform.position.y / 100));
        if (newChunck != playerChunck)
        {
            UpdateFloor(newChunck);
            playerChunck = newChunck;
        }
    }

    void UpdateFloor(Vector2Int newChunck)
    {
        foreach (var tile in floorTiles)
        {
            Destroy(tile.Value.gameObject);
        }
        floorTiles.Clear();
        for (int x = newChunck.x - 1; x <= newChunck.x + 1; x++)
            for (int y = newChunck.y - 1; y <= newChunck.y + 1; y++)
                floorTiles.Add(new Vector2Int(x, y), Instantiate(floor, new Vector2(x*100, y*100), transform.rotation));
    }
}
