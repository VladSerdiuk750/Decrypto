using System.Collections;
using System.Collections.Generic;
using System.Net;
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

    private GameManager _gameManager;
   
    void Start()
    {
        _gameManager = Singleton<GameManager>.instance;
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

    private void SetUpCode()
    {
        _gameManager.CodeManager.GenerateCode(_placements.Count - 1);
        _codeField.text = "Code: " + _gameManager.CodeManager.GetCode();
    }

    private string CheckCode()
    {
        const int DEFAULT_CODE_LENGTH = 3;
        
        if (_codeInputList.Count != DEFAULT_CODE_LENGTH) { 
            return "There are not 3 numbers in code";
        }
        
        for (var i = 0; i < _codeInputList.Count; i++)
        {
            if (_gameManager.CodeManager.Code.CodeList[i] != _codeInputList[i].GetEnteredCode())
            {
                return "Code is incorrect";
            }
        }
        
        return "Code is correct!";
    }

    public void ConfirmClues()
    {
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
        foreach(var code in _codeInputList)
        {
            code.DisableEditing();
        }
        
        _endGamePopup.Show(CheckCode());
    }
}