using AppointmentBookingSystemCore.Models;
using AppointmentBookingSystemCore.ViewModels;
using AppointmentBookingSystemRepository.Interface;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository.Implementation;

public class LoginRepo : ILoginRepo
{
    private readonly AppointmentBookingSystemDbContext _context;
    public LoginRepo(AppointmentBookingSystemDbContext context)
    {
        _context = context;
    }
    public async Task<bool> Authenticate(string email, string password)
    {
        Users user = await _context.Users.FirstOrDefaultAsync(user => user.Email.ToLower() == email.ToLower());
        if (user != null)
        {
            return BCrypt.Net.BCrypt.Verify(password, user.HashPassword);
        }
        return false;

    }

    public async Task<RefreshToken> GetRefreshToken(string tokenData)
    {
        return await _context.RefreshTokens.Include(i => i.User).FirstOrDefaultAsync(token => !token.IsDeleted && token.Token == tokenData);
    }


    public async Task<Users> GetUserByEmail(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(user => user.Email.ToLower().Equals(email.ToLower()));
    }
    public async Task<Users> GetUserById(int id)
    {
        return await _context.Users.FirstOrDefaultAsync(user => user.UserId == id);
    }

    public async Task<Users> GetUserDetails(int userId)
    {
        return await _context.Users.Include(a => a.ProviderAvailabilities).FirstOrDefaultAsync(user => !user.IsDeleted && user.UserId == userId);
    }


    public async Task Register(Users user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ResetPassword(ResetRequest user)
    {
        Users dbuser = await _context.Users.FirstOrDefaultAsync(m => m.IsDeleted == false && m.Email.ToLower() == user.Email.ToLower() && m.ResetToken.Equals(user.Token));
        if (dbuser != null)
        {
            dbuser.HashPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);
            dbuser.ModifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task SetJwtRefreshToken(string jwtRefreshToken, int userId)
    {

        RefreshToken prevToken = await _context.RefreshTokens.FirstOrDefaultAsync(token => token.UserId == userId);
        if (prevToken != null)
        {
            prevToken.IsDeleted = false;
            prevToken.Token = jwtRefreshToken;
            prevToken.CreatedDate = DateTime.UtcNow;
        }
        else
        {
            await _context.RefreshTokens.AddAsync(
                new RefreshToken()
                {
                    Token = jwtRefreshToken,
                    UserId = userId,
                    IsDeleted = false,
                    CreatedDate = DateTime.UtcNow
                }
            );
        }
        await _context.SaveChangesAsync();

    }

    public async Task SetToken(string forgotPasswordEmail, string guid)
    {
        Users dbuser = await _context.Users.FirstOrDefaultAsync(m => m.Email.ToLower() == forgotPasswordEmail.ToLower() && !m.IsDeleted);
        if (dbuser != null)
        {
            dbuser.ResetToken = guid;
            dbuser.ModifiedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        return;
    }

    public async Task UpdateUser(Users user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ValidateToken(string email, string token)
    {
        Users user = await _context.Users.FirstOrDefaultAsync(m => !m.IsDeleted && m.Email.ToLower() == email.ToLower());
        if (user != null)
        {
            TimeSpan isvalid = DateTime.UtcNow.Subtract(user.ModifiedAt);
            if (isvalid.TotalMinutes < 5)
            {
                return true;
            }
        }
        return false;
    }

    public bool ValidateUser(string forgotPasswordEmail)
    {
        return _context.Users.Any(user => user.Email.ToLower() == forgotPasswordEmail.ToLower() && !user.IsDeleted);
    }



}
