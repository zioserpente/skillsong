using UnityEngine;
using UnityEngine.UI;

public class BatteryUIManager : MonoBehaviour
{
    [SerializeField] private Image[] batteryImages;
    private int currentEnergy=3;
    private const int maxEnergy = 3;
    private void Start()
    {
        UpdateBatteryUI();
    }

    public void IncreaseEnergy(int amount)
    {
        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0, maxEnergy);
        UpdateBatteryUI();
    }

    public void DecreaseEnergy(int amount)
    {
        currentEnergy = Mathf.Clamp(currentEnergy - amount, 0, maxEnergy);
        UpdateBatteryUI();
    }

    private void UpdateBatteryUI()
    {
        for (int i = 0; i < batteryImages.Length; i++)
        {
            batteryImages[i].enabled = i < (currentEnergy+1);
        }
        // print(currentEnergy);
    }

    public bool HasEnergy()
    {
        return currentEnergy > 0;
    }
    public int getEnergy(){
        return currentEnergy;
    }
}
