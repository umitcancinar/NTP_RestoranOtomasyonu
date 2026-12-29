using System.Data.Common;
using Microsoft.Data.Sqlite;

namespace Restoran.Testler
{
    internal static partial class Program
    {
        private static DbConnection Baglanti(string yol) => new SqliteConnection($"Data Source={yol};Pooling=False");
    }
}
