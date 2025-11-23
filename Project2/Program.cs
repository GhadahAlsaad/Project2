using Project2;


var person = new PersonUser
{
    Name = "Person",
    Email = "person@gmail.com",
    PhoneNumber = "07900000",
    BirthDate = DateTime.Now,
    Status = Status.Single,
    Permissions = new List<Permissions>()
};

var company = new CompnayUser
{
    Name = "Company",
    Email = "company@gmail.com",
    PhoneNumber = "07900000",
    UnifiedNumber = "123",
    ExpirDate = DateTime.Now,
    Permissions = new List<Permissions>()
};

var p1 = new Permissions { Name = "Read" };
var p2 = new Permissions { Name = "Write" };
var p3 = new Permissions { Name = "Delete" };
var p4 = new Permissions { Name = "Share" };
var permissionsList = new List<Permissions> { p1, p2, p3, p4 };
var p5 = new Permissions { Name = "Export" };

person.AddPermission(new List<Permissions> { p1, p2, p3 });
company.AddPermission(new List<Permissions> { p4 });
company.AddPermission(p5);

person.Search("read", null);
company.Search("share", null);

person.HoldPermission(p1);
company.HoldPermission(p4);

person.Search("read", true);
company.Search("share", true);

person.RemovePermission(p2);
company.RemovePermission(p5);