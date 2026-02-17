
using System.ComponentModel.Design;
using System.Numerics;

class Programm
{
    static int posx;
    static int posy;

    static int nextposx;
    static int nextposy;

    static bool validold = false;
    static bool validnew = false;

    static bool Player3 = true;
    static bool gameRunning = true;

    static void Main(string[] args)
    {
        int[,] SetUpGrid =
            {
               {2, 2, 2}, //0
               {0, 0, 0}, //1
               {3, 3, 3}, //2
              //0  1  2 
            };

        int[,] Grid =
            {
               {2, 2, 2},
               {0, 0, 0},
               {3, 3, 3},
            };

        while (true)
        {
            if (gameRunning == false)
            {
                Console.Clear();
                Console.WriteLine("Game End");
                Console.Write("[Do u want to play again 1/2] : ");
                string inPut = Console.ReadLine();

                if (inPut == "1")
                {
                    Console.Clear();
                    gameRunning = true;
                    SetUpGrid = Grid;
                }
                else if (inPut == "2")
                {
                    Console.WriteLine("GAME END");
                    break;
                }

            }

            while (gameRunning == true)
            {
                {
                    if (Player3 == true)
                    {
                        Console.WriteLine("Player 3 ist am zug");
                        Console.WriteLine();
                    }
                    else if (gameRunning == true)
                    {
                        Console.WriteLine("Player 2 ist am zug");
                        Console.WriteLine();
                    }
                }
                draw_grid(SetUpGrid);
                MovePossible(SetUpGrid);

                Console.Write("[X Cords] : ");
                string input_posx = Console.ReadLine();

                Console.Write("[Y Cords] : ");
                string input_posy = Console.ReadLine();
                oldinput_check(input_posy, input_posx, SetUpGrid);


                Console.Write("[TO X Cords] : ");
                string next_posx = Console.ReadLine();

                Console.Write("[TO Y Cords] : ");
                string next_posy = Console.ReadLine();
                newinput_check(next_posx, next_posy, SetUpGrid);

                movement3(SetUpGrid);
                HasAny3InRow0(SetUpGrid);
                HasAny2InRow2(SetUpGrid);
            }
        }

        static void oldinput_check(string input_posy, string input_posx, int[,] grid)
        {
            bool inposy = int.TryParse(input_posy, out posy);
            bool inposx = int.TryParse(input_posx, out posx);

            if (inposx && inposy && (posx < 3 && posy < 3))
            {
                //Console.WriteLine("position X " + posx);
                //Console.WriteLine("position Y " + posy);
                Console.WriteLine();
                Console.WriteLine("Grid : " + grid[posy, posx]);
                Console.WriteLine();
                Console.WriteLine();
                validold = true;
            }
            else
            {
                Console.WriteLine("INVAILD INPUT");
                validnew = false;
            }
        }

        static void newinput_check(string next_posx, string next_posy, int[,] grid)
        {
            bool nextiny = int.TryParse(next_posy, out nextposy);
            bool nextinx = int.TryParse(next_posx, out nextposx);

            if (nextinx && nextiny && (nextposx < 3 && nextposy < 3))
            {
                //Console.WriteLine("position X " + posx);
                //Console.WriteLine("position Y " + posy);
                Console.WriteLine();
                Console.WriteLine("TOGrid : " + grid[nextposy, nextposx]);
                Console.WriteLine();
                Console.WriteLine();
                validnew = true;
            }
            else
            {
                Console.WriteLine("INVAILD INPUT");
                validnew = false;
            }
        }

        static void movement3(int[,] grid)
        {

            if (grid[posy, posx] == 3 && grid[nextposy, nextposx] == 0 && validold && validnew && posy - 1 == nextposy && posx == nextposx && Player3)
            {
                Console.Clear();
                grid[posy, posx] = 0;
                grid[nextposy, nextposx] = 3;
                Player3 = !Player3;
            }
            else if (grid[posy, posx] == 3 && grid[nextposy, nextposx] == 2 && validold && validnew && posy - 1 == nextposy && (posx - 1 == nextposx || posx + 1 == nextposx) && Player3)
            {
                Console.Clear();
                grid[posy, posx] = 0;
                grid[nextposy, nextposx] = 3;
                Player3 = !Player3;
            }
            else if (grid[posy, posx] == 2 && grid[nextposy, nextposx] == 0 && validold && validnew && posy + 1 == nextposy && posx == nextposx && Player3 == false)
            {
                Console.Clear();
                grid[posy, posx] = 0;
                grid[nextposy, nextposx] = 2;
                Player3 = !Player3;
            }
            else if (grid[posy, posx] == 2 && grid[nextposy, nextposx] == 3 && validold && validnew && posy + 1 == nextposy && (posx - 1 == nextposx || posx + 1 == nextposx) && Player3 == false)
            {
                Console.Clear();
                grid[posy, posx] = 0;
                grid[nextposy, nextposx] = 2;
                Player3 = !Player3;
            }
            else
            {
                Console.Clear();
                Console.WriteLine("INVALID INPUT");
                Console.WriteLine();
            }

        }

        static void MovePossible(int[,] grid)
        {
            for (int i = 0; i < grid.GetLength(0); i++)      
            {
                for (int j = 0; j < grid.GetLength(1); j++)  
                {
                    if (grid[i, j] == 3 && gameRunning && Player3)
                    {
                        if (i - 1 >= 0 && grid[i - 1, j] == 0)
                        {
                            
                        } 
                        else if (
                            (i - 1 >= 0 && j + 1 < grid.GetLength(1) && grid[i - 1, j + 1] == 2) ||
                            (i - 1 >= 0 && j - 1 >= 0 && grid[i - 1, j - 1] == 2)
                        )
                        {
                            
                        }
                        else
                        {
                            gameRunning = false;
                            Console.Clear();
                            Console.WriteLine("GAMEOVER Player 3 won");

                        }
                    }

                    else if (grid[i, j] == 2 && gameRunning && !Player3)
                    {
                        if (i + 1 < grid.GetLength(0) && grid[i + 1, j] == 0)
                        {
                            
                        }
                        else if (
                            (i + 1 < grid.GetLength(0) && j + 1 < grid.GetLength(1) && grid[i + 1, j + 1] == 3) ||
                            (i + 1 < grid.GetLength(0) && j - 1 >= 0 && grid[i + 1, j - 1] == 3)
                        )
                        {
                            
                        }
                        else
                        {
                            gameRunning = false;
                            Console.Clear();
                            Console.WriteLine("GAMEOVER Player 2 won");
                            
                        }
                    }
                }
            }
        }

        static void HasAny3InRow0(int[,] grid)
        {
            for (int i = 0; i < grid.GetLength(1); i++)
            {
                if (grid[0, i] == 3)
                {
                    gameRunning = false;
                }

            }
        }

        static void HasAny2InRow2(int[,] grid)
        {
            for (int i = 0; i < grid.GetLength(1); i++)
            {
                if (grid[2, i] == 2)
                {
                    gameRunning = false;


                }

            }
        }

        static void draw_grid(int[,] grid)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            int gridint = 0;

            for (int i = 0; i < rows; i++)
            {
                Console.Write("| ");
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(grid[i, j] + " ");

                    if (j == cols - 1)
                    {
                        Console.WriteLine("|  " + gridint);
                        gridint++;
                    }
                }

            }
            Console.WriteLine("           Y");
            Console.WriteLine("  0 1 2 X");
            Console.WriteLine();
        }
    }
}
