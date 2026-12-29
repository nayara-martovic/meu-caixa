using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using static SQLitePCL.raw;

namespace CashBox.Repository.Helpers
{
    /// <summary>Identifica o motivo de um erro do banco ao gravar.</summary>
    public static partial class DbUpdateExceptionHelper
    {
        /// <summary>Indica violação de chave única, incluindo a chave primária repetida.</summary>
        public static bool IsUniqueViolation(this DbUpdateException exception) =>
            exception.InnerException is SqliteException
            {
                SqliteExtendedErrorCode: SQLITE_CONSTRAINT_UNIQUE or SQLITE_CONSTRAINT_PRIMARYKEY
            };

        /// <summary>Indica violação de chave estrangeira. O SQLite não informa qual foi o vínculo.</summary>
        public static bool IsForeignKeyViolation(this DbUpdateException exception) =>
            exception.InnerException is SqliteException { SqliteExtendedErrorCode: SQLITE_CONSTRAINT_FOREIGNKEY };

        /// <summary>Propriedades da chave única violada. Vazio se não for possível identificar.</summary>
        public static IReadOnlyList<string> GetUniqueFields(this DbUpdateException exception)
        {
            var properties = exception.Entries.SelectMany(x => x.Metadata.GetProperties()).ToList();

            // O SQLite só informa as colunas no texto: "UNIQUE constraint failed: category.name".
            return UniqueColumnsRegex().Match(exception.InnerException?.Message ?? string.Empty)
                .Groups["column"].Captures
                .Select(x => properties.Find(property => property.GetColumnName() == x.Value)?.Name)
                .OfType<string>()
                .ToList();
        }

        [GeneratedRegex(@"UNIQUE constraint failed: (?:\w+\.(?<column>\w+)(?:, )?)+")]
        private static partial Regex UniqueColumnsRegex();
    }
}
