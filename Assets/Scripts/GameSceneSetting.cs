using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GameSceneSetting")]
public class GameSceneSetting : ScriptableObject
{
    static GameSceneSetting GameData;

    public static GameSceneSetting data
    {
        get
        {
            if (GameData == null)
            {
                GameData = Resources.Load<GameSceneSetting>("GameSceneSetting");
            }
            return GameData;
        }
    }
    public GamePlayerData[] gamePlayerData;
    public TeksCardsData[] teksCardData;
}

[System.Serializable]
public class GamePlayerData
{
    public string name;
    public int health;
    public int currentTotalCards;
    public List<GameObject> currentCards;
    public List<GameObject> totalCards;
}

[System.Serializable]
public class TeksCardsData
{
    public string cardHolderName;
    public string cardRarity;
    public string teksAbility;
    public int attackCount;
    public int blockCount;
    public int healCount;
}