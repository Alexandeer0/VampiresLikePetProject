using System.IO;
using UnityEngine;

public static class PlayerStatsController
{
    static string path = Path.Combine(Application.persistentDataPath, "PlayerStats.json");
    
    public static void PlayerStatsCheck()
    {
        if (!File.Exists(path))
        {
            PlayerData data = new PlayerData();
            File.WriteAllText(path, JsonUtility.ToJson(data, true));
        }
    }

    public static PlayerData GetPlayerStats()
    {
        PlayerStatsCheck();
        return JsonUtility.FromJson<PlayerData>(File.ReadAllText(path));
    }

    public static void SavePlayerStats(PlayerClass pc)
    {
        PlayerData data = new PlayerData();

        data.health = pc.health;
        data.maxHealth = pc.maxHealth;
        data.speed = pc.speed;

        data.resist = pc.resist;
        data.damageMelee = pc.damageMelee;
        data.damageRange = pc.damageRange;

        data.exp = pc.exp;
        data.level = pc.level;

        File.WriteAllText(path, JsonUtility.ToJson(data, true));
    }
}
