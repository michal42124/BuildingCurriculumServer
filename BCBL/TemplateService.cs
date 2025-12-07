using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BCBL
{
    public class TemplateService
    {

        private readonly BaseRepository<APP_Template> _template;

        public TemplateService(BaseRepository<APP_Template> template)
        {
            _template = template;
        }
        public async Task<APP_Template> AddTemplate(APP_Template aPP_Template)
        {
            EntityEntry<APP_Template> result = _template.Add(aPP_Template);
            await _template.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<APP_Template> GetTemplateByID(int schoolID)
        {
            return await _template.Items.FindAsync(schoolID);
        }

    }
}
