using Microsoft.EntityFrameworkCore;
using IQTestProject.Entities;

namespace IQTestProject.Interfaces
{
    public interface IContext //: DBContext
    {
        public DbSet<User> Users { set; get; }
        public DbSet<QuestionTemplate> QuestionTemplates { set; get; }
        public DbSet<Test> Tests { set; get; }
        public DbSet<Answer> Answers { set; get; }
        public Task Save();

    }
}
