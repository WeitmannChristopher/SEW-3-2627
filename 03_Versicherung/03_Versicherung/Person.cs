using System.Collections.Generic;

namespace _03_Versicherung
{
    internal class Person
    {
        private List<Versicherungsvertrag> versicherungen;
        private List<Versicherungsvertrag> mitversicherter;

        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
            versicherungen = new List<Versicherungsvertrag>();
            mitversicherter = new List<Versicherungsvertrag>();
        }

        internal void VersicherungHinzufuegen(Versicherungsvertrag vertrag)
        {
            if (!versicherungen.Contains(vertrag))
            {
                versicherungen.Add(vertrag);
            }
        }

        internal void MitversicherungHinzufuegen(Versicherungsvertrag vertrag)
        {
            if (!mitversicherter.Contains(vertrag))
            {
                mitversicherter.Add(vertrag);
            }
        }
    }
}
