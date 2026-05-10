using System;
using Shared.Core.Views;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Shared.UI.Input
{
    public sealed class TouchAreaView : MonoBehaviour, ITouchAreaView, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public event Action<Vector2> PointerDown;
        public event Action<Vector2> PointerDragged;
        public event Action PointerUp;

        public void OnPointerDown(PointerEventData eventData)
        {
            PointerDown?.Invoke(eventData.position);
        }

        public void OnDrag(PointerEventData eventData)
        {
            PointerDragged?.Invoke(eventData.position);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            PointerUp?.Invoke();
        }
    }
}
