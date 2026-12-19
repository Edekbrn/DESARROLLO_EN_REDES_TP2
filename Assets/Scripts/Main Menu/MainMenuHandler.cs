using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class MainMenuHandler : MonoBehaviour
{

    [SerializeField] NetworkRunnerHandler _networkRunnerHandler;

    [Header("Panels")]
    [SerializeField] GameObject _initialPanel;
    [SerializeField] GameObject _statusPanel;
    [SerializeField] GameObject _ErrorJoinLobbyPanel;
    [SerializeField] GameObject _sessionBrowserPanel;
    [SerializeField] GameObject _hostGamePanel;

    [Header("Buttons")]
    [SerializeField] Button _joinLobbyBtn;
    [SerializeField] Button _ErrorJoinLobby;
    [SerializeField] Button _goToHostPanelBtn;
    [SerializeField] Button _hostGameBtn;

    [Header("InputField")]
    [SerializeField] TMP_InputField _sessionNameField;
    [SerializeField] TMP_InputField _nicknameField;

    [Header("Texts")]
    [SerializeField] TMP_Text _statusText;

    private void Start()
    {
        _joinLobbyBtn.onClick.AddListener(Btn_JoinLobby);
        _ErrorJoinLobby.onClick.AddListener(BTN_ReturnToInitialPanel);
        _goToHostPanelBtn.onClick.AddListener(Btn_GoToHostPanel);
        _hostGameBtn.onClick.AddListener(Btn_HostGame);

        _networkRunnerHandler.OnJoinedLobby += () =>
        {
            _statusPanel.SetActive(false);
            _sessionBrowserPanel.SetActive(true);
        };

        _networkRunnerHandler.OnErrorToJoinLobby += () =>
        {
            _ErrorJoinLobbyPanel.SetActive(true);
        } ;
    }
    

    void Btn_JoinLobby()
    {
        _initialPanel.SetActive(false);
        _statusPanel.SetActive(true);

        _networkRunnerHandler.JoinLobby();

        string Username = _nicknameField.text.Trim();

        if(string.IsNullOrEmpty(Username)) Username = "GenericPerson" + Random.Range(100, 999);

        PlayerPrefs.SetString("Nickname", Username);
        PlayerPrefs.Save();
        _statusText.text = "Joining Lobby...";
    }

    void BTN_ReturnToInitialPanel()
    {
        _ErrorJoinLobbyPanel.SetActive(false);
        _statusPanel.SetActive(false);
        _initialPanel.SetActive(true);

    }

    void Btn_GoToHostPanel()
    {
        _sessionBrowserPanel.SetActive(false);
        _hostGamePanel.SetActive(true);
    }

    void Btn_HostGame()
    {
        _hostGameBtn.interactable = false;

        //_networkRunnerHandler.HostGame(_sessionNameField.text, "Game");
        _networkRunnerHandler.HostGame(_sessionNameField.text, "Lobby");
       // WaitingPlayers.Contenedor(_sessionNameField.text);
       //_networkRunnerHandler.HostGame(_sessionNameField.text, "WaitingPlayers");
    }
}
