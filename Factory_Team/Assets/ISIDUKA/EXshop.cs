using UnityEngine;

public class EXshop : Machine_Base
{
    [SerializeField] private Base baseManager;

    // アイテムを受け取る処理
    public override bool Recive_Item(Item item)
    {
        if (item == null)
        {
            Debug.Log("受け取ったアイテムがnullです");
            return false;
        }

        Debug.Log("売却機がアイテムを受け取りました：" + item.name);

        // アイテムIDから売却価格を取得
        int price = baseManager.GetSellPrice(item.itemID);

        // 所持金に加算
        baseManager.AddMoney(price);

        Debug.Log(item.itemID + " を " + price + " 円で売却！");

        // アイテムを削除
        Destroy(item.gameObject);

        return true;
    }
}