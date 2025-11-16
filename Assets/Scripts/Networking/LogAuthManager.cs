using System;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;

public class LocalAuthManager : MonoBehaviour {
    public static LocalAuthManager Instance { get; private set; }

    private UsersContainer _container = new UsersContainer();
    private string _filePath;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _filePath = Path.Combine(Application.persistentDataPath, "local_users.json");
        LoadUsers();
    }

    #region Public API
    public bool Register(string username, string email, string password, out string error) {
        error = null;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email)) {
            error = "Username, email and password required.";
            return false;
        }

        if (FindByEmail(email) != null) {
            error = "Email already registered.";
            return false;
        }

        if (FindByUsername(username) != null) {
            error = "Username already taken.";
            return false;
        }

        if (_container.users.Exists(u => 
                !string.IsNullOrWhiteSpace(u.username) && 
                u.username.Trim().Equals(username.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            error = "Username already taken.";
            return false;
        }
        
        var u = new UserAccount();
        u.userId = Guid.NewGuid().ToString();
        u.username = username;
        u.email = email.ToLowerInvariant();
        u.passwordHash = HashPassword(password);
        u.createdAtIso = DateTime.UtcNow.ToString("o");
        u.providers = new ProviderEntry[0];

        _container.users.Add(u);
        SaveUsers();
        return true;
    }

    public bool Login(string emailOrUsername, string password, out UserAccount found, out string error) {
        found = null;
        error = null;
        if (string.IsNullOrWhiteSpace(emailOrUsername) || string.IsNullOrWhiteSpace(password)) {
            error = "Username/email and password required.";
            return false;
        }

        // allow login by email or username
        UserAccount u = FindByEmail(emailOrUsername) ?? FindByUsername(emailOrUsername);
        if (u == null) {
            error = "User not found.";
            return false;
        }

        if (!VerifyPassword(password, u.passwordHash)) {
            error = "Invalid password.";
            return false;
        }

        found = u;
        return true;
    }
    #endregion

    #region Persistence
    private void LoadUsers() {
        try {
            if (!File.Exists(_filePath)) {
                _container = new UsersContainer();
                SaveUsers();
                return;
            }
            string raw = File.ReadAllText(_filePath);
            Debug.Log(raw);
            if (string.IsNullOrWhiteSpace(raw)) {
                _container = new UsersContainer();
                return;
            }
            
            _container = JsonUtility.FromJson<UsersContainer>(raw);
            
            Debug.Log(_container.users.Count + " users loaded.");
            Debug.Log(_container.users[0].username + " is the first user");
            
            if (_container == null) _container = new UsersContainer();
            
            
        } catch (Exception ex) {
            Debug.LogError("LoadUsers failed: " + ex);
            _container = new UsersContainer();
        }
    }

    private void SaveUsers() {
        try {
            string json = JsonUtility.ToJson(_container, true);
            File.WriteAllText(_filePath, json);
        } catch (Exception ex) {
            Debug.LogError("SaveUsers failed: " + ex);
        }
    }
    #endregion

    #region Helpers
    private UserAccount FindByEmail(string email) {
        if (string.IsNullOrWhiteSpace(email)) return null;
        
        Debug.Log("Searching: '" + email + "'");
        
        string search = email.Trim().ToLowerInvariant();
        
        return _container.users.Find(u => u.email.Trim().ToLowerInvariant() == search);
    }

    private UserAccount FindByUsername(string username) {
        if (string.IsNullOrWhiteSpace(username)) return null;
        
        Debug.Log("Searching: '" + username + "'");
        
        string search = username.Trim().ToLowerInvariant();
        
        return _container.users.Find(u => u.username.Trim().ToLowerInvariant() == search);
    }
    #endregion

    #region Password hashing (PBKDF2)
    // Format: iterations.salt64.hash64
    private string HashPassword(string password) {
        const int saltSize = 16;
        const int hashSize = 32; // 256-bit hash
        const int iterations = 100000; // reasonable for prototype

        byte[] salt = new byte[saltSize];
        using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);

        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256)) {
            byte[] hash = pbkdf2.GetBytes(hashSize);
            string parts = $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
            return parts;
        }
    }

    private bool VerifyPassword(string password, string stored) {
        try {
            var parts = stored.Split('.');
            if (parts.Length != 3) return false;
            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] hash = Convert.FromBase64String(parts[2]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256)) {
                byte[] computed = pbkdf2.GetBytes(hash.Length);
                return ConstantTimeEquals(hash, computed);
            }
        } catch {
            return false;
        }
    }

    private bool ConstantTimeEquals(byte[] a, byte[] b) {
        if (a == null || b == null || a.Length != b.Length) return false;
        int diff = 0;
        for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
        return diff == 0;
    }
    #endregion
}