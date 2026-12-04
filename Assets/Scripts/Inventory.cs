using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public int gold = 0;

    public TMP_Text keyText;
    public TMP_Text goldText;
    void Start()   // 이 함수를 새로 추가
    {
        keys = GameData.keys;
        keyText.text = "열쇠 " + keys;
        gold = GameData.gold;
        goldText.text = "골드 " + gold;
    }


    public void AddKey()
    {
        keys += 1;
        GameData.keys = keys;   // 이 줄 추가
        keyText.text = "열쇠 " + keys;
    }

    public void AddGold(int amount)
    {
        gold += 1;
        GameData.gold = gold;   // 이 줄 추가
        goldText.text = "골드 " + gold;
    }





}