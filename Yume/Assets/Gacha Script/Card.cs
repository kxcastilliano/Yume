using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Card : MonoBehaviour
{
    [SerializeField] private Image merchandise;
    [SerializeField] private TextMeshProUGUI merchname;
    public CardInfo merch;
    // Start is called before the first frame update
    void Start()
    {
        if( merch != null) {
            merchandise.sprite = merch.merch;
            merchname.text = merch.Name;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Start();
    }
}
