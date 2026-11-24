using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using _02_Personenverwaltung;

namespace PersonenverwaltungWPF
{
    public partial class MainWindow : Window
    {
        private List<Adresse> adressen = new List<Adresse>();
        private List<Person> personen = new List<Person>();

        public MainWindow()
        {
            InitializeComponent();
            DatenAnlegen();
            foreach (Adresse adresse in adressen)
            {
                ListViewItem zeile = new ListViewItem();
                zeile.Tag = adresse;
                zeile.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                zeile.Content = ZeileErstellen(new string[]
                {
                    adresse.Strasse, adresse.Hausnummer, adresse.PLZ.ToString(),
                    adresse.Ort, adresse.Bundesland, adresse.Land
                });
                lvAdressen.Items.Add(zeile);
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

        private void lvAdressen_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Nur auf einen Doppelklick in einer Datenzeile reagieren.
            ListViewItem zeile = ItemsControl.ContainerFromElement(lvAdressen, e.OriginalSource as DependencyObject) as ListViewItem;
            if (zeile == null)
            {
                return;
            }

            Adresse adresse = zeile.Tag as Adresse;
            if (adresse == null)
            {
                return;
            }

            lvPersonen.Items.Clear();
            foreach (Person person in personen)
            {
                if (person.Hauptwohnsitz == adresse)
                {
                    ListViewItem personenZeile = new ListViewItem();
                    personenZeile.Tag = person;
                    personenZeile.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                    personenZeile.Content = ZeileErstellen(new string[]
                    {
                        person.Id.ToString(), person.Vorname, person.Nachname,
                        person.Geburtsdatum.ToString("dd.MM.yyyy"), person.EMail
                    });
                    lvPersonen.Items.Add(personenZeile);
                }
            }

        }

        private UniformGrid ZeileErstellen(string[] werte)
        {
            UniformGrid zeile = new UniformGrid();
            zeile.Columns = werte.Length;

            foreach (string wert in werte)
            {
                TextBlock zelle = new TextBlock();
                zelle.Text = wert;
                zelle.Margin = new Thickness(4);
                zelle.TextWrapping = TextWrapping.Wrap;
                zeile.Children.Add(zelle);
            }

            return zeile;
        }
    }
}
