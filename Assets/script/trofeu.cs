using UnityEngine;

public class TrofeuFinal : MonoBehaviour
{
    public Transform spawnPoint;
    public float tempoRespawn = 1.5f;

    private bool ativado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !ativado)
        {
            ativado = true;

            PlayerController player = collision.GetComponent<PlayerController>();

            if (player != null)
            {
                StartCoroutine(VoltarProSpawn(player));
            }
        }
    }

    System.Collections.IEnumerator VoltarProSpawn(PlayerController player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Animator anim = player.GetComponent<Animator>();

        // para o player
        rb.linearVelocity = Vector2.zero;

        // toca animação de morte
        anim.Play("jogador-morte");

        // espera
        yield return new WaitForSeconds(tempoRespawn);

        // volta pro spawn
        player.transform.position = spawnPoint.position;

        ativado = false;
    }
}