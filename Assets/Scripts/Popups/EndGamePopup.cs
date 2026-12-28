using System;
using TMPro;
using UnityEngine;

public class EndGamePopup : MonoBehaviour
{
    [SerializeField] private TMP_Text _description;
    [SerializeField] private TMP_Text _newGameText;
    [SerializeField] private TMP_Text _newRoundText;

    public event Action NewGameClicked;
    public event Action NewRoundClicked;

    private void Awake()
    {
        _newGameText.text = UIStrings.NewGame;
        _newRoundText.text = UIStrings.NewRound;
    }
    public void Show(string description)
    {
        _description.text = description;
        gameObject.SetActive(true);
    }
    
    public void Hide() => gameObject.SetActive(false);

    public void StartNewGame()
    {
        Hide();
        NewGameClicked?.Invoke();
    }

    public void StartNewRound()
    {
        Hide();
        NewRoundClicked?.Invoke();
    }
}
