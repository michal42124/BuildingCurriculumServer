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
    public class FieldService
    {
        private readonly BaseRepository<T_Field> _field;

        public FieldService(BaseRepository<T_Field> field)
        {
            _field = field;
        }
   
        public async Task<T_Field> AddField(T_Field field)
        {
            EntityEntry<T_Field> result = _field.Add(field);
            await _field.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<T_Field> GetFieldByID(int fieldID)
        {
            return await _field.Items.FindAsync(fieldID);
        }

        public async Task<List<T_Field>> GetField()
        {
            var result = await _field.Items.ToListAsync();
            return result;
        }

    }
}
