namespace PRELIM_LAB3_31A1_ZAINULCALEB_MONTANO.Models
{
    public class BaseEntity
    {
        public string CustomerID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public DateTime Birthday { get; set; }

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - Birthday.Year;
                if (Birthday > today.AddYears(-age)) age--;
                return age;
            }
        }

        public string FullName => $"{FirstName} {MiddleName} {LastName}";
    }
}