using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemView : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private SpriteRenderer          _spriteRenderer;
    [SerializeField]
    private PolygonCollider2D       _collider;
    [SerializeField]
    private float                   _disappearDuration = 0.5f;

    private bool                    _isClickable;

    public event Action<ItemView>   ItemClickedEvent;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_isClickable)
        {
            HandleItemClick();
        }
    }

    public void SetSprite(Sprite sprite)
    {
        _spriteRenderer.sprite = sprite;
        SetupCollider();
    }

    public void SetClickable(bool clickable)
    {
        _isClickable = clickable;
        _collider.enabled = clickable;
    }

    private void SetupCollider()
    {
        Sprite sprite = _spriteRenderer.sprite;
        _collider.pathCount = sprite.GetPhysicsShapeCount();

        List<Vector2> path = new List<Vector2>();
        for (int i = 0; i < _collider.pathCount; i++)
        {
            path.Clear();
            sprite.GetPhysicsShape(i, path);
            _collider.SetPath(i, path.ToArray());
        }
    }

    private void HandleItemClick()
    {
        if (_isClickable)
        {
            _isClickable = false;
            _collider.enabled = false;

            PlayDisappearAnimation();
        }
    }

    private void PlayDisappearAnimation()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Join(transform.DOScale(Vector3.zero, _disappearDuration)
            .SetEase(Ease.InBack));

        sequence.Join(_spriteRenderer.DOFade(0f, _disappearDuration)
            .SetEase(Ease.Linear));

        sequence.OnComplete(() =>
        {
            ItemClickedEvent?.Invoke(this);
            gameObject.SetActive(false);
        });

        sequence.Play();
    }
}
