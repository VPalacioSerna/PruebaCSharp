using Microsoft.AspNetCore.Mvc;
using PruebaCSharp.DTO.SpaceDTO;
using PruebaCSharp.Interfaces;
using PruebaCSharp.Models;

namespace PruebaCSharp.Controllers;

public class SpaceController : Controller
{
    private readonly ISpaceService _spaceService;
    public SpaceController(ISpaceService spaceService)
    {
        _spaceService = spaceService;
    }
    
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var response = await _spaceService.GetAll();
        if (!response.Success)
        {
            TempData["Error"] = response.Message;
            return View(new List<SpaceResponseDTO>()); 
        }
    
        return View(response.Data); 
    }
    
    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        var response = await _spaceService.GetById(id);
        if (!response.Success)
        {
            TempData["Error"] = response.Message;
            return View(new List<SpaceResponseDTO>()); 
        }
    
        return View(response.Data); 
    }
    
    public IActionResult Create()
    {
        ViewBag.TypeSpace = Enum.GetValues<TypeSpaceEnum>();
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Store(CreateSpaceDTO dto)
    {
        var response = await _spaceService.Create(dto);
        if (response.Success) 
        {
            TempData["Success"] = response.Message;
            return RedirectToAction("Index");
        }
    
        TempData["Error"] = response.Message;
        ViewBag.TypeSpace = Enum.GetValues<TypeSpaceEnum>();
        return View("Create", dto);
    }
        
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        ViewBag.TypeSpace = Enum.GetValues<TypeSpaceEnum>();
        var response = await _spaceService.GetById(id);
        if (!response.Success || response.Data == null)
        {
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }
    
        var dto = new UpdateSpaceDTO()
        {
            Id = response.Data.Id,
            Name =  response.Data.Name,
            TypeSpace =  response.Data.TypeSpace,
            Capacity =  response.Data.Capacity
        };
    
        return View(dto);
    }
    
    [HttpPost]
    public async Task<IActionResult> Update(UpdateSpaceDTO dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.TypeSpace = Enum.GetValues<TypeSpaceEnum>();
            return View("Edit", dto);
        }

        var response = await _spaceService.Update(dto);
        if (response.Success)
        {
            TempData["Success"] = response.Message;
            return RedirectToAction("Index");
        }
    
        TempData["Error"] = response.Message;
        ViewBag.TypeSpace = Enum.GetValues<TypeSpaceEnum>();
        return View("Edit", dto); 
    }
    
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _spaceService.Delete(id);
        TempData[response.Success ? "Success" : "Error"] = response.Message;
        return RedirectToAction("Index");
    }
}