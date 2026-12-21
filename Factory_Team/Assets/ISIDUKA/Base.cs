using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{

    // 所持金
    [SerializeField] private int money = 10;
    // 現在のレベル
    [SerializeField] private int level = 1;
    // 累計獲得金額
    [SerializeField] private int total_money = 0;

    // レベルごとの目標金額
    [SerializeField]
    private int[] levelTargets =
    {
    10,
    30,
    60,
    100,
    150
};
    // 素材の値段
    private Dictionary<Item.ItemID, int> sellPrices =
        new Dictionary<Item.ItemID, int>()
    {
        { Item.ItemID.wheat, 3 },     //小麦
        { Item.ItemID.choco, 3 },     //チョコ
        { Item.ItemID.Cake, 20 },     //ケーキ
        { Item.ItemID.Bread, 20 },     //パン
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
        if (amount <= 0) return;

        money += amount;
        total_money += amount;

        // 確認用ログ
        Debug.Log("獲得金額：" + amount);
        Debug.Log("累計獲得金額：" + total_money);
        Debug.Log("現在のレベル：" + level);
        Debug.Log("次の目標金額：" + levelTargets[level - 1]);

        // レベルアップ判定
        while (level <= levelTargets.Length &&
               total_money >= levelTargets[level - 1])
        {
            level++;
            Debug.Log("レベルアップ！ 現在のレベル：" + level);
        }

        Debug.Log("現在の所持金：" + money);
    }

    // 設置時にお金を減らす
    public bool TrySpendMoney(int amount)
    {
        // お金がない場合
        if (money < amount)
        {
            Debug.Log("お金が足りません！");
            return false;
        }

        money -= amount;

        Debug.Log("購入！ 残り所持金：" + money);

        return true;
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

    // 現在のレベルを取得
    public int GetLevel()
    {
        return level;
    }
    // レベルアップゲージの進行度を取得
    public float GetLevelProgress()
    {
        // 最大レベルに到達している場合
        if (level > levelTargets.Length)
        {
            return 1f;
        }

        // 現在レベルの目標金額
        int currentTarget = levelTargets[level - 1];

        // 現在レベルの開始金額
        int previousTarget = 0;

        if (level > 1)
        {
            previousTarget = levelTargets[level - 2];
        }

        // 進行度を計算
        float progress =
            (float)(total_money - previousTarget)
            / (currentTarget - previousTarget);

        return Mathf.Clamp01(progress);
    }
}