
#

## 陌生
架构，分层架构、洋葱架构、垂直架构
Nuget包，Mysql.Data、Configuration、Configuration.JSON，配置文件App.config -> appsettings.json
dto、依赖注入
yield return，语法糖
异常处理、记录日志？

## 问题
- 1.BorrowRepository中操作的是数据库实体（如 `BorrowRecord`），而不是 DTO。DTO 是在服务层转换后用于传输的对象。
DTO 的作用是将数据库实体与 UI 或外部接口解耦，提供更灵活的数据传输方式。通常在服务层中将实体转换为 DTO，以便在 UI 层或 API 中使用。

- 2.UserRepsoitory中添加、修改User类、数据库中的User时，有几个参数没有操作，比如Salt、RegistrationDate。
而且在此文件中，似乎无法识别FullName属性，明明已经定义，却说没有。
不操作，是可以为NULL？还是其他原因？感觉可能就是因为没有识别完整，所以没有操作。

- 3.（1）在Repository.cs文件中有大量重复代码段。getByName、id、等等 
    （2）查找主键时只有一个结果，不需要使用list储存结果。
    （3） List语句放在try外还是try内更好？

- 4.IBookService.cs和IBookRepository.cs中，方法并不完全一致。比如
        IEnumerable<BookDto> SearchBooks(string keyword);
        IEnumerable<BookDto> GetAvailableBooks();
        IEnumerable<BookDto> GetBorrowedBooks();

        IEnumerable<Book> SearchBooks(string keyword);
        IEnumerable<Book> GetBooksByStatus(bool isAvailable);
多出来的是，从GetBooksByStatus方法中获取了true、false两种状态

那，IBookService和IBookRepository，也就是说，Service和Repository的方法不完全一致，但大体上是一致的么？
我先直接从Repository复制到Service行不行？
Service和Repository的区别在于，Service是对外提供的接口，Repository是对数据库操作的接口。

可以看IUserService和IUserRepository,这两个也有不一样的。

- 5.有一些属性没有。BorrowRecordDto中没有BookTitle、Username等属性。
-ai-：这是因为 DTO 只包含需要传输的数据，而这些属性可能在服务层或 UI 层通过其他方式获取
（如通过 BookId 和 UserId 查询得到）。DTO 的设计是为了简化数据传输，避免直接暴露数据库结构。

？在BorrowService中              // 如果BookRecord中没有BookTitle字段，但BookRecordDto中有，这里怎么使用BookTitle呢？
                    // 如果是从其他地方得到，那是从BookService中获取的？

- 6.GetBorrowRecordById,GetBorrowRecordsByUserId中，有细微差别，用Id（主键？）查找时，会多一部分：
                if (record == null)
                {
                    return null; // 或者抛出异常
                }
以及，很多地方重复代码段了。。。再提一次。




## ai DTO
**DTO** 是 **Data Transfer Object**（数据传输对象）的缩写。

---

### 1. DTO 是什么？

DTO 是一种用于在不同层（如服务层、数据访问层、UI层）之间传递数据的对象。它通常只包含数据属性，不包含业务逻辑。

---

### 2. 为什么要用 DTO？

- **解耦**：DTO 将数据库实体（如 `BorrowRecord`）与界面或外部接口解耦，防止直接暴露数据库结构。
- **安全性**：可以只暴露需要的数据，隐藏敏感字段。
- **灵活性**：DTO 可以组合多个实体的数据，或添加额外的显示字段（如 `BookTitle`、`Username`）。
- **便于序列化**：DTO 适合用于网络传输、API 返回等场景。

---

### 3. 具体怎么使用？

**示例：借阅记录**

- 数据库实体（`BorrowRecord`）只包含数据库字段。
- DTO（`BorrowRecordDto`）可以包含更多展示或传输需要的字段。

#### 典型用法流程：

