using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [Header("Префабы для Body1")]
    [SerializeField] private GameObject carBody1_VerticalBlade;
    [SerializeField] private GameObject carBody1_HorizontalBlade;

    [Header("Префабы для Body2")]
    [SerializeField] private GameObject carBody2_Bucket;
    [SerializeField] private GameObject carBody2_Hammer;

    [Header("Префабы для Body3 (новые)")]
    [SerializeField] private GameObject carBody3_Stick;    // Машина с палкой
    [SerializeField] private GameObject carBody3_Ram;      // Машина с тараном/машиной

    [SerializeField] private Transform spawnPoint;

    private void Start()
    {
        Debug.Log($"Выбрано: Body={GameData.SelectedBody}, Weapon={GameData.SelectedWeapon}");

        // Принудительно выведем ВСЕ поля
        Debug.Log($"=== ПРОВЕРКА ВСЕХ ПОЛЕЙ ===");
        Debug.Log($"carBody1_VerticalBlade: {(carBody1_VerticalBlade != null ? carBody1_VerticalBlade.name : "NULL")}");
        Debug.Log($"carBody1_HorizontalBlade: {(carBody1_HorizontalBlade != null ? carBody1_HorizontalBlade.name : "NULL")}");
        Debug.Log($"carBody2_Bucket: {(carBody2_Bucket != null ? carBody2_Bucket.name : "NULL")}");
        Debug.Log($"carBody2_Hammer: {(carBody2_Hammer != null ? carBody2_Hammer.name : "NULL")}");
        Debug.Log($"carBody3_Stick: {(carBody3_Stick != null ? carBody3_Stick.name : "NULL")}");
        Debug.Log($"carBody3_Ram: {(carBody3_Ram != null ? carBody3_Ram.name : "NULL")}");

        GameObject prefab = GetSelectedPrefab();
        Debug.Log($"GetSelectedPrefab вернул: {(prefab != null ? prefab.name : "NULL")}");

        if (prefab != null)
        {
            GameObject spawned = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            spawned.SetActive(true);
            Debug.Log($"Заспавнен: {spawned.name}");
        }

        GameData.Reset();
    }

    private GameObject GetSelectedPrefab()
    {
        // Body1
        if (GameData.SelectedBody == GameData.BodyType.Body1)
        {
            if (GameData.SelectedWeapon == GameData.WeaponType.VerticalBlade) return carBody1_VerticalBlade;
            if (GameData.SelectedWeapon == GameData.WeaponType.HorizontalBlade) return carBody1_HorizontalBlade;
        }
        // Body2
        else if (GameData.SelectedBody == GameData.BodyType.Body2)
        {
            if (GameData.SelectedWeapon == GameData.WeaponType.Bucket) return carBody2_Bucket;
            if (GameData.SelectedWeapon == GameData.WeaponType.Hammer) return carBody2_Hammer;
        }
        // Body3 (новые варианты)
        else if (GameData.SelectedBody == GameData.BodyType.Body3)
        {
            if (GameData.SelectedWeapon == GameData.WeaponType.Stick) return carBody3_Stick;
            if (GameData.SelectedWeapon == GameData.WeaponType.Ram) return carBody3_Ram;
        }

        return null;
    }
}