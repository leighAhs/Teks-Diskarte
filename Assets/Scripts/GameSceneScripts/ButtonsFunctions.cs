using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonFunctions : MonoBehaviour
{

    [SerializeField] RectTransform canvasParent;

    [SerializeField] GameObject teks;
    GameController gameController;
    GameObject controller;
    GameObject enemyTeksDeck;
    private void Start()
    {
        controller = GameObject.Find("GameController");
        gameController = controller.GetComponent<GameController>();

        enemyTeksDeck = GameObject.Find("EnemyTeksCards");
    }
    public void OnSwitchButtonClick()
    {
        gameController.playerTeksActiveIndex++;
    }

    public void OnDropButtonClick()
    {
        if (teks.transform.childCount != 0)
        {
            for (int i = 0; i < teks.transform.childCount; i++)
            {
                GameObject child = teks.transform.GetChild(i).gameObject;

                if (child.activeSelf)
                {
                    child.name = "PlayerTeks";
                    child.transform.SetParent(canvasParent.transform);
                    Teks.playerOnDrop = true;
                }
            }
        }

    }
    

    void OnPanelButtonClick()
    {

    }
}
