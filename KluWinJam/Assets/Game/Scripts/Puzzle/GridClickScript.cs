using KluJam.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KluJam.Puzzle
{

    public class GridClickScript : MonoBehaviour, IPointerClickHandler
    {
        public GameSession gameSession;

        public void OnPointerClick(PointerEventData eventData)
        {
            Debug.Log("Clicked on grid");
            RectTransform gridRect = GetComponent<RectTransform>();

            bool isRightClick = eventData.button == PointerEventData.InputButton.Right;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                gridRect,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint
            );

            gameSession.HandleGridClick(localPoint, isRightClick);
        }
    }
}
