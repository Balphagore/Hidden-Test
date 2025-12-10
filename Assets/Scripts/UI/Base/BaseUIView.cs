using UnityEngine;

public abstract class BaseUIView : MonoBehaviour
{
    [SerializeField]
    protected GameObject _content;

    public virtual void Show()
    {
        _content.SetActive(true);
    }

    public virtual void Hide() 
    {
        _content.SetActive(false);
    }
}
