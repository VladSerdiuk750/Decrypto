using System;
using TMPro;
using UnityEngine;

public class EndGamePopup : MonoBehaviour
{
    [SerializeField] private TMP_Text _description;
    [SerializeField] private TMP_Text _newGameText;
    [SerializeField] private TMP_Text _newRoundText;
    [SerializeField] private GameObject _newRoundButton;
    [SerializeField] private RectTransform _newGameButton;

    public event Action NewGameClicked;
    public event Action NewRoundClicked;

    private RectTransform _newRoundRect;

    // Where the buttons stand when both are visible
    private Vector2 _newGamePosition;
    private Vector2 _newRoundPosition;

    private void Awake()
    {
        _newGameText.text = UIStrings.NewGame;
        _newRoundText.text = UIStrings.NewRound;

        _newRoundRect = _newRoundButton.GetComponent<RectTransform>();
        _newGamePosition = _newGameButton.anchoredPosition;
        _newRoundPosition = _newRoundRect.anchoredPosition;
    }

    // Call SetNewRoundVisible before Show, so the buttons are placed correctly
    public void Show(string description)
    {
        _description.text = description;
        gameObject.SetActive(true);    // the first time, this also runs Awake
        PlaceButtons();
    }

    private void PlaceButtons()
    {
        // Start from the normal positions
        _newGameButton.anchoredPosition = _newGamePosition;
        _newRoundRect.anchoredPosition = _newRoundPosition;

        bool newGameVisible = _newGameButton.gameObject.activeSelf;
        bool newRoundVisible = _newRoundButton.activeSelf;

        // Both visible (or both hidden): nothing to center
        if (newGameVisible == newRoundVisible) return;

        // Only one is visible: move it to the middle between the two positions
        float middleX = (_newGamePosition.x + _newRoundPosition.x) / 2f;
        RectTransform visibleButton = newGameVisible ? _newGameButton : _newRoundRect;
        visibleButton.anchoredPosition = new Vector2(middleX, visibleButton.anchoredPosition.y);
    }

    public void SetNewRoundVisible(bool visibility)
    {
        _newRoundButton.SetActive(visibility);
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
