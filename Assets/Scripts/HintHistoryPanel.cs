using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
    
    public class HintHistoryPanel : MonoBehaviour
    {
        [SerializeField] private List<Transform> _wordHintColumns;
        [SerializeField] private TextMeshProUGUI _hintItemPrefab;
        [SerializeField] private ScrollRect _scrollRect;

        public void AddHint(int wordNumber, string hintText)
        {
            Transform column = _wordHintColumns[wordNumber - 1];
            
            TextMeshProUGUI item = Instantiate(_hintItemPrefab, column, false);
            item.text = hintText;
            Canvas.ForceUpdateCanvases();
            _scrollRect.verticalNormalizedPosition = 0f;
        }

        public void Clear()
        {
            foreach (Transform column in _wordHintColumns)
            {
                for (int i = column.childCount - 1; i >= 0; i--)
                {
                    Destroy(column.GetChild(i).gameObject);
                }
            }
        }
    }
