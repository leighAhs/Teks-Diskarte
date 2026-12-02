using System;
using TMPro;
using UnityEngine;

public class GameData : MonoBehaviour
{
    public static int PlayerHealth = 10;
    public static int EnemyHealth = 10;

    GameObject playerTeks;
    GameObject enemyTeks;

    Teks playerTeksScript;
    Teks enemyTeksScript;

    [SerializeField] TextMeshProUGUI playerLife;
    [SerializeField] TextMeshProUGUI enemyLife;


    [Header("Player Teks Data")]
    [SerializeField] TextMeshProUGUI playerCardRarity;
    [SerializeField] TextMeshProUGUI playerTeksAbility;
    [SerializeField] TextMeshProUGUI playerTeksAbilityCount;


    [Header("Enemy Teks Data")]
    [SerializeField] TextMeshProUGUI enemyCardRarity;
    [SerializeField] TextMeshProUGUI enemyTeksAbility;
    [SerializeField] TextMeshProUGUI enemyTeksAbilityCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerLife.text = PlayerHealth.ToString();
        enemyLife.text = EnemyHealth.ToString();

        for(int i = 0; i < GameSceneSetting.data.teksCardData.Length; i++)
        {
            GameSceneSetting.data.teksCardData[i].cardRarity = null;
            GameSceneSetting.data.teksCardData[i].teksAbility = null;
            GameSceneSetting.data.teksCardData[i].attackCount = 0;
            GameSceneSetting.data.teksCardData[i].blockCount = 0;
            GameSceneSetting.data.teksCardData[i].healCount = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {

        playerLife.text = PlayerHealth.ToString();
        enemyLife.text = EnemyHealth.ToString();

        GameSceneSetting.data.gamePlayerData[0].health = PlayerHealth;
        GameSceneSetting.data.gamePlayerData[1].health = EnemyHealth;

        PlayerTeksDataChecker();
        EnemyTeksDataChecker();
    }

    void PlayerTeksDataChecker()
    {
        playerTeks = GameObject.Find("PlayerTeks");


        if (playerTeks != null)
        {
            playerTeksScript = playerTeks.GetComponent<Teks>();
        }

        if (playerTeksScript != null)
        {
            string rarity = playerTeksScript.rarity;
            string ability = playerTeksScript.ability;
            int abilityCount = 0;

            if (ability.Contains("attack", StringComparison.OrdinalIgnoreCase))
            {
                abilityCount = playerTeksScript.attackCount;
            }
            else if (ability.Contains("block", StringComparison.OrdinalIgnoreCase))
            {
                abilityCount = playerTeksScript.blockCount;

            }
            else if (ability.Contains("heal", StringComparison.OrdinalIgnoreCase))
            {
                abilityCount = playerTeksScript.addLifeCount;
            }
            if (rarity.Contains("Epic", StringComparison.OrdinalIgnoreCase))
            {
                playerTeksAbilityCount.enabled = false;
            }

            playerCardRarity.text = rarity;
            playerTeksAbility.text = ability;
            playerTeksAbilityCount.text = abilityCount.ToString();

            GameSceneSetting.data.teksCardData[0].cardRarity = playerTeksScript.rarity;
            GameSceneSetting.data.teksCardData[0].teksAbility = playerTeksScript.ability;
            GameSceneSetting.data.teksCardData[0].attackCount = playerTeksScript.attackCount;
            GameSceneSetting.data.teksCardData[0].blockCount = playerTeksScript.blockCount;
            GameSceneSetting.data.teksCardData[0].healCount = playerTeksScript.addLifeCount;
        }

    }

    void EnemyTeksDataChecker()
    {
        enemyTeks = GameObject.Find("EnemyTeks");

        if (enemyTeks != null)
        {
            enemyTeksScript = enemyTeks.GetComponent<Teks>();
        }

        if (enemyTeksScript != null)
        {

            string rarity = enemyTeksScript.rarity;
            string ability = enemyTeksScript.ability;
            int abilityCount = 0;

            if (ability.Contains("Attack", StringComparison.OrdinalIgnoreCase))
            {
                abilityCount = enemyTeksScript.attackCount;
            }
            else if (ability.Contains("Block", StringComparison.OrdinalIgnoreCase))
            {
                abilityCount = enemyTeksScript.blockCount;

            }
            else if (ability.Contains("Heal", StringComparison.OrdinalIgnoreCase))
            {
                abilityCount = enemyTeksScript.addLifeCount;
            }
            if (rarity.Contains("Epic", StringComparison.OrdinalIgnoreCase))
            {
                enemyTeksAbilityCount.enabled = false;
            }

            enemyCardRarity.text = rarity;
            enemyTeksAbility.text = ability;
            enemyTeksAbilityCount.text = abilityCount.ToString();

            GameSceneSetting.data.teksCardData[1].cardRarity = enemyTeksScript.rarity;
            GameSceneSetting.data.teksCardData[1].teksAbility = enemyTeksScript.ability;
            GameSceneSetting.data.teksCardData[1].attackCount = enemyTeksScript.attackCount;
            GameSceneSetting.data.teksCardData[1].blockCount = enemyTeksScript.blockCount;
            GameSceneSetting.data.teksCardData[1].healCount = enemyTeksScript.addLifeCount;
        }

    }
}
