using UnityEngine;

[CreateAssetMenu(fileName = "NewRound", menuName = "Rounds")]
public class RoundData : ScriptableObject
{
    public int totalEnemies;

    public int patrolEnemies;
    public int chaserEnemies;
    public int teleporterEnemies;

    public float spawnRate = 1f;

    public void Awake()
    {
        totalEnemies = patrolEnemies + chaserEnemies + teleporterEnemies;
    }
}
