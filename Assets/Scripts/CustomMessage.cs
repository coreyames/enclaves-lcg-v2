using UnityEngine;
using UnityEngine.EventSystems;

public static class CustomMessage {
    public class CustomData<T> : BaseEventData {
        public CustomData(EventSystem eventSystem) : base(eventSystem) { }
        public T CustomDataValue;
    }
    
    public class CustomCardData {
        public CardComponent cardComponent;
        public Vector2 position = new(0f,0f);
    }
    
    public class CustomHandData {
        public ViewCardStackComponent stackComponent;
    }
    
    public class CustomStackData {
        public CardStackComponent stackComponent;
        public Vector2 position = new(0f,0f);
        public int drawCount = 0;
    }

    public interface IMessageCardToGame : IEventSystemHandler {
        void SelectedCard(CustomData<CustomCardData> eventData);
        void CardDrawn(CustomData<CustomStackData> eventData);
        void RightClickDeck(CustomData<CustomStackData> eventData);
        void RightClickDiscard(CustomData<CustomStackData> eventData);
        void RightClickCard(CustomData<CustomCardData> eventData);
    } 
     
    public interface IMessageHandToGame : IEventSystemHandler {
        void SelectedHand(CustomData<CustomHandData> eventData);
    }
    
    public interface IMessageCardToHand : IEventSystemHandler {
        void HoveredCard(CustomData<CustomCardData> eventData);
        void ExitHoveredCard(CustomData<CustomCardData> eventData);
    }
}