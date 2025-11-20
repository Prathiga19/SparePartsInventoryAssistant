// See https://aka.ms/new-console-template for more information

        Console.WriteLine("Heii. Welcome to the Spare parts inventory! ");
        bool partAvaliable = false;

        while (!partAvaliable)
        {
            Console.WriteLine("Which part do u need? ");
            string line = Console.ReadLine();

            if (line == "hydraulic pump" || line == "PLC module" || line == "servo motor")
            {
                Console.WriteLine("I've got" + line + "here for u. byebye!");
                partAvaliable = true;
            }
            else if (line == "Do you actually have any parts?" || line == "Is there anything in stock at all?")
            {
                Console.WriteLine("We have 3 part(s)!");
                Console.WriteLine("hydraulic pump");
                Console.WriteLine("PLC module");
                Console.WriteLine("servo motor");
            }
            else
            {
                Console.WriteLine("I am sry but we don't have any" + line + "in the inventory");
            }
        }