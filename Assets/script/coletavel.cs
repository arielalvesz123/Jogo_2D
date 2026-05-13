using UnityEngine;

public class Coletavel : MonoBehaviour
{
    public GameObject explosaoPrefab;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Cria a explosão na posição da maçã
            GameObject explosao = Instantiate(
                explosaoPrefab,
                transform.position,
                Quaternion.identity
            );

            // Destroi a explosão depois de 1 segundo
            Destroy(explosao, 1f);

            // Destroi a maçã
            Destroy(gameObject);
        }
    }
}