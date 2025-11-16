using Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AuthUI : MonoBehaviour {
    [Header("Register")]
    public TMP_InputField regUsername;
    public TMP_InputField regEmail;
    public TMP_InputField regPassword;
    public Button regButton;

    [Header("Login")]
    public TMP_InputField loginUserOrEmail;
    public TMP_InputField loginPassword;
    public Button loginButton;

    public TextMeshProUGUI messageText;

    private RemoteAuthService _remoteAuthService;
    
    private void Start() {
        regButton.onClick.AddListener(OnRegisterClicked);
        loginButton.onClick.AddListener(OnLoginClicked);
        _remoteAuthService = new RemoteAuthService();
    }

    private void OnRegisterClicked() {
        string username = regUsername.text.Trim();
        string email = regEmail.text.Trim();
        string pwd = regPassword.text;
        
        if (_remoteAuthService.Register(username, email, pwd).Result) {
            messageText.text = "Registered OK. You can log in.";
        } else {
            messageText.text = "Register failed. See console for details.";
        }
        
    }

    private void OnLoginClicked() {
        string who = loginUserOrEmail.text.Trim();
        string pwd = loginPassword.text;
        
        if (_remoteAuthService.Login(who, pwd).Result) {
            messageText.text = "Logged in successfully!";
        } else {
            messageText.text = "Log In failed. See console for details.";
        }
    }
    
    //Local Auth Logic
    /*
    private void OnRegisterClicked() {
        string username = regUsername.text.Trim();
        string email = regEmail.text.Trim();
        string pwd = regPassword.text;
        
        if (LocalAuthManager.Instance.Register(username, email, pwd, out string err)) {
            messageText.text = "Registered OK. You can log in.";
        } else {
            messageText.text = "Register failed: " + err;
        }
    }

    private void OnLoginClicked() {
        string who = loginUserOrEmail.text.Trim();
        string pwd = loginPassword.text;
        
        if (LocalAuthManager.Instance.Login(who, pwd, out var user, out string err)) {
            messageText.text = $"Welcome {user.username} (id: {user.userId})";
            // store user info in game state as needed
        } else {
            messageText.text = "Login failed: " + err;
        }
    }
    */
}