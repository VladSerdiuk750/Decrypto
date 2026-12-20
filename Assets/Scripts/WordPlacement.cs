using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.UI;

public class WordPlacement : MonoBehaviour
{
    /// <summary>
    /// Main word textfield object
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI _textField;

    /// <summary>
    /// Sequence number textfield object 
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI _sequenceNumber;

    /// <summary>
    /// Id textfield object
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI _id;

    [SerializeField]
    private Button _placementButton;

    private Word _currentWord;

    public Word CurrentWord => _currentWord; 

    private GameManager _gameManager;

    private void OnEnable()
    {
        _gameManager = Singleton<GameManager>.instance;
        _gameManager.OnConfirmStatusChanged += ChangeButtonInteractability;
    }
    
    private void OnDestroy()
    {
        _gameManager.OnConfirmStatusChanged -= ChangeButtonInteractability;
    }
    
    public void AssignWord(Word word) 
    {
        _currentWord = word;
        _textField.text = word.word;
        _id.text = word.id.ToString();
    }

    public void RandomTargetWord()
    {
        if (_gameManager.ConfirmStatus == PlacementsConfirmStatus.UnConfirm)
        {
            AssignWord(_gameManager.WordDictionaryManager.GetRandomWord(_currentWord));
        }
    }

    private void ChangeButtonInteractability(bool isInteractable)
    {
        _placementButton.interactable = isInteractable;
        _id.gameObject.SetActive(isInteractable);
    }
}

