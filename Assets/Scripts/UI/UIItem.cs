using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIItem : MonoBehaviour
{
    [SerializeField]
    private Image _image;
    [SerializeField]
    private TextMeshProUGUI _text;

    public void SetSprite(Sprite sprite)
    {
        _image.sprite = sprite;
        _image.enabled = true;
        _text.enabled = false;
    }

    public void SetText(string text)
    {
        _text.text = text;
        _text.enabled = true;
        _image.enabled = false;
    }
}
