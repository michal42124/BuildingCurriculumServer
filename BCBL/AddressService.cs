using BCDAL;
using BCDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
namespace BCBL
{
    public class AddressService
    {
        //*
        private readonly BaseRepository<TAB_Street> _TAB_Street;
        private readonly BaseRepository<APP_Address> _APP_Address;
        private readonly BaseRepository<TAB_City> _TAB_City;

        public AddressService(BaseRepository<TAB_Street> tAB_Street, BaseRepository<APP_Address> aPP_Address, BaseRepository<TAB_City> tAB_City)
        {
            _TAB_Street = tAB_Street;
            _APP_Address = aPP_Address;
            _TAB_City = tAB_City;
        }

        public async Task<TAB_City> GetCityByID(int cityID)
        {
            return await _TAB_City.Items.FindAsync(cityID);
        }

        public async Task<List<TAB_City>> GetCities()
        {
            var result = await _TAB_City.Items.ToListAsync();
            return result;
        }
       
        public async Task<List<TAB_Street>> GetStreetsByCityID(int cityID)
        {
            List<TAB_Street> streets = new List<TAB_Street>();
            streets = await _TAB_Street.Items.Where(a => a.CityID == cityID).ToListAsync();
            return streets;
        }


        public async Task<List<TAB_Street>> GetStreets()
        {
            var result= await _TAB_Street.Items.ToListAsync();
            return result.ToList();
        }
      
        public async Task<APP_Address> AddAddress(APP_Address _app_Address)
        {
            EntityEntry<APP_Address> result = _APP_Address.Add(_app_Address);
            await _APP_Address.SaveChangesAsync();
            return result.Entity;
        }
		public async Task<List<APP_Address>> GetAdress()
		{
			var result = await _APP_Address.Items.ToListAsync();
			return result.ToList();
		}


	}
}
