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
    public class RoleService
    {
        private readonly BaseRepository<SEC_Role> _role;

        public RoleService(BaseRepository<SEC_Role> role)
        {
            _role = role;
        }

        public async Task<SEC_Role> AddRole(SEC_Role sEC_Role)
        {
            EntityEntry<SEC_Role> result = _role.Add(sEC_Role);
            await _role.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<SEC_Role> GetRoleByID(int id)
        {
            return await _role.Items.FindAsync(id);
        }


        public async Task<List<SEC_Role>> GetRole()
        {
            var result = await _role.Items.ToListAsync();
            return result;
        }
        public async Task<SEC_Role> UpdateAsync(int id, SEC_Role entity)
        {
            entity.RoleId = id;
            var saveRole = _role.Update(entity);
            await _role.SaveChangesAsync();
            return saveRole.Entity;
        }
        public async Task DeleteAsync(int id)
        {
            _role.RemoveById(id);
            await _role.SaveChangesAsync();
        }
    }
}
