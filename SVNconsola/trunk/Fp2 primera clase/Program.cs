using System.Globalization;

namespace Fp2_primera_clase
{
    internal class Program
    {// structs (registros)
        const double EPS = 1e-15;
        struct Colores //declaras tipo
        {
            public string amarillo; //declaración de campos
            public string rojo;
            public int cosas; 
            //...
        }
        static void Main(string[] args)
        {
            Colores uncolor; //la variable uncolor es como un array pero cada elemento puede tener distintos tipos
            uncolor.amarillo = "si";
            uncolor.rojo = "no";

            Dias d = Dias.Sabado;
            d++;    // se comporta como int
            Finde(d);   
            Console.WriteLine(d);   // se comporta como un string
            foreach (Dias d2 in Enum.GetValues(typeof(Dias))) Console.WriteLine(d2);
        }
        //tipo enumerado
        enum Dias { Lunes,Martes,Miercoles,Jueves,Viernes,Sabado,Domingo} 

        static bool Eqdouble (double c1, double c2) { return Math.Abs(c1 - c2) < EPS; }

        static bool Finde (Dias d)
        { return d >= Dias.Sabado; }
                            //
                            //cosas de polinomios
                            //
        struct Monomio
        {
            public double coef;
            public int exp;
        }
        struct Polinomio
        {
            public Monomio[] mon;
            public int nMon; //numero de monomios
        }

        static  void LeeMonomio (out Monomio p)
        {
            p.exp = 0;
            p.coef=int.Parse(Console.ReadLine());
            if (!Eqdouble(p.coef,0)) p.exp = int.Parse(Console.ReadLine());
        }
        static void LeePolinomio (out Polinomio p)
        {
            p.mon=new Monomio[100];
            p.nMon = 0;

            Monomio m;
            LeeMonomio(out m);
        }
        //me perdí cosas
        static void Leearchivo (string a, out Polinomio p)
        {
            StreamReader file;
            file=new StreamReader(a);
            p.nMon = 0;
            p.mon= new Monomio[100];

            while(!file.EndOfStream)
            {
                string s = file.ReadLine();
                //string ss=s.Split " ";
            }
        }
        //ayuda estoy perdida
        // algoritmos de ordenacion

    }
}
