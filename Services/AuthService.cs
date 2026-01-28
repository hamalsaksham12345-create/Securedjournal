using Microsoft.Maui.Storage;

namespace JournalApp.Services
{
    public class AuthService
    {
        private const string AUTH_KEY = "is_authenticated";
        private static bool _isAuthenticated = false;

        public event Action? OnAuthenticationChanged;

        public async Task<bool> IsAuthenticatedAsync()
        {
            try
            {
                var isAuthenticated = await SecureStorage.GetAsync(AUTH_KEY);
                _isAuthenticated = isAuthenticated == "true";
                return _isAuthenticated;
            }
            catch
            {
                _isAuthenticated = false;
                return false;
            }
        }

        public async Task SetAuthenticatedAsync(bool authenticated)
        {
            try
            {
                _isAuthenticated = authenticated;
                await SecureStorage.SetAsync(AUTH_KEY, authenticated ? "true" : "false");
                OnAuthenticationChanged?.Invoke();
            }
            catch
            {
                _isAuthenticated = authenticated;
                OnAuthenticationChanged?.Invoke();
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                _isAuthenticated = false;
                await SecureStorage.SetAsync(AUTH_KEY, "false");
                OnAuthenticationChanged?.Invoke();
            }
            catch
            {
                _isAuthenticated = false;
                OnAuthenticationChanged?.Invoke();
            }
        }
    }
}
