using UnityEngine;

public class PassaroInimigo : MonoBehaviour
{
    public Transform pontoA;
    public Transform pontoB;

    public float velocidade = 2f;

    private Transform alvo;

    private SpriteRenderer sprite;

    void Start()
    {
        alvo = pontoB;
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            alvo.position,
            velocidade * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, alvo.position) < 0.1f)
        {
            if (alvo == pontoB)
            {
                alvo = pontoA;
                sprite.flipX = true;
            }
            else
            {
                alvo = pontoB;
                sprite.flipX = false;
            }
        }
    }

}