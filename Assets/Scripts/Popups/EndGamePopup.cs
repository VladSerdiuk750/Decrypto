using TMPro;
using UnityEngine;

public class EndGamePopup : MonoBehaviour
{
    [SerializeField] private TMP_Text _description;

    public void Show(string description)
    {
        _description.text = description;
        gameObject.SetActive(true);
    }

    public void StartNewGame()
    {

    }

    public void StartNewRound()
    {
        
    }
}
