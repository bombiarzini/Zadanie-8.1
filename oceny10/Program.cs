

Console.WriteLine("Podaj ocene");
string ocena = Console.ReadLine();

int ocena1 = int.Parse(ocena);
switch (ocena1)
{
    case 1:
        Console.WriteLine("1 – Niedostateczny");
        break;

    case 2:
        Console.WriteLine("2 – Dopuszczający");
        break;

    case 3:
        Console.WriteLine(" 3 – Dostateczny ");
        break;

    case 4:
        Console.WriteLine("4 – Dobry ");
        break;

    case 5:
        Console.WriteLine("5 – Bardzo dobry ");
        break;

    case 6:
        Console.WriteLine("6 – Celujący ");
        break;
    default:
        Console.WriteLine("Bledna ocena");
        break;
}