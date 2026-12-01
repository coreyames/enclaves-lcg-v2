using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DeckClickMenuPanel : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler {
    public Button DrawButton { get; set; }
    public TMP_InputField DrawValueTMP { get; set; }
    public Button ViewContentsButton { get; set; }
    public Button ShuffleButton { get; set; }
    public Button ToDiscardButton { get; set; }
    public TMP_InputField DiscardValueTMP { get; set; }
    public Button FlipTopButton { get; set; }
    public Button DiscardShuffleButton { get; set; }
    public CardStackComponent TargetDiscard { get; set; }
    public ViewCardStackComponent TargetHand { get; set; }
    public CardStackComponent ParentDeck { get; set; }
    public GameObject ViewCardStackPrefab { get; set; }
    
    public void Awake() {
        DrawButton           = GameObject.Find("DrawButton").GetComponent<Button>();
        ViewContentsButton   = GameObject.Find("ContentsButton").GetComponent<Button>();
        ShuffleButton        = GameObject.Find("ShuffleButton").GetComponent<Button>();
        ToDiscardButton      = GameObject.Find("ToDiscardButton").GetComponent<Button>();
        FlipTopButton        = GameObject.Find("FlipTopButton").GetComponent<Button>();
        DiscardShuffleButton = GameObject.Find("DiscardShuffleButton").GetComponent<Button>();
        DrawValueTMP         = DrawButton.gameObject.transform.Find("InputValue").GetComponent<TMP_InputField>();
        DiscardValueTMP      = DrawButton.gameObject.transform.Find("InputValue").GetComponent<TMP_InputField>();
        ViewCardStackPrefab  = Game.BoardGameObject.GetComponent<Game>().ViewCardStackPrefab;
         
    }
    
    public void Start() {
        if (TargetDiscard == null ) {
            Debug.Log("discard target missing");   
        }
        else if (TargetHand == null) {
            Debug.Log("hand target missing");
        } else if (ParentDeck == null) {
            Debug.Log("parent deck reference missing");
        }
        
        DrawButton.onClick.AddListener(() => {
            HandleDraw();
        });
        ViewContentsButton.onClick.AddListener(() => {
            HandleViewContents();
        });
        ShuffleButton.onClick.AddListener(() => {
            HandleShuffle();
        });
        ToDiscardButton.onClick.AddListener(() => {
            HandleDraw();
        });
        FlipTopButton.onClick.AddListener(() => {
            HandleToDiscard();
        });
        DiscardShuffleButton.onClick.AddListener(() => {
            HandleShuffleWithDiscard();
        });
        return;
    }
    
    public void OnPointerClick(PointerEventData eventData) {
        Debug.Log("hello");
    }

    public void OnPointerDown(PointerEventData eventData) {
        return;
    }

    public void OnPointerUp(PointerEventData eventData) {
        return;
    }
    
    public class HandleDrawEventData : PointerEventData {
        public int DrawCount { get; set; } = 0; 
        public HandleDrawEventData(EventSystem eventSystem) : base(eventSystem) {}
    }
    
    public void HandleDraw() {
        Debug.Log(DrawValueTMP.text);
        int drawCount =  int.Parse(DrawValueTMP.text.Trim());
        HandleDrawEventData eventData = new(null)
        {
            button = PointerEventData.InputButton.Left,
            clickCount = 2
        
        };
        if (drawCount > 0) {
            eventData.DrawCount = drawCount;
        }
        ParentDeck.OnPointerClick(eventData);
        return;
    }
    
    public void HandleViewContents() {
        GameObject viewStackObject = Instantiate(ViewCardStackPrefab);
        viewStackObject.transform.SetParent(Game.BoardGameObject.transform);
        viewStackObject.transform.localPosition = gameObject.transform.localPosition;
        viewStackObject.GetComponent<ViewCardStackComponent>().Cards = ParentDeck.Cards
            .ConvertAll(Game.BoardGameObject.GetComponent<Game>().CloneCardsListFunc);
        return;
    }
    
    public void HandleShuffle() {
        
        return;
    }
    
    public void HandleToDiscard() {
        return;    
    }
    
    public void HandleFlipTop() {
        return;
    }
    
    public void HandleShuffleWithDiscard() {
        return;
    }    
}