using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal;
using Dal.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Dal.Repositories
{
    public class UsersRepository : IUser
    {
        private readonly IContaxt context;
        private readonly ILogger<string> logger;

        public UsersRepository(IContaxt context, ILogger<string> logger)
        {
            this.context = context;
            this.logger = logger;
        }

        public async Task<int> AddAsync(User user)
        {
            try
            {
                var newUser = await this.context.Users.AddAsync(user);
                await context.SaveChangesAsync();
                return newUser.Entity.Id;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to add user" + ex.Message.ToString());
                return 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var user = await context.Users.FirstOrDefaultAsync(p => p.Id == id);
                context.Users.Remove(user);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to delete user" + ex.Message.ToString());
                return false;
            }
        }

        public async Task<List<User>> GetAllAsync()
        {
            try
            {
                return await context.Users.Include(u => u.Inventions).ThenInclude(i => i.IdTripNavigation).ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError("failed to get users" + ex.Message.ToString());
                return new List<User>();
            }
        }

        public async Task<User> GetByEmailAndPasswordAsync(string mail, string password)
        {
            try
            {
                var user = await context.Users.FirstOrDefaultAsync(p => (p.Email.Equals(mail) && p.Password.Equals(password)));
                if (user == null)
                {
                    logger.LogError("The user is null");
                    return new User();
                }
                return user;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to get user" + ex.Message.ToString());
                return new User();
            }
        }

        public async Task<bool> UpdateAsync(User user)
        {
            try
            {
                var userToUpdate = await context.Users.FirstOrDefaultAsync(p => p.Id == user.Id);

                if (userToUpdate == null)
                {
                    logger.LogError("the code is not exit");
                    return false;
                }
                userToUpdate.FirstName = user.FirstName;
                userToUpdate.LastName = user.LastName;
                userToUpdate.Email = user.Email;
                userToUpdate.Password = user.Password;
                userToUpdate.FirstHelp = user.FirstHelp;
                userToUpdate.Phone = user.Phone;
               
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError("failed to update user" + ex.Message.ToString());
                return false;
            }
        }
    }
}
