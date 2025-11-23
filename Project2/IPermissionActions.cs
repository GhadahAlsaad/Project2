namespace Project2
{
    public interface IPermissionActions
    {
        void AddPermission(Permissions p);
        void AddPermission(List<Permissions> list);
        void RemovePermission(Permissions p);
        void HoldPermission(Permissions p);
    }
}
