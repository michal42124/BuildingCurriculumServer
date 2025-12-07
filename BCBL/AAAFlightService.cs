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
	public class AAAFlightService
	{


		private readonly BaseRepository<AAA_Flight> _flight;
		public AAAFlightService(BaseRepository<AAA_Flight> flight)
		{
			_flight = flight;
		}

		public async Task<List<AAA_Flight>> GetFlight()
		{
			return await _flight.Items.Include(f=>f.packages).ToListAsync();
		}


	}
}

