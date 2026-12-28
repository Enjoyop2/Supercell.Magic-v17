namespace Supercell.Magic.Servers.Core.Database
{
    using System.Data.Common;

    // SQL fragments here take server-owned column names, paths and expressions.
    // Values coming from clients always go through DbParameters.
    public interface IDatabaseDialect
    {
        DbConnection Open(string path, bool shortTimeout);
        DbTransaction BeginSnapshot(DbConnection connection);
        DbTransaction BeginWrite(DbConnection connection, string scope);

        string Integer { get; }
        string Blob { get; }
        string Identity { get; }
        string Now { get; }
        string ForUpdate { get; }
        string NoticeIndex { get; }
        string ValidDocument { get; }
        string After(string name, string operation, string statement, string condition = null);
        string JsonText(string path, string column = "json");
        string JsonNumber(string path, string column = "json");
        string JsonBoolean(string path, string column = "json");
        string JsonArray(string column, string path = null);
        string JsonSet(string column, string key, string parameter);
        string ContainsName(string expression);
        string JsonField(string column, string parameter);
    }
}
