using BichinhoVirtual;

Console.WriteLine("Pokemons");

pokemons Pokemon = new pokemons();
Pokemon.nascer();


while (Pokemon.estado)
{
    Console.WriteLine("[1] - Comer\n [2] - Correr\n [3] - Dormir\n [4] - Morrer\n ");
    var resultado=Console.ReadLine();
    switch (resultado)
    {
        case "1":Pokemon.comer(); break;
        case "2": Pokemon.correr(); break;
        case "3": Pokemon.dormir(); break;
        case "4": Pokemon.morrer(); break;

    }
}
