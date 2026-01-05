using IQTestProject.Entities;
using IQTestProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    internal class AnswerRepository : IRepository<Answer>
    {
        private readonly IContext ctx;
        public AnswerRepository(IContext context)
        {
            ctx = context;
        }
        public async Task<Answer> AddItem(Answer item)
        {
            ctx.Answers.Add(item);
            await ctx.Save();
            return item;
        }

        public async Task DeleteItem(int id)
        {
            var answer = await ctx.Answers.FindAsync(id);
            if (answer == null)
                return;

            ctx.Answers.Remove(answer);
            await ctx.Save();
        }

        public async Task<List<Answer>> GetAll()
        {
            return await ctx.Answers.ToListAsync();
        }

        public async Task<Answer> GetById(int id)
        {
            return await ctx.Answers.FindAsync(id);
        }

        public async Task<Answer> UpdateItem(int id, Answer item)
        {
            var existingAnswer = await ctx.Answers.FindAsync(id);
            if (existingAnswer == null)
                return null;

            existingAnswer.TestId = item.TestId;
            existingAnswer.UserAnswerJson = item.UserAnswerJson;
            existingAnswer.IsCorrect = item.IsCorrect;
            existingAnswer.Score = item.Score;
            existingAnswer.TimeSpentSeconds = item.TimeSpentSeconds;

            await ctx.Save();
            return existingAnswer;
        }
    }

}
