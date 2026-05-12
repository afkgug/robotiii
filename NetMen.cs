using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkManagerr : MonoBehaviourPunCallbacks
{
    public static NetworkManagerr Instance;
    private string generatedRoomCode;

    void Awake()
    {
        if (Instance == null) Instance = this;
        ConnectToPhoton();
        DontDestroyOnLoad(gameObject); // Сохраняем между сценами
        PhotonNetwork.AutomaticallySyncScene = true;
    }

    void ConnectToPhoton()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }

    public void CreateRoom()
    {
        generatedRoomCode = GenerateRoomCode();
        RoomOptions options = new RoomOptions();
        options.MaxPlayers = 6;
        PhotonNetwork.CreateRoom(generatedRoomCode, options);
    }

    public void JoinRoom(string code)
    {
        if (string.IsNullOrEmpty(code)) return;
        PhotonNetwork.JoinRoom(code.ToUpper());
    }

    private string GenerateRoomCode()
    {
        const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        System.Random rand = new System.Random();
        char[] code = new char[5];

        // Генерация 4 цифр
        for (int i = 0; i < 4; i++)
            code[i] = chars[rand.Next(0, 10)];

        // Генерация 1 буквы
        code[4] = chars[rand.Next(10, chars.Length)];

        return new string(code);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined room: " + PhotonNetwork.CurrentRoom.Name);

        // Загружаем игровую сцену для всех участников комнаты
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.LoadLevel("GameScene");
        }
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Join failed: " + message);
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Create failed: " + message);
        CreateRoom(); // Попробовать снова с новым кодом
    }
}