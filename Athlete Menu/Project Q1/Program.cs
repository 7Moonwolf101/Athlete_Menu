namespace Project_Q2
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.IO;
    using static System.Net.Mime.MediaTypeNames;
    using System.Xml.Linq;
    using System.Runtime.CompilerServices;

    internal class Program
    {
        
        static void Main(string[] args)
        {
            int choice = 0;
            bool exit = false;
            string filepath = "player_information.txt";



            List<Athlete> atheleteDetails = new List<Athlete>();
            while (exit == false) 
            {
                Console.WriteLine("---------------------------------------------------------");
                Console.WriteLine($"Welcome to the soccer management system!");
                Console.WriteLine($"Menu:");
                Console.WriteLine($"1. Add a player");
                Console.WriteLine($"2. Remove a player");
                Console.WriteLine($"3.Search for a player");
                Console.WriteLine($"4.Display All players");
                Console.WriteLine($"5.Print Player Information to file");
                Console.WriteLine($"6.Exit");
                Console.WriteLine($"Enter your Choice!");
                Console.WriteLine("---------------------------------------------------------");



                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }



                if (choice == 6)
                {
                    exit = true;
                }


                else if (choice == 1 )
                {                   
                   
                    try
                    {
                        addAthlete(atheleteDetails);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    
                }

                else if (choice == 2)
                {
                   


                    try
                    {
                        removeAthlete(atheleteDetails);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                else if (choice == 3)
                {
                   
                    try
                    {
                        seartchForAthlete(atheleteDetails);

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                else if (choice == 4)
                {
                    

                    try
                    {
                        displayAllAthletes(atheleteDetails);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }


                else if (choice == 5)
                {


                    try
                    {
                        printAthletesToFile(atheleteDetails);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }



                else 
                { 
                    Console.WriteLine("You have entered an invalid choice. Enter a number from 1-5");
                }

                
                
            }

            if (exit == true)
            {
                Environment.Exit(0);
            }

            void addAthlete(List<Athlete> athleteDetails)
            {
                Console.WriteLine($"Enter player details:");
                Console.WriteLine($"Name:");
                string playerName = Console.ReadLine();
                Console.WriteLine($"Age:");
                int playerAge = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Position:");
                string playerPosition = Console.ReadLine();

                Athlete athlete = new Athlete(playerName, playerAge, playerPosition);
                atheleteDetails.Add(athlete);
                Console.WriteLine("Player has successfully been added!");
            }

            void removeAthlete(List<Athlete> athleteDetails)
            {
                Console.WriteLine($"Enter the name of the player you want to remove: ");

                string name = Convert.ToString( Console.ReadLine() );

                int removedCount = atheleteDetails.RemoveAll(a => a.playerName.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (removedCount > 0)
                {
                    Console.WriteLine($"{removedCount} player(s) named {name} removed.");
                }
                else
                {
                    Console.WriteLine($"No player found with the name {name}.");
                }


            }

            void seartchForAthlete(List<Athlete> athleteDetails)
            {
                Console.WriteLine("Enter the name of the player to search for: ");
                string name = Console.ReadLine();

                var foundAthletes = athleteDetails.FindAll(a => a.playerName.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (foundAthletes.Count > 0)
                {
                    Console.WriteLine($"Found {foundAthletes.Count} player(s) named {name}:");
                    foreach (var athlete in foundAthletes)
                    {
                        Console.WriteLine($"Name: {athlete.playerName}, Age: {athlete.playerAge}, Position: {athlete.playerPosition}");
                    }
                }
                else
                {
                    Console.WriteLine($"No player found with the name {name}.");
                }
            }

            void displayAllAthletes(List<Athlete> athleteDetails)
            {
                Console.WriteLine("All players:");
                foreach (var athlete in athleteDetails)
                {
                    Console.WriteLine($"Name: {athlete.playerName}, Age: {athlete.playerAge}, Position: {athlete.playerPosition}");
                }
            }


            void printAthletesToFile(List<Athlete> athleteDetails)
            {

                
                StreamWriter sw = new StreamWriter(filepath);


                foreach (var athlete in athleteDetails)
                {
                    sw.WriteLine(athlete.playerName + " " + athlete.playerAge + " " + athlete.playerPosition);
                }

                sw.Close();
                Console.WriteLine("Player information printed to player_information.txt");

            }



        }
    }
}
