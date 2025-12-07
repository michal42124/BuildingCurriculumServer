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
	public class AAAPackageService
	{
		private readonly BaseRepository<AAAPackage> _package;

		public AAAPackageService(BaseRepository<AAAPackage> package)
		{
			_package = package;	

		}

		public async Task<List<AAAPackage>> GetPackage()
		{
			return await _package.Items.Include(p=>p.Flight).ToListAsync();
		}

		public async Task<List<AAAPackage>> UpdatePackageFlight(List<AAAPackage> packages,int flightID)
		{

			List<AAAPackage> result=new List<AAAPackage>();
			packages.ForEach(p =>
			{
				p.FlightID = flightID;
				var savePackage = _package.Update(p).Entity;
				result.Add(savePackage);
			});
			 
			await _package.SaveChangesAsync();
			return result;
		}
	}
}
