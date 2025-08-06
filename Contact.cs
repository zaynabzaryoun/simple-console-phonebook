using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classExercise2
{
    internal class Contact
    {
        private string name;
        private string number;
        public Contact(string contactName, string contactNumber)
        {
            name = contactName;
            number = contactNumber;
        }

        public override string ToString()
        {
            return $"Name: {name}, Number: {number}\n";
        }
    }
}
