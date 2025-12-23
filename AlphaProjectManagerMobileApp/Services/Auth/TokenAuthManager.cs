using AlphaProjectManagerMobileApp.Utility;

namespace AlphaProjectManagerMobileApp.Services.Auth;

public class TokenAuthManager
{
    public void SetAccessToken(string token)
    {
        Preferences.Set(PreferencesKeys.RefreshToken, token);
    }
    
    public bool TryGetAccessToken(out string token)
    {
        token = Preferences.Get(PreferencesKeys.AccessToken, "");
        return !string.IsNullOrWhiteSpace(token);
    }

    public void LogoutUser()
    {
        Preferences.Set(PreferencesKeys.AccessToken, "");
    }

    public void SetRefreshToken(string refreshToken)
    {
        Preferences.Set(PreferencesKeys.RefreshToken, refreshToken);
    }

    public bool TryGetRefreshToken(out string refreshToken)
    {
        refreshToken = Preferences.Get(PreferencesKeys.RefreshToken, "");
        return !string.IsNullOrWhiteSpace(refreshToken);
    }
}