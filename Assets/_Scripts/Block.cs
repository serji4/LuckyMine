using System;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int points = 10;

    int currentHealth;
    bool isDead;

    // Lo escucha el GameManager; envía los puntos del bloque destruido
    public static event Action<int> OnBlockDestroyed;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    // Lo llama el jugador al golpear el bloque
    public void TakeHit(int damage)
    {
        // Evita destruir dos veces si llegan golpes en el mismo frame
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log("Minando!");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        OnBlockDestroyed?.Invoke(points);
        Destroy(gameObject);
    }
}