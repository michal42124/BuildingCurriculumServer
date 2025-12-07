using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class UserRoleService
    {
        private readonly BaseRepository<SEC_UserRole> _userRole;

        public UserRoleService(BaseRepository<SEC_UserRole> userRole)
        {
            _userRole = userRole;
        }

        public async Task<SEC_UserRole> AddUserRole(SEC_UserRole sEC_UserRole)
        {
            EntityEntry<SEC_UserRole> result = _userRole.Add(sEC_UserRole);
            await _userRole.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<SEC_UserRole> GetUserRoleByID(int id)
        {
            return await _userRole.Items.FindAsync(id);
        }


        public async Task<List<SEC_UserRole>> GetUserRole()
        {
            var result = await _userRole.Items.ToListAsync();
            return result;
        }
        public async Task<SEC_UserRole> UpdateAsync(int id, SEC_UserRole entity)
        {
            entity.UserRoleId=id;
            var saveUserRole = _userRole.Update(entity);
            await _userRole.SaveChangesAsync();
            return saveUserRole.Entity;
        }
        public async Task DeleteAsync(int id)
        {
            _userRole.RemoveById(id);
            await _userRole.SaveChangesAsync();
        }

    }
}
