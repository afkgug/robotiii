using Photon.Pun;
using TMPro;
using UnityEngine;

public class RoomCodeDisplay : MonoBehaviourPunCallbacks
{
    [SerializeField] private TMP_Text roomCodeText;

    private void Start()
    {
        // Проверяем при старте, если уже находимся в комнате
        UpdateDisplay();
    }

    public override void OnJoinedRoom()
    {
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (roomCodeText == null) return;

        if (PhotonNetwork.InRoom)
        {
            roomCodeText.text = $"Код комнаты: {PhotonNetwork.CurrentRoom.Name}";
        }
        else
        {
            roomCodeText.text = "Нет комнаты.";
        }
    }

    // Обновляем отображение при изменении комнаты
    public override void OnLeftRoom()
    {
        UpdateDisplay();
    }
}