using System;

namespace WindowsFormsApp2
{
    public class CitizenProfile
    {
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; set; }
        public string CitizenshipStatus { get; set; }

        public CitizenProfile(string fullName, string idNumber, string citizenshipStatus)
        {
            FullName = fullName;
            IDNumber = idNumber;
            CitizenshipStatus = citizenshipStatus;
            Age = CalculateAge();
        }

        private int CalculateAge()
        {
            if (string.IsNullOrEmpty(IDNumber) || IDNumber.Length < 6)
                return 0;

            string yyPart = IDNumber.Substring(0, 2);
            string mmPart = IDNumber.Substring(2, 2);
            string ddPart = IDNumber.Substring(4, 2);

            if (!int.TryParse(yyPart, out int yy) ||
                !int.TryParse(mmPart, out int mm) ||
                !int.TryParse(ddPart, out int dd))
            {
                return 0;
            }

            int currentYearShort = DateTime.Now.Year % 100;
            int century = (yy > currentYearShort) ? 1900 : 2000;
            int fullYear = century + yy;

            try
            {
                DateTime birthDate = new DateTime(fullYear, mm, dd);
                int age = DateTime.Now.Year - birthDate.Year;

                if (DateTime.Now.Month < birthDate.Month ||
                   (DateTime.Now.Month == birthDate.Month && DateTime.Now.Day < birthDate.Day))
                {
                    age--;
                }

                return age;
            }
            catch
            {
                return 0;
            }
        }

        public string ValidateID()
        {
            if (string.IsNullOrEmpty(IDNumber))
                return "Invalid ID. No ID number entered.";

            if (IDNumber.Length != 13)
                return "Invalid ID. ID number must be exactly 13 digits.";

            foreach (char c in IDNumber)
            {
                if (!char.IsDigit(c))
                    return "Invalid ID. ID number must contain digits only.";
            }

            if (Age <= 0 || Age > 120)
                return "Invalid ID. Calculated age is not realistic.";

            return $"Valid ID. {CitizenshipStatus} is {Age} years old.";
        }
    }
}