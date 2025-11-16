using System;

[Serializable]
public class UserAccount {
    public string userId;
    public string username;
    public string email;
    public string passwordHash; // iterations.salt.hash in base64: e.g. 100000.<saltB64>.<hashB64>
    public string createdAtIso;
    public ProviderEntry[] providers;
}