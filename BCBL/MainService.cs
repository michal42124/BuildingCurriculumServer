using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class MainService
    {
        private readonly BaseRepository<T_RestrictionType> _restrictionType;
        private readonly BaseRepository<T_CourseField> _courseField;
        private readonly BaseRepository<T_Field> _field;
        private readonly BaseRepository<T_EventsType> _eventsType;


        public MainService(BaseRepository<T_Field> field, BaseRepository<T_RestrictionType> restrictionType, BaseRepository<T_CourseField> courseField,BaseRepository<T_EventsType>eventsType)
        {
            _field = field;
            _restrictionType = restrictionType;
            _courseField = courseField; 
            _eventsType = eventsType;
        }
        //courseField
        public async Task<T_CourseField?> GetCourseFieldByID(short courseFieldID)
        {
            return await _courseField.Items.FindAsync(courseFieldID);
        }
       
        public async Task<List<T_CourseField>> GetCourseField()
        {
            var result = await _courseField.Items.ToListAsync();
            return result;
        }
       
        //restrictionType
        public async Task<T_RestrictionType?> GetRestrictionTypeByID(int restrictionTypeId)
        {
            return await _restrictionType.Items.FindAsync(restrictionTypeId);
        }
        public async Task<List<T_RestrictionType>> GetRestrictionType()
        {
           var result = await _restrictionType.Items.ToListAsync();
             return result;

        }
        //field
        public async Task<T_Field> AddField(T_Field aPP_Field)
        {
            EntityEntry<T_Field> result = _field.Add(aPP_Field);
            await _field.SaveChangesAsync();
            return result.Entity;

        }
        public async Task<T_Field?> GetFieldByID(int field)
        {
            return await _field.Items.FindAsync(field);
        }

        public async Task<List<T_Field>> GetField()
        {
            var result = await _field.Items.ToListAsync();
            return result;
        }
        public async Task<List<T_EventsType>> GetEventsType()
        {
            var result = await _eventsType.Items.ToListAsync();
            return result;
        }


    }
}
