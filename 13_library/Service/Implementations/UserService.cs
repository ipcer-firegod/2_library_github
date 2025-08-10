using _13_library.Core.Common;
using _13_library.Core.DTOs;
using _13_library.Core.Entities;
using _13_library.Data.Interfaces;
using _13_library.Service.Interfaces;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace _13_library.Service.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IValidator<UserRegisterDto> _registerValidator;
        private readonly IValidator<UserLoginDto> _loginValidator;
        private readonly IValidator<UserUpdatePwdDto> _updatePwdValidator;

        public UserService(
            IUserRepository userRepository,
            IValidator<UserRegisterDto> registerValidator,
            IValidator<UserLoginDto> loginValidator,
            IValidator<UserUpdatePwdDto> updatePwdValidator)
        {
            _userRepository = userRepository;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _updatePwdValidator = updatePwdValidator;
        }


        public OperationResult Register(UserRegisterDto dto)
        {
            var validation = _registerValidator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            // 密码加密
            var salt = SecurityHelper.GenerateSalt();
            var hash = SecurityHelper.HashPassword(dto.Password, salt);

            var user = new User
            {
                UserId = dto.UserId,
                FullName = dto.FullName,
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = hash,
                Salt = salt,
                Role = Core.Enums.UserRole.Member,
                RegistrationDate = DateTime.Now
            };
            return _userRepository.Add(user);
        }

        public OperationResult UpdatePassword(UserUpdatePwdDto dto)
        {
            var validation = _updatePwdValidator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var userResult = _userRepository.Search(dto.Username, "Username");
            var user = userResult.Data.FirstOrDefault();
            if (user == null)
                return OperationResult.FailureResult("用户不存在");

            // 添加 核对旧密码 功能
            bool isOldPasswordValid = SecurityHelper.VerifyPassword(dto.OldPassword, user.PasswordHash, user.Salt);
            if (!isOldPasswordValid)
                return OperationResult.FailureResult("旧密码不正确");

            var salt = SecurityHelper.GenerateSalt();
            var hash = SecurityHelper.HashPassword(dto.NewPassword, salt);

            user.PasswordHash = hash;
            user.Salt = salt;

            return _userRepository.Update(user);
        }

        public OperationResult Delete(int id)
        {
            return _userRepository.Delete(id);
        }

        public OperationResult<UserDto> GetById(int id)
        {
            var result = _userRepository.GetById(id);
            if (!result.Success) return OperationResult<UserDto>.FailureResult(result.Message);
            return OperationResult<UserDto>.SuccessResult(UserDto.FromEntity(result.Data));
        }

        public OperationResult<IEnumerable<UserDto>> GetAll()
        {
            var result = _userRepository.GetAll();
            if (!result.Success) return OperationResult<IEnumerable<UserDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<UserDto>>.SuccessResult(result.Data.Select(UserDto.FromEntity));
        }

        public OperationResult<IEnumerable<UserDto>> Search(string? keyword = null, string? field = null)
        {
            var result = _userRepository.Search(keyword, field);
            if (!result.Success) return OperationResult<IEnumerable<UserDto>>.FailureResult(result.Message);
            return OperationResult<IEnumerable<UserDto>>.SuccessResult(result.Data.Select(UserDto.FromEntity));
        }

        public OperationResult<UserDto> Login(UserLoginDto dto)
        {
            var validation = _loginValidator.Validate(dto);
            if (!validation.IsValid)
                return OperationResult<UserDto>.FailureResult(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

            var validResult = _userRepository.ValidateUserCredentials(dto.Username, dto.Password);
            if (!validResult.Success || !validResult.Data)
                return OperationResult<UserDto>.FailureResult("用户名或密码错误2");

            var userResult = _userRepository.GetByUsername(dto.Username);
            var user = userResult.Data;
            if (user == null)
                return OperationResult<UserDto>.FailureResult("用户不存在");

            return OperationResult<UserDto>.SuccessResult(UserDto.FromEntity(user), "登录成功111");//, "登录成功111"
        }
        public OperationResult UpdateRole(int Id, Core.Enums.UserRole newRole)
        {
            var userResult = _userRepository.GetById(Id);
            if (!userResult.Success)
                return OperationResult.FailureResult(userResult.Message);

            var user = userResult.Data;
            user.Role = newRole;
            return _userRepository.Update(user);
        }

        public OperationResult UpdateUserProfile(UserUpdateProfileDto dto)
        {
            var userResult = _userRepository.Search(dto.oldUserId, "UserId");
            if (!userResult.Success)
                return OperationResult.FailureResult(userResult.Message);

            var user = userResult.Data.FirstOrDefault();
            if (user == null)
                return OperationResult.FailureResult("未找到指定用户");

            user.UserId = dto.UserId;
            user.FullName = dto.FullName;
            user.Username = dto.Username; // 注意属性名差异
            user.Email = dto.Email;
            return _userRepository.Update(user);
        }

    }
}