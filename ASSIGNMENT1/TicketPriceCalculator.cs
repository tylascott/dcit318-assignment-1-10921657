    class TicketPriceCalculator
    {
        public static void Run()
        {
            Console.Clear();
            Console.WriteLine("=== Movie Ticket Price Calculator ===");
            Console.WriteLine("Enter your age:");
            
            try
            {
                string input = Console.ReadLine();
                int age = Convert.ToInt32(input);
                
                if (age < 0)
                {
                    Console.WriteLine("Error: Age cannot be negative.");
                }
                else
                {
                    decimal ticketPrice = CalculateTicketPrice(age);
                    
                    Console.WriteLine($"Age: {age}");
                    Console.WriteLine($"Ticket Price: GHC{ticketPrice}");
                    
                    if (age <= 12)
                    {
                        Console.WriteLine("Child discount applied!");
                    }
                    else if (age >= 65)
                    {
                        Console.WriteLine("Senior citizen discount applied!");
                    }
                    else
                    {
                        Console.WriteLine("Regular price - no discount applied.");
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid age (whole number).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }
        
        private static decimal CalculateTicketPrice(int age)
        {
            const decimal regularPrice = 10.00m;
            const decimal discountPrice = 7.00m;
            
            if (age <= 12 || age >= 65)
            {
                return discountPrice;
            }
            else
            {
                return regularPrice;
            }
        }
    }