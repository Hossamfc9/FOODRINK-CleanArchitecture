namespace FOODRINK.Data.AppMetaData;
public static class Router
{
    public const string root = "api";
    public const string version = "v1";
    public const string rule = root + "/" + version;

    public static class CustomerRout
    {
        public const string Prefix = rule + "/customer";
        public const string GetAll = Prefix;
        public const string GetById = Prefix + "/{id}";
        public const string Add = Prefix + "/add";
        public const string Edit = Prefix + "/edit";
        public const string Delete = Prefix + "/delete/{id}";
    }
    public static class UserRout
    {
        public const string Prefix = rule + "/user";
        public const string GetAll = Prefix;
        public const string GetAllPaginated = Prefix + "/paginated";
        public const string Edit = Prefix + "/edit";
    }
}
