using UnityEngine;
using static Item;

public class Item : MonoBehaviour
{

          public enum ItemID
          {
              wheat,//小麦
              Choco,//チョコ
              Cake,//ケーキ
              Braed,//パン
              Cookie,//クッキー
              dumpling,//団子
              Creampuff,//シュークリーム
              Macaron,//マカロン
              Pudding,//プリン
              flour,//小麦粉
              water,//水
              egg,//卵
              milk,//乳
              butter,//バター
              suger,//砂糖
              meringue,//メレンゲ
              strawberry,//苺
              Jam,//ジャム
              Kiji,//生地
              SweetBread,//菓子パン
              JamBread,//ジャムパン
              solt,//塩


              None = 9999,
          } 

    public ItemID itemID;

    //アイテムの種類を取得する
    public ItemID GetItemID()
    {
        return itemID;
    }

    public void SetItemID(ItemID id)
    {
        itemID = id;
    }
}
