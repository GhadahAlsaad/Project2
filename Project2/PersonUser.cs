using System.Security;

namespace Project2
{
    public class PersonUser : User, IPermissionActions
    {
        public DateTime BirthDate {  get; set; }
        private int _Age { get; set; }
        public int Age 
        {
            get
            {
                return _Age;
            }
           private set 
            {
                _Age = DateTime.Now.Year - BirthDate.Year;
            } 
        }
        public Status Status { get; set; }

        public void AddPermission(Permissions p)
        {
            Permissions.Add(p);
        }

        public void AddPermission(List<Permissions> list)
        {
            foreach (var p in list)
                AddPermission(p);
        }

        public void RemovePermission(Permissions p)
        {
            Permissions.Remove(p);
        }

        public void HoldPermission(Permissions p)
        {
            p.Hold();
        }
        public void ShowInfo()
        {
            Console.WriteLine($"PersonUser Id: {Id}, Name: {Name}, Phone: {PhoneNumber}, Email: {Email}, Age: {Age}, Status: {Status}");
        }
        public List<Permissions> Search(string name, bool? isHold)
        {
            var result = Permissions.Where(x => (string.IsNullOrEmpty(name) ? true
            : !string.IsNullOrEmpty(x.Name) &&
            x.Name.Trim().ToLower().Contains(name.Trim().ToLower()))
            && (isHold.HasValue ? x.IsHold == isHold.Value : true)).ToList();

            if (!result.Any())
            {
                Console.WriteLine("No results found");
            }

            return result;
        }

    }
}