1. **数据访问层** 查询数据库，返回实体对象（如 `BorrowRecord`）。
2. **服务层** 将实体对象转换为 DTO（如 `BorrowRecordDto`），补充额外信息（如书名、用户名）。
3. **UI层** 只与 DTO 交互，显示或编辑数据。

#### 代码示例

```csharp
// 实体
var record = new BorrowRecord { BookId = 1, UserId = 2, ... };

// 服务层转换为 DTO
var dto = new BorrowRecordDto
{
    BorrowRecordDtoId = record.BorrowRecordId,
    BookId = record.BookId,
    BookTitle = "C#入门经典", // 通过 BookId 查询得到
    UserId = record.UserId,
    Username = "张三",        // 通过 UserId 查询得到
    BorrowDate = record.BorrowDate,
    DueDate = record.DueDate,
    ReturnDate = record.ReturnDate,
    Notes = record.Notes
};

// UI层只用 dto 展示数据
```

---

**总结**：  
DTO 用于不同层之间安全、灵活地传递数据，避免直接暴露数据库结构，提升系统的可维护性和安全性。



## ai 依赖注入有关
你的理解是正确的：  
**BookTitle** 字段并不属于 `BorrowRecord` 实体（数据库表），而是属于 `BorrowRecordDto`，用于前端展示或数据传输。  
在实际开发中，`BookTitle` 需要通过 `BookId` 关联到图书表，再查出对应的书名。

---

### 具体做法

1. **BookTitle 的来源**
   - 通过 `BookId` 查询图书信息（如 `BookService` 或 `BookRepository`），获取书名。
   - 不是直接存储在借阅记录表（BorrowRecord）中的。

2. **在 BorrowService 中的实现方式**
   - 需要在 `BorrowService` 中注入 `IBookService`（或 `IBookRepository`），在映射 DTO 时通过 `BookId` 查询书名。

---

### 示例代码

假设你有如下接口：

```csharp
public interface IBookService
{
    BookDto GetBookById(int bookId);
}
```

则 `BorrowService` 构造函数和 `MapToDto` 方法应这样写：

```csharp
private readonly IBorrowRepository _borrowRepository;
private readonly IBookService _bookService;

public BorrowService(IBorrowRepository borrowRepository, IBookService bookService)
{
    _borrowRepository = borrowRepository;
    _bookService = bookService;
}

// 辅助方法：映射实体到DTO
private BorrowRecordDto MapToDto(BorrowRecord record)
{
    var book = _bookService.GetBookById(record.BookId);
    return new BorrowRecordDto
    {
        Id = record.Id,
        BookId = record.BookId,
        BookTitle = book?.Title ?? string.Empty,
        UserId = record.UserId,
        // 其他字段...
        BorrowDate = record.BorrowDate,
        DueDate = record.DueDate,
        ReturnDate = record.ReturnDate,
        Notes = record.Notes
    };
}
```

---

### 总结

- `BookTitle` 不是直接存储在借阅记录表中的，而是通过 `BookId` 查询图书表获得。
- 推荐在 `BorrowService` 中注入 `IBookService`，在组装 DTO 时动态获取书名。
- 这样可以保证 DTO 数据完整且解耦，符合分层架构设计原则。




## ai dto、注入
你的问题非常专业，下面分点详细解答：

---

### 1. 在 AddBorrowRecord、UpdateBorrowRecord 方法中如何获取 BookTitle 和 Username？

**原则**：  
- `BookTitle` 和 `Username` 不是 `BorrowRecord` 实体的字段，而是通过 `BookId`、`UserId` 关联查得，主要用于 DTO 展示或业务校验。

**用法建议**：

- **在 AddBorrowRecord、UpdateBorrowRecord 中**，如果你需要用到 `BookTitle` 或 `Username`（比如用于日志、校验、返回结果等），可以像在 `MapToDto` 中一样，通过注入的 `IBookService` 和 `IUserService` 获取：

