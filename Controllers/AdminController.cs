using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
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
        List<Categories> categoriesList = [.. _categoriesContext.tblCategories.ToList()];

        ViewBag.categories = categoriesList;

        return View(_permalinksContext.tblPermalinks.ToList());
    }

    // ----------------------------------------------------------- edit category
    [Route("Admin/EditCategory/{categoryId:int}")]
    public IActionResult EditCategory(Categories categories, int categoryId)
    {
        categories = _categoriesContext.tblCategories.Where(c =>c.id == categoryId).First();

        return View("EditCategory", categories);
    }

    [HttpPost]
    public IActionResult EditCategorySubmit(Categories categories)
    {
        Categories updateCategory = _categoriesContext.tblCategories.Single(c => c.id == categories.id);

        updateCategory.category = categories.category;

        _categoriesContext.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

    // --------------------------------------------------------------- create link
    [Route("Admin/CreatePermalink/{categoryId:int}")]
    public IActionResult CreatePermalink(Permalinks permalinks, int categoryId)
    {
        ViewBag.category = _categoriesContext.tblCategories.Where(c =>c.id == categoryId).Select(c => c.category).First();

        ViewBag.categoryId = categoryId;

        return View("CreatePermalink", permalinks);
    }

    [HttpPost]
    public IActionResult SubmitCreatePermalink(Permalinks permalinks)
    {
        _permalinksContext.Add(new Permalinks { 
            categoryId = permalinks.categoryId, 
            permalink = permalinks.permalink, 
            pinned = permalinks.pinned
        });

        _permalinksContext.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

    // -------------------------------------------------------------- edit link
    [Route("Admin/EditPermalink/{permalinkId:int}")]
    public IActionResult EditPermalink(Permalinks permalinks, int permalinkId)
    {
        permalinks = _permalinksContext.tblPermalinks.Where(p =>p.id == permalinkId).First();

        SelectList categoriesList = new(
            _categoriesContext.tblCategories.ToList(),
            "id",
            "category"
        );

        ViewBag.categories = categoriesList;

        return View("EditPermalink", permalinks);
    }

    [HttpPost]
    public IActionResult EditPermalinkSubmit(Permalinks permalinks)
    {
        Permalinks updatePermalink = _permalinksContext.tblPermalinks.Single(p => p.id == permalinks.id);

        updatePermalink.categoryId = permalinks.categoryId;
        updatePermalink.permalink = permalinks.permalink;
        updatePermalink.pinned = permalinks.pinned;

        _permalinksContext.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

    // --------------------------------------------------------------------- delete link

    [Route("Admin/DeletePermalink/{permalinkId:int}")]
    public IActionResult DeletePermalink(Permalinks permalinks, int permalinkId)
    {
        permalinks = _permalinksContext.tblPermalinks.Where(p => p.id == permalinkId).First();

        return View("DeletePermalink", permalinks);
    }

    [HttpPost]
    public IActionResult SubmitDeletePermalink(Permalinks permalinks)
    {
        _permalinksContext.tblPermalinks.Remove(permalinks);
        _permalinksContext.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

}
