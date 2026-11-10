using System.Collections.Generic;

namespace _03_Versicherung
{
    internal class Versicherungsgesellschaft
    {
        private List<Versicherungsvertrag> vertraege;

        public string Name { get; set; }

        public Versicherungsgesellschaft(string name)
        {
            Name = name;
            vertraege = new List<Versicherungsvertrag>();
        }

        internal void VertragHinzufuegen(Versicherungsvertrag vertrag)
        {
            if (!vertraege.Contains(vertrag))
            {
                vertraege.Add(vertrag);
            }
        }
    }
}
