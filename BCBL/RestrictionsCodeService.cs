using Azure.Core;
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
    public class RestrictionsCodeService
    {
        private readonly BaseRepository<APP_RestrictionsCode> _restrictionsCode;
       
        public RestrictionsCodeService(BaseRepository<APP_RestrictionsCode> restrictionsCode)
        {
            _restrictionsCode = restrictionsCode;
        }

        //public async Task<APP_RestrictionsCode> GetRestrictionsCodeBySchoolID(int restCodeID)
        //{
        //    return await Task.Run(() => { return _restrictionsCode.GetById(restCodeID); });
        //}
        public async Task<APP_RestrictionsCode> AddRestrictionsCode(APP_RestrictionsCode app_RestrictionsCode)
        {
            EntityEntry<APP_RestrictionsCode> result = _restrictionsCode.AddOrUpdate(app_RestrictionsCode);
            await _restrictionsCode.SaveChangesAsync();
            return result.Entity;
        }
    }

}





