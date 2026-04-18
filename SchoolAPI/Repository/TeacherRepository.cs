using SchoolAPI.Data;

namespace SchoolAPI.Repository
{
    public class TeacherRepository: Repository<Teacher>, ITeacherRepository
    {
        public TeacherRepository(ApplicationDbContext dbContext) : base(dbContext) { }  
                            
    }
}
