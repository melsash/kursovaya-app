namespace KursovayaApp.Models
{
    public class Employee
    {
        public string Name { get; set; } = string.Empty;

        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public double HourlyRate { get; set; }

        public double WorkedHours
        {
            get
            {
                if (CheckOut <= CheckIn)
                    return 0;

                return (CheckOut - CheckIn).TotalHours;
            }
        }

        public double Salary
        {
            get
            {
                return WorkedHours * HourlyRate;
            }
        }
    }
}