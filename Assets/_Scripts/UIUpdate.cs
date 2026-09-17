using TMPro;
using UnityEngine;

public class UIUpdate : MonoBehaviour
{
    [SerializeField]
    private CharacterAI _characterAI;
    
    [SerializeField]
    private TextMeshProUGUI _countText;



    private void OnEnable()
    {
        if( _characterAI != null )
        {
            _characterAI.OnCountChangeText += ChangeCountText;
        }
    }

    private void ChangeCountText(int count)
    {
        _countText.text = count.ToString();
    }
}
