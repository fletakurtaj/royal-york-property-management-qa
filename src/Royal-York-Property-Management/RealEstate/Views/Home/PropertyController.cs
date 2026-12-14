using InfraStructure.Implementation;
using InfraStructure.Interfaces;
using InfraStructure.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;

namespace RealEstate.Controllers
{
    public class PropertyController : Controller
    {
        private readonly ITypeRepository typeRepository;
        private readonly IChoiseRepository choiseRepository;
        private readonly IPropertyRepository propertyRepository;
        private readonly IHomeRepository homeRepository;
        private readonly IOperationsRepository operationsRepository;
        private readonly IWebHostEnvironment _hostEnvironment;

        public PropertyController(ITypeRepository typeRepository,IChoiseRepository choiseRepository, IPropertyRepository propertyRepository, IWebHostEnvironment webHostEnvironment,IHomeRepository homeRepository, IOperationsRepository operationsRepository)
        {
            this.typeRepository = typeRepository;
            this.choiseRepository = choiseRepository;
            this.propertyRepository = propertyRepository;
            this._hostEnvironment = webHostEnvironment;
            this.homeRepository = homeRepository;
            this.operationsRepository = operationsRepository;

        }
        public async Task<IActionResult> AddProperty()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            var viewModel = new PropertyCreatVm();
            viewModel.types = await typeRepository.TypeGetAll();
            viewModel.choises = await choiseRepository.ChoiseGetAll();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddProperty(PropertyCreatVm model)
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            //retrive owner model of current owner from session becaue we need owner id in property
            var result = HttpContext.Session.GetObject<OwnerVm>("LogInModel");

            if (result != null) 
            {
                model.OwnerId=result.Id;
            }

            model.types = await typeRepository.TypeGetAll();
            model.choises = await choiseRepository.ChoiseGetAll();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!(await propertyRepository.IsImageFile(model.ImageFile)))
            {
                ViewBag.ErrorMessage = "Only image files are allowed.";
                return View(model);
            }

