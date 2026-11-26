using client; // UpcomingMoviesForm lives in the client namespace
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

public partial class LoginForm : Form // Login and Registration form
{
    // Database connection string
    private const string ConnectionString =
    "Server=.;Database=TicketBookingDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public LoginForm() // Constructor
    {
        InitializeComponent();
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Login / Register";
    }

    private void btnLogin_Click(object? sender, EventArgs e) // Login button click handler
    {
        bool ok;
        try
        {
            ok = AuthenticateUser(txtUsername.Text, txtPassword.Text);
        }
        catch (SqlException ex) // SQL Server not running or database missing
        {
            lblMessage.Text = "Cannot connect to the database.";
            MessageBox.Show("Database error:\n\n" + ex.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (ok)
        {
            Hide();
            using (var moviesForm = new UpcomingMoviesForm(ConnectionString))
            {
                moviesForm.ShowDialog();
            }
            Close();
        }
        else
        {
            lblMessage.Text = "Invalid username or password.";
        }
    }

    private void btnRegister_Click(object? sender, EventArgs e) // Register button click handler
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            lblMessage.Text = "Enter a username and password.";
            return;
        }

        bool ok;
        try
        {
            ok = RegisterUser(txtUsername.Text, txtPassword.Text);
        }
        catch (SqlException ex) // SQL Server not running or database missing
        {
            lblMessage.Text = "Cannot connect to the database.";
            MessageBox.Show("Database error:\n\n" + ex.Message, "Register", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (ok)
        {
            lblMessage.Text = "Registered successfully. You can now login.";
        }
        else
        {
            lblMessage.Text = "Username already exists.";
        }
    }

    private bool RegisterUser(string username, string password) // User registration
    {
        // Basic validation
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return false;

        using var con = new SqlConnection(ConnectionString);
        con.Open();

        // Check if username exists
        using (var chk = new SqlCommand("SELECT COUNT(*) FROM Users WHERE username=@u", con))
        {
            chk.Parameters.AddWithValue("@u", username);
            if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                return false;
        }

        // Create password hash (stores iterations.salt.hash)
        var storedHash = CreatePasswordHash(password);

        using var insert = new SqlCommand("INSERT INTO Users (username, passwordHash) VALUES (@u, @p)", con);
        insert.Parameters.AddWithValue("@u", username);
        insert.Parameters.AddWithValue("@p", storedHash);

        return insert.ExecuteNonQuery() == 1;
    }

    // PBKDF2 helpers: store as "iterations.salt.hash" (base64 parts)
    private static string CreatePasswordHash(string password)
    {   // Parameters
        const int iterations = 100_000;
        const int saltSize = 16;
        const int hashSize = 32;

        var salt = RandomNumberGenerator.GetBytes(saltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, hashSize);

        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string stored) // Verify password against stored hash
    {
        try
        {
            var parts = stored.Split('.');
            if (parts.Length != 3)
                return false;

            var iterations = int.Parse(parts[0]);
            var salt = Convert.FromBase64String(parts[1]);
            var hash = Convert.FromBase64String(parts[2]);

            var computed = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, hash.Length);

            return CryptographicOperations.FixedTimeEquals(computed, hash);
        }
        catch
        {
            return false;
        }
    }

    private bool AuthenticateUser(string username, string password) // User authentication
    {
        using SqlConnection con = new(ConnectionString);
        using SqlCommand cmd = new SqlCommand("SELECT passwordHash FROM Users WHERE username = @u", con);
        cmd.Parameters.AddWithValue("@u", username);

        con.Open();
        var result = cmd.ExecuteScalar();
        if (result is string storedHash)
        {
            return VerifyPassword(password, storedHash);
        }

        return false;
    }
}