namespace _03_Versicherung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Versicherungsgesellschaft generali = new Versicherungsgesellschaft("Generali");
            Versicherungsgesellschaft uniqa = new Versicherungsgesellschaft("Uniqa");

            Person anna = new Person("Anna");
            Person ben = new Person("Ben");
            Person clara = new Person("Clara");
            Person david = new Person("David");
            Person emma = new Person("Emma");

            Versicherungsvertrag vertrag1 = new Versicherungsvertrag(generali, anna);
            Versicherungsvertrag vertrag2 = new Versicherungsvertrag(generali, ben);
            Versicherungsvertrag vertrag3 = new Versicherungsvertrag(uniqa, clara);
            Versicherungsvertrag vertrag4 = new Versicherungsvertrag(uniqa, david);

            vertrag1.MitversichertenHinzufuegen(emma);
            vertrag2.MitversichertenHinzufuegen(clara);
            vertrag3.MitversichertenHinzufuegen(emma);
            vertrag4.MitversichertenHinzufuegen(anna);
        }
    }
}