```csharp
var book = _bookService.GetBookById(recordDto.BookId);
var user = _userService.GetUserById(recordDto.UserId);
var bookTitle = book?.Title ?? string.Empty;
var username = user?.Username ?? string.Empty;
```

- **举例：用于返回 OperationResult 的 Message**：

```csharp
return new OperationResult(true, $"用户 {username} 成功借阅了《{bookTitle}》");
```

- **注意**：  
  - 只有在需要展示或业务逻辑用到时才查，不要在保存到数据库的实体中加这两个字段。
  - 如果只是保存借阅记录，直接用 `BookId`、`UserId` 即可。

---

### 2. 此文档可优化的地方

#### （1）构造函数依赖注入不完整

当前构造函数只注入了 `IBookService`，但 `MapToDto` 里用到了 `_userService`，应补全：

```csharp
public BorrowService(IBorrowRepository borrowRepository, IBookService bookService, IUserService userService)
{
    _borrowRepository = borrowRepository;
    _bookService = bookService;
    _userService = userService;
}
```

#### （2）代码重复优化

- **异常处理重复**：每个方法都 try-catch 并抛出类似异常，可以封装为统一的异常处理方法或用 AOP/装饰器简化。
- **DTO映射重复**：`records.Select(MapToDto)` 多次出现，可以提取为一个通用方法。
- **校验逻辑重复**：`BorrowValidator.Validate(recordDto)` 每次都写，可以封装为私有方法。

#### （3）建议的优化代码结构

##### 1. 提取通用异常处理

可以写一个私有方法：

```csharp
private OperationResult TryExecute(Func<OperationResult> action, string errorMsg)
{
    try
    {
        return action();
    }
    catch (Exception ex)
    {
        return new OperationResult(false, $"{errorMsg}: {ex.Message}");
    }
}
```
然后这样用：

```csharp
public OperationResult AddBorrowRecord(BorrowRecordDto recordDto)
{
    var validationResult = BorrowValidator.Validate(recordDto);
    if (!validationResult.Success) return validationResult;

    return TryExecute(() =>
    {
        var borrowRecord = new BorrowRecord
        {
            BookId = recordDto.BookId,
            UserId = recordDto.UserId,
            BorrowDate = recordDto.BorrowDate,
            DueDate = recordDto.DueDate,
            ReturnDate = recordDto.ReturnDate,
            Notes = recordDto.Notes
        };
        return _borrowRepository.AddBorrowRecord(borrowRecord);
    }, "添加借阅记录失败");
}
```

##### 2. 批量DTO映射

```csharp
private IEnumerable<BorrowRecordDto> MapToDtos(IEnumerable<BorrowRecord> records)
{
    return records.Select(MapToDto);
}
```

##### 3. 校验逻辑封装

```csharp
private OperationResult ValidateBorrowRecord(BorrowRecordDto recordDto)
{
    return BorrowValidator.Validate(recordDto);
}
```

---

#### （4）其他建议

- **方法命名**：建议所有方法名统一风格（如 GetAllBorrowRecords，不要加 Dto 后缀）。
- **注释和文档**：为每个方法加上 XML 注释，便于维护和自动生成文档。
- **异常处理**：对于只读操作（如 Get），可以直接抛出异常或返回 null，不必都用 OperationResult。

---

### 总结

1. 需要 BookTitle/Username 时，通过服务查出即可，不要存到实体。
2. 构造函数应注入所有依赖。
3. 异常处理、DTO映射、校验等可提取为通用方法，减少重复。
4. 保持方法命名、注释、异常处理风格一致，提升代码可维护性。

如需具体优化代码示例，可进一步说明。




##  `BookTitle` 和 `Username` 
你的观察是正确的：  
当前 `AddBorrowRecord` 方法**并没有**直接为 `BorrowRecordDto` 填充 `BookTitle` 和 `Username` 字段。  
实际上，`AddBorrowRecord` 方法的主要职责是将 DTO 转为实体并存储，**BookTitle** 和 **Username** 这两个字段不会被存入数据库（实体 `BorrowRecord` 也没有这两个字段），它们只用于展示或数据传输。

