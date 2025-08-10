using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.Common
{
    //`Data`属性为`object`类型，使用时需要强制类型转换，不够安全。
    //** 优化建议**：添加泛型版本
    // 添加静态工厂方法

    internal class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public OperationResult()
        {
            Success = false;
            Message = string.Empty;
        }

        public OperationResult(bool success) : this()
        {
            Success = success;
        }

        public OperationResult(bool success, string message) : this(success)
        {
            Message = message;
        }

        public OperationResult(bool success, string message, object data) : this(success, message)
        {
            Data = data;
        }
    }
}
