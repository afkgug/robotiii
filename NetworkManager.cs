using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using TMPro; // Добавляем пространство имён для TextMeshPro

public class NetworkManager : MonoBehaviourPunCallbacks
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private TextMeshProUGUI playersCountText; // Ссылка на компонент TMP
    private bool _isSceneLoaded = false;
    private bool _isPlayerCreated = false;

    private void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
    }

    public override void OnJoinedRoom()
    {
        if (PhotonNetwork.InRoom && _isSceneLoaded && !_isPlayerCreated)
        {
            CreatePlayer();
            _isPlayerCreated = true;
        }
        UpdatePlayerList(); // Обновляем при присоединении к комнате
    }

    private void OnLevelWasLoaded(int level)
    {
        _isSceneLoaded = true;

        if (PhotonNetwork.InRoom && !_isPlayerCreated)
        {
            CreatePlayer();
            _isPlayerCreated = true;
        }

        UpdatePlayerList(); // Обновляем при загрузке уровня
    }

    private void CreatePlayer()
    {
        if (!PhotonNetwork.InRoom)
        {
            Debug.LogError("Попытка создать игрока вне комнаты!");
            return;
        }

        Vector3 spawnPosition = new Vector3(
            Random.Range(-5f, 5f),
            2f,
            Random.Range(-5f, 5f)
        );

        PhotonNetwork.Instantiate(
            playerPrefab.name,
            spawnPosition,
            Quaternion.identity
        );
        Debug.Log($"Игрок создан: {PhotonNetwork.NickName}");
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log($"Игрок {newPlayer.NickName} присоединился!");
        UpdatePlayerList();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.Log($"Игрок {otherPlayer.NickName} вышел!");
        UpdatePlayerList();
    }

    private void UpdatePlayerList()
    {
        // Обновляем текстовое поле
        if (playersCountText != null && PhotonNetwork.CurrentRoom != null)
        {
            int currentPlayers = PhotonNetwork.PlayerList.Length;
            int maxPlayers = PhotonNetwork.CurrentRoom.MaxPlayers;
            playersCountText.text = $"{currentPlayers}/{maxPlayers}";
        }

        // Оставьте логирование для отладки
        foreach (var player in PhotonNetwork.PlayerList)
        {
            Debug.Log($"Игрок в комнате: {player.NickName}");
        }
    }

    public override void OnLeftRoom()
    {
        _isPlayerCreated = false;
        PhotonNetwork.DestroyAll();
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        PhotonNetwork.LeaveRoom();
    }
}