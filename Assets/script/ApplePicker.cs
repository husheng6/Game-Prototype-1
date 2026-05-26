using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ApplePicker : MonoBehaviour
{
    public GameObject basketPrefab;
    public int numBaskets = 3;
    public float basketBottomY = -14f;
    public float basketSpacingY = 2f;
    public List<GameObject> basketList;

    void Start()
    {
        SfxManager.EnsureInstance();
        basketList = new List<GameObject>();
        for (int i = 0; i < numBaskets; i++)
        {
            GameObject tBasketGO = Instantiate(basketPrefab);
            Vector3 pos = Vector3.zero;
            pos.y = basketBottomY + (basketSpacingY * i);
            tBasketGO.transform.position = pos;
            basketList.Add(tBasketGO);
        }
    }

    void Update()
    {
        // 篮子全部消失 → 跳结束界面
        if (basketList.Count <= 0)
        {
            SceneManager.LoadScene("GameOverScene");
        }
    }

    // 篮子被销毁时调用
    public void BasketDestroyed(GameObject basket)
    {
        basketList.Remove(basket);
    }

    public void AppleDestroyed()
    {
        SfxManager.EnsureInstance().PlayMissApple();
        foreach (GameObject tGO in GameObject.FindGameObjectsWithTag("Apple"))
            Destroy(tGO);

        if (basketList == null || basketList.Count == 0)
            return;

        GameObject selectedBasket = basketList[basketList.Count - 1];
        basketList.Remove(selectedBasket);
        Destroy(selectedBasket);
    }
}