### 详细说明

- **添加借阅记录时**，只会将 `BookId` 和 `UserId` 等信息存入数据库。
- **BookTitle** 和 **Username** 的填充，通常发生在“查询/展示”时（即 DTO 映射时），而不是“添加”时。
- 在你的 `MapToDto` 方法中，已经通过 `_bookService.GetBookById(record.BookId)` 和 `_userService.GetUserById(record.UserId)` 获取并填充了 `BookTitle` 和 `Username`。

### 典型流程

1. **添加时**  
   - 只存储 `BookId`、`UserId` 等。
2. **查询/展示时**  
   - 通过 `MapToDto`，用 `BookId` 查 `BookTitle`，用 `UserId` 查 `Username`，再组装成 DTO 返回给 UI。

### 如果你想在添加成功后返回包含 `BookTitle` 和 `Username` 的 DTO

你可以在 `AddBorrowRecord` 成功后，重新查询并组装 DTO：

```csharp
public OperationResult AddBorrowRecord(BorrowRecordDto recordDto)
{
    var validationResult = ValidateBorrowRecord(recordDto);
    if (!validationResult.Success) return validationResult;

    return TryExecute(() =>
    {
        var borrowRecord = MapToEntity(recordDto);
        var result = _borrowRepository.AddBorrowRecord(borrowRecord);
        if (result.Success)
        {
            // 假设仓储返回了新插入的ID
            var newRecord = _borrowRepository.GetBorrowRecordById(borrowRecord.Id);
            var dto = MapToDto(newRecord);
            return new OperationResult(true, "添加借阅记录成功", dto);
        }
        return result;
    }, "添加借阅记录失败");
}
```

---

**总结：**  
- `BookTitle` 和 `Username` 不会在添加时直接存储或赋值，而是在查询/展示时通过服务查出并填充到 DTO。
- 你的代码已经在 `MapToDto` 中正确处理了这两个字段。  
- 如果需要在添加后立即返回完整 DTO，可以如上所示补充逻辑。



## ai 依赖注入究竟是什么？（ai一行一行补全出来的。）
依赖注入（Dependency Injection，DI）是一种**软件设计模式**，用于实现控制反转（Inversion of Control，IoC）。它的核心思想是将对象的依赖关系从代码中抽离出来，通过外部注入的方式提供给对象，而不是在对象内部直接创建或管理这些依赖。
### 1. 为什么要使用依赖注入？
- **解耦**：依赖注入使得类之间的依赖关系更加松散，降低了模块之间的耦合度。
- **可测试性**：通过依赖注入，可以轻松地替换依赖对象（如使用 Mock 对象进行单元测试），提高代码的可测试性。
- **可维护性**：依赖注入使得代码更易于维护和扩展，因为依赖关系被集中管理，可以在不修改类的情况下更改依赖实现。
- **灵活性**：可以在运行时动态地注入不同的依赖实现，提供更大的灵活性。
- **配置管理**：依赖注入容器可以集中管理应用程序的配置和依赖关系，使得配置更清晰。
- **生命周期管理**：依赖注入容器可以管理对象的生命周期（如单例、瞬态等），简化资源管理。

