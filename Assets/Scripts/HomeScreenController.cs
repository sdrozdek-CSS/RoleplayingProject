using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class HomeScreenController : MonoBehaviour
{
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button quitButton;


    public void Start()
    {
        newGameButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("CharacterCreation");
        });

        quitButton.onClick.AddListener(() =>
            {
                Application.Quit();
            }
        );
    }
}
