using Microsoft.AspNetCore.Authorization;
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

    public AdminController(PermalinksContext permalinksContext)
    {
        _permalinksContext = permalinksContext;
    }

    public IActionResult Index()
    {
        List<Categories> categoriesList = [.. _permalinksContext.tblCategories.ToList()];

        ViewBag.categories = categoriesList;

        return View(_permalinksContext.tblPermalinks.OrderBy(p => p.label).ToList());
    }

    // ----------------------------------------------------------- edit category
    [Route("Admin/EditCategory/{categoryId:int}")]
    public IActionResult EditCategory(Categories categories, int categoryId)
    {
        // this is needed to prevent validation triggering on page render
        ModelState.Clear();

        categories = _permalinksContext.tblCategories.Where(c =>c.id == categoryId).First();

        return View(categories);
    }

    [HttpPost]
    public IActionResult EditCategorySubmit(Categories categories)
    {
        if (!ModelState.IsValid) return View("EditCategory",categories);   

        Categories updateCategory = _permalinksContext.tblCategories.Single(c => c.id == categories.id);

        updateCategory.category = categories.category;

        _permalinksContext.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

    // --------------------------------------------------------------- create link
    [Route("Admin/CreatePermalink/{categoryId:int}")]
    public IActionResult CreatePermalink(Permalinks permalinks, int categoryId)
    {
        ModelState.Clear();

        ViewBag.category = _permalinksContext.tblCategories.Where(c =>c.id == categoryId).First();

        return View(permalinks);
    }

    [HttpPost]
    public IActionResult SubmitCreatePermalink(Permalinks permalinks)
    {
        if (!ModelState.IsValid)
        {
            // saves categoryId in the view bag to be used in CreatePermalink
            ViewBag.categories = _permalinksContext.tblCategories.Where(c =>c.id == permalinks.categoryId).First();
            return View("CreatePermalink",permalinks);
        }
        
        _permalinksContext.Add(new Permalinks { 
            categoryId = permalinks.categoryId,
            label = permalinks.label, 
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
        ModelState.Clear();

        permalinks = _permalinksContext.tblPermalinks.Where(p =>p.id == permalinkId).First();

        SelectList categoriesList = new(
            _permalinksContext.tblCategories.ToList(),
            "id",
            "category"
        );

        ViewBag.categories = categoriesList;

        return View("EditPermalink", permalinks);
    }

    [HttpPost]
    public IActionResult EditPermalinkSubmit(Permalinks permalinks)
    {
        if (!ModelState.IsValid)return View("EditPermalink",permalinks);

        Permalinks updatePermalink = _permalinksContext.tblPermalinks.Single(p => p.id == permalinks.id);

        updatePermalink.categoryId = permalinks.categoryId;
        updatePermalink.permalink = permalinks.permalink;
        updatePermalink.label = permalinks.label;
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
