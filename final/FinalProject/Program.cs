using System;
using System.Collections;
using System.Linq.Expressions;

class Program
{
    
    static void Main(string[] args)
    {
        bool isGameRunning = true;

        Menu myMenu = new Menu();
        Combat myCombat = new Combat();
        FileManagement myFile = new FileManagement();

        Console.WriteLine("Welcome to the Tower Battle Game!");
        Console.WriteLine("Try to reach the highest level possible!");

        int choice = myMenu.MainMenu();
        while (isGameRunning)
        {
            switch (choice)
            {
                case 1 :
                    bool isFileThere = myFile.ValidGameFileChecker();
                    if (isFileThere)
                    {
                        myCombat.CombatLoop();
                    }
                    else
                    {
                        return;
                    }
                    break;
                case 2 :
                    myCombat.CombatLoop();
                    break;
                case 3 :
                    myFile.LoadGameFile();
                    break;
                case 4 :
                    Console.Write("Thank you for playing!");
                    isGameRunning = false;
                    break;
                default :
                    Console.WriteLine("Invalid Input. Please try again.");
                    return;
            }
        }

    }
}