using System;
using UnityEngine;

public class PlayerEnergy : MonoBehaviour
{
    [SerializeField] private int maxEnergy = 20;
    [SerializeField] private int energyPerHit = 1;

    private int currentEnergy;

    public bool IsDepleted => currentEnergy <= 0;

    // (energía actual, energía máxima)
    public static event Action<int, int> OnEnergyChanged;
    public static event Action OnEnergyDepleted;

    private void Awake()
    {
        currentEnergy = maxEnergy;
    }

    private void Start()
    {
        // En Start para que los suscriptores (OnEnable) ya estén escuchando
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }

    public void SpendEnergy()
    {
        if (IsDepleted) return;

        currentEnergy = Mathf.Max(0, currentEnergy - energyPerHit);
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);

        if (IsDepleted)
        {
            OnEnergyDepleted?.Invoke();
        }
    }
}
