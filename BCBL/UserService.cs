using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class UserService
    {
        private readonly BaseRepository<APP_UserPerSchool> _user;

        public UserService(BaseRepository<APP_UserPerSchool> user)
        {
            _user = user;
        }

        public async Task<List<APP_UserPerSchool>> GetAllUsersBySchoolId(int schoolId)
        {
            return await _user.Items.Where(u=>u.SchoolId==schoolId).ToListAsync();
        }

        public async Task<APP_UserPerSchool> GetUserPerSchoolById(int id)
        {
            return await _user.Items.Include(u => u.ContactInformation).FirstOrDefaultAsync(u => u.IduserPerSchool == id);
        }
    }
}
