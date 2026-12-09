using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private const float HoverScale = 1.08f;
    private const float PressedScale = 0.94f;
    private const float Duration = 0.18f;

    private Vector3 restScale = Vector3.one;
    private bool pointerOver;

    private void Awake()
    {
        restScale = transform.localScale;
    }

    public void Stop()
    {
        DOTween.Kill(this);
        pointerOver = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!CanAnimate())
            return;

        pointerOver = true;
        TweenScale(restScale * HoverScale, Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerOver = false;

        if (!CanAnimate())
            return;

        TweenScale(restScale, Ease.OutQuad);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!CanAnimate())
            return;

        TweenScale(restScale * PressedScale, Ease.OutQuad, 0.08f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!CanAnimate())
            return;

        Vector3 scale = pointerOver ? restScale * HoverScale : restScale;
        TweenScale(scale, Ease.OutBack);
    }

    private bool CanAnimate()
    {
        Button button = GetComponent<Button>();
        return button == null || button.interactable;
    }

    private void TweenScale(Vector3 scale, Ease ease, float duration = Duration)
    {
        DOTween.Kill(this);
        transform.DOScale(scale, duration)
            .SetEase(ease)
            .SetUpdate(true)
            .SetId(this);
    }

    private void OnDisable()
    {
        DOTween.Kill(this);
        transform.localScale = restScale;
        pointerOver = false;
    }
}
