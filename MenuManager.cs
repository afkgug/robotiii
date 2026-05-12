using UnityEngine;
using TMPro;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using UnityEngine.UIElements;


public class MenuManager : MonoBehaviourPunCallbacks
{
    [Header("UI Panels")]
    [SerializeField] private GameObject settings;
    [SerializeField] private GameObject Kodpanel;

    private bool _isInLobby;
    private bool _isReady;
    private Dictionary<string, RoomInfo> _cachedRooms = new Dictionary<string, RoomInfo>();

    #region Unity Callbacks
    private void Start()
    {
        settings.SetActive(false);
        Kodpanel.SetActive(false);
        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.GameVersion = "1.0";
        PhotonNetwork.AutomaticallySyncScene = true;
    }
    #endregion

    #region UI Handlers
    public void ShowSettings()
    {
        settings.SetActive(true);
    }
    public void CancelShowSettings()
    {
        settings.SetActive(false);
    }
    public void ShowKodpanel()
    {
        Kodpanel.SetActive(true);
    }
    public void CancelKodpanel()
    {
        Kodpanel.SetActive(false);
    }
    #endregion
}