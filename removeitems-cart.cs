
using System;
using System.Collections.Generic;

class Cart
{
    static List<string> items = new List<string>
    {
        "Laptop",
        "Headphones",
        "Mouse",
        "Keyboard"
    };

    static void DisplayItems()
    {
        Console.WriteLine("\nShopping Cart:");

        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i]}");
        }
    }

    static void RemoveItem(int itemNumber)
    {
        if (itemNumber >= 1 && itemNumber <= items.Count)
        {
            string removedItem = items[itemNumber - 1];
            items.RemoveAt(itemNumber - 1);

            Console.WriteLine($"{removedItem} removed successfully!");
        }
        else
        {
            Console.WriteLine("Invalid item number.");
        }
    }

    static void Main()
    {
        DisplayItems();

        Console.Write("\nEnter item number to remove: ");
        int number = Convert.ToInt32(Console.ReadLine());

        RemoveItem(number);

        DisplayItems();
    }
}
