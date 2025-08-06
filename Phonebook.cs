using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classExercise2
{
    internal class Phonebook
    {
        private string contactList;
        
        public string AddContact(string contact)
        {
            return contactList += contact; 
        }


        public void ShowContacts()
        {
            Console.WriteLine($"Your phonebook: \n {contactList}");
        }



    }
}
