using IQTestProject.Entities;
using IQTestProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{

    internal class UserRepository : IRepository<User>
    {
        private readonly IContext ctx;

        public UserRepository(IContext context)
        {
            ctx = context;
        }

        public async Task<User> AddItem(User item)
        {
            ctx.Users.Add(item);
            await ctx.Save();
            return item;
        }

        public async Task DeleteItem(int id)
        {
            var user = await ctx.Users.FindAsync(id);
            if (user == null)
                return;

            ctx.Users.Remove(user);
            await ctx.Save();
        }

        public async Task<List<User>> GetAll()
        {
            return await ctx.Users.ToListAsync();
        }

        public async Task<User> GetById(int id)
        {
            return await ctx.Users.FindAsync(id);
        }

        public async Task<User> UpdateItem(int id, User item)
        {
            var existingUser = await ctx.Users.FindAsync(id);
            if (existingUser == null)
                return null;
            existingUser.Username = item.Username;
            existingUser.Email = item.Email;
            existingUser.Password = item.Password;
            await ctx.Save();
            return existingUser;
        }
    }
}