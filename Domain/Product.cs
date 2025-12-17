namespace ConsoleEShop.Models
{
    public class Product
    {
        public int Id { get; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        private static int _nextId = 0; //Temporary solution. Id must be assigned by DB
        public Product()
        {
            Id = IncrNextID();
        }
        
        public static int IncrNextID()
        {
            int temp = _nextId;
            _nextId++;
            return temp;
        }
        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Price: {Price}";
        }
    }
}
