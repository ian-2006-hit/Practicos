using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class rebote222 : MonoBehaviour
{
    public float velocidad = 8f;

    void Update()
    {
        float movimiento = 0;

        if (Input.GetKey(KeyCode.A))
            movimiento = -1;

        if (Input.GetKey(KeyCode.D))
            movimiento = 1;

        transform.Translate(Vector2.right * movimiento * velocidad * Time.deltaTime);
    }
}
