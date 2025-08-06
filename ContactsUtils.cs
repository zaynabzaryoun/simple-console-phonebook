using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classExercise2
{
    public static class ContactsUtils
    {
        public static bool UserWantToContinue(string wantContinue)
        {
            return wantContinue == "yes" || wantContinue == "YES" || wantContinue == "Yes";
        }
        public static bool IsInvalidNumber(string number)
        {
            return number == string.Empty || number.Length < 10 || number.Length > 13;
        }
    }
}
