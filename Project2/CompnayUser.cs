namespace Project2
{
    public class CompnayUser : User, IPermissionActions
    {
        public string UnifiedNumber { get; set; }
        private bool _IsExpired { get; set; }

        public bool IsExpired
        {
            get
            {
              
                _IsExpired = DateTime.Today > ExpirDate;
                return _IsExpired;
            }
            private set
            {
                _IsExpired = value;
            }
        }
        public DateTime ExpirDate { get; set; }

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
            Console.WriteLine($"PersonUser Id: {Id}, Name: {Name}, Phone: {PhoneNumber}, Email: {Email}, UnifiedNumber: {UnifiedNumber}, ExpirDate: {ExpirDate}, IsExpired: {IsExpired}");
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
