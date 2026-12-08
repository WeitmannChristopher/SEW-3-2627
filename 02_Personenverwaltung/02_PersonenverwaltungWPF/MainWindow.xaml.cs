using PersonenLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace PersonenverwaltungWPF
{
    public partial class MainWindow : Window
    {
        private List<Adresse> adressen = new List<Adresse>();
        private List<Person> personen = new List<Person>();
        private string datenOrdner = Path.Combine(Path.GetDirectoryName(typeof(MainWindow).Assembly.Location), "Daten");
        private bool datenGeladen = false;

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                DatenLaden();
                datenGeladen = true;
                AdressenAnzeigen();
            }
            catch (Exception ex)
            {
                txtStatus.Text = "Daten konnten nicht geladen werden: " + ex.Message
                    + " Die Dateien werden nicht überschrieben. Bitte Dateien prüfen und neu starten.";
                gridInhalt.IsEnabled = false;
            }
        }

        private void DatenAnlegen()
        {
            Adresse a1 = new Adresse("Hauptstraße", "12a", 3340, "Waidhofen an der Ybbs", "Niederösterreich");
            Adresse a2 = new Adresse("Mariahilfer Straße", "45", 1060, "Wien", "Wien");
            Adresse a3 = new Adresse("Herrengasse", "8", 8010, "Graz", "Steiermark");
            Adresse a4 = new Adresse("Maria-Theresien-Straße", "21", 6020, "Innsbruck", "Tirol");

            adressen.Add(a1);
            adressen.Add(a2);
            adressen.Add(a3);
            adressen.Add(a4);

            personen.Add(new Person(1, "Anna", "Huber", a1, new DateTime(2009, 3, 12), "anna.huber@example.at"));
            personen.Add(new Person(2, "Markus", "Huber", a1, new DateTime(1980, 7, 5), "markus.huber@example.at"));
            personen.Add(new Person(3, "Sabine", "Huber", a1, new DateTime(1982, 11, 19), "sabine.huber@example.at"));
            personen.Add(new Person(4, "Lukas", "Gruber", a2, new DateTime(2001, 1, 23), "lukas.gruber@example.at"));
            personen.Add(new Person(5, "Mira", "Yilmaz", a2, new DateTime(1999, 9, 14), "mira.yilmaz@example.at"));
            personen.Add(new Person(6, "Thomas", "Bauer", a3, new DateTime(1975, 4, 30), "thomas.bauer@example.at"));
            personen.Add(new Person(7, "Julia", "Steiner", a4, new DateTime(2004, 12, 8), "julia.steiner@example.at"));
            personen.Add(new Person(8, "Felix", "Moser", a4, new DateTime(2003, 6, 17), "felix.moser@example.at"));
        }
        private void AdressenAnzeigen()
        {
            lbAdressen.Items.Clear();
            cbNeueAdresse.Items.Clear();
            foreach (Adresse adresse in adressen)
            {
                ListBoxItem eintrag = new ListBoxItem();
                eintrag.Content = adresse.Strasse + " " + adresse.Hausnummer + ", " + adresse.PLZ + " " + adresse.Ort;
                eintrag.Tag = adresse;
                lbAdressen.Items.Add(eintrag);
                cbNeueAdresse.Items.Add(adresse);
            }
        }

        private Adresse AusgewaehlteAdresse()
        {
            ListBoxItem eintrag = lbAdressen.SelectedItem as ListBoxItem;
            if (eintrag == null)
            {
                return null;
            }
            return eintrag.Tag as Adresse;
        }

        private void lbAdressen_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            PersonenAnzeigen();
        }

        private void PersonenAnzeigen()
        {
            lbPersonen.Items.Clear();
            Adresse adresse = AusgewaehlteAdresse();
            foreach (Person person in personen)
            {
                if (person.Hauptwohnsitz == adresse)
                {
                    ListBoxItem eintrag = new ListBoxItem();
                    eintrag.Content = person.VollerName();
                    eintrag.Tag = person;
                    lbPersonen.Items.Add(eintrag);
                }
            }
        }

        // Das Semikolon trennt die Werte in unseren Textdateien.
        private string EingabePruefen(string text)
        {
            text = text.Trim();
            if (text.Contains(";") || text.Contains("\r") || text.Contains("\n"))
            {
                throw new ArgumentException("Bitte keine Semikolons oder Zeilenumbrüche eingeben.");
            }
            return text;
        }

        private void btnAdresseSpeichern_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int plz;
                if (!int.TryParse(txtPLZ.Text, out plz))
                {
                    throw new ArgumentException("Bitte eine gültige PLZ eingeben.");
                }
                Adresse adresse = new Adresse(EingabePruefen(txtStrasse.Text), EingabePruefen(txtHausnummer.Text),
                    plz, EingabePruefen(txtOrt.Text), EingabePruefen(txtBundesland.Text), EingabePruefen(txtLand.Text));
                adressen.Add(adresse);
                AdressenAnzeigen();
                lbAdressen.SelectedIndex = adressen.Count - 1;
                txtStrasse.Clear();
                txtHausnummer.Clear();
                txtPLZ.Clear();
                txtOrt.Clear();
                txtBundesland.Clear();
                txtLand.Text = "Österreich";
                txtStatus.Text = "Adresse erstellt. Sie hat noch keine Bewohner.";
            }
            catch (ArgumentException ex)
            {
                txtStatus.Text = ex.Message;
            }
        }

        private void btnPersonSpeichern_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Adresse adresse = AusgewaehlteAdresse();
                if (adresse == null)
                {
                    throw new ArgumentException("Bitte zuerst links eine Adresse auswählen.");
                }
                if (dpGeburtsdatum.SelectedDate == null)
                {
                    throw new ArgumentException("Bitte das Geburtsdatum auswählen.");
                }
                int id = 1;
                foreach (Person person in personen)
                {
                    if (person.Id >= id)
                    {
                        id = person.Id + 1;
                    }
                }
                Person neuePerson = new Person(id, EingabePruefen(txtVorname.Text), EingabePruefen(txtNachname.Text),
                    adresse, dpGeburtsdatum.SelectedDate.Value, EingabePruefen(txtEMail.Text));
                personen.Add(neuePerson);
                PersonenAnzeigen();
                txtVorname.Clear();
                txtNachname.Clear();
                dpGeburtsdatum.SelectedDate = null;
                txtEMail.Clear();
                txtStatus.Text = "Person erstellt. Hauptwohnsitz ist die ausgewählte Adresse.";
            }
            catch (ArgumentException ex)
            {
                txtStatus.Text = ex.Message;
            }
        }

        private void btnUmziehen_Click(object sender, RoutedEventArgs e)
        {
            ListBoxItem eintrag = lbPersonen.SelectedItem as ListBoxItem;
            Adresse neueAdresse = cbNeueAdresse.SelectedItem as Adresse;
            if (eintrag == null || neueAdresse == null)
            {
                txtStatus.Text = "Bitte eine Person und eine neue Adresse auswählen.";
                return;
            }
            Person person = eintrag.Tag as Person;
            if (person.Hauptwohnsitz == neueAdresse)
            {
                txtStatus.Text = "Die Person wohnt bereits an dieser Adresse.";
                return;
            }
            person.Umziehen(neueAdresse);
            PersonenAnzeigen();
            txtStatus.Text = person.VollerName() + " ist umgezogen nach " + neueAdresse;
        }

        private void DatenLaden()
        {
            string adressDatei = Path.Combine(datenOrdner, "Adressen.txt");
            string personenDatei = Path.Combine(datenOrdner, "Personen.txt");
            // Nur beim allerersten Start verwenden wir die bisherigen Beispieldaten.
            if (!File.Exists(adressDatei) && !File.Exists(personenDatei))
            {
                DatenAnlegen();
                return;
            }
            foreach (string zeile in File.ReadAllLines(adressDatei))
            {
                string[] werte = zeile.Split(';');
                if (werte.Length != 6)
                {
                    throw new FormatException("Ungültige Zeile in Adressen.txt.");
                }
                adressen.Add(new Adresse(werte[0], werte[1], int.Parse(werte[2]), werte[3], werte[4], werte[5]));
            }
            foreach (string zeile in File.ReadAllLines(personenDatei))
            {
                string[] werte = zeile.Split(';');
                if (werte.Length != 6)
                {
                    throw new FormatException("Ungültige Zeile in Personen.txt.");
                }
                int adressIndex = int.Parse(werte[3]);
                if (adressIndex < 0 || adressIndex >= adressen.Count)
                {
                    throw new FormatException("Eine Person hat keine gültige Adresse.");
                }
                personen.Add(new Person(int.Parse(werte[0]), werte[1], werte[2], adressen[adressIndex],
                    DateTime.ParseExact(werte[4], "yyyy-MM-dd", CultureInfo.InvariantCulture), werte[5]));
            }
        }

        private void DatenSpeichern()
        {
            Directory.CreateDirectory(datenOrdner);
            List<string> adressZeilen = new List<string>();
            foreach (Adresse adresse in adressen)
            {
                adressZeilen.Add(string.Join(";", adresse.Strasse, adresse.Hausnummer, adresse.PLZ.ToString(),
                    adresse.Ort, adresse.Bundesland, adresse.Land));
            }
            List<string> personenZeilen = new List<string>();
            foreach (Person person in personen)
            {
                // Der Index verbindet die Person mit der Adresse in Adressen.txt.
                personenZeilen.Add(string.Join(";", person.Id.ToString(), person.Vorname, person.Nachname,
                    adressen.IndexOf(person.Hauptwohnsitz).ToString(), person.Geburtsdatum.ToString("yyyy-MM-dd"), person.EMail));
            }
            File.WriteAllLines(Path.Combine(datenOrdner, "Adressen.txt"), adressZeilen);
            File.WriteAllLines(Path.Combine(datenOrdner, "Personen.txt"), personenZeilen);
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (!datenGeladen)
            {
                return;
            }
            try
            {
                DatenSpeichern();
            }
            catch (Exception ex)
            {
                e.Cancel = true;
                txtStatus.Text = "Speichern fehlgeschlagen: " + ex.Message + " Bitte erneut versuchen.";
            }
        }
    }
}
