using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Vaultify
{
    public partial class DashboardWindow : Window
    {
        private SimplePasswordManager passwordManager;

        public DashboardWindow()
        {
            InitializeComponent();
            passwordManager = new SimplePasswordManager();

            // Suchfeld reagiert auf Eingaben
            SearchBox.TextChanged += SearchBox_TextChanged;

            // Passwort-Übersicht
            ShowAllPasswords();
        }

        private void ShowAllPasswords()
        {
            AllPasswordsContent.Visibility = Visibility.Visible;
            AddPasswordContent.Visibility = Visibility.Collapsed;
            LoadPasswords();
        }

        private void ShowAddPassword()
        {
            AllPasswordsContent.Visibility = Visibility.Collapsed;
            AddPasswordContent.Visibility = Visibility.Visible;

            // Felder zurücksetzen
            TxtWebsite.Text = "";
            TxtUsername.Text = "";
            TxtPassword.Password = "";
        }

        // Passwörter laden und anzeigen
        private void LoadPasswords(string searchWord = "")
        {
            PasswordList.Children.Clear();

            var passwords = string.IsNullOrEmpty(searchWord)
                ? passwordManager.GetAllPasswords()
                : passwordManager.SearchPasswords(searchWord);

            if (passwords.Count == 0)
            {
                ShowEmptyMessage(searchWord);
                return;
            }

            foreach (var entry in passwords)
            {
                var card = MakePasswordCard(entry);
                PasswordList.Children.Add(card);
            }
        }

        private void ShowEmptyMessage(string searchWord)
        {
            PasswordList.Children.Clear(); 

            var emptyPanel = new StackPanel();
            emptyPanel.HorizontalAlignment = HorizontalAlignment.Center;
            emptyPanel.VerticalAlignment = VerticalAlignment.Center;
            emptyPanel.Margin = new Thickness(0, 40, 0, 0); // Unterschiedliche Werte

         
            if (searchWord == "")
            {
                var txt = new TextBlock();
                txt.Text = "Hier ist noch nichts...";
                txt.Foreground = Brushes.DarkGray;
                txt.FontSize = 14;
                emptyPanel.Children.Add(txt);
            }
            else
            {
                var txt = new TextBlock();
                txt.Text = "Nix gefunden für \"" + searchWord + "\"";
                txt.Foreground = Brushes.Gray;
                emptyPanel.Children.Add(txt);
            }

            PasswordList.Children.Add(emptyPanel);
        }


        private Border MakePasswordCard(PasswordEntry entry)
        {
            var card = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(40, 50, 65)),
                CornerRadius = new CornerRadius(6),
                Margin = new Thickness(0, 0, 0, 12),
                Padding = new Thickness(15),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            var content = new StackPanel();

            // Website (fett und groß)
            var txtWebsite = new TextBlock
            {
                Text = entry.Website,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                FontSize = 16
            };
            content.Children.Add(txtWebsite);

            // Benutzername
            var txtUser = new TextBlock
            {
                Text = "Benutzer: " + entry.Username,
                Foreground = Brushes.LightGray,
                Margin = new Thickness(0, 6, 0, 0)
            };
            content.Children.Add(txtUser);

            // Datum
            var txtDate = new TextBlock
            {
                Text = "Hinzugefügt: " + entry.AddedDate.ToString("dd.MM.yyyy"),
                Foreground = Brushes.Gray,
                FontSize = 12,
                Margin = new Thickness(0, 4, 0, 0)
            };
            content.Children.Add(txtDate);

            // Notizen (wenn vorhanden)
            if (!string.IsNullOrEmpty(entry.Notes))
            {
                var txtNotes = new TextBlock
                {
                    Text = "Notiz: " + entry.Notes,
                    Foreground = Brushes.DarkGray,
                    FontSize = 11,
                    Margin = new Thickness(0, 4, 0, 0),
                    FontStyle = FontStyles.Italic
                };
                content.Children.Add(txtNotes);
            }

            
            card.MouseDown += (s, e) =>
            {
                // Einfache Info anzeigen
                MessageBox.Show(
                    "Website: " + entry.Website + "\n" +
                    "Benutzer: " + entry.Username + "\n" +
                    "Gespeichert am: " + entry.AddedDate.ToString("dd.MM.yyyy HH:mm"),
                    "Passwort-Details",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            };

            card.Child = content;
            return card;
        }

    

        private void BtnAllPasswords_Click(object sender, RoutedEventArgs e)
        {
            ShowAllPasswords();
        }

        private void BtnAddPassword_Click(object sender, RoutedEventArgs e)
        {
            ShowAddPassword();
        }

        private void BtnGeneratePassword_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = passwordManager.GeneratePassword();
            string strength = passwordManager.CheckPasswordStrength(newPassword);

            MessageBox.Show(
                "Hier ist ein neues Passwort:\n\n" +
                newPassword + "\n\n" +
                "Stärke: " + strength + "\n\n" +
                "Du kannst es kopieren und oben einfügen.",
                "Passwort generiert",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        private void BtnSavePassword_Click(object sender, RoutedEventArgs e)
        {
            // Einfache Prüfung
            if (string.IsNullOrWhiteSpace(TxtWebsite.Text) ||
                string.IsNullOrWhiteSpace(TxtUsername.Text) ||
                string.IsNullOrWhiteSpace(TxtPassword.Password))
            {
                MessageBox.Show("Bitte alles ausfüllen!", "Fehlt was",
                               MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            try
            {
                passwordManager.AddPassword(
                    TxtWebsite.Text.Trim(),
                    TxtUsername.Text.Trim(),
                    TxtPassword.Password
                );

                ShowAllPasswords();
                MessageBox.Show("Gespeichert!", "Erfolg",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Konnte nicht speichern: " + ex.Message,
                               "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancelAdd_Click(object sender, RoutedEventArgs e)
        {
            ShowAllPasswords();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadPasswords(SearchBox.Text);
        }

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Einstellungen sind noch in Arbeit!\n\n" +
                "Geplant:\n" +
                "• Master-Passwort ändern\n" +
                "• Daten exportieren\n" +
                "• Dunkelmodus\n\n" +
                "Version: Vaultify 1.0 (Lernprojekt)",
                "Einstellungen",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Wirklich ausloggen?", "Vaultify",
                                        MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new MainWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}