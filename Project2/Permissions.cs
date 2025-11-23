namespace Project2
{
    public class Permissions
    {
        public int Id { get; private set; }
        private string _Name { get; set; }
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    _Name = "Invalid Name";
                }
                else
                {
                    _Name = value;
                }
            }
        }
        public bool IsHold {  get; private set; } = false;

        public void Hold()
        {
            IsHold = true;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Permission Id: {Id}, Name: {Name}, Holdness: {IsHold}");
        }

        public List<Permissions> Search(List<Permissions> Permissions, string name)
        {
            var result = Permissions.Where(x => (string.IsNullOrWhiteSpace(name)
                    ? true
                    : (!string.IsNullOrEmpty(x.Name) &&
                       x.Name.Trim().ToLower().Contains(name.Trim().ToLower()))
            )).ToList();

            if (!result.Any())
            {
                Console.WriteLine("No results found");
            }

            return result;
        }

    }
}
