using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccountProj
{
    /// <summary>
    /// Handles authentication operations for bank accounts
    /// Follows Single Responsibility Principle - only handles authentication
    /// </summary>
    public class AuthenticationService : IAuthenticationService
    {
        private readonly Dictionary<string, AuthenticationData> _authData;
        private const int MAX_PIN_ATTEMPTS = 3;

        public AuthenticationService()
        {
            _authData = new Dictionary<string, AuthenticationData>();
        }

        public bool ValidatePin(string accountNumber, string enteredPin)
        {
            var authInfo = GetOrCreateAuthData(accountNumber);

            if (authInfo.IsLocked)
            {
                throw new InvalidPinException("Account is locked due to too many failed attempts");
            }

            if (authInfo.Pin == enteredPin)
            {
                authInfo.FailedAttempts = 0;
                authInfo.LastAccessTime = DateTime.Now;
                return true;
            }

            authInfo.FailedAttempts++;
            if (authInfo.FailedAttempts >= MAX_PIN_ATTEMPTS)
            {
                authInfo.IsLocked = true;
                throw new InvalidPinException("Account has been locked due to too many failed PIN attempts");
            }

            throw new InvalidPinException(MAX_PIN_ATTEMPTS - authInfo.FailedAttempts);
        }

        public bool ChangePin(string accountNumber, string currentPin, string newPin)
        {
            // First validate current PIN
            ValidatePin(accountNumber, currentPin);

            // Validate new PIN format
            if (string.IsNullOrWhiteSpace(newPin) || newPin.Length != 4 || !newPin.All(char.IsDigit))
                throw new InvalidAccountException("New PIN must be exactly 4 digits");

            if (newPin == currentPin)
                throw new InvalidAccountException("New PIN must be different from current PIN");

            // Update PIN
            var authInfo = GetOrCreateAuthData(accountNumber);
            authInfo.Pin = newPin;
            return true;
        }

        public void UnlockAccount(string accountNumber)
        {
            var authInfo = GetOrCreateAuthData(accountNumber);
            authInfo.IsLocked = false;
            authInfo.FailedAttempts = 0;
        }

        public bool IsAccountLocked(string accountNumber)
        {
            var authInfo = GetOrCreateAuthData(accountNumber);
            return authInfo.IsLocked;
        }

        public int GetFailedAttempts(string accountNumber)
        {
            var authInfo = GetOrCreateAuthData(accountNumber);
            return authInfo.FailedAttempts;
        }

        /// <summary>
        /// Sets up authentication data for a new account
        /// </summary>
        public void InitializeAccount(string accountNumber, string pin)
        {
            if (string.IsNullOrWhiteSpace(pin) || pin.Length != 4 || !pin.All(char.IsDigit))
                throw new InvalidAccountException("PIN must be exactly 4 digits");

            _authData[accountNumber] = new AuthenticationData
            {
                Pin = pin,
                FailedAttempts = 0,
                IsLocked = false,
                LastAccessTime = DateTime.Now
            };
        }

        private AuthenticationData GetOrCreateAuthData(string accountNumber)
        {
            if (!_authData.ContainsKey(accountNumber))
            {
                // Create default auth data for existing accounts (for backward compatibility)
                _authData[accountNumber] = new AuthenticationData
                {
                    Pin = "0000", // Default PIN - should be changed
                    FailedAttempts = 0,
                    IsLocked = false,
                    LastAccessTime = DateTime.Now
                };
            }
            return _authData[accountNumber];
        }

        /// <summary>
        /// Internal class to store authentication data
        /// </summary>
        private class AuthenticationData
        {
            public string Pin { get; set; } = "";
            public int FailedAttempts { get; set; }
            public bool IsLocked { get; set; }
            public DateTime LastAccessTime { get; set; }
        }
    }
}