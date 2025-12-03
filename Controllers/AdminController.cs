using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc;
using web_application_project_3_notyourunclebob.Data;
using web_application_project_3_notyourunclebob.Models;

namespace web_application_project_3_notyourunclebob.Controllers;

[Authorize]
public class AdminController : Controller
{
    private PermalinksContext _permalinksContext;
    private CategoriesContext _categoriesContext;

    public AdminController(PermalinksContext permalinksContext, CategoriesContext categoriesContext)
    {
        _permalinksContext = permalinksContext;
        _categoriesContext = categoriesContext;
    }

    public IActionResult Index()
    {
        List<Categories> categoriesList = new List<Categories>(
            _categoriesContext.tblCategories.ToList()
        );

        ViewBag.categories = categoriesList;

        return View(_permalinksContext.tblPermalinks.ToList());
    }

}
