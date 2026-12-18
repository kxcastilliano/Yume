using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class GachaManager : MonoBehaviour
{
    [SerializeField] private Gacharate[] gacha;
    [SerializeField] private Transform parent, pos;
    [SerializeField] private GameObject merchCardGo;
    GameObject merchCard;
    Card cards;
    public void Gacha()
    {
if (merchCard == null)
        {
            merchCard = Instantiate(merchCardGo, pos.position, Quaternion.identity) as GameObject;
            merchCard.transform.SetParent(parent);
            merchCard.transform.localScale = new Vector3(1, 1, 1);
            cards = merchCard.GetComponent<Card>();

            int rnd = UnityEngine.Random.Range(1, 101);
            for (int i = 0; i < gacha.Length; i++) 
            { 
                if (rnd <= gacha[i].rate)
                {
                    cards.merch = Reward(gacha[i].rarity);
                    return;
                }
                   
            }
        }


    }

    CardInfo Reward (string rarity)
    {
        Gacharate gr = Array.Find(gacha, rt => rt.rarity == rarity);
        CardInfo[] reward = gr.reward;

        int rnd = UnityEngine.Random.Range(0, reward.Length);
        return reward[rnd];
    }
}
