#

1.internal改成public？

2.异常处理不完整、不统一。可以提取出来，在每个方法中都使用。

3. MySQL不支持OUTPUT INSERTED.Id，使用LAST_INSERT_ID()？

4.测试？

5.异步处理？
        // 异步方法
        Task<DataTable> ExecuteQueryAsync(string sql, IDbDataParameter[]? parameters = null);
        Task<int> ExecuteNonQueryAsync(string sql, IDbDataParameter[]? parameters = null);
        Task<object> ExecuteScalarAsync(string sql, IDbDataParameter[]? parameters = null);