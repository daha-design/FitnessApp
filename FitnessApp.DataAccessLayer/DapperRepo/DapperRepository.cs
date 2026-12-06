using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using Dapper;
using FitnessApp.Core.Interfaces;
using FitnessApp.DataAccessLayer.Interfaces;
using Microsoft.Data.SqlClient;

namespace FitnessApp.DataAccessLayer.DapperRepo
{
    /// <summary>
    /// Реализует CRUD-операции с помощью Dapper.
    /// Имя таблицы равно имени класса с окончанием "s" (Trainings, Exercises).
    /// </summary>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private readonly PropertyInfo[] _columns;

        public DapperRepository(string connectionString)
        {
            _connectionString = connectionString;
            _tableName = typeof(T).Name + "s";
            _columns = typeof(T)
                .GetProperties()
                .Where(p => p.Name != nameof(IDomainObject.ID) && p.CanWrite && IsSimpleType(p.PropertyType))
                .ToArray();
        }

        private static bool IsSimpleType(Type type)
        {
            Type t = Nullable.GetUnderlyingType(type) ?? type;
            return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal) || t == typeof(DateTime);
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public void Add(T entity)
        {
            string columns = string.Join(", ", _columns.Select(p => "[" + p.Name + "]"));
            string values = string.Join(", ", _columns.Select(p => "@" + p.Name));
            string sql = $"INSERT INTO [{_tableName}] ({columns}) VALUES ({values}); SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (IDbConnection db = CreateConnection())
            {
                entity.ID = db.QuerySingle<int>(sql, entity);
            }
        }

        public void Delete(T entity)
        {
            string sql = $"DELETE FROM [{_tableName}] WHERE [ID] = @ID";

            using (IDbConnection db = CreateConnection())
            {
                db.Execute(sql, new { entity.ID });
            }
        }

        public IEnumerable<T> ReadAll()
        {
            string sql = $"SELECT * FROM [{_tableName}]";

            using (IDbConnection db = CreateConnection())
            {
                return db.Query<T>(sql).ToList();
            }
        }

        public T? ReadById(int id)
        {
            string sql = $"SELECT * FROM [{_tableName}] WHERE [ID] = @ID";

            using (IDbConnection db = CreateConnection())
            {
                return db.QueryFirstOrDefault<T>(sql, new { ID = id });
            }
        }

        public void Update(T entity)
        {
            string setPart = string.Join(", ", _columns.Select(p => $"[{p.Name}] = @{p.Name}"));
            string sql = $"UPDATE [{_tableName}] SET {setPart} WHERE [ID] = @ID";

            using (IDbConnection db = CreateConnection())
            {
                db.Execute(sql, entity);
            }
        }
    }
}