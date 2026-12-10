using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{

    // 所持金
    [SerializeField] private int money = 0;

    // 素材の値段
    private Dictionary<Item.ItemID, int> sellPrices =
        new Dictionary<Item.ItemID, int>()
    {
        { Item.ItemID.wheat, 3 },     //小麦
        { Item.ItemID.choco, 3 },     //チョコ
        { Item.ItemID.Cake, 20 },     //ケーキ
        { Item.ItemID.Braed, 20 },     //パン
        { Item.ItemID.Cookie, 20 },    //クッキー
        { Item.ItemID.Dumpling, 30 },   //団子
        { Item.ItemID.Creampuff, 30 }, //シュークリーム
        { Item.ItemID.Macaron, 30 },   //マカロン
        { Item.ItemID.Pudding, 50 },   //プリン
    };

    // 所持金を取得
    public int GetMoney()
    {
        return money;
    }

    public void AddMoney(int amount)
    {
        money += amount;
        Debug.Log("現在の所持金：" + money);
    }

    // 売却価格を取得
    public int GetSellPrice(Item.ItemID id)
    {
        if (sellPrices.ContainsKey(id))
        {
            return sellPrices[id];
        }

        return 0;
    }
}