using classExercise2;
using Microsoft.VisualBasic.FileIO;
using System;

public class Program
{
    static void Main(string[] args)
    {


        Phonebook myPhonebook = new Phonebook();

        string option;
        bool isInValidPhoneNumber;

        Console.WriteLine("****** WELCOME TO SIMPLE CONSOLE PHONEBOOK ******");
        do
        {
            Console.WriteLine("** MENU ** \n 0.Create New Contact \n 1.Show The Contact List \n 2.Exit");
            option = Console.ReadLine();

            switch (option)
            {
                case "0":
                    Console.WriteLine("Enter the contact name: ");
                    string name1 = Console.ReadLine();
                    Console.WriteLine("Enter the contact number: ");
                    string number1 = Console.ReadLine();
                    isInValidPhoneNumber = ContactsUtils.IsInvalidNumber(number1);
                    while (isInValidPhoneNumber)
                    {
                        Console.WriteLine("Invalid phone number! enter a valid number: ");
                        number1 = Console.ReadLine();
                        isInValidPhoneNumber = ContactsUtils.IsInvalidNumber(number1);
                    }
                    Contact contact = new Contact(name1, number1);
                    string newContact = contact.ToString();
                    myPhonebook.AddContact(newContact);

                    break;

                case "1":
                    myPhonebook.ShowContacts();
                    break;
            }

        } while (option != "2");


        Console.WriteLine("Goodbye!");

    }
}
