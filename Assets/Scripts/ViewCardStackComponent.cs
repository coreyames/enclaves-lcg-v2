using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static CustomMessage;
using CardNetStruct = CardComponent.CardNetStruct; 

public class ViewCardStackComponent : NetworkBehaviour, IPointerDownHandler, IMessageCardToHand {
    private static readonly string CardPrefabPath   = "Prefabs/CardPanel";
    private static readonly float CardOverlapAmount = 0.7f;
    private static readonly int PanelMargin         = 50;
    private static readonly int Spacing             = (int)(500.0f * CardOverlapAmount);
    public GameObject CardPrefab            { get; set; }
    public List<Card> Cards                 { get; set; } 
    public GameObject TopBarObject          { get; set; }
    public CardComponent CurrentHoveredCard { get; set; }
    public int HoveredCardOriginalIndex     { get; set; }
    public Game.Player Player               { get; set; }
    public string StackName                 { get; set; }
    public CardStackComponent StackRef      { get; set; }
    public bool IsHand                      { get; set; } = false;
    public NetworkList<CardNetStruct> NV_Cards = new();


    public void Awake() {
        CardPrefab = Resources.Load<GameObject>(CardPrefabPath);   
        TopBarObject = gameObject.transform.Find("TopBar").gameObject;
        return;
    }
    
    // edit actual nv from self
    private void ConvertCardListToNV() {
        NV_Cards.Clear();
        for (int i = 0; i < Cards.Count; i++) {
            Card c = Cards[i];
            NV_Cards.Add(new CardNetStruct(){
                Title = c.Title,
                Text  = c.Text,
                Image = c.Image,
                IsFaceDown = false,
                IsSideways = false
            });     
        }
        return;
    }
    
    // create new list of nv contents to be used 
    private List<CardNetStruct> ConvertCardListToStruct(List<Card> cards) {
        List<CardNetStruct> newList = new();
        for (int i = 0; i < cards.Count; i++) {
            Card c = cards[i];
            newList.Add(new CardNetStruct(){
                Title = c.Title,
                Text  = c.Text,
                Image = c.Image,
                IsFaceDown = false,
                IsSideways = false
            });     
        }
        return newList;
    }
    
    // convert direct from nv to new List<Card>
    private List<Card> ConvertNetToCardList() {
        List<Card> newCardList = new();
        for (int i = 0; i < NV_Cards.Count; i++) {
            CardNetStruct nvCard = NV_Cards[i];
            newCardList.Add(new(){
                Title = nvCard.Title,
                Text  = nvCard.Text,
                Image = nvCard.Image    
            });
        }
        return newCardList;
    }
    
    public override void OnNetworkSpawn() {
        if (IsHost) {
            ConvertCardListToNV();
        } else {
            NV_Cards.OnListChanged += UpdateCardsLocal;
        } 
        return;
    }
    
    private void UpdateCardsLocal(NetworkListEvent<CardNetStruct> e) {
        Cards = ConvertNetToCardList();
        UpdateHandUI(false);
        return;
    }
     
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void UpdateCardsNV_RPC(CardNetStruct[] list) {
        NV_Cards.Clear();
        for (int i = 0; i < list.Count<CardNetStruct>(); i++) {
            NV_Cards.Add(list[i]);
        }
        Cards = ConvertNetToCardList();
        UpdateHandUI(false); 
        return;
    }
    
    public CustomData<CustomHandData> MessageData() {
        CustomData<CustomHandData> customData = new(null);
        CustomHandData value = new() {
            stackComponent = this
        };
        customData.CustomDataValue = value;
        return customData;
    }
 
    public void Start() {
        gameObject.transform.localScale = Vector3.one * CardComponent.DefaultCardScale;
        TopBarObject.transform.Find("PlayerLabel").GetComponent<TextMeshProUGUI>().text = Player.Name;
        TopBarObject.transform.Find("StackNameLabel").GetComponent<TextMeshProUGUI>().text = StackName;
        if (IsHand) {
            Destroy(TopBarObject.transform.Find("CloseButton").gameObject);
        } else {
            TopBarObject.transform.Find("CloseButton").GetComponent<Button>().onClick.AddListener(() => {
                StackRef.StackViewIsOpen = false;
                Destroy(gameObject);
            });
        }
        UpdateHandUI(false);
        return;
    }
     
    public void HoveredCard(CustomData<CustomCardData> eventData) {
        Transform cardTransform = eventData.CustomDataValue.cardComponent.gameObject.transform;
        HoveredCardOriginalIndex = cardTransform.GetSiblingIndex();
        cardTransform.SetAsLastSibling();
        return;
    }
    
    public void ExitHoveredCard(CustomData<CustomCardData> eventData) {
        Transform cardTransform = eventData.CustomDataValue.cardComponent.gameObject.transform;
        cardTransform.SetSiblingIndex(HoveredCardOriginalIndex);
        return;
    }
    
    public void OnPointerDown(PointerEventData eventData) {
        if (eventData.pointerPressRaycast.gameObject == TopBarObject) {
            ExecuteEvents.Execute<IMessageHandToGame>(Game.BoardGameObject, eventData, (x,y)=>x.SelectedHand(MessageData()));
        }
        return;        
    }
    
    public int AddCard(Card card) {
        Cards.Add(card);
        if (!IsHand) {
            StackRef.PlaceOnTop(card);
        }
        UpdateHandUI();
        return Cards.Count;
    }
    
    public int AddCards(List<Card> cards) {
        Cards.AddRange(cards);
        if (!IsHand) {
            cards.ForEach((c) => StackRef.PlaceOnTop(c));
        }
        UpdateHandUI();
        return Cards.Count;
    }
    
    public void RemoveCard(Card card) {
        Cards.Remove(card);
        if (!IsHand) {
            StackRef.Cards.Remove(card);
            StackRef.UpdateStackUI();
        }
        UpdateHandUI();
        return;
    }
   
    public void ResizeHandPanel() {
        var n = Cards.Count - 1.0f;
        if (n < 0) n = 0;
        float width = 500.0f + (n * 350.0f) + 100.0f;
        gameObject.GetComponent<RectTransform>().sizeDelta = new(width, 800.0f);
        TopBarObject.GetComponent<RectTransform>().sizeDelta = new(width, 50.0f);
        return;
    }

    public void UpdateHandUI(bool updateNV = true) {
        if (updateNV) {
            if (IsHost) {
                ConvertCardListToNV();
            } else {
                UpdateCardsNV_RPC(ConvertCardListToStruct(Cards).ToArray());
            } 
        }
        
        CardComponent[] oldCards = gameObject.GetComponentsInChildren<CardComponent>();
        for (int c = 0; c < oldCards.Length; c ++) {
            Destroy(oldCards[c].gameObject);
        }
        for (int i = 0; i < Cards.Count; i++) {
            
            GameObject newCardObject = Instantiate(CardPrefab);
            CardComponent cardComponent = newCardObject.GetComponent<CardComponent>();
            
            cardComponent.gameObject.transform.Find("CardBack").gameObject.GetComponent<Image>().enabled = false;
            cardComponent.CardData = Cards[i];
            cardComponent.IsInHand = true;
            cardComponent.CurrentOwner = Player;

            newCardObject.transform.SetParent(gameObject.transform);
            newCardObject.transform.localScale = Vector3.one;
            newCardObject.transform.localPosition = new(PanelMargin + (i*Spacing),-PanelMargin);
        }
        ResizeHandPanel();
        return;
    }
}