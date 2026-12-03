using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class GameController : MonoBehaviour
{
    [SerializeField] GameObject canvasParent;

    [SerializeField] public int playerTeksActiveIndex = 0;
    [SerializeField] public static int enemyTeksActiveIndex = 0;
    [SerializeField] public static int totalOnhandTeks;
    int firstThrower;

    [SerializeField] GameObject playerTeksDeck;
    [SerializeField] GameObject enemyTeksDeck;

    GameObject playerTeks;
    GameObject enemyTeks;

    public static bool playerTurn;
    public static bool enemyTurn;
    public static bool enemyIsDropping;
    public static bool teksChecking;

    GameObject buttonObject;
    Button button;

    GameObject playerDropTeksPosition;
    GameObject enemyDropTeksPosition;

    Teks playerTeksScript;

    [SerializeField] TextMeshProUGUI currentCardData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        buttonObject = GameObject.Find("Button");
        button = buttonObject.GetComponent<Button>();
        enemyDropTeksPosition = GameObject.Find("EnemyDropTeksPosition");
        playerDropTeksPosition = GameObject.Find("PlayerDropTeksPosition");

        totalOnhandTeks = playerTeksDeck.transform.childCount;

        startingCard();

        firstToThrowCard();
    }

    // Update is called once per frame
    private void Update()
    {

        gameData();

        playerTeks = GameObject.Find("PlayerTeks");
        enemyTeks = GameObject.Find("EnemyTeks");

        playerCardSwitching();

        if (enemyIsDropping)
        {
            enemyDropTeks();
        }

        if(playerTurn || enemyTurn)
        {
            teksChecking = false;
        }

        if((enemyTeks != null && playerTeks != null) && 
            (playerTeks.transform.position == playerDropTeksPosition.transform.position && 
            enemyTeks.transform.position == enemyDropTeksPosition.transform.position))
        {
            teksChecking = true;
        }

        if (enemyTeks == null && enemyTurn)
        {
            StartCoroutine(enemyPickRandomCard());
            enemyTurn = false;
        }

        cardChecking(teksChecking);
    }

    void firstToThrowCard()
    {
        int firstDrop = UnityEngine.Random.Range(1, 3);
        Debug.Log(firstDrop);
        if (firstDrop == 1)
        {
            playerTurn = true;
            button.enabled = true;
            enemyTurn = false;
        }
        else if (firstDrop == 2)
        {

            int randomEnemyTeks = UnityEngine.Random.Range(0, enemyTeksDeck.transform.childCount);

            GameObject child = enemyTeksDeck.transform.GetChild(randomEnemyTeks).gameObject;

            child.transform.SetParent(canvasParent.transform);
            child.name = "EnemyTeks";

            button.enabled = false;
            playerTurn = false;
            enemyIsDropping = true;
        }
    }

    void startingCard()
    {
        for (int i = 0; i < playerTeksDeck.transform.childCount; i++)
        {
            playerTeksDeck.transform.GetChild(i).gameObject.SetActive(false);

        }
        playerTeksDeck.transform.GetChild(0).gameObject.SetActive(true);
    }

    void playerCardSwitching()
    {
        if (playerTeksActiveIndex >= playerTeksDeck.transform.childCount)
        {
            if (playerTeksDeck.transform.childCount != 0)
            {
                totalOnhandTeks = playerTeksDeck.transform.childCount;
                playerTeksActiveIndex = 0;
                playerTeksDeck.transform.GetChild(playerTeksActiveIndex).gameObject.SetActive(true);
                playerTeksDeck.transform.GetChild(playerTeksDeck.transform.childCount - 1).gameObject.SetActive(false);
            }

        }

        for (int i = 0; i < playerTeksDeck.transform.childCount; i++)
        {
            GameObject child = playerTeksDeck.transform.GetChild(i).gameObject;

            if (child.activeSelf)
            {
                child.SetActive(false);
            }
            playerTeksDeck.transform.GetChild(playerTeksActiveIndex).gameObject.SetActive(true);

            playerTeksScript = playerTeksDeck.transform.GetChild(playerTeksActiveIndex).GetComponent<Teks>();

            if(playerTeksDeck.transform.childCount != 0)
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

            currentCardData.text = $"{rarity} - {ability} - {abilityCount}";
            }
            
        }
    }

    void enemyDropTeks()
    {
        enemyTeks = GameObject.Find("EnemyTeks");

        if (enemyTeks != null)
        {
            enemyTeks.transform.position = Vector3.MoveTowards(enemyTeks.transform.position, enemyDropTeksPosition.transform.position, 4f * Time.deltaTime);
        }

        if (enemyTeks && enemyTeks.transform.position == enemyDropTeksPosition.transform.position)
        {
            if (enemyTeks != null)
            {
                button.enabled = true;
                playerTurn = true;
                enemyIsDropping = false;
            }

            //Destroy(enemyTeks, 0.3f);
        }
    }
    IEnumerator enemyPickRandomCard()
    {
        GameObject enemy = GameObject.Find("EnemyTeks");
        int random = UnityEngine.Random.Range(1, 6);
        if (enemyTeksDeck.transform.childCount != 0)
        {
            Debug.Log(random);
            yield return new WaitForSeconds(random);
            int randomEnemyTeks = UnityEngine.Random.Range(0, enemyTeksDeck.transform.childCount);

            GameObject child = enemyTeksDeck.transform.GetChild(randomEnemyTeks).gameObject;

            child.transform.SetParent(canvasParent.transform);
            child.name = "EnemyTeks";

            enemyIsDropping = true;
        }
    }
    void gameData()
    {

        enemyTeks = GameObject.Find("EnemyTeks");
        playerTeks = GameObject.Find("PlayerTeks");

        if (enemyTeksDeck != null)
        {
            GameSceneSetting.data.gamePlayerData[0].currentTotalCards = enemyTeksDeck.transform.childCount;
        }

        if (playerTeksDeck != null)
        {
            GameSceneSetting.data.gamePlayerData[1].currentTotalCards = playerTeksDeck.transform.childCount;
        }

        
    }
    void cardChecking(bool checking)
    {

        enemyTeks = GameObject.Find("EnemyTeks");
        playerTeks = GameObject.Find("PlayerTeks");

        int playerHealth = GameData.PlayerHealth;
        int enemyHealth = GameData.EnemyHealth;

        GameData.PlayerHealth = playerHealth;
        GameData.EnemyHealth = enemyHealth;

        int playerAttack = GameSceneSetting.data.teksCardData[0].attackCount;
        int playerBlock = GameSceneSetting.data.teksCardData[0].blockCount;
        int playerHeal = GameSceneSetting.data.teksCardData[0].healCount;

        int enemyAttack = GameSceneSetting.data.teksCardData[1].attackCount;
        int enemyBlock = GameSceneSetting.data.teksCardData[1].blockCount;
        int enemyHeal = GameSceneSetting.data.teksCardData[1].healCount;

        if (checking) 
        {
            if (playerAttack > 0 && enemyBlock <= 0)
            {
                GameData.EnemyHealth -= playerAttack;
            }
            
            if(enemyAttack > 0 && playerBlock <= 0)
            {
                GameData.PlayerHealth -= enemyAttack;
            } 

            if(playerBlock > 0 && enemyAttack > 0)
            {
                GameData.EnemyHealth -= enemyAttack;
                int blockedAttack = enemyAttack - playerBlock;

                if (blockedAttack > 0)
                {
                    Debug.Log("playerMinus");
                    GameData.EnemyHealth += blockedAttack;
                }
            }

            if (enemyAttack > 0 && playerAttack > 0)
            {
                GameData.EnemyHealth -= playerAttack;
                int blockedAttack = playerAttack - enemyBlock;

                if (blockedAttack > 0)
                {
                    Debug.Log("enemyMinus");
                    GameData.EnemyHealth += blockedAttack;
                }
            }

            if (playerHeal > 0)
            {
                GameData.PlayerHealth += playerHeal;
            }

            if (enemyHeal > 0)
            {
                GameData.EnemyHealth -= enemyHeal;
            }

                Destroy(playerTeks);
            Destroy(enemyTeks);
            teksChecking = false;
        }
    }
}
