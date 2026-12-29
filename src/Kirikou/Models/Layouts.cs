namespace Kirikou.Models;

public static class Layouts
{
    public static readonly string[] Level1 =
    {
        "#############",
        "#A..........#",
        "#.#F###.###.#",
        "#.#.#...#Wo.#",
        "#.#.#.###o###",
        "#.#F....#h.o#",
        "#.###.#.#W..#",
        "#.h...#....Z#",
        "#############",
    };
    public static readonly string[] Level2 =
    {
        "#############",
        "#A....#..Wo.#",
        "#.###.#.###.#",
        "#.#o..F.#...#",
        "#.#.###.#.#.#",
        "#......W....#",
        "#.###.###P###",
        "#K..#..o#.FZ#",
        "#############",
    };
    
    public static readonly string[] Level3 =
    {
        "#############",
        "#A.o#..W..o.#",
        "#.#.#.###.#.#",
        "#K#...o...#.#",
        "#.###.#.###.#",
        "#..W..#.W...#",
        "##.####F#####",
        "#o...P..o.FZ#",
        "#############",
    };
    
    public static string[] Get(int number)
    {
        switch (number)
        {
            case 1:
                return Level1;
            case 2:
                return Level2;
            case 3:
                return Level3;
            default:
                throw new ArgumentOutOfRangeException(nameof(number), "Le niveau doit être 1, 2 ou 3.");
        }
    }
}
