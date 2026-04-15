using UnityEngine;

[CreateAssetMenu(fileName = "EnemyClass", menuName = "Scriptable Objects/Enemy")]
public class EnemyClass : ScriptableObject
{
    public GameObject enemy;
    public EnemyType enemyType;
    public string id;
    public int health;
    public float speed;
    public int attack;
    public int reward;
}

public enum EnemyType
{
    Ground,
    Flying,
    Walking,
    Boss
}
