using UnityEngine;
using static Item;

public class Item : MonoBehaviour
{

          public enum ItemID
          {
              wheat,//小麦
              flour,//小麦粉
              custard,//カスタード
              solt,//塩
        　　　choco,//チョコ
              water,//水
              egg,//卵
              milk,//乳
              butter,//バター
              suger,//砂糖
              strawberry,//苺


              Cookie,//クッキー
              Dumpling,//団子
              Creampuff,//シュークリーム
              Macaron,//マカロン
              Pudding,//プリン
              Jam,//ジャム
              Kiji,//生地
              SweetBread,//菓子パン
              JamBread,//ジャムパン
              Cake,//ケーキ
            　Bread,//パン
              StrawberryMilk,//苺ミルク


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
