using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc;
using web_application_project_3_notyourunclebob.Data;
using web_application_project_3_notyourunclebob.Models;

namespace web_application_project_3_notyourunclebob.Controllers;

public class HomeController : Controller
{
    private PermalinksContext _permalinksContext;

    public HomeController(PermalinksContext permalinksContext)
    {
        _permalinksContext = permalinksContext;
    }

    public IActionResult Index()
    {
        List<Categories> categoriesList = new List<Categories>(
            _permalinksContext.tblCategories.ToList()
        );

        ViewBag.categories = categoriesList;

        return View(_permalinksContext.tblPermalinks.ToList());
    }

}
