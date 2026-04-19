string[] squares = { " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
bool play = true;
bool spotcheck = false;
int xwin = 0;
int owin = 0;
int draw =0;
string win = "Nul";
string input = " ";
string player = "O";
string score = " ";
string gameboard = (squares[7] + "|" + squares[8] + "|" + squares[9] + "\n-----\n" + squares[4] + "|" + squares[5] + "|" + squares[6] + "\n-----\n" + squares[1] + "|" + squares[2] + "|" + squares[3]);
int played = 0;
squares[played] = player;
while (play == true)
{
    gameboard = (squares[7] + "|" + squares[8] + "|" + squares[9] + "\n-----\n" + squares[4] + "|" + squares[5] + "|" + squares[6] + "\n-----\n" + squares[1] + "|" + squares[2] + "|" + squares[3]);
    score = "X wins: " + xwin + ". O Wins: " + owin + ". Draws:" + draw;
    if (win == "X" || win == "O" || win == "No one")
    {
        Console.WriteLine("\n"+win + " Wins!!");
        Console.WriteLine(gameboard);
        Console.WriteLine(score);
        Console.WriteLine("Play again? (Yes or No)\n");
        input = Console.ReadLine();
        if (input == "Yes")
        {
            play = true;
            Console.Clear();
        }
        else if (input == "No")
        {
            Console.WriteLine(score + "\nGame over!");
            play = false;
            System.Environment.Exit(0);
        }
        win = "Nul";
        squares = new string[] { " ", " ", " ", " ", " ", " ", " ", " ", " ", " " };
    }
    else
    {
        if (player == "X")
            player = "O";
        else if (player == "O")
            player = "X";
        Console.WriteLine("\nCurrent Player: " + player);
        Console.WriteLine(gameboard);
        spotcheck = true;
        while (spotcheck == true)
        {
            Console.WriteLine("Please Enter Wanted Square (1-9) or Score, Board or End:");
            input = Console.ReadLine();
            if (input == "Score")
            {
                Console.WriteLine("\n" + score + "\n");
            }
            else if (input == "End")
            {
                Console.WriteLine(score + "\nGame over!");
                play = false;
                System.Environment.Exit(0);
            }
            else if (input == "Board")
            { Console.WriteLine("\n" + gameboard); }
            else if (input == "1" || input == "2" || input == "3" || input == "4" || input == "5" || input == "6" || input == "7" || input == "8" || input == "9")
            {
                played = Convert.ToInt32(input);
                if (squares[played] == " ")
                {
                    squares[0] = " ";
                    squares[played] = player;
                    spotcheck = false;
                }
                else
                { Console.WriteLine("\nInvalid!"); }
            }
            else
            { Console.WriteLine("\nInvalid!"); }
        }
        if (squares[7] + squares[8] + squares[9] == "XXX" || squares[4] + squares[5] + squares[6] == "XXX" || squares[1] + squares[2] + squares[3] == "XXX" || squares[7] + squares[4] + squares[1] == "XXX" || squares[8] + squares[5] + squares[2] == "XXX" || squares[9] + squares[6] + squares[3] == "XXX" || squares[7] + squares[5] + squares[3] == "XXX" || squares[9] + squares[5] + squares[1] == "XXX")
        {
            win = "X";
            xwin = xwin + 1;
            player = "O";
        }
        else if (squares[7] + squares[8] + squares[9] == "OOO" || squares[4] + squares[5] + squares[6] == "OOO" || squares[1] + squares[2] + squares[3] == "OOO" || squares[7] + squares[4] + squares[1] == "OOO" || squares[8] + squares[5] + squares[2] == "OOO" || squares[9] + squares[6] + squares[3] == "OOO" || squares[7] + squares[5] + squares[3] == "OOO" || squares[9] + squares[5] + squares[1] == "OOO")
        {
            win = "O";
            owin = owin + 1;
            player = "O";
        }
        else if (squares[1] != " " && squares[2] != " " && squares[3] != " " && squares[4] != " " && squares[5] != " " && squares[6] != " " && squares[7] != " " && squares[8] != " " && squares[9] != " ")
        {
            win = "No one";
            draw = draw + 1;
            player = "O";
        }
        else
            win = "Nul";
    }
}