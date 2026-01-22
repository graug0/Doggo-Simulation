using System;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Threading;


namespace DogSim
{
    internal class Simulation
    {
        public class Stats
        {
            public int hunger;
            public int fun;
            public int happiness;
            public int evolution;
            public Stats()
            {
                hunger = 100;
                fun = 50;
                happiness = 50;
                evolution = 0;
            }
        }

        public class Player
        {
            public string name;
            public int sanity;
            public Player(string playerName)
            {
                name = playerName;
                sanity = 100;

            }
        }
        public void Intro()
        {
            Console.WriteLine("INTERCOM: thou hast been granted el' doggo! thou shalt care for the doggo that was once abandoned.");
            Console.ReadLine();
            Console.WriteLine("INTERCOM: le doggo shalt be fed, entertained and kept happy! just, don't let it (REDACTED). good luck!\n\n\n\n\n\n");
            Console.ReadLine();
        }

        public class SimulationRun
        {
            private Stats doggo = new Stats();
            public int day = 0;
            public void Run()
            {
                day += 1;
                doggo.hunger -= 10;
                doggo.fun -= 5;
                doggo.happiness -= 5;

                Console.WriteLine("\n\n\n\n\n\n\n\n\n\nDAY:" + day);
                Console.WriteLine("Doggo stats, hunger: " + doggo.hunger + ", fun: " + doggo.fun + ", happiness: " + doggo.happiness + ", ???: " + doggo.evolution);
            }
            public void RandomEvent()
            {
                Random rand = new Random();
                int roll = rand.Next(1, 5);

                switch (roll)
                {
                    case 1:
                        Console.WriteLine("EVENT: There he stands excitedly, tail wagging, eyes gleaming; and mouth oozing some sort of black tar.\n");
                        doggo.happiness += 5;
                        break;

                    case 2:
                        Console.WriteLine("EVENT: He jumps around excitedly; seemingly in a state of 'zoomies'. You find it cute, besides the soulless eyes.\n");
                        doggo.fun += 10;
                        break;

                    case 3:
                        Console.WriteLine("EVENT: He rubs his head on your leg, whining and watching you with his dark puppy eyes. You feel compelled to feed him.\n");
                        doggo.hunger += 15;
                        break;

                    case 4:
                        Console.WriteLine("EVENT: He sits by the corner, whining at the direction of a room. It's pitch black in there, you wish to not investigate\n");
                        doggo.happiness -= 10;
                        break;

                    default:
                        break;

                }

            }

            public void UserDecision()
            {
                Console.WriteLine("What do you want to do today?");
                for (int i = 0; i <  2; i++)
                {
                    if (i + 1 == 1)
                    {
                        Console.Write("Turn 1| Type 1 to 'feed', 2 'play', 3 'pet', 4 'waste turn', 5 'end day'\n");
                    }
                    
                    if (i + 1 == 2)
                    {
                        Console.WriteLine("Final turn: ");
                    }

                    string input = Console.ReadLine();

                    switch (input)
                    {
                        case "1":
                            Console.WriteLine("\nThe dog feasts upon the food you gave him\n");
                            doggo.hunger += 15;
                            break;

                        case "2":
                            Console.WriteLine("\nYou play with the doggo.\n");
                            doggo.fun += 10;
                            doggo.happiness += 5;
                            break;

                        case "3":
                            Console.WriteLine("\nYou pet the doggo.\n");
                            doggo.happiness += 15;
                            break;

                        case "4":
                            Console.WriteLine("\nYou ignore the doggo.\n");
                            break;

                        case "5":
                            Console.WriteLine("\nYou're too tired for this.\n");
                            i += 2;
                            break;

                        default:
                            Console.WriteLine("\nTry again?");
                            UserDecision();
                            break;
                    }
                }
            }

            public void Limits()
            {
                if (doggo.hunger > 100)
                {
                    doggo.happiness += 5;
                }

                if ((doggo.hunger > 100 && doggo.fun > 100) ||
                (doggo.hunger > 100 && doggo.happiness > 100))
                {
                    doggo.hunger = 100;
                    if (doggo.fun > 100)
                    {
                        doggo.fun = 100;
                    }
                    if (doggo.happiness > 100)
                    {
                        doggo.happiness = 100;
                    }

                    doggo.evolution += 1;
                }

                if (doggo.fun > 100)
                {
                    doggo.fun = 100;
                    doggo.happiness += 5;
                }

                if (doggo.happiness > 100)
                {
                    doggo.happiness = 100;
                    doggo.fun += 5;
                }

                if (doggo.hunger < 0 || doggo.fun < 0 || doggo.happiness < 0)
                {
                    Console.WriteLine("\n\n\n\n\nYour doggo, he grows; not physically, but mentally. The anger seeping out of him takes form, and he glares at you. Game over.");
                    Environment.Exit(0);
                }

                if (doggo.evolution >= 5)
                {
                    Console.WriteLine("\n\n\n\n\nYour doggo... it takes a different form. A form so grotesque, so horrifying; you're certain this 'pet' does not belong in this realm of reality. It's hungry, and turns towards you.");
                    Environment.Exit(0);
                }
            }

        }

        public class Program
        {
            static void Main(string[] args)
            {

                Simulation sim = new Simulation();
                sim.Intro();
                EvilDog doggolevil = new EvilDog();
                Thread thread1 = new Thread(new ThreadStart(doggolevil.Insane));
                thread1.Start();


                // Note: SimulationRun is a nested class, so we access it via Simulation
                Simulation.SimulationRun run = new Simulation.SimulationRun();

                while (true)
                {
                    run.Run();           // Day starts, stats drop
                    run.RandomEvent();   // Random event happens
                    run.UserDecision();  // User plays 3 turns
                    run.Limits();        // Check for Game Over

                    // Win Condition
                    if (run.day >= 30)
                    {
                        Console.WriteLine("\n\n\n\n\n\nThe dog stares at you, oddly. Today he does not want.");
                        Console.WriteLine("You try to pet him, but he steps away. He pants, black tar oozing out. Then, he says 'Thank you.'");
                        Console.WriteLine("The dog leaves, disappearing into the dark. You feel as if a large boulder had been lifted off your back.");
                        Console.ReadLine(); // Pause before closing
                        break;
                    }

                }
            }
        }


        public class EvilDog
        {
            private Player dood = new Player("playerName");
            private Stats doggo = new Stats();

            public void Insane()
            {
                for(int i = 100; i >= 0; i--)
                {

                    dood.sanity -= 1;
                    Thread.Sleep(500);

                    if (i == 75)
                    {
                        Console.WriteLine("\n\nYou hear.. voices. Whispers. Who's calling you?");
                        Console.WriteLine($"your sanity: {dood.sanity}\n\n");
                    }

                    if (i == 50)
                    {
                        Console.WriteLine("\n\nIt's hard to differentiate your conscious thoughts from the words uttered by that creature you're seeing in the dark.");
                        Console.WriteLine("Your doggo senses it, the evil presence. Your doggo's joy is detrimented.\n\n");
                        doggo.happiness -= 10;
                        doggo.fun -= 10;

                    }

                    if (i == 25)
                    {
                        Console.WriteLine("\n\nThe creature has grown confident. He looms over you often, even laying his hands on you. You're terrified");
                        Console.WriteLine("Your doggo is well aware of what's happening. He increases his (REDACTED) to help.\n\n");
                        doggo.evolution += 1;
                    }

                    if (i == 0)
                    {
                        Console.WriteLine("\n\nThe creature is actively trying to kill you. You're in no position to care for your doggo.");
                        Console.WriteLine("Your doggo understands, and has pushed himself to his max.\n");
                        doggo.evolution += 6;
                        doggo.hunger += 200;
                    }

                }
            }
        }
    }
}