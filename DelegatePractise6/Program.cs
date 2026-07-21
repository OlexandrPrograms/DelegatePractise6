namespace DelegatePractise6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Collection collection = new Collection();

            collection.CollectionChanged += (sender, message) =>
            {
                Console.WriteLine($"Collection changed: {message}");
            };

            collection.Add(5);
            collection.Edit(5, 10);
            collection.Delete(10);
        }
    }
}
