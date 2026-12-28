using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [SerializeField] private List<WordPlacement> _placements;
    [SerializeField] private GameObject _randomizeButton;
    [SerializeField] private GameObject _confirmButton;
    [SerializeField] private GameObject _confirmCluesButton;
    [SerializeField] private TextMeshProUGUI _codeField;
    [SerializeField] private GameObject _cluesPlacement;
    [SerializeField] private List<CluePlacement> _clueList;
    [SerializeField] private GameObject _codeSelection;
    [SerializeField] private List<InputCodeField> _codeInputList;
    [SerializeField] private EndGamePopup _endGamePopup;
    [SerializeField] private TextMeshProUGUI _hintText;
    [SerializeField] private TextMeshProUGUI _miscommunicationText;
    [SerializeField] private HintHistoryPanel _hintHistory;
    
    private GameManager _gameManager;
    
    private const int MaxMiscommunications = 2;
    private int _miscommunications = 0;
   
    private void Start()
    {
        _gameManager = Singleton<GameManager>.instance;
        UpdateMiscommunicationText();
        _endGamePopup.NewRoundClicked += StartNewRound;
        _endGamePopup.NewGameClicked += StartNewGame;
    }

    private void OnDestroy()
    {
        _endGamePopup.NewRoundClicked -= StartNewRound;
        _endGamePopup.NewGameClicked -= StartNewGame;
    }
    
    
    public void RandomizeAllWords()
    {
        _gameManager.WordDictionaryManager.ClearCurrentWords();
        foreach (var item in _placements)
        {
            Word currentWord = _gameManager.WordDictionaryManager.GetRandomWord();
            item.AssignWord(currentWord);
        }

        _randomizeButton.SetActive(false);
        _confirmButton.SetActive(true);
        _gameManager.ConfirmStatus = PlacementsConfirmStatus.UnConfirm; 
        _gameManager.OnStatusUnConfirmed();
    }

    public void ConfirmWords()
    {
        _gameManager.ConfirmStatus = PlacementsConfirmStatus.Confirm;
        _gameManager.OnStatusConfirmed();
        _confirmButton.SetActive(false);
        SetUpCode();
        _codeField.gameObject.SetActive(true);
        _cluesPlacement.SetActive(true);    
    }

    private void SaveHintsToHistory()
    {
        List<int> code = _gameManager.CodeManager.Code.CodeList;

        for (var i = 0; i < _clueList.Count; i++)
        {
            // Hint number i belongs to word number code[i]
            _hintHistory.AddHint(code[i], _clueList[i].GetClue());
            
        }
    }
    
    private void ResetRoundUI()
    {
        foreach (var clue in _clueList) clue.ResetClue();
        foreach (var field in _codeInputList) field.ResetField();
        HideHint();
        _codeSelection.SetActive(false);
    }

    private void StartNewRound()
    {
        ResetRoundUI();
        SetUpCode();    // new code, same words
        _codeField.gameObject.SetActive(true);
        _cluesPlacement.SetActive(true);
        _confirmCluesButton.SetActive(true);
    }

    private void StartNewGame()
    {
        ResetRoundUI();
        _miscommunications = 0;
        _hintHistory.Clear();
        UpdateMiscommunicationText();
        _codeField.gameObject.SetActive(false);
        _cluesPlacement.SetActive(false);
        _confirmCluesButton.SetActive(true);
        _gameManager.ConfirmStatus = PlacementsConfirmStatus.None;
        _randomizeButton.SetActive(true);   // player picks new words
    }
    
    private void SetUpCode()
    {
        _gameManager.CodeManager.GenerateCode(_placements.Count - 1);
        _codeField.text = UIStrings.CodeLabel + _gameManager.CodeManager.GetCode();
    }

    private void UpdateMiscommunicationText()
    {
        _miscommunicationText.text = UIStrings.MiscommunicationLabel + _miscommunications + "/" + MaxMiscommunications;
        _miscommunicationText.color = _miscommunications > 0 ? Color.red : Color.green;
    }

    private void ShowHint(string text)
    {
        _hintText.text = text;
        _hintText.gameObject.SetActive(true);
    }

    private void HideHint()
    {
        _hintText.gameObject.SetActive(false);
    }

    private bool TryReadClues(out string error)
    {
        error = null;
        var used = new List<string>();
        foreach (var clue in _clueList)
        {
            string text = clue.GetClue();
            if (string.IsNullOrEmpty(text)) { error = UIStrings.HintFillAllClues; return false; }
            foreach (var p in _placements)
                if (string.Equals(text, p.CurrentWord.word, System.StringComparison.OrdinalIgnoreCase))
                { error = UIStrings.HintClueIsSecretWord; return false; }
            if (used.Contains(text.ToLower())) { error = UIStrings.HintCluesMustDiffer; return false; }
            used.Add(text.ToLower());
        }
        return true;
    }
    
    private bool TryReadCode(out List<int> entered, out string error)
    {
        entered = new List<int>();
        error = null;
        foreach (var field in _codeInputList)
        {
            if (!field.TryGetEnteredCode(out int digit))
            { error = UIStrings.HintEnterDigits; return false; }
            if (entered.Contains(digit))
            { error = UIStrings.HintDigitsMustDiffer; return false; }
            entered.Add(digit);
        }
        return true;
    }
    
    public void ConfirmClues()
    {
        if (!TryReadClues(out var error))
        {
            ShowHint(error);
            return;
        }
        HideHint();
        
        _codeField.gameObject.SetActive(false);
        _confirmCluesButton.SetActive(false);
        foreach(CluePlacement clue in _clueList)
        {
            clue.DisableEditing();
        }
        _codeSelection.SetActive(true);
    }

    public void ConfirmAnswer()
    {
        if (!TryReadCode(out var entered, out var error))
        {
            ShowHint(error);
            return;
        }
        HideHint();
        
        foreach (var code in _codeInputList)
        {
            code.DisableEditing();
        }

        bool isCorrect = true;
        for (int i = 0; i < entered.Count; i++)
        {
            if (_gameManager.CodeManager.Code.CodeList[i] != entered[i])
            {
                isCorrect = false;
            }
        }

        SaveHintsToHistory();
        
        if (!isCorrect)
        {
            _miscommunications++;
            UpdateMiscommunicationText();
        }

        if (_miscommunications >= MaxMiscommunications)
        {
            _endGamePopup.SetNewRoundVisible(false);
            _endGamePopup.Show(UIStrings.LostByMiscommunication);
            return;
        }

        _endGamePopup.SetNewRoundVisible(true);
        _endGamePopup.Show(isCorrect ? UIStrings.CodeCorrect : UIStrings.CodeIncorrect);
    }
}