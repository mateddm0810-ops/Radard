namespace radard;

class Program
{
    static void Main(string[] args)
    {
        //Variables
        double vitesse;


        //Saisie pour l'utilisateur
        Console.WriteLine("Entrez la vitesse");
        vitesse=Convert.ToDouble(Console.ReadLine());
        if(vitesse > 110)
        {
            Console.WriteLine("Excès de vitesse , amende de 50000 FCFA");
        }
        else if(vitesse < 40)
        {
            Console.WriteLine("Vitesse trop base, danger");
        }
        else
        {
             Console.WriteLine("Viesse correcte.Bonne route !!!");
        }
}    }
        
