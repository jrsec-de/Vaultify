using System;
using System.Windows;
using System.Windows.Input;

namespace Vaultify
{
    public partial class MainWindow : Window
    {
        private const string MASTER_PASSWORD = "Masterpassword123!";

        public MainWindow()
        {
            InitializeComponent();

            Loaded += (s, e) => MasterPasswordBox.Focus();
            MasterPasswordBox.KeyDown += MasterPasswordBox_KeyDown;
        }

        private void MasterPasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                UnlockVault_Click(sender, e);
            }
        }

        private void UnlockVault_Click(object sender, RoutedEventArgs e)
        {
            string password = MasterPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter your master password");
                return;
            }

            if (password != MASTER_PASSWORD)
            {
                ShowError("Incorrect master password. Hint: Masterpassword123!");
                MasterPasswordBox.SelectAll();
                MasterPasswordBox.Focus();
                return;
            }

            // Dashboard öffnen
            try
            {
                var dashboard = new DashboardWindow();
                dashboard.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }
    }
}