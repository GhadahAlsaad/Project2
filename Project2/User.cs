namespace Project2
{
    public class User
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
        private string _Email;
        public string Email
        {
            get 
            { 
                return _Email; 
            }
            set
            {
                if (!value.Contains("@") || !value.Contains("."))
                {
                    _Email = "Invalid email";
                }
                else
                {
                    _Email = value;
                }
            }
        }
        private string _PhoneNumber;
        public string PhoneNumber 
        { 
            get 
            { 
                return _PhoneNumber;
            } 
            set 
            {
                if (value.Length != 10)
                    _PhoneNumber = "Invalid Number";
                else
                    _PhoneNumber = value;
            } 
        }
        public List<Permissions> Permissions { get; set; }

    }
}
