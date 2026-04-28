using Microsoft.AspNetCore.Mvc;
using PruebaCSharp.DTO.UserDTO;
using PruebaCSharp.Interfaces;

namespace PruebaCSharp.Controllers;

public class UserController : Controller
{
    private readonly IUserService _userService;
    
    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var response = await _userService.GetAll();
        if (!response.Success)
        {
            TempData["Error"] = response.Message;
            return View(new List<UserResponseDTO>()); 
        }
    
        return View(response.Data); 
    }
    
    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        var response = await _userService.GetById(id);
        if (!response.Success)
        {
            TempData["Error"] = response.Message;
            return View(new List<UserResponseDTO>()); 
        }
    
        return View(response.Data); 
    }
    
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Store(CreateUserDTO dto)
    {
        var response = await _userService.Create(dto);
        if (response.Success) 
        {
            TempData["Success"] = response.Message;
            return RedirectToAction("Index");
        }
    
        TempData["Error"] = response.Message;
        return View("Create", dto);
    }
    
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var response = await _userService.GetById(id);
        if (!response.Success || response.Data == null)
        {
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }
    
        var dto = new UpdateUserDTO
        {
            Id = response.Data.Id,
            Document =  response.Data.Document,
            Name = response.Data.Name,
            Email = response.Data.Email,
            Phone = response.Data.Phone
        };
    
        return View(dto);
    }
    
    [HttpPost]
    public async Task<IActionResult> Update(UpdateUserDTO dto)
    {
        if (!ModelState.IsValid) 
            return View("Edit", dto);
    
        var response = await _userService.Update(dto);
        if (response.Success)
        {
            TempData["Success"] = response.Message;
            return RedirectToAction("Index");
        }
    
        TempData["Error"] = response.Message;
        return View("Edit", dto); 
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _userService.Delete(id);
        TempData[response.Success ? "Success" : "Error"] = response.Message;
        return RedirectToAction("Index");
    }
}
