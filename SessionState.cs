using MiniTienda.Controllers;
using MiniTienda.Enums;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniTienda
{
    internal class SessionState
    {
        static SessionState? instance;

        List<User> users;
        public List<User> GetUsers() => users;
        bool isLogged;
        User? currentUser;

        public event Action? OnSessionChange;
        public event Action? OnUsersChanged;

        public User? CurrentUser => currentUser;
        public bool IsLogged => isLogged;

        public static SessionState Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SessionState();
                }
                return instance;
            }
        }

        SessionState()
        {
            users = Session.LoadUsers();
            isLogged = false;
        }

        public User? GetAdmin()
        {
            return users.Find(u => u.Role == UserRole.admin);
        }

        internal User? SearchUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;
            string trimmed = username.Trim();
            return users.Find(u => string.Equals(u.Username, trimmed, StringComparison.OrdinalIgnoreCase));
        }

        public bool VerifyAdminPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return false;
            return users.Any(u => u.Role == UserRole.admin && Session.VerifyPassword(u, password));
        }

        public bool Login(string username, string password)
        {
            User? userToVerify = SearchUser(username);
            if (userToVerify == null)
                return false;

            if (Session.VerifyPassword(userToVerify, password))
            {
                currentUser = userToVerify;
                isLogged = true;
                OnSessionChange?.Invoke();
                return true;
            }

            return false;
        }

        public void Logout()
        {
            currentUser = null;
            isLogged = false;
            CartManager.Instance.ClearCart();
            OnSessionChange?.Invoke();
        }

        public void CreateNewUser(User newUser)
        {
            string cleanUsername = newUser.Username.Trim();
            if (string.Equals(cleanUsername, "root", StringComparison.OrdinalIgnoreCase))
                throw new Exception("El nombre de usuario reservado 'root' no está permitido.");

            if (!Exists(cleanUsername))
            {
                newUser.Username = cleanUsername;
                newUser.Name = newUser.Name.Trim();
                users.Add(newUser);
                Session.SaveUsers(users);
                OnUsersChanged?.Invoke();
            }
            else
            {
                throw new Exception("Ese nombre de usuario ya está en uso");
            }
        }

        public void ModifyUser(string originalUsername, string newUsername, string newName, string newPassword)
        {
            string trimmedNewUser = newUsername?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(trimmedNewUser) && string.Equals(trimmedNewUser, "root", StringComparison.OrdinalIgnoreCase))
                throw new Exception("El nombre de usuario reservado 'root' no está permitido.");

            bool sameUsername = string.Equals(originalUsername, trimmedNewUser, StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(trimmedNewUser) || sameUsername || !Exists(trimmedNewUser))
            {
                User? selected = SearchUser(originalUsername);
                if (selected != null)
                {
                    if (!string.IsNullOrWhiteSpace(trimmedNewUser) && !string.Equals(trimmedNewUser, selected.Username, StringComparison.Ordinal))
                        selected.Username = trimmedNewUser;

                    if (!string.IsNullOrWhiteSpace(newName))
                        selected.Name = newName.Trim();

                    if (!string.IsNullOrEmpty(newPassword))
                        selected.Password = Session.EncryptPassword(newPassword);

                    Session.SaveUsers(users);
                    OnUsersChanged?.Invoke();
                }
                else
                {
                    throw new Exception("No existe el usuario que quiere modificar");
                }
            }
            else
            {
                throw new Exception("Ese nombre de usuario ya está en uso");
            }
        }

        public bool DeleteUser(string username)
        {
            User? aux = SearchUser(username);
            if (aux == null)
                return false;

            if (currentUser != null && string.Equals(currentUser.Username, aux.Username, StringComparison.OrdinalIgnoreCase))
                return false;

            if (aux.Role == UserRole.admin && users.Count(u => u.Role == UserRole.admin) <= 1)
                return false;

            users.Remove(aux);
            Session.SaveUsers(users);
            OnUsersChanged?.Invoke();
            return true;
        }

        public bool Exists(string _username)
        {
            if (string.IsNullOrWhiteSpace(_username)) return false;
            string trimmed = _username.Trim();
            return users.Any(u => string.Equals(u.Username, trimmed, StringComparison.OrdinalIgnoreCase));
        }
    }
}
