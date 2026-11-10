using System.Collections.Generic;

namespace _03_Versicherung
{
    internal class Versicherungsvertrag
    {
        private Versicherungsgesellschaft versicherungsgesellschaft;
        private Person versicherungsnehmer;
        private List<Person> mitversicherte;

        public Versicherungsvertrag(Versicherungsgesellschaft gesellschaft, Person nehmer)
        {
            versicherungsgesellschaft = gesellschaft;
            versicherungsnehmer = nehmer;
            mitversicherte = new List<Person>();

            // Die Beziehung wird auf beiden Seiten gespeichert.
            versicherungsgesellschaft.VertragHinzufuegen(this);
            versicherungsnehmer.VersicherungHinzufuegen(this);
        }

        public void MitversichertenHinzufuegen(Person person)
        {
            if (!mitversicherte.Contains(person))
            {
                mitversicherte.Add(person);
                person.MitversicherungHinzufuegen(this);
            }
        }
    }
}
