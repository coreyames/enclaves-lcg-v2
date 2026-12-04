using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using static CustomMessage;

public class CardComponent : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler {
    public static readonly float DefaultCardScale  = 0.2f;
    private readonly float RotateDegreesToSideways = 90f;
    public Card CardData            { get; set; }
    public TextMeshProUGUI TitleTMP { get; set; }
    public TextMeshProUGUI TextTMP  { get; set; }
    public bool IsFaceDown          { get; private set; } = false;
    public bool IsInHand            { get; set; } = false;
    private GameObject CardBack     { get; set; }
    public bool IsSideways          { get; set; } = false;
    public Game.Player CurrentOwner { get; set; }

    public void Start() {
        CardBack = gameObject.transform.Find("CardBack").gameObject;
        TitleTMP = gameObject.GetComponentsInChildren<TextMeshProUGUI>()[0];
        TextTMP  = gameObject.GetComponentsInChildren<TextMeshProUGUI>()[1];
        string title = "";
        string text  = "";
        
        if (CardData != null) {
            title = CardData.Title;
            text = CardData.Text;
        }
            
        TitleTMP.SetText(title);
        TextTMP.SetText(text);
        CardBack.SetActive(IsFaceDown);
        return;
    }

    private CustomData<CustomCardData> MessageData(PointerEventData eventData) {
        CustomData<CustomCardData> customData = new(null);
        CustomCardData value = new() {
            cardComponent = this,
            position = eventData.position
        };
        customData.CustomDataValue = value;
        return customData;
    }

    public void OnPointerDown(PointerEventData eventData) {
        if (gameObject.transform.parent.GetComponent<CardStackComponent>() != null) {
            return;
        }
        GameObject pressRaycastObject = eventData.pointerPressRaycast.gameObject; 
        if (gameObject == pressRaycastObject
            || gameObject == pressRaycastObject.transform.parent.gameObject 
            || gameObject == pressRaycastObject.transform.parent.gameObject.transform.parent.gameObject) {
            if (eventData.button != PointerEventData.InputButton.Right ) {
                ExecuteEvents.Execute<IMessageCardToGame>(Game.BoardGameObject, eventData, (x,y)=>x.SelectedCard(MessageData(eventData)));
            }
        }
        return;
    }
    
    public void SetIsFaceDown(bool faceDown) {
        IsFaceDown = faceDown;
        if (CardBack != null) {
            CardBack.SetActive(IsFaceDown);
        }
        return;
    }
    
    public void SetIsSideways(bool sideways) {
        IsSideways = sideways;
        Quaternion newRotation = new();
        if (sideways) {
            newRotation.x = RotateDegreesToSideways;
        } else {
            newRotation.x = 0f;
        }
        gameObject.transform.rotation = newRotation;
    }

    public void OnPointerEnter(PointerEventData eventData) {
        if (IsInHand) {
            GameObject parent = gameObject.transform.parent.gameObject;
            ExecuteEvents.Execute<IMessageCardToHand>(parent, eventData, (x,y)=>x.HoveredCard(MessageData(eventData)));
        }
        return;
    }

    public void OnPointerExit(PointerEventData eventData) {
        if (IsInHand) {
            GameObject parent = gameObject.transform.parent.gameObject;
            ExecuteEvents.Execute<IMessageCardToHand>(parent, eventData, (x,y)=>x.ExitHoveredCard(MessageData(eventData)));
        }
        return;
    }

    public void OnPointerClick(PointerEventData eventData) {
        CardStackComponent possibleStack = gameObject.transform.parent.GetComponent<CardStackComponent>();
        if (eventData.button == PointerEventData.InputButton.Right) {
            if (possibleStack != null) {
                possibleStack.OnPointerClick(eventData);
            } else {
                ExecuteEvents.Execute<IMessageCardToGame>(Game.BoardGameObject, eventData, (x,y)=>x.RightClickCard(MessageData(eventData)));
            }
        } else if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount == 2) {
            if (possibleStack != null) {
                eventData.displayIndex = 1; // this is the draw count, again, because i am awful. see deckclickmenu
                possibleStack.OnPointerClick(eventData);
            }
        }
    }
}