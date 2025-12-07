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
    public class ProfessionService
    {

        private readonly BaseRepository<APP_Profession> _profession;
        public ProfessionService(BaseRepository<APP_Profession> profession)
        {
            _profession = profession;
        }

        public async Task<APP_Profession> AddProfession(APP_Profession profession)
        {
            EntityEntry<APP_Profession> result = _profession.Add(profession);
            await _profession.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_Profession> GetProfessionByID(int id)
        {
            return await _profession.Items.FindAsync(id);
        }

        public async Task<List<APP_Profession>> GetProfession()
        {
            var result = await _profession.Items.ToListAsync();
            return result;
        }
    }
}
