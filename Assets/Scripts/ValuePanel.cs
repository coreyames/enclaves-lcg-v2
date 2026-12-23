using TMPro;
using Unity.Netcode;
using UnityEngine.UI;

public class ValuePanel : NetworkBehaviour {
    private Button plus;
    private Button minus;
    private TextMeshProUGUI valueTMP;
    private int value;

    public void Start() {
        Button[] buttons = GetComponentsInChildren<Button>();
        plus = buttons[0];
        plus.onClick.AddListener(OnClickPlus);
        minus = buttons[1];
        minus.onClick.AddListener(OnClickMinus);
        valueTMP = GetComponentInChildren<TextMeshProUGUI>();
    }

    public int SetValue(int _value, bool updateNV = true) {
        int old = value;
        value = _value;
        valueTMP.SetText(""+value);
        if (updateNV) {
            if (IsHost) {
                gameObject.transform.parent.GetComponent<ResourceCountsComponent>().UpdateCountsNV_Host();        
            } else {
                gameObject.transform.parent.GetComponent<ResourceCountsComponent>().UpdateCountsRPC();
            }
        } 
        return old;
    }
 
    public int GetValue() {
        return value;
    }
    
    private void OnClickPlus() {
        value++;
        SetValue(value);              
        return;
    }

    private void OnClickMinus() {
        value--;
        SetValue(value);       
        return;
    }
}