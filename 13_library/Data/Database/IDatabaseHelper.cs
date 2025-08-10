using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Data.Database
{
    public interface IDatabaseHelper
    {
        // 返回IDbConnection接口
        IDbConnection GetConnection();
        DataTable ExecuteQuery(string sql, IDbDataParameter[]? parameters = null);
        int ExecuteNonQuery(string sql, IDbDataParameter[]? parameters = null);
        object ExecuteScalar(string sql, IDbDataParameter[]? parameters = null);
        DataSet ExecuteQueryDataSet(string sql, IDbDataParameter[]? parameters = null);

    }
}
