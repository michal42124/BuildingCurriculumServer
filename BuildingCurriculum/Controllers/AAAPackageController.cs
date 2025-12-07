using AutoMapper;
using BCBL;
using BCDB;
using BuildingCurriculum.DTO;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingCurriculum.Controllers
{


	[Route("api/[controller]")]
	[ApiController]
	public class AAAPackageController : Controller
	{

		private readonly AAAPackageService _packageService;
		private readonly IMapper _mapper;
		private readonly ILogger<ActionController> _logger;
		public AAAPackageController(AAAPackageService packageService, IMapper mapper, ILogger<ActionController> logger)
		{
			_packageService = packageService;
			_mapper = mapper;
			_logger = logger;
		}

		[HttpGet("package")]
		public async Task<ActionResult<List<AAAPackageModel>>> Get()
		{
			return _mapper.Map<List<AAAPackageModel>>(await _packageService.GetPackage());
		}


		[HttpPut("{flightID}")]
		public async Task<List<AAAPackageModel>> Update([FromBody] List<AAAPackageModel> packages, int flightID)
		{
			var result = await _packageService.UpdatePackageFlight(_mapper.Map<List<AAAPackage>>(packages), flightID);
			return _mapper.Map<List<AAAPackageModel>>(result);
		}


	//// GET: AAAPackageController
	//public ActionResult Index()
	//{
	//	return View();
	//}

	//// GET: AAAPackageController/Details/5
	//public ActionResult Details(int id)
	//{
	//	return View();
	//}

	//// GET: AAAPackageController/Create
	//public ActionResult Create()
	//{
	//	return View();
	//}

	//// POST: AAAPackageController/Create
	//[HttpPost]
	//[ValidateAntiForgeryToken]
	//public ActionResult Create(IFormCollection collection)
	//{
	//	try
	//	{
	//		return RedirectToAction(nameof(Index));
	//	}
	//	catch
	//	{
	//		return View();
	//	}
	//}

	//// GET: AAAPackageController/Edit/5
	//public ActionResult Edit(int id)
	//{
	//	return View();
	//}

	//// POST: AAAPackageController/Edit/5
	//[HttpPost]
	//[ValidateAntiForgeryToken]
	//public ActionResult Edit(int id, IFormCollection collection)
	//{
	//	try
	//	{
	//		return RedirectToAction(nameof(Index));
	//	}
	//	catch
	//	{
	//		return View();
	//	}
	//}

	//// GET: AAAPackageController/Delete/5
	//public ActionResult Delete(int id)
	//{
	//	return View();
	//}

	//// POST: AAAPackageController/Delete/5
	//[HttpPost]
	//[ValidateAntiForgeryToken]
	//public ActionResult Delete(int id, IFormCollection collection)
	//{
	//	try
	//	{
	//		return RedirectToAction(nameof(Index));
	//	}
	//	catch
	//	{
	//		return View();
	//	}
	//}
}
}
