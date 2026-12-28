using TMPro;
using UnityEngine;

public class InputCodeField : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField _inputCode;

    public bool TryGetEnteredCode(out int enteredCode)
    {
        enteredCode = 0;
        return int.TryParse(_inputCode.text, out enteredCode) &&  enteredCode >= 1 &&  enteredCode <= 4;
        
    }
    
    public void DisableEditing()
    {
        _inputCode.interactable = false;
    }
}

