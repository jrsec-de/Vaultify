using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace Vaultify
{
    
    public class PasswordEntry
    {
        public string Website { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }  
        public DateTime AddedDate { get; set; }
        public string Notes { get; set; }  
    }

    
    public class SimplePasswordManager
    {
        
        private List<PasswordEntry> allPasswords = new List<PasswordEntry>();
        private string saveFile = "";

        public SimplePasswordManager()
        {
            // Speicherort: Dokumente/Vaultify/passwords.txt
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            saveFile = Path.Combine(docs, "Vaultify", "passwords.txt");

            // Ordner anlegen falls nicht da
            string folder = Path.GetDirectoryName(saveFile);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            // Alte Passwörter laden
            try
            {
                if (File.Exists(saveFile))
                {
                    LoadFromFile();
                }
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Konnte alte Passwörter nicht laden: " + ex.Message);
                allPasswords = new List<PasswordEntry>();
            }
        }

      
        public void AddPassword(string website, string username, string password)
        {
            // Prüfung
            if (string.IsNullOrWhiteSpace(website) || string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Website und Benutzername müssen ausgefüllt sein!");
                return;
            }

            // Schauen ob es schon existiert
            foreach (var entry in allPasswords)
            {
                if (entry.Website.ToLower() == website.ToLower() &&
                    entry.Username.ToLower() == username.ToLower())
                {
                    MessageBox.Show("Dieser Eintrag existiert schon!");
                    return;
                }
            }

            // Neuen Eintrag erstellen
            var newEntry = new PasswordEntry
            {
                Website = website,
                Username = username,
                Password = password, 
                AddedDate = DateTime.Now,
                Notes = ""  
            };

            allPasswords.Add(newEntry);
            SaveToFile();
        }

     
        public List<PasswordEntry> GetAllPasswords()
        {
            // Nach Website sortieren ist praktischer
            return allPasswords.OrderBy(p => p.Website).ToList();
        }

        // Nach Passwörtern suchen
        public List<PasswordEntry> SearchPasswords(string searchWord)
        {
            if (string.IsNullOrEmpty(searchWord))
                return GetAllPasswords();

            var found = new List<PasswordEntry>();
            searchWord = searchWord.ToLower();

            foreach (var entry in allPasswords)
            {
                // In Website oder Username suchen
                if (entry.Website.ToLower().Contains(searchWord) ||
                    entry.Username.ToLower().Contains(searchWord))
                {
                    found.Add(entry);
                }
            }

            return found;
        }

        // Passwort-löschen
        public bool DeletePassword(string website, string username)
        {
            for (int i = 0; i < allPasswords.Count; i++)
            {
                if (allPasswords[i].Website.ToLower() == website.ToLower() &&
                    allPasswords[i].Username.ToLower() == username.ToLower())
                {
                    allPasswords.RemoveAt(i);
                    SaveToFile();
                    return true;
                }
            }

            MessageBox.Show("Konnte den Eintrag nicht finden!");
            return false;
        }

        // Passwort-Generieren
        public string GeneratePassword()
        {
            
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#";
            Random rnd = new Random();

            // 12 Zeichen
            int length = 12;
            char[] newPassword = new char[length];

            for (int i = 0; i < length; i++)
            {
                newPassword[i] = chars[rnd.Next(chars.Length)];
            }

            return new string(newPassword);
        }

        // Passwort-Prüfung
        public string CheckPasswordStrength(string password)
        {
            if (string.IsNullOrEmpty(password))
                return "Leer";

            if (password.Length < 6)
                return "Schwach";

            bool hasUpper = false;
            bool hasLower = false;
            bool hasNumber = false;
            bool hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsLower(c)) hasLower = true;
                if (char.IsDigit(c)) hasNumber = true;
                if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }

            int score = 0;
            if (hasUpper) score++;
            if (hasLower) score++;
            if (hasNumber) score++;
            if (hasSpecial) score++;
            if (password.Length >= 8) score++;
            if (password.Length >= 12) score++;

            if (score <= 2) return "Schwach";
            else if (score <= 4) return "Mittel";
            else return "Stark";
        }
        public bool ChangePassword(string website, string username, string newPassword)
        {
            foreach (var entry in allPasswords)
            {
                if (entry.Website.ToLower() == website.ToLower() &&
                    entry.Username.ToLower() == username.ToLower())
                {
                    entry.Password = newPassword;
                    entry.AddedDate = DateTime.Now;  // Update Datum
                    SaveToFile();
                    return true;
                }
            }

            return false;
        }

     
        private void SaveToFile()
        {
            try
            {
                List<string> lines = new List<string>();

                foreach (var entry in allPasswords)
                {
                    // Mit drei Doppelpunkten trennen, damit's sicher ist
                    string line = entry.Website + ":::" +
                                 entry.Username + ":::" +
                                 entry.Password + ":::" +
                                 entry.AddedDate.ToString("yyyy-MM-dd HH:mm:ss") + ":::" +
                                 (entry.Notes ?? "");
                    lines.Add(line);
                }

                File.WriteAllLines(saveFile, lines, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Speichern fehlgeschlagen: " + ex.Message);
            }
        }

        private void LoadFromFile()
        {
            allPasswords.Clear();

            if (!File.Exists(saveFile))
                return;

            string[] lines = File.ReadAllLines(saveFile, Encoding.UTF8);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(new string[] { ":::" }, StringSplitOptions.None);

                if (parts.Length >= 4)
                {
                    var entry = new PasswordEntry
                    {
                        Website = parts[0],
                        Username = parts[1],
                        Password = parts[2]
                    };

                    // Datum parsen
                    if (DateTime.TryParse(parts[3], out DateTime date))
                        entry.AddedDate = date;
                    else
                        entry.AddedDate = DateTime.Now;

                    // Notizen (falls vorhanden)
                    if (parts.Length >= 5)
                        entry.Notes = parts[4];

                    allPasswords.Add(entry);
                }
            }
        }

        // Kleine Extra-Funktion die ich praktisch fand
        public int GetPasswordCount()
        {
            return allPasswords.Count;
        }

        public string GetOldestPasswordDate()
        {
            if (allPasswords.Count == 0)
                return "Keine Passwörter";

            return allPasswords.Min(p => p.AddedDate).ToShortDateString();
        }
    }
}