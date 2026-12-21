namespace DriverApp
{
    public class Driver
    {
        public int Id { get; set; }
        public string Fio {  get; set; }
        public string Phone { get; set; }

        public Driver(int id, string fio, string phone)
        {
            Id = id;
            Fio = fio;
            Phone = phone;
        }
    }
}