### 2. 如何使用依赖注入？
依赖注入通常有三种方式：构造函数注入、属性注入和方法注入。最常用的是构造函数注入。
#### 2.1 构造函数注入
在构造函数中声明依赖项，依赖注入容器会在创建对象时自动注入这些依赖。
```csharp
public class BookService
{
    private readonly IBookRepository _bookRepository;
    // 通过构造函数注入依赖
    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }
    public IEnumerable<BookDto> GetAllBooks()
    {
        return _bookRepository.GetAllBooks();
    }
}
```
#### 2.2 属性注入
在类中声明属性，依赖注入容器会在创建对象后设置这些属性。
```csharp
public class BookService
{
    public IBookRepository BookRepository { get; set; }
    // 属性注入
    public void Initialize(IBookRepository bookRepository)
    {
        BookRepository = bookRepository;
    }
    public IEnumerable<BookDto> GetAllBooks()
    {
        return BookRepository.GetAllBooks();
    }
}
```
#### 2.3 方法注入
在方法参数中声明依赖项，依赖注入容器会在调用方法时注入这些依赖。
```csharp
public class BookService
{
    public IEnumerable<BookDto> GetAllBooks(IBookRepository bookRepository)
    {
        return bookRepository.GetAllBooks();
    }
}
```
### 3. 依赖注入容器
依赖注入容器是一个框架或库，用于管理对象的创建和依赖关系的注入。常见的依赖注入容器有：
- .NET Core 内置的依赖注入容器
- Autofac
- Ninject
- Unity
- Castle Windsor

### 4. .NET Core 中的依赖注入
.NET Core 内置了一个轻量级的依赖注入容器，可以通过 `Startup.cs` 文件中的 `ConfigureServices` 方法进行配置。
```csharp
public void ConfigureServices(IServiceCollection services)
{
    // 注册依赖
    services.AddScoped<IBookRepository, BookRepository>();
    services.AddScoped<IBookService, BookService>();
}
```
### 5. 总结
依赖注入是一种设计模式，用于实现控制反转，降低模块之间的耦合度，提高代码的可测试性、可维护性和灵活性。
通过依赖注入容器，可以集中管理应用程序的依赖关系和配置，使得代码更清晰、更易于理解和扩展。


## 异常处理
日志记录
    // 添加日志记录
    Console.WriteLine($"Error retrieving books: {ex.Message}");
    // 可以考虑使用日志框架如Serilog、NLog等
    return new List<Book>(); // 统一返回空集合而不是null




你的问题很有代表性，下面详细解答：

---

## 1. 如何让添加、删除图书方法返回自定义结果类型？

### 步骤

1. **定义自定义结果类型**  
   例如，可以定义一个泛型结果类型 `Result<T>` 或 `OperationResult<T>`，包含操作是否成功、消息、数据等属性：

```csharp
public class Result<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }

    public Result(bool success, string message, T data = default)
    {
        Success = success;
        Message = message;
        Data = data;
       }
   }
```

2. **修改接口和实现**  
   将 `IBookRepository` 相关方法签名改为返回 `Result<T>`，如：

```csharp
Result<Book> AddBook(Book book);
   Result<bool> DeleteBook(int id);
```

   实现时返回自定义类型：

```csharp
public Result<Book> AddBook(Book book)
   {
       // ...数据库操作
       if (成功)
           return new Result<Book>(true, "添加成功", book);
       else
           return new Result<Book>(false, "添加失败");
   }
```

### 影响

- **接口风格变化**：  
  原来所有操作都返回 `OperationResult`，现在有的返回 `Result<T>`，有的返回集合或实体，接口风格变得不统一。
- **调用方代码需同步调整**：  
  需要根据新返回类型做相应的处理和类型判断。

---

## 2. 如果返回空集合呢？

- 对于查询方法（如 `GetAllBooks`），如果发生异常或没有数据，返回空集合（如 `new List<Book>()`）是常见做法。
- 这样调用方可以直接遍历，不用担心空引用异常，代码更简洁。

**示例：**
```csharp
public IEnumerable<Book> GetAllBooks()
{
    try
    {
        // ...数据库查询
        return books;
    }
    catch
    {
        return new List<Book>(); // 返回空集合
    }
}
```

---

## 3. 推荐哪种返回形式？

