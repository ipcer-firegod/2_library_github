using NUnit.Framework;
using Moq;
using _13_library.Data.Repositories;
using _13_library.Data.Database;
using _13_library.Core.Entities;
using _13_library.Core.Enums;
using System.Data;

namespace _13_library.Test.RepositoryTests
{
    [TestFixture]
    public class UserRepositoryTests
    {
        private Mock<IDatabaseHelper> _databaseHelperMock;
        private UserRepository _userRepository;

        [SetUp]
        public void Setup()
        {
            _databaseHelperMock = new Mock<IDatabaseHelper>();
            _userRepository = new UserRepository(_databaseHelperMock.Object);
        }

        [Test]
        public void GetUserById_ShouldReturnUser_WhenUserExists()
        {
            // Arrange
            var userId = 1;
            var dataTable = new DataTable();
            dataTable.Columns.Add("Id");
            dataTable.Columns.Add("FullName");
            dataTable.Columns.Add("Username");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("PasswordHash");
            dataTable.Columns.Add("Salt");
            dataTable.Columns.Add("Role");
            dataTable.Columns.Add("IsActive");
            dataTable.Columns.Add("RegistrationDate");

            var row = dataTable.NewRow();
            row["Id"] = userId;
            row["FullName"] = "Test User";
            row["Username"] = "testuser";
            row["Email"] = "test@example.com";
            row["PasswordHash"] = "hashedpassword";
            row["Salt"] = "salt";
            row["Role"] = (int)UserRole.Member;
            row["IsActive"] = true;
            row["RegistrationDate"] = new DateTime(2022, 1, 1);
            dataTable.Rows.Add(row);

            _databaseHelperMock.Setup(d => d.ExecuteQuery(It.IsAny<string>(), It.IsAny<IDbDataParameter[]>()))
                .Returns(dataTable);

            // Act
            var result = _userRepository.GetUserById(userId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(userId));
            Assert.That(result.FullName, Is.EqualTo("Test User"));
        }
    }
}