using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
public class RegisterModel: PageModel
{
private readonly AppDbContext _context;
public RegisterModel(AppDbContext context)
{
_context=context;
}
[BindProperty]
public string name { get; set; }
[BindProperty]
public string email { get; set; }
[BindProperty]
public string department { get; set; }
[BindProperty]
public int Age { get; set; }
public IActionResult OnPost()
{
var student = new Student
{
name=name,
email= email,
department=department,
Age=Age,
};
_context.Students.Add(student);
_context.SaveChanges();
return RedirectToPage();
}
}