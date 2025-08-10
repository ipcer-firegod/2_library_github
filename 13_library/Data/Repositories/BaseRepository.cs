using _13_library.Core.Common;
using _13_library.Core.Entities;
using _13_library.Data.Database;
using _13_library.Data.Interfaces;
using Microsoft.Extensions.Logging;
using MySql.Data.MySqlClient;
using System.Data;
using System.Text;


namespace _13_library.Data.Repositories
{
    public abstract class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly IDatabaseHelper _dbHelper;
        protected readonly ILogger _logger;
        protected readonly string _tableName;
        protected readonly string[] _searchFields;

        protected BaseRepository(IDatabaseHelper dbHelper, ILogger logger, string tableName, string[] searchFields)
        {
            _dbHelper = dbHelper;
            _logger = logger;
            _tableName = tableName;
            _searchFields = searchFields;
        }

        // 通用添加方法
        public virtual OperationResult Add(T entity)
        {
            return ExecuteWithLogging(() =>
            {
                var parameters = CreateParameters(entity, includeId: false);
                //var sql = $"INSERT INTO {_tableName} ({string.Join(",",parameters.Select(p => p.ParameterName.TrimStart('@')))}) VALUES ({string.Join(",", parameters.Select(p => p.ParameterName))})";
                var sql = $"INSERT INTO {_tableName} (" +
                          $"{string.Join(",", parameters.Select(p => p.ParameterName.TrimStart('@')))}" +
                          $") VALUES ({string.Join(",", parameters.Select(p => p.ParameterName))})";

                int rows = _dbHelper.ExecuteNonQuery(sql, parameters);
                return rows > 0
                    ? OperationResult.SuccessResult($"{_tableName}添加成功")
                    : OperationResult.FailureResult($"{_tableName}添加失败");
            }, $"{_tableName}添加");
        }

        // 通用更新方法
        public virtual OperationResult Update(T entity)
        {
            return ExecuteWithLogging(() =>
            {
                var parameters = CreateParameters(entity, includeId: true);
                var setClause = string.Join(",", parameters.Where(p => p.ParameterName != "@Id")
                    .Select(p => $"{p.ParameterName.TrimStart('@')} = {p.ParameterName}"));

                var sql = $"UPDATE {_tableName} SET {setClause} WHERE Id = @Id";
                int rows = _dbHelper.ExecuteNonQuery(sql, parameters);

                return rows > 0
                    ? OperationResult.SuccessResult($"{_tableName}更新成功")
                    : OperationResult.FailureResult($"{_tableName}更新失败");
            }, $"{_tableName}更新");
        }

        // 通用删除方法
        public virtual OperationResult Delete(int id)
        {
            return ExecuteWithLogging(() =>
            {
                const string sql = "DELETE FROM {0} WHERE Id = @Id";
                var parameters = new[] { new MySqlParameter("@Id", id) };

                int rows = _dbHelper.ExecuteNonQuery(string.Format(sql, _tableName), parameters);
                return rows > 0
                    ? OperationResult.SuccessResult($"{_tableName}删除成功")
                    : OperationResult.FailureResult($"{_tableName}删除失败");
            }, $"{_tableName}删除");
        }

        // 通用查询单个实体方法
        public virtual OperationResult<T> GetById(int id)
        {
            return QueryWithLogging(() =>
            {
                var sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";
                var parameters = new[] { new MySqlParameter("@Id", id) };
                var dt = _dbHelper.ExecuteQuery(sql, parameters);

                return dt.Rows.Count == 0
                    ? OperationResult<T>.FailureResult($"未找到指定ID的{_tableName}")
                    : OperationResult<T>.SuccessResult(DataRowToEntity(dt.Rows[0]));
            }, $"{_tableName}查询");
        }

        // 通用查询所有实体方法
        public virtual OperationResult<IEnumerable<T>> GetAll()
        {
            return QueryWithLogging(() =>
            {
                var dt = _dbHelper.ExecuteQuery($"SELECT * FROM {_tableName}");
                return OperationResult<IEnumerable<T>>.SuccessResult(ConvertDataTableToEntities(dt));
            }, $"{_tableName}查询所有");
        }

        // 通用搜索方法
        public virtual OperationResult<IEnumerable<T>> Search(string? keyword = null, string? field = null)

        {
            return QueryWithLogging(() =>
            {
                var sql = new System.Text.StringBuilder($"SELECT * FROM {_tableName} WHERE 1=1");
                var parameters = new List<MySqlParameter>();

                if (!string.IsNullOrEmpty(keyword))
                {
                    var searchFields = field?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? _searchFields;
                    sql.Append(" AND (" + string.Join(" OR ", searchFields.Select(f => $"{f} LIKE @kw")) + ")");
                    parameters.Add(new MySqlParameter("@kw", $"%{keyword}%"));
                }

                var dt = _dbHelper.ExecuteQuery(sql.ToString(), parameters.ToArray());
                return OperationResult<IEnumerable<T>>.SuccessResult(ConvertDataTableToEntities(dt));
            }, $"{_tableName}搜索");
        }

        // 抽象方法：实体转换（由子类实现）
        protected abstract T DataRowToEntity(DataRow row);

        // 抽象方法：参数创建（由子类实现）
        protected abstract MySqlParameter[] CreateParameters(T entity, bool includeId);

        // 通用数据转换
        protected IEnumerable<T> ConvertDataTableToEntities(DataTable dt)
        {
            return dt.Rows.Cast<DataRow>().Select(DataRowToEntity);
        }

        // 通用命令执行方法
        protected OperationResult ExecuteWithLogging(Func<OperationResult> action, string operationName)
        {
            try { return action(); }
            catch (Exception ex)
            {
                var errorMsg = $"{operationName}失败: {ex.Message}";
                _logger?.LogError(ex, errorMsg);
                return OperationResult.FailureResult(errorMsg);
            }
        }

        // 通用查询执行方法
        protected OperationResult<T> QueryWithLogging<T>(Func<OperationResult<T>> action, string operationName)
        {
            try { return action(); }
            catch (Exception ex)
            {
                var errorMsg = $"{operationName}失败: {ex.Message}";
                _logger?.LogError(ex, errorMsg);
                return OperationResult<T>.FailureResult(errorMsg);
            }
        }
    }
}
