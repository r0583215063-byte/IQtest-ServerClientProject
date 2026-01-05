using IQTestProject.Entities;
using IQTestProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{

    internal class TestRepository : IRepository<Test>
    {
        private readonly IContext ctx;

        public TestRepository(IContext context)
        {
            ctx = context;
        }
        public async Task<Test> AddItem(Test item)
        {
            ctx.Tests.Add(item);
            await ctx.Save();
            return item;
        }

        public async Task DeleteItem(int id)
        {
            var test = await ctx.Tests.FindAsync(id);
            if (test == null)
                return;

            ctx.Tests.Remove(test);
            await ctx.Save();
        }

        public async Task<List<Test>> GetAll()
        {
            return await ctx.Tests.ToListAsync();
        }

        public async Task<Test> GetById(int id)
        {
            return await ctx.Tests.FindAsync(id);
        }

        public async Task<Test> UpdateItem(int id, Test item)
        {
            var existingTest = await ctx.Tests.FindAsync(id);
            if (existingTest == null)
                return null;

            existingTest.UserId = item.UserId;
            existingTest.StartedAt = item.StartedAt;
            existingTest.FinishedAt = item.FinishedAt;
            existingTest.TotalScore = item.TotalScore;
            existingTest.Subjects = item.Subjects;
            existingTest.Duration = item.Duration;
            existingTest.Level = item.Level;

            await ctx.Save();
            return existingTest;
        }
    }
}
