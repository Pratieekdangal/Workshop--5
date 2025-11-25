namespace WorkshopTask3
{
    public class Teacher
    {
        public string Name { get; set; } = string.Empty;

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English.");
        }

        public void SalaryInfo()
        {
            Console.WriteLine("Salary cannot be overridden.");
        }
    }
}