            string wwwRootPath = _hostEnvironment.WebRootPath;
            string fileName = Path.GetFileNameWithoutExtension(model.ImageFile.FileName);
            string extension = Path.GetExtension(model.ImageFile.FileName);
            model.Image = fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
            string path = Path.Combine(wwwRootPath + "/images/", fileName);
            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await model.ImageFile.CopyToAsync(fileStream);
            }

            if (await propertyRepository.AddProperty(model))
            {
                TempData["SuccessMessage"] = "Property added successfully.";
                return RedirectToAction("ShowOwnerPropertyList");
            }

            ViewBag.ErrorMessage = "Something went wrong.";
            return View(model);

        }

        //List of all propery for home dropdown list
        public async Task<IActionResult> PropertyGetAll()
        {
            var properties = await homeRepository.PropertyList();
            return View(properties);
        }

        //List of all propery for owner pannel
        public async Task<IActionResult> PropertyGetAllForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            var properties = await homeRepository.PropertyList();
            return View(properties);
        }

        //List of all propery type for home dropdown list
        public async Task<IActionResult> PropertyTypeGetAll()
        {
            var types = await homeRepository.PropertyTypeCount();
            return View(types);
        }



        //Action to show all property list for specific owner
        public async Task<IActionResult> ShowOwnerPropertyList()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            //retrive owner model of current owner from session becaue we need owner id in property
            var result = HttpContext.Session.GetObject<OwnerVm>("LogInModel");

            if (result == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            var proprtyList=await propertyRepository.PropertyListForOwner(result.Id);
            return View(proprtyList);
        }

        //Actions to show all property list for specific type id
        public async Task<IActionResult> ApartmentList()
        {
            int id = 1; //id for apartment
            var proprtyList = await propertyRepository.PropertyListForType(id);
            if(proprtyList == null)
            {
                ViewBag.ErrorMessage = "No listing yet";
                return View(proprtyList);
            }
            else
            {
                return View(proprtyList);
            }
            
        }
        public async Task<IActionResult> ApartmentListForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            int id = 1; //id for apartment
            var proprtyList = await propertyRepository.PropertyListForType(id);
            if (proprtyList == null)
            {
                ViewBag.ErrorMessage = "No listing yet";
                return View(proprtyList);
            }
            else
            {
                return View(proprtyList);
            }

        }

        public async Task<IActionResult> villaList()
        {
            int id = 2; //id for villa
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> villaListForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            int id = 2; //id for villa
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> HomeList()
        {
            int id = 3; //id for home
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> HomeListForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            int id = 3; //id for home
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> TownHouseList()
        {
            int id = 4; //id for townhouse
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> TownHouseListForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            int id = 4; //id for townhouse
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> BuildingList()
        {
            int id = 5; //id for building
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> BuildingListForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            int id = 5; //id for building
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> OfficeList()
        {
            int id = 6; //id for office
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> OfficeListForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            int id = 6; //id for office
            var proprtyList = await propertyRepository.PropertyListForType(id);
            return View(proprtyList);
        }

        //-------------------------------------------------------------------------------------------------------
        //Actions to show all property list for specific Choise id like rent or sale for home page
        public async Task<IActionResult> SaleList()
        {
            int id = 1; //id for sale
            var proprtyList = await propertyRepository.PropertyListForChoise(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> SaleListForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            int id = 1; //id for sale
            var proprtyList = await propertyRepository.PropertyListForChoise(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> RentList()
        {
            int id = 2; //id for rent
            var proprtyList = await propertyRepository.PropertyListForChoise(id);
            return View(proprtyList);
        }

        public async Task<IActionResult> RentListForOwner()
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            int id = 2; //id for rent
            var proprtyList = await propertyRepository.PropertyListForChoise(id);
            return View(proprtyList);
        }


        //-------------------------------------------------------------------------------------------------------
        //Actions to show all details of specific property on click
        public async Task<IActionResult> PropertyDetails(int id)
        {
          var result=await propertyRepository.PropertyDetails(id);
          return View(result);
        }

        public async Task<IActionResult> BookShowing(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Admin" || role == "Manager" || role == "Staff")
            {
                return RedirectToAction("PropertyDetailsForOwner", new { id });
            }

            var property = await propertyRepository.PropertyDetails(id);
            if (property == null)
            {
                return RedirectToAction("PropertyGetAll");
            }

            var model = new ShowingRequestVm
            {
                PropertyId = property.Id,
                PropertyTitle = property.Title,
                PreferredDate = DateTime.Today.AddDays(1)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookShowing(ShowingRequestVm model)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Admin" || role == "Manager" || role == "Staff")
            {
                return RedirectToAction("PropertyDetailsForOwner", new { id = model.PropertyId });
            }

            var property = await propertyRepository.PropertyDetails(model.PropertyId);
            if (property == null)
            {
                return RedirectToAction("PropertyGetAll");
            }

            model.PropertyTitle = property.Title;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.RequestedOn = DateTime.UtcNow;
            model.Status = "Pending";
            await operationsRepository.CreateShowingRequest(model);

            TempData["SuccessMessage"] = "Viewing request sent successfully.";
            return RedirectToAction("BookingConfirmed", new { id = model.PropertyId });
        }

        public async Task<IActionResult> BookingConfirmed(int id)
        {
            var property = await propertyRepository.PropertyDetails(id);
            if (property == null)
            {
                return RedirectToAction("PropertyGetAll");
            }

            return View(property);
        }

        public async Task<IActionResult> PropertyDetailsForOwner(int id)
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            var result = await propertyRepository.PropertyDetails(id);
            return View(result);
        }

        //Actions for delete property by owner after sale
        public async Task<IActionResult> PropertyDelete(int id)
        {
            if (HttpContext.Session.GetString("FirstName") == null)
            {
                return RedirectToAction("LogIn", "Login");
            }

            if(await propertyRepository.PropertyDelete(id))
            {
                return RedirectToAction("ShowOwnerPropertyList");
            }
            else
            {
                return RedirectToAction("ShowOwnerPropertyList");
            }  
        }

    }
}
