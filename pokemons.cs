using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BichinhoVirtual
{
    public class pokemons
    {
        public string nome { get; set; }
        public int forca { get; set; }
        public int caloria { get; set; }
        public bool estado { get; set; }
        public int idade { get; set; }
        public string classe { get; set; }
        public void nascer()
        {
            Console.WriteLine("Digite o nome do Pokemon:");
            nome = Console.ReadLine();
            Console.WriteLine("Digite a classe do Pokemon:");
            classe = Console.ReadLine();

            forca = 10;
            caloria = 10;
            idade = 0;
            estado = true;
        }    
            public void morrer()
        {
            forca = 0;
            estado = false;
        }
        public void comer()
        {
            if (estado == true && caloria < 100)
            {
               
                caloria += 10;
                forca -= 2;
            }
        }

        public void correr()
        {
            if (estado == true && caloria  > 0)
            {

                forca -= 5;
                caloria -= 5;
            }
        }
        public void dormir()
        {
            if (estado == true)
            {
                forca = 10;
                caloria -= 2;
            }
        }
    }
}
