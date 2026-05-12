using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ConstructorMenu : MonoBehaviour
{
    [Header("Главное меню и панель конструктора")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject constructorPanel;

    [Header("Кнопки выбора корпуса")]
    [SerializeField] private Button body1Button;
    [SerializeField] private Button body2Button;
    [SerializeField] private Button body3Button; // Новая кнопка

    [Header("Подсветка выбранного корпуса")]
    [SerializeField] private Image body1Highlight;
    [SerializeField] private Image body2Highlight;
    [SerializeField] private Image body3Highlight; // Новая подсветка

    [Header("Контейнеры с кнопками оружия")]
    [SerializeField] private GameObject weaponsForBody1;
    [SerializeField] private GameObject weaponsForBody2;
    [SerializeField] private GameObject weaponsForBody3; // Новый контейнер

    [Header("Игровая сцена")]
    [SerializeField] private string gameSceneName = "GameScene";

    private void Start()
    {
        constructorPanel.SetActive(false);
        weaponsForBody1.SetActive(false);
        weaponsForBody2.SetActive(false);
        weaponsForBody3.SetActive(false); // Скрыть новый контейнер по умолчанию

        if (body1Button != null)
            body1Button.onClick.AddListener(() => SelectBody(GameData.BodyType.Body1));
        if (body2Button != null)
            body2Button.onClick.AddListener(() => SelectBody(GameData.BodyType.Body2));
        if (body3Button != null) // Новая кнопка
            body3Button.onClick.AddListener(() => SelectBody(GameData.BodyType.Body3));
    }

    public void OpenConstructor()
    {
        GameData.Reset();
        mainMenuPanel.SetActive(false);
        constructorPanel.SetActive(true);

        weaponsForBody1.SetActive(false);
        weaponsForBody2.SetActive(false);
        weaponsForBody3.SetActive(false);

        if (body1Highlight != null) body1Highlight.enabled = false;
        if (body2Highlight != null) body2Highlight.enabled = false;
        if (body3Highlight != null) body3Highlight.enabled = false;
    }

    private void SelectBody(GameData.BodyType body)
    {
        GameData.SelectedBody = body;
        GameData.SelectedWeapon = GameData.WeaponType.None;

        // Показываем только контейнер с оружием для выбранного корпуса
        weaponsForBody1.SetActive(body == GameData.BodyType.Body1);
        weaponsForBody2.SetActive(body == GameData.BodyType.Body2);
        weaponsForBody3.SetActive(body == GameData.BodyType.Body3); // Новый контейнер

        // Обновляем подсветку
        if (body1Highlight != null) body1Highlight.enabled = (body == GameData.BodyType.Body1);
        if (body2Highlight != null) body2Highlight.enabled = (body == GameData.BodyType.Body2);
        if (body3Highlight != null) body3Highlight.enabled = (body == GameData.BodyType.Body3); // Новая подсветка
    }

    // === Кнопки оружия для Body1 ===
    public void SelectVerticalBlade()
    {
        GameData.SelectedWeapon = GameData.WeaponType.VerticalBlade;
        LoadGameScene();
    }

    public void SelectHorizontalBlade()
    {
        GameData.SelectedWeapon = GameData.WeaponType.HorizontalBlade;
        LoadGameScene();
    }

    // === Кнопки оружия для Body2 ===
    public void SelectBucket()
    {
        GameData.SelectedWeapon = GameData.WeaponType.Bucket;
        LoadGameScene();
    }

    public void SelectHammer()
    {
        GameData.SelectedWeapon = GameData.WeaponType.Hammer;
        LoadGameScene();
    }

    // === Кнопки оружия для Body3 (новые) ===
    public void SelectStick()
    {
        Debug.Log("Выбрана палка");
        GameData.SelectedWeapon = GameData.WeaponType.Stick;
        Debug.Log($"SelectedWeapon установлен в: {GameData.SelectedWeapon}");
        Debug.Log($"SelectedBody: {GameData.SelectedBody}");
        LoadGameScene();
    }

    public void SelectRam()
    {
        Debug.Log("Выбран таран");
        GameData.SelectedWeapon = GameData.WeaponType.Ram;
        LoadGameScene();
    }

    private void LoadGameScene()
    {
        Debug.Log($"LoadGameScene вызван, пробую загрузить сцену: {gameSceneName}");
        Debug.Log($"CanStreamedLevelBeLoaded: {Application.CanStreamedLevelBeLoaded(gameSceneName)}");

        if (Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            Debug.Log($"Загружаем сцену: {gameSceneName}");
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogError($"Сцена '{gameSceneName}' не найдена в Build Settings!");
        }
    }
}