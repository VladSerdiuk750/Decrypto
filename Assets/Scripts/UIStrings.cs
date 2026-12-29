/// <summary>
/// All texts shown to the player, in one place.
/// To change or translate a text, edit it here only.
/// </summary>
public static class UIStrings
{
    // Code
    public const string CodeLabel = "Код: ";
    public const string CodeCorrect = "Код правильний!";
    public const string CodeIncorrect = "Неправильний код";

    // Hints for clues
    public const string HintFillAllClues = "Заповніть усі 3 підказки";
    public const string HintClueIsSecretWord = "Підказка не може бути одним із секретних слів";
    public const string HintCluesMustDiffer = "Підказки не повинні повторюватися";

    // Hints for the code
    public const string HintEnterDigits = "Введіть цифру від 1 до 4 у кожне поле";
    public const string HintDigitsMustDiffer = "Цифри в коді не повинні повторюватися";

    // End of round popup (for the round loop card)
    public const string NewGame = "Нова гра";
    public const string NewRound = "Новий раунд";
    
    // Miscommunication tokens
    public const string MiscommunicationLabel = "Непорозуміння: ";
    public const string LostByMiscommunication = "Поразка! Ви двічі не відгадали свій код.";
}
