using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using HandleDrawEventData = DeckClickMenuPanel.HandleDrawEventData; 
using static CustomMessage;
using System;
using Unity.Netcode;

public class CardStackComponent : NetworkBehaviour, IPointerClickHandler, IEquatable<CardStackComponent> { 
    public CardComponent TopCard     { get; set; }
    public GameObject CountPanel     { get; set; }
    public GameObject CountTMPObject { get; set; }
    public GameObject CardPrefab     { get; set; }
    public Vector3 CardLocalLocation { get; set; }
    public bool StackViewIsOpen      { get; set; } = false;
    
    //index is # from top if ordered
    public List<Card> Cards { get; private set; }
    public void SetCards(List<Card> _cards) { 
        Cards = _cards;
        UpdateStackUI();
        return;
    }
    public void InitCards(List<Card> _cards) { 
        Cards = _cards;
        return;
    }
    
    public bool IsTopCardFaceDown { get; private set; } = false;
    public Game.Player Player { get; private set; }

    public void InitTopCardFaceDown(bool toSet) {
        IsTopCardFaceDown = toSet;
        return;
    }
    
    public void FlipTopCard() {
        TopCard.SetIsFaceDown(!IsTopCardFaceDown);
        IsTopCardFaceDown = !IsTopCardFaceDown;
        return;
    } 
    
    public void Awake() {
        TopCard = gameObject.GetComponentInChildren<CardComponent>();
        return;
    }
    
    public void Start() {
        CardPrefab = Game.BoardGameObject.GetComponent<Game>().CardPrefab;
        Player = Game.BoardGameObject.GetComponent<Game>().FindPlayerFromStack(this);
        CountPanel = gameObject.transform.Find("CountPanel").gameObject;
        CountTMPObject = CountPanel.transform.Find("CountTMP").gameObject;
        CardLocalLocation = TopCard.gameObject.transform.localPosition;
        Cards ??= new List<Card>();
        UpdateStackUI();
        return;
    }
    
    // done in place - copy if needed before shuffling
    public void Shuffle() {
        for (int i = Cards.Count - 1; i > 0; i--) {
            Card ci = Cards[i];
            int j = UnityEngine.Random.Range(0, i);
            Cards[i] = Cards[j];
            Cards[j] = ci;    
        }
        UpdateStackUI();
        return;
    }
        
    // various convenience access methods
    public Card Top() {
        return ViewCard(0);
    }
    
    public Card ViewCard(int index) {
        Card card = null;
        if (index < Cards.Count) {
            card = Cards[index];
        }
        return card;
    }
    
    public Card RemoveCard(int index) {
        if (index >= Cards.Count) {
            return null;
        }
        Card card = Cards[index];
        Cards.RemoveAt(index);
        UpdateStackUI();
        return card;
    }

    public Card TakeTopCard() {
        return RemoveCard(0);
    }
    
    public List<Card> Draw(int n) {
        if (n > 0) {
            List<Card> drawnCards = Cards.Take(n).Cast<Card>().ToList();
            Cards.RemoveRange(0, n);
            UpdateStackUI();
            return drawnCards;
        } else {
            return new List<Card>();
        }
    }
    
    public void InsertCard(int index, Card card) {
        Cards.Insert(index, card);    
        UpdateStackUI(); 
        return;
    }
    
    public void PlaceOnTop(Card card) {
        Cards.Insert(0, card);    
        UpdateStackUI();
        return;
    }
    
    public void PlaceOnBottom(Card card) {
        Cards.Insert(Cards.Count-1, card);    
        UpdateStackUI();
        return;
    }
     
    public void UpdateStackUI() {
        if (TopCard != null) {
            Destroy(TopCard.gameObject);
        }
        GameObject newCardObject = Instantiate(CardPrefab);
        newCardObject.transform.localScale = Vector3.one * CardComponent.DefaultCardScale;
        newCardObject.transform.SetParent(gameObject.transform);
        newCardObject.transform.localPosition = CardLocalLocation;
        TopCard = newCardObject.GetComponent<CardComponent>();
        TopCard.SetIsFaceDown(IsTopCardFaceDown);
        TopCard.CurrentOwner = Player;
        if (Cards.Count > 0) {
            TopCard.gameObject.SetActive(true);
            TopCard.CardData = Cards[0];
        } else {
            TopCard.gameObject.SetActive(false);
        }
        if (CountTMPObject != null) {
            CountTMPObject.GetComponent<TextMeshProUGUI>().SetText(""+Cards.Count);
        }
        return;
    }
   
    private CustomData<CustomStackData> MessageData(PointerEventData eventData) {    
        CustomData<CustomStackData> customData = new(null);
        CustomStackData value = new() {
            stackComponent = this,
            position = eventData.position,
        };
        if (eventData is HandleDrawEventData data) {
            value.drawCount = data.DrawCount;
        }
        customData.CustomDataValue = value;
        return customData;
    } 
  
    // this is most often actually called in cardcomp's onclick, when it is a TopCard
    // or when a draw action is sent back from a menu
    public void OnPointerClick(PointerEventData eventData) {
        if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount == 2 && !gameObject.name.Contains("Discard")) {
            if ( eventData is HandleDrawEventData data && data.DrawCount <= Cards.Count) {
                ExecuteEvents.Execute<IMessageCardToGame>(Game.BoardGameObject, data, (x,y)=>x.CardDrawn(MessageData(data)));
            }
        } else if (eventData.button == PointerEventData.InputButton.Right && gameObject.name.Contains("Deck")) {
            ExecuteEvents.Execute<IMessageCardToGame>(Game.BoardGameObject, eventData, (x,y)=>x.RightClickDeck(MessageData(eventData))); 
        } else if (eventData.button == PointerEventData.InputButton.Right && gameObject.name.Contains("Discard")) {
            ExecuteEvents.Execute<IMessageCardToGame>(Game.BoardGameObject, eventData, (x,y)=>x.RightClickDiscard(MessageData(eventData)));    
        }
        return;
    }

    public bool Equals(CardStackComponent other) {
        return false;
    }
}