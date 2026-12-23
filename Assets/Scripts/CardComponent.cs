using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using HandleDrawEventData = DeckClickMenuPanel.HandleDrawEventData; 
using static CustomMessage;
using UnityEngine.UI;
using System;
using Unity.Netcode;

public class CardComponent : NetworkBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, 
    IEquatable<CardComponent> {
    public static readonly float DefaultCardScale  = 0.2f;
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
        // diasabling possible drag off of stack behavior for now 
        if (gameObject.transform.parent.GetComponent<CardStackComponent>() != null) return;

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
        gameObject.GetComponent<RectTransform>().SetPivotWithCounterAdjust(new(0.5f, 0.5f));
        LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.GetComponent<RectTransform>());
        if (IsSideways && !sideways) {
            gameObject.transform.Rotate(gameObject.transform.eulerAngles + new Vector3(0,0,1), 90);
            IsSideways = false;
        } else if (!IsSideways && sideways) {
            gameObject.transform.Rotate(gameObject.transform.localEulerAngles + new Vector3(0,0,1), -90);
            IsSideways = true;
        }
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
                HandleDrawEventData drawEventData = new(null)
                {
                    button = PointerEventData.InputButton.Left,
                    clickCount = 2,
                    DrawCount = 1,
                };
                possibleStack.OnPointerClick(drawEventData);
            }
        }
        return;
    }

    public bool Equals(CardComponent other) {
        return false;
    }
}