using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13_library.Core.Common
{
    //`Data`属性为`object`类型，使用时需要强制类型转换，不够安全。
    //** 优化建议**：添加泛型版本、添加静态工厂方法

    /// <summary>
    /// 非泛型操作结果，兼容旧代码。推荐优先使用泛型版本。
    /// </summary>
    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        // 只保留一个构造函数，参数均有默认值
        public OperationResult(bool success = false, string message = "", object data = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        // 静态工厂方法
        public static OperationResult SuccessResult(object data = null, string message = "")
            => new OperationResult(true, message, data);

        public static OperationResult FailureResult(string message = "")
            => new OperationResult(false, message);
    }

    /// <summary>
    /// 泛型操作结果，类型安全，推荐使用。
    /// </summary>
    public class OperationResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }

        // 只保留一个构造函数，参数均有默认值
        public OperationResult(bool success = false, string message = "", T data = default)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        // 静态工厂方法
        public static OperationResult<T> SuccessResult(T data, string message = "")
            => new OperationResult<T>(true, message, data);

        public static OperationResult<T> FailureResult(string message = "")
            => new OperationResult<T>(false, message);
    }
}
