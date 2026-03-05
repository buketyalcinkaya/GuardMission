using Microsoft.Data.Sqlite;

string connectionString = "Data Source=GuardMission.db";

using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    // --- DATABASE SETUP ---
    string setupQuery = @"
        CREATE TABLE IF NOT EXISTS Roles (Id INTEGER PRIMARY KEY, RoleName TEXT NOT NULL UNIQUE);
        CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT NOT NULL UNIQUE, Password TEXT NOT NULL, RoleId INTEGER, FOREIGN KEY (RoleId) REFERENCES Roles(Id));
        CREATE TABLE IF NOT EXISTS Missions (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT NOT NULL, Status TEXT DEFAULT 'Pending', AssignedUserId INTEGER, FOREIGN KEY (AssignedUserId) REFERENCES Users(Id));";

    string seedQuery = @"
        INSERT OR IGNORE INTO Roles (Id, RoleName) VALUES (1, 'Admin'), (2, 'Engineer'), (3, 'Auditor');
        INSERT OR IGNORE INTO Users (Id, Username, Password, RoleId) VALUES (1, 'Buket', 'Admin123', 1);";

    using (var cmd = new SqliteCommand(setupQuery + seedQuery, connection)) 
    { 
        cmd.ExecuteNonQuery(); 
    }

    // --- LOGIN SYSTEM ---
    int currentUserId = 0; 
    string currentUsername = ""; 
    string currentUserRoleName = "";

    Console.WriteLine("--- GUARDMISSION ACCESS CONTROL ---");
    Console.Write("Username: "); string inputUser = Console.ReadLine();
    Console.Write("Password: "); string inputPass = Console.ReadLine();

    string loginQuery = "SELECT u.Id, u.Username, r.RoleName FROM Users u JOIN Roles r ON u.RoleId = r.Id WHERE u.Username = @user AND u.Password = @pass";
    
    using (var loginCmd = new SqliteCommand(loginQuery, connection))
    {
        loginCmd.Parameters.AddWithValue("@user", inputUser);
        loginCmd.Parameters.AddWithValue("@pass", inputPass);
        
        using (var reader = loginCmd.ExecuteReader())
        {
            if (reader.Read())
            {
                currentUserId = reader.GetInt32(0);
                currentUsername = reader.GetString(1);
                currentUserRoleName = reader.GetString(2);
                Console.WriteLine($"\n✅ Welcome, {currentUsername}! Role: {currentUserRoleName}");
            }
            else 
            { 
                Console.WriteLine("\n❌ Invalid credentials."); 
                return; 
            }
        }
    }

    // --- MAIN MENU ---
    bool exit = false;
    while (!exit)
    {
        Console.WriteLine($"\n--- {currentUserRoleName.ToUpper()} DASHBOARD ---");
        Console.WriteLine("1. View All Missions");
        
        if (currentUserRoleName == "Admin") 
        {
            Console.WriteLine("2. [ADMIN] Create New Mission");
        }
        
        Console.WriteLine("0. Logout & Exit");
        Console.Write("\nChoice: "); 
        string choice = Console.ReadLine();

        if (choice == "0")
        {
            exit = true;
        }
        else if (choice == "1")
        {
            // MISSION LISTING
            Console.WriteLine("\n--- SYSTEM MISSIONS ---");
            string listSql = "SELECT m.Title, m.Status, u.Username FROM Missions m LEFT JOIN Users u ON m.AssignedUserId = u.Id";
            using (var listCmd = new SqliteCommand(listSql, connection))
            using (var rdr = listCmd.ExecuteReader())
            {
                int count = 0;
                while (rdr.Read())
                {
                    count++;
                    Console.WriteLine($"{count}. [{rdr.GetString(1)}] {rdr.GetString(0)} | Responsible: {rdr.GetString(2)}");
                }
                if (count == 0) Console.WriteLine("No missions assigned yet.");
            }
        }
        else if (choice == "2" && currentUserRoleName == "Admin")
        {
            // ADMIN MISSION CREATION
            Console.Write("Enter Mission Title: ");
            string title = Console.ReadLine();
            
            string addSql = "INSERT INTO Missions (Title, AssignedUserId) VALUES (@t, @u)";
            using (var addCmd = new SqliteCommand(addSql, connection))
            {
                addCmd.Parameters.AddWithValue("@t", title);
                addCmd.Parameters.AddWithValue("@u", currentUserId);
                addCmd.ExecuteNonQuery();
                Console.WriteLine("✅ Mission created successfully!");
            }
        }
        else
        {
            Console.WriteLine("Invalid selection or Unauthorized.");
        }
    }
}