### 增删改方法
- 推荐返回**自定义结果类型**（如 `OperationResult` 或 `Result<T>`），这样可以携带操作成功与否、消息、必要的数据（如新ID）。
- 这样调用方可以根据 `Success` 字段判断是否成功，并获取详细信息。

### 查询方法
- 推荐返回**集合**（如 `IEnumerable<Book>`），如果出错返回空集合。
- 这样调用方可以直接遍历，代码简洁，符合 C# 习惯。

---

## 总结

- **增删改**：推荐返回 `OperationResult` 或自定义泛型结果类型，便于传递操作状态和消息。
- **查询**：推荐返回集合，异常时返回空集合，调用方无需额外判断。
- **接口风格统一**：建议同一类操作（如增删改）返回同一类型，查询返回集合，保持风格一致，便于维护。

如需具体代码示例或泛型结果类型实现，可随时告知。


#
在仓储（Repository）层，**应当只操作实体类（Entity）对象，而不是DTO对象**。  
DTO（数据传输对象）主要用于数据展示、前后端交互、API返回等，Repository 层关注的是与数据库的直接交互和实体的持久化。

---

## 1. Repository层操作的对象类型

- **Repository层**：只处理实体类（如 `BorrowRecord`、`Book`、`User`），不处理DTO。
- **DTO**：通常在Service层或Controller层进行实体与DTO的转换。

---

## 2. BorrowRepository中的参数与映射处理

### CreateParametersFromRecord

- 只需要处理 `BorrowRecord` 的数据库字段（如 `BookId`、`UserId`），**不需要处理 Book、User 导航属性，也不需要处理 BookTitle、UserName**。
- 只需将 `BorrowRecord` 的主属性转为参数即可。

**示例：**
```csharp
private MySqlParameter[] CreateParametersFromRecord(BorrowRecord record, bool includeId = false)
{
    var list = new List<MySqlParameter>
    {
        new MySqlParameter("@BookId", record.BookId),
        new MySqlParameter("@UserId", record.UserId),
        new MySqlParameter("@BorrowDate", record.BorrowDate),
        new MySqlParameter("@DueDate", record.DueDate),
        new MySqlParameter("@ReturnDate", (object?)record.ReturnDate ?? DBNull.Value),
        new MySqlParameter("@Notes", record.Notes ?? string.Empty)
    };
    if (includeId)
        list.Add(new MySqlParameter("@Id", record.Id));
    return list.ToArray();
}
```

---

### MapToBorrowRecord

- 只需将 `DataRow` 映射为 `BorrowRecord` 实体对象。
- **不需要**在此处处理 `Book`、`User` 导航属性，也不需要处理 `BookTitle`、`UserName`。
- 如果需要 `Book` 或 `User` 的详细信息，建议在Service层通过关联查询后再组装DTO。

**示例：**
```csharp
private BorrowRecord MapToBorrowRecord(DataRow row)
{
    if (row == null) return null!;
    return new BorrowRecord
    {
        Id = Convert.ToInt32(row["Id"]),
        BookId = Convert.ToInt32(row["BookId"]),
        UserId = Convert.ToInt32(row["UserId"]),
        BorrowDate = Convert.ToDateTime(row["BorrowDate"]),
        DueDate = Convert.ToDateTime(row["DueDate"]),
        ReturnDate = row["ReturnDate"] != DBNull.Value ? Convert.ToDateTime(row["ReturnDate"]) : (DateTime?)null,
        Notes = row["Notes"]?.ToString()
        // Book、User属性不在此处赋值
    };
}
```

---

## 3. BookTitle、UserName 的处理

- 这些是**DTO层的职责**，不应在Repository层处理。
- 在Service层或DTO的 `FromEntity` 方法中，可以通过查找 `Book`、`User` 实体后赋值给DTO的 `BookTitle`、`UserName` 字段。

---

## 总结

- **Repository层**：只处理实体对象，参数和映射只关注数据库字段。
- **DTO层/Service层**：负责将实体对象转换为DTO，处理如 `BookTitle`、`UserName` 等展示属性。
- **导航属性**（如 `Book`、`User`）在Repository层通常不处理，除非做了多表联查并手动组装。

如需具体Service层组装DTO的示例，可随时告知。





#
下面对你给出的三种 `BookValidator` 实现方式进行对比分析，并给出最优推荐及代码。

---

## 1. 逐条手写校验（返回 OperationResult）

**优点：**
- 逻辑直观，易于理解和调试。
- 可以灵活地自定义每一条校验逻辑和返回信息。
- 直接返回 `OperationResult`，便于与业务层集成。

**缺点：**
- 代码冗长，重复性高，维护成本大。
- 只能返回第一条错误，不能一次性返回所有错误信息。
- 不易扩展和复用，校验规则分散。

---

## 2. 数据注解+业务规则（返回错误列表）

**优点：**
- 利用 .NET 标准的数据注解，减少重复代码，易于维护。
- 可以一次性返回所有校验错误，用户体验更好。
- 业务规则和数据注解分离，结构清晰。
- 易于扩展，便于后续增加新规则。

**缺点：**
- 需要实体类上有数据注解属性。
- 返回的是错误字符串列表，业务层需自行处理结果。
- 不能直接用于DTO校验（除非DTO也加注解）。

---

## 3. FluentValidation（第三方库，链式校验）

**优点：**
- 语法简洁，链式调用，易于阅读和维护。
- 支持复杂规则、条件校验、局部校验、国际化等高级特性。
- 可以直接用于DTO或实体，灵活性高。
- 易于单元测试和扩展。

**缺点：**
- 需要引入第三方库（FluentValidation）。
- 需要额外的依赖注入配置。
- 对于简单项目可能略显“重”。

---

## 推荐与最优实现

**推荐优先级：**
- 如果项目允许引入第三方库，**推荐使用 FluentValidation（方案3）**，最为灵活、强大、易维护。
- 如果只用.NET标准库，**推荐方案2**，结构清晰、易扩展。
- 方案1适合非常简单的小项目或临时脚本，不推荐用于正式项目。

---

## 最优代码（FluentValidation 方案）

假设你可以引入 FluentValidation：

```csharp
using _13_library.Core.DTOs;
using FluentValidation;
using System;

namespace _13_library.Service.Validation
{
    public class BookValidator : AbstractValidator<BookDto>
    {
        public BookValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("书名不能为空")
                .MaximumLength(100).WithMessage("书名长度不能超过100个字符");

            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("作者不能为空")
                .MaximumLength(50).WithMessage("作者名称不能超过50个字符");

            RuleFor(x => x.ISBN)
                .NotEmpty().WithMessage("ISBN不能为空")
                .Length(10, 13).WithMessage("ISBN长度必须在10-13个字符之间");

            RuleFor(x => x.PublicationDate)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("出版日期不能晚于当前日期");

            RuleFor(x => x.TotalCopies)
                .GreaterThan(0).WithMessage("总藏书量必须大于0");

            RuleFor(x => x.AvailableCopies)
                .GreaterThanOrEqualTo(0).WithMessage("可借数量不能小于0")
                .LessThanOrEqualTo(x => x.TotalCopies).WithMessage("可借数量不能大于总藏书量");
        }
    }
}
```

**使用方式：**

```csharp
var validator = new BookValidator();
var result = validator.Validate(bookDto);
if (!result.IsValid)
{
    var errors = string.Join("；", result.Errors.Select(e => e.ErrorMessage));
    // 返回或处理错误
}
```

---

## 总结

- **FluentValidation** 是最优选择，适合中大型项目，易于维护和扩展。
- 若不引入第三方库，推荐用数据注解+业务规则（方案2）。
- 方案1不推荐用于正式项目。

如需 FluentValidation 的 NuGet 安装和集成指导，可随时告知。