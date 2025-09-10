

public class Game
        {
            public static void Main(string[] args)
            {
                // Начальное состояние игры
                string currentLocation = "темная комната";
                bool hasKey = false;
                bool hasWon = false;

                Console.WriteLine("Добро пожаловать в игру-квест!");

                while (!hasWon && currentLocation != "Game_Over") // Основной игровой цикл
                {
                    Console.WriteLine($"\nВы находитесь в: {currentLocation}");

                    if (currentLocation == "темная комната")
                    {
                        Console.WriteLine("Есть только один выход.");
                        Console.Write("Что вы хотите сделать? (войти / осмотреться): ");
                        string input = Console.ReadLine().ToLower();

                        if (input == "войти")
                        {
                            currentLocation = "коридор";
                        }
                        else if (input == "осмотреться")
                        {
                            Console.WriteLine("Вы нашли ключ!");
                            hasKey = true;
                        }
                    }
                    else if (currentLocation == "коридор")
                    {
                        Console.WriteLine("Перед вами запертая дверь.");
                        if (hasKey)
                        {
                            Console.Write("Что вы хотите сделать? (открыть дверь / вернуться): ");
                            string input = Console.ReadLine().ToLower();
                            if (input == "открыть дверь")
                            {
                                hasWon = true;
                                Console.WriteLine("Дверь открылась! Поздравляем, вы прошли квест!");
                            }
                            else if (input == "вернуться")
                            {
                                currentLocation = "темная комната";
                            }
                        }
                        else
                        {
                            Console.Write("Что вы хотите сделать? (вернуться / ждать): ");
                            string input = Console.ReadLine().ToLower();
                            if (input == "вернуться")
                            {
                                currentLocation = "темная комната";
                            }
                            else if (input == "ждать")
                            {
                                Console.WriteLine("Прождав немного, ничего не происходит.");
                            }
                        }
                    }
                    // Добавьте другие локации и логику
                }

                Console.WriteLine("\nИгра окончена.");
            }
        }

    
