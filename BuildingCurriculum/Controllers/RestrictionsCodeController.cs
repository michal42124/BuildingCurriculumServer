using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using Microsoft.AspNetCore.Mvc;
using BCDB;

namespace BuildingCurriculum.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class RestrictionsCodeController:ControllerBase
    {
        private readonly ILogger<RestrictionsCodeController> _logger;
        private readonly IMapper _mapper;
        private readonly RestrictionsCodeService _restrictionsCodeService;
        public RestrictionsCodeController(RestrictionsCodeService restrictionsCodeService, ILogger<RestrictionsCodeController> logger)
        {
            _restrictionsCodeService = restrictionsCodeService;
            var conf = new MapperConfiguration(m => m.AddProfile<MappingProfile>());
            _mapper = conf.CreateMapper();
            _logger = logger;
        }
        //[HttpGet]
        //public async Task<RestrictionsCodeDTO> Get( int restCodeID)
        //{
        // /* return _mapper.Map.*/  
        //// return _mapper.Map _restrictionsCodeService.GetRestrictionsCodeBySchoolID(schoolID);
        // return _mapper.Map<RestrictionsCodeDTO>( await _restrictionsCodeService.GetRestrictionsCodeBySchoolID(restCodeID));

        //}
    }
}
