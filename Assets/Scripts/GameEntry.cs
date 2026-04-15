using UnityEngine;

public class GameEntry : MonoBehaviour
{
    void Start()
    {
        GameManager.StartGame();
    }

    // This method will be called from Flutter
    public void GetPlayerDataFromFlutter(string jsonData)
    {
        PlayerData playerData = JsonUtility.FromJson<PlayerData>(jsonData);
        GameManager.PlayerId = playerData.playerId;
        GameManager.PlayerNickname = playerData.nickname;
        GameManager.PlayerTimeSpendHighscore = ConvertTimeToSeconds(playerData.timeScore);
        GameManager.PlayerMoneyUsedHighscore = playerData.moneyScore != null ? int.Parse(playerData.moneyScore) : 0;
    }

    public static int ConvertTimeToSeconds(string timeString)
    {
        // Expecting format "MM:SS"
        if (string.IsNullOrWhiteSpace(timeString))
            return 0;

        string[] parts = timeString.Split(':');

        if (parts.Length != 2)
            return 0; // invalid format

        if (int.TryParse(parts[0], out int minutes) &&
            int.TryParse(parts[1], out int seconds))
        {
            return (minutes * 60) + seconds;
        }

        return 0; // fallback if parsing failed
    }
}

[System.Serializable]
public class PlayerData
{
    public string playerId;
    public string nickname;
    public string timeScore;
    public string moneyScore;
}
