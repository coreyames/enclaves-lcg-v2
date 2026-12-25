using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using HandleDrawEventData = DeckClickMenuPanel.HandleDrawEventData; 
using static CustomMessage;
using UnityEngine.UI;
using System;
using Unity.Netcode;
using Unity.Collections;

public class CardComponent : NetworkBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler {
    
    [Serializable]
    public struct CardNetStruct: INetworkSerializeByMemcpy, IEquatable<CardNetStruct> {
        public FixedString64Bytes Title;
        public FixedString64Bytes Text;
        public FixedString64Bytes Image;
        public bool IsFaceDown;
        public bool IsSideways;

        public readonly bool Equals(CardNetStruct other) {
            return Title == other.Title && Text == other.Text && Image == other.Image &&
                   IsFaceDown == other.IsFaceDown && IsSideways == other.IsSideways;
        }
    }
    
    public static readonly float DefaultCardScale  = 0.2f;
    public Card CardData            { get; set; }
    public TextMeshProUGUI TitleTMP { get; set; }
    public TextMeshProUGUI TextTMP  { get; set; }
    public bool IsFaceDown          { get; private set; } = false;
    public bool IsInHand            { get; set; } = false;
    public GameObject CardBack      { get; set; }
    public bool IsSideways          { get; set; } = false;
    public Game.Player CurrentOwner { get; set; }
    public NetworkVariable<CardNetStruct> NV_Card = new();
    
    public void Awake() {
        if (IsServer) {
            UpdateCardNV_Host();
        } else {
            NV_Card.OnValueChanged += UpdateCardLocal;
        }
    }

    public void Start() {
        CardBack = gameObject.transform.Find("CardBack").gameObject;
        TitleTMP = gameObject.GetComponentsInChildren<TextMeshProUGUI>()[0];
        TextTMP  = gameObject.GetComponentsInChildren<TextMeshProUGUI>()[1];
        string title = "";
        string text  = "";
        
        if (CardData != null) {
            title = CardData.Title.ToString();
            text  = CardData.Text.ToString();
        }
        TitleTMP.SetText(title);
        TextTMP.SetText(text);
        CardBack.GetComponent<Image>().enabled = IsFaceDown; 
        return;
    }
 
    private void UpdateCardLocal(CardNetStruct previous, CardNetStruct current) {
        if (IsFaceDown != current.IsFaceDown) {
            SetIsFaceDown(current.IsFaceDown, false);
        }
        if (IsSideways != current.IsSideways) {
            SetIsSideways(current.IsSideways, false);
        }
        TitleTMP.SetText(current.Title.ToString());
        TextTMP.SetText(current.Text.ToString());
        
        return;
    }
    
    private void UpdateCardNV_Host() {
        NV_Card.Value = new() {
            Title = CardData.Title,
            Text  = CardData.Text,
            Image = CardData.Image,
            IsFaceDown = IsFaceDown,
            IsSideways = IsSideways
        };
        return;
    }
    
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)] 
    private void UpdateCardNV_RPC(CardNetStruct nvCard) {
        CardNetStruct old = NV_Card.Value;
        NV_Card.Value = nvCard;
        UpdateCardLocal(old, nvCard);
           
    }
    
    private void UpdateCardRPC() {
        CardNetStruct nvCard = new() {
            Title = CardData.Title,
            Text  = CardData.Text,
            Image = CardData.Image,
            IsFaceDown = IsFaceDown,
            IsSideways = IsSideways
        };
        UpdateCardNV_RPC(nvCard);    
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
    
    public void SetIsFaceDown(bool faceDown, bool updateNV = true) {
        IsFaceDown = faceDown;
        if (CardBack != null) {
            CardBack.GetComponent<Image>().enabled = IsFaceDown;
        }
        if (updateNV) {
            if (IsHost) {
                UpdateCardNV_Host();
            } else {
                UpdateCardRPC();
            }
        }
        return;
    }
    
    public void SetIsSideways(bool sideways, bool updateNV = true) {
        gameObject.GetComponent<RectTransform>().SetPivotWithCounterAdjust(new(0.5f, 0.5f));
        LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.GetComponent<RectTransform>());
        if (IsSideways && !sideways) {
            gameObject.transform.Rotate(gameObject.transform.eulerAngles + new Vector3(0,0,1), 90);
            IsSideways = false;
        } else if (!IsSideways && sideways) {
            gameObject.transform.Rotate(gameObject.transform.localEulerAngles + new Vector3(0,0,1), -90);
            IsSideways = true;
        }
        if (updateNV) {
            if (IsHost) {
                UpdateCardNV_Host();
            } else {
                UpdateCardRPC();
            }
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
}