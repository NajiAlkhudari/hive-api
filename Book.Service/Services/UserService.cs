using AutoMapper;
using Microsoft.AspNetCore.Http;
using Book.Common.Dtos;
using Book.Common.Exceptions;
using Book.DB.Models;
using Book.Repository;
using Book.Utils;
using Book.DB.Enums;
using System.Security.Cryptography;

namespace Book.Service.Services;

public class UserService : BookBaseService
{
    private readonly UserRepository _repository;
    private readonly VendorProfileRepository _vendorProfileRepository;
    public readonly IMapper _mapper;
       private readonly PasswordResetRepository _passwordResetRepository;
    private readonly EmailService _emailService;

    public UserService(IHttpContextAccessor httpContextAccessor, UserRepository repository, IMapper mapper , VendorProfileRepository vendorProfileRepository,PasswordResetRepository passwordResetRepository, EmailService emailService ) : base(httpContextAccessor)
    {
        _repository = repository;
        _mapper = mapper;
        _vendorProfileRepository = vendorProfileRepository;
        _passwordResetRepository = passwordResetRepository;  
        _emailService = emailService;  
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        return _mapper.Map<List<UserDto>>(await _repository.GetAllUsersAsync());
    }

    public async Task<UserDto> GetById(Guid id)
    {
        var res = await _repository.GetUserByIdAsync(id);
        if (res != null)
            return _mapper.Map<UserDto>(res);
        else
            throw new BaseException("User Not Found", 404, new ErrorResponse("User Not Found", 404, "User Not Found"));
    }



public async Task<UserDto> AddAsync(CreateUpdateUserDto createUpdateUserDto)
{
    // فحص البريد الإلكتروني
    var existingUserByEmail = await _repository.GetByUserEmailAsync(createUpdateUserDto.Email);
    if (existingUserByEmail != null)
    {
        throw new BaseException(
            "Email Already Exists", 
            400, 
            new ErrorResponse("Email Already Exists", 400, "Email Already Exists")
        );
    }

    var existingUserByPhone = await _repository.GetByUserPhoneAsync(createUpdateUserDto.Phone);
    if (existingUserByPhone != null)
    {
        throw new BaseException(
            "Phone Number Already Exists", 
            400, 
            new ErrorResponse("Phone Number Already Exists", 400, "Phone Number Already Exists")
        );
    }

    var user = _mapper.Map<User>(createUpdateUserDto);
    user.PasswordHash = HashPassword(createUpdateUserDto.Password);

    await _repository.AddUserAsync(user);

    try
    {
        await _repository.SaveChangesAsync();
        return _mapper.Map<UserDto>(user);
    }
    catch (Exception e)
    {
        Console.WriteLine($"❌ EF Error: {e}");
        throw new BaseException(
            "Unhandled Exception", 
            500, 
            new ErrorResponse(e.Message, 500, e.Data)
        );
    }
}

    private string HashPassword(string password)
{
    using var sha256 = System.Security.Cryptography.SHA256.Create();
    var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
    return Convert.ToBase64String(hashedBytes);
}



  public async Task<UserDto> UpdateAsync(Guid id, CreateUpdateUserDto createUpdateUserDto)
{
    var existingUser = await _repository.GetUserByIdAsync(id);
    if (existingUser == null)
    {
        throw new BaseException(
            "User Not Found", 
            404, 
            new ErrorResponse("User Not Found", 404, "User Not Found")
        );
    }

    // فحص البريد الإلكتروني للمستخدمين الآخرين
    var userWithSameEmail = await _repository.GetByUserEmailAsync(createUpdateUserDto.Email);
    if (userWithSameEmail != null && userWithSameEmail.Id != id)
    {
        throw new BaseException(
            "Email Already Exists", 
            400, 
            new ErrorResponse("Email Already Exists", 400, "Email Already Exists")
        );
    }

    // فحص رقم الهاتف للمستخدمين الآخرين
    var userWithSamePhone = await _repository.GetByUserPhoneAsync(createUpdateUserDto.Phone);
    if (userWithSamePhone != null && userWithSamePhone.Id != id)
    {
        throw new BaseException(
            "Phone Number Already Exists", 
            400, 
            new ErrorResponse("Phone Number Already Exists", 400, "Phone Number Already Exists")
        );
    }

    // تحديث بيانات المستخدم
    _mapper.Map(createUpdateUserDto, existingUser);
    if (!string.IsNullOrEmpty(createUpdateUserDto.Password))
    {
        existingUser.PasswordHash = HashPassword(createUpdateUserDto.Password);
    }

    try
    {
        await _repository.UpdateUserAsync(existingUser);
        await _repository.SaveChangesAsync();
        return _mapper.Map<UserDto>(existingUser);
    }
    catch (Exception e)
    {
        Console.WriteLine($"❌ EF Error: {e}");
        throw new BaseException(
            "Unhandled Exception", 
            500, 
            new ErrorResponse(e.Message, 500, e.Data)
        );
    }
}

  
  
  
    public async Task<Guid> DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteUserAsync(id);
            await _repository.SaveChangesAsync();

            return id;
        }
        catch (Exception e)
        {
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }


    // public async Task<UserDto> MeAsync()
    // {
    //     var res = await _repository.GetUserByIdAsync(GetUserId());
    //     if (res != null)
    //         return _mapper.Map<UserDto>(res);
    //     else
    //         throw new BaseException("Invalid Cridentials", 401, new ErrorResponse("Invalid Cridentials", 401, "Invalid Cridentials"));
    // }
        
public async Task<UserDto> MeAsync()
{
    var user = await _repository.GetUserByIdAsync(GetUserId());

    if (user == null)
        throw new BaseException("Invalid Credentials", 401, new ErrorResponse("Invalid Credentials", 401, "Invalid Credentials"));

    var dto = _mapper.Map<UserDto>(user);

    if (user.VendorProfile != null)
    {
        dto.VendorProfile = _mapper.Map<VendorProfileDto>(user.VendorProfile);
    }

    return dto;
}


    public async Task<UserDto> RegisterAsync(CreateUpdateUserDto createUserDto)
    {
        var existingUser = await _repository.GetByUserEmailAsync(createUserDto.Email);
        if (existingUser != null)
        {
            throw new BaseException("email Already Exists", 400, new ErrorResponse("userName Already Exists", 400, "userName Already Exists"));
        }

        var existingUserByPhone = await _repository.GetByUserPhoneAsync(createUserDto.Phone);
        if (existingUserByPhone != null)
        {
            throw new BaseException(
                "Phone Number Already Exists",
                400,
                new ErrorResponse("Phone Number Already Exists", 400, "Phone Number Already Exists")
            );
        }

        var user = _mapper.Map<User>(createUserDto);
        user.PasswordHash = HashPassword(createUserDto.Password);
        await _repository.AddUserAsync(user);
        try
        {
            await _repository.SaveChangesAsync();
            return _mapper.Map<UserDto>(user);
        }
        catch (Exception e)
        {
            Console.WriteLine($"❌ EF Error: {e}");
            throw new BaseException("Unhandeled Exception", 500, new ErrorResponse(e.Message, 500, e.Data));
        }
    }

     
     public async Task<UserDto> RegisterVendorAsync(CreateVendorDto dto)
{
    var existingUser = await _repository.GetByUserEmailAsync(dto.Email);
    if (existingUser != null)
        throw new BaseException("Email Already Exists", 400, new ErrorResponse("Email Already Exists", 400, "Email Already Exists"));

    var existingPhone = await _repository.GetByUserPhoneAsync(dto.Phone);
    if (existingPhone != null)
        throw new BaseException("Phone Already Exists", 400, new ErrorResponse("Phone Already Exists", 400, "Phone Already Exists"));

    var user = new User
    {
        Email = dto.Email,
        Phone = dto.Phone,
        FullName = dto.FullName,
        PasswordHash = HashPassword(dto.Password),
        Role = UserRole.Vendor,
        IsActive = true
    };

    var vendorProfile = new VendorProfile
    {
        User = user,
        ShopeName = dto.ShopeName,
        Address = dto.Address,
        AddressTwo = dto.AddressTwo,
        Description = dto.Description,
        Info = dto.Info,
        IsActive = true
    };

    // أضف عبر المستودعين
    await _repository.AddUserAsync(user);
    await _vendorProfileRepository.AddVendorProfileAsync(vendorProfile);

    // احفظ عبر مستودع المستخدم
    await _repository.SaveChangesAsync();

    var result = _mapper.Map<UserDto>(user);
    result.VendorProfile = _mapper.Map<VendorProfileDto>(vendorProfile);

    return result;
}


    public async Task<string> UploadProfileImageAsync(Guid userId, IFormFile file, HttpContext httpContext)
    {
        var user = await _repository.GetUserByIdAsync(userId);
        if (user == null)
            throw new BaseException("User Not Found", 404, new ErrorResponse("User Not Found", 404, "User Not Found"));

        // Validate file type
        var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (file == null || !allowedTypes.Contains(file.ContentType))
            throw new BaseException("Invalid file type", 400, new ErrorResponse("Only image files are allowed", 400, "Invalid file type"));

        // Generate unique filename
        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "users");
        if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);
        var filePath = Path.Combine(uploadPath, fileName);

        // Delete old image if exists
        if (!string.IsNullOrEmpty(user.ProfileImagePath))
        {
            var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.ProfileImagePath.TrimStart('/'));
            if (File.Exists(oldImagePath)) File.Delete(oldImagePath);
        }

        // Save new image
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Update user profile image path
        user.ProfileImagePath = $"/uploads/users/{fileName}";
        await _repository.UpdateUserAsync(user);
        await _repository.SaveChangesAsync();

        // Return image URL
        var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        return baseUrl + user.ProfileImagePath;
    }




    public async Task<PasswordResetResponseDto> RequestPasswordResetAsync(
        ForgotPasswordRequestDto request, 
        HttpContext httpContext
    )
    {
        try
        {
            // البحث عن المستخدم بالبريد الإلكتروني
            var user = await _repository.GetByUserEmailAsync(request.Email);
            
            // لأسباب أمنية، لا نخبر المستخدم إذا كان البريد موجوداً أم لا
            if (user == null)
            {
                return new PasswordResetResponseDto
                {
                    Success = true,
                    Message = "إذا كان البريد الإلكتروني موجوداً في نظامنا، ستتلقى رسالة لإعادة تعيين كلمة المرور."
                };
            }

            // التحقق من أن المستخدم نشط
            if (!user.IsActive)
            {
                throw new BaseException(
                    "Account Inactive", 
                    403, 
                    new ErrorResponse("Your account is inactive", 403, "Account Inactive")
                );
            }

            // إبطال جميع الرموز السابقة للمستخدم
            await _passwordResetRepository.InvalidateAllUserTokensAsync(user.Id);

            // إنشاء رمز جديد (آمن ومشفر)
            var token = GenerateSecureToken();

            // حفظ الرمز في قاعدة البيانات (صالح لمدة ساعة واحدة)
            await _passwordResetRepository.CreateResetTokenAsync(user.Id, token, expirationHours: 1);

            // إنشاء رابط إعادة تعيين كلمة المرور
            var resetLink = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/reset-password?token={token}";

            // إرسال البريد الإلكتروني
            await _emailService.SendPasswordResetEmailAsync(user.Email, resetLink, user.FullName);

            return new PasswordResetResponseDto
            {
                Success = true,
                Message = "تم إرسال رابط إعادة تعيين كلمة المرور إلى بريدك الإلكتروني."
            };
        }
        catch (BaseException)
        {
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error in RequestPasswordResetAsync: {ex}");
            throw new BaseException(
                "Error Processing Request", 
                500, 
                new ErrorResponse("حدث خطأ أثناء معالجة الطلب", 500, ex.Message)
            );
        }
    }

 
    public async Task<PasswordResetResponseDto> ResetPasswordAsync(ResetPasswordDto request)
    {
        try
        {
            // التحقق من صحة الرمز
            var resetToken = await _passwordResetRepository.GetValidTokenAsync(request.Token);
            
            if (resetToken == null)
            {
                throw new BaseException(
                    "Invalid or Expired Token", 
                    400, 
                    new ErrorResponse("الرابط غير صالح أو منتهي الصلاحية", 400, "Invalid Token")
                );
            }

            // الحصول على المستخدم
            var user = resetToken.User;
            
            if (user == null || !user.IsActive)
            {
                throw new BaseException(
                    "User Not Found or Inactive", 
                    404, 
                    new ErrorResponse("المستخدم غير موجود أو غير نشط", 404, "User Not Found")
                );
            }

            // تحديث كلمة المرور
            user.PasswordHash = HashPassword(request.NewPassword);
            await _repository.UpdateUserAsync(user);
            await _repository.SaveChangesAsync();

            // تعليم الرمز كمستخدم
            await _passwordResetRepository.MarkTokenAsUsedAsync(resetToken.Id);

            return new PasswordResetResponseDto
            {
                Success = true,
                Message = "تم إعادة تعيين كلمة المرور بنجاح. يمكنك الآن تسجيل الدخول."
            };
        }
        catch (BaseException)
        {
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error in ResetPasswordAsync: {ex}");
            throw new BaseException(
                "Error Resetting Password", 
                500, 
                new ErrorResponse("حدث خطأ أثناء إعادة تعيين كلمة المرور", 500, ex.Message)
            );
        }
    }

    /// <summary>
    /// التحقق من صلاحية رمز إعادة تعيين كلمة المرور
    /// </summary>
    public async Task<bool> ValidateResetTokenAsync(string token)
    {
        var resetToken = await _passwordResetRepository.GetValidTokenAsync(token);
        return resetToken != null;
    }

    /// <summary>
    /// إنشاء رمز آمن
    /// </summary>
    private string GenerateSecureToken()
    {
        // إنشاء رمز مكون من 64 بايت (512 بت) آمن
        var randomBytes = new byte[64];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }
        
        // تحويل إلى Base64 URL-safe
        return Convert.ToBase64String(randomBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");
    }

}
