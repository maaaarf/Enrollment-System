using System;
using System.Text.RegularExpressions;

// Stores data and login-attempt rules for one user
class UserAccount
{
    public string Username { get; }
    public string Password { get; }
    public int FailedAttempts { get; set; }
    public bool IsLocked { get; set; }

    public UserAccount(string username, string password)
    {
        Username = username;
        Password = password;
        FailedAttempts = 0;
        IsLocked = false;
    }

    public void RecordFailedAttempt(int maxAttempts)
    {
        FailedAttempts++;
        if (FailedAttempts >= maxAttempts)
        {
            IsLocked = true;
        }
    }

    public void ResetAttempts()
    {
        FailedAttempts = 0;
    }
}

// Manages the dynamic array of UserAccount objects, registration, and login
class AccountManager
{
    private UserAccount[] accounts;
    private int count;
    private const int MaxFailedAttempts = 3;

    // Hardcoded admin credentials
    private const string AdminUsername = "admin";
    private const string AdminPassword = "admin123";

    public int Count => count;
    public int Capacity => accounts.Length;
    public string ActiveUser { get; private set; }

    public AccountManager(int startCapacity = 2)
    {
        if (startCapacity < 1)
        {
            startCapacity = 2;
        }

        accounts = new UserAccount[startCapacity];
        count = 0;
        ActiveUser = null;

        // Add the hardcoded admin account right away
        AddDefaultAdminAccount();
    }

    private void AddDefaultAdminAccount()
    {
        if (count == accounts.Length)
        {
            ResizeArray();
        }

        accounts[count] = new UserAccount(AdminUsername, AdminPassword);
        count++;
    }

    public bool RegisterUser(string username, string password, out string message)
    {
        string cleanUsername = (username ?? "").Trim();
        string rawPassword = password ?? "";

        // Validate username
        if (cleanUsername.Length < 3 || cleanUsername.Contains(" "))
        {
            message = "Invalid input: Username must be at least 3 characters with no spaces.";
            return false;
        }

        if (FindAccount(cleanUsername) != null)
        {
            message = "Invalid input: That username is already taken.";
            return false;
        }

        // Validate password
        if (rawPassword.Length < 6)
        {
            message = "Invalid input: Password must be at least 6 characters long.";
            return false;
        }
        else
        {
            if (
                !Regex.IsMatch(rawPassword, @"[A-Z]") ||                 //Checks if password has 1 uppercase letter
                !Regex.IsMatch(rawPassword, @"[a-z]") ||                 //Checks if password has 1 lowercase letter
                !Regex.IsMatch(rawPassword, @"\d")    ||                 //Checks if password has 1 digit
                !Regex.IsMatch(rawPassword, @"[!@#$%^&*(),.?""':{}|<>]") //Checks if password has 1 special character
               )
            {
                message = "Invalid input: Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.";
                return false;
            }
        }


        // Grow array if full
        if (count == accounts.Length)
        {
            ResizeArray();
        }

        accounts[count] = new UserAccount(cleanUsername, rawPassword);
        count++;

        message = "Registration successful!";
        return true;
    }

    public bool LoginUser(string username, string password, out string message)
    {
        string cleanUsername = (username ?? "").Trim();
        string rawPassword = password ?? "";

        if (cleanUsername == "" || rawPassword == "")
        {
            message = "Invalid input: Please enter both a username and a password.";
            return false;
        }

        UserAccount user = FindAccount(cleanUsername);
        if (user == null)
        {
            message = "Authentication failed: Incorrect username or password.";
            return false;
        }

        if (user.IsLocked)
        {
            message = $"Authentication failed: '{user.Username}' is locked after {MaxFailedAttempts} failed attempts.";
            return false;
        }

        if (user.Password != rawPassword)
        {
            user.RecordFailedAttempt(MaxFailedAttempts);
            int attemptsLeft = MaxFailedAttempts - user.FailedAttempts;

            if (user.IsLocked)
            {
                message = $"Authentication failed: Wrong password. '{user.Username}' is now locked.";
            }
            else
            {
                message = $"Authentication failed: Wrong password. {attemptsLeft} attempt(s) remaining.";
            }
            return false;
        }

        user.ResetAttempts();
        ActiveUser = user.Username;
        message = $"Authentication successful! Welcome, {ActiveUser}.";
        return true;
    }

    public bool LogoutUser(out string message)
    {
        if (ActiveUser == null)
        {
            message = "Invalid action: No user is currently logged in.";
            return false;
        }

        message = $"Logged out '{ActiveUser}'.";
        ActiveUser = null;
        return true;
    }

    private UserAccount FindAccount(string username)
    {
        for (int i = 0; i < count; i++)
        {
            if (accounts[i].Username.Equals(username, StringComparison.OrdinalIgnoreCase))
            {
                return accounts[i];
            }
        }
        return null;
    }

    private void ResizeArray()
    {
        int newCapacity = accounts.Length * 2;
        UserAccount[] biggerArray = new UserAccount[newCapacity];

        for (int i = 0; i < count; i++)
        {
            biggerArray[i] = accounts[i];
        }

        accounts = biggerArray;
    }
}



// Handles console menus and reads/writes user prompts
public class LoginPrograms
{
    public static void LoginMain()
    {
        AccountManager manager = new AccountManager(startCapacity: 2);
        bool keepRunning = true;

        while (keepRunning)
        {
            Console.WriteLine("\n=== Account System ===");
            string status = manager.ActiveUser ?? "Guest";
            Console.WriteLine($"Current User: {status}");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Logout");
            Console.WriteLine("4. Exit");
            Console.Write("Select an option (1-4): ");

            string choice = (Console.ReadLine() ?? "").Trim();

            if (choice == "1")
            {
                ShowRegisterScreen(manager);
            }
            else if (choice == "2")
            {
                ShowLoginScreen(manager);
            }
            else if (choice == "3")
            {
                manager.LogoutUser(out string logoutMessage);
                Console.WriteLine(logoutMessage);
            }
            else if (choice == "4")
            {
                keepRunning = false;
                Console.WriteLine("Program closed.");
            }
            else
            {
                Console.WriteLine("Invalid input: Please choose 1, 2, 3, or 4.");
            }
        }
    }

    static void ShowRegisterScreen(AccountManager manager)
    {

        Console.WriteLine("\n--- Register ---");
        Console.Write("Username (3+ chars, no spaces): ");
        string username = Console.ReadLine();

        Console.Write("Password (6+ chars, with uppercase, lowercase, digit, and special character): ");
        string password = Console.ReadLine();

        manager.RegisterUser(username, password, out string message);
        Console.WriteLine(message);
    }

    static void ShowLoginScreen(AccountManager manager)
    {
        Console.WriteLine("\n--- Login ---");
        Console.Write("Username: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        manager.LoginUser(username, password, out string message);
        Console.WriteLine(message);
    }
}