using IQTestProject.Entities;
using IQTestProject.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    internal class QuestionTemplateRepository : IRepository<QuestionTemplate>
    {
        private readonly IContext ctx;

        public QuestionTemplateRepository(IContext context)
        {
            ctx = context;
        }

        public async Task<QuestionTemplate> AddItem(QuestionTemplate item)
        {
            ctx.QuestionTemplates.Add(item);
            await ctx.Save();
            return item;
        }

        public async Task DeleteItem(int id)
        {
            var questionTemplate = await ctx.QuestionTemplates.FindAsync(id);
            if (questionTemplate == null)
                return;

            ctx.QuestionTemplates.Remove(questionTemplate);
            await ctx.Save();
        }

        public async Task<List<QuestionTemplate>> GetAll()
        {
            return await ctx.QuestionTemplates.ToListAsync();
        }

        public async Task<QuestionTemplate> GetById(int id)
        {
            return await ctx.QuestionTemplates.FindAsync(id);
        }

        public async Task<QuestionTemplate> UpdateItem(int id, QuestionTemplate item)
        {
            var existingTemplate = await ctx.QuestionTemplates.FindAsync(id);
            if (existingTemplate == null)
                return null;

            existingTemplate.Type = item.Type;
            existingTemplate.Difficulty = item.Difficulty;
            existingTemplate.Time = item.Time;

            await ctx.Save();
            return existingTemplate;
        }
    }
}
