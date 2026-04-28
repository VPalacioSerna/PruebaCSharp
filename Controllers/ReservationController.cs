using Microsoft.AspNetCore.Mvc;
using PruebaCSharp.DTO.ReservationDTO;
using PruebaCSharp.Interfaces;
using PruebaCSharp.Models;

namespace PruebaCSharp.Controllers;

public class ReservationController: Controller
{
    private readonly IReservationService _reservationService;
    private readonly IUserService _userService;
    private readonly ISpaceService _spaceService;
    
    public  ReservationController(IReservationService reservationService,  IUserService userService, ISpaceService spaceService)
    {
        _reservationService = reservationService;
        _userService = userService;
        _spaceService = spaceService;
    }
    
    private async Task ViewBags()
    {
        var users  = await _userService.GetAll();
        var spaces = await _spaceService.GetAll();
        ViewBag.Users  = users.Data;
        ViewBag.Spaces = spaces.Data;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var response = await _reservationService.GetAll();
        if (!response.Success)
        {
            TempData["Error"] = response.Message;
            return View(new List<ReservationResponseDTO>());
        }
        return View(response.Data);
    }
    
    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        var response = await _reservationService.GetById(id);
        if (!response.Success)
        {
            TempData["Error"] = response.Message;
            return RedirectToAction("Index");
        }
        return View(response.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await ViewBags();
        return View(new CreateReservationDTO()); //pasar modelo vacio
    }
    
    [HttpPost]
    public async Task<IActionResult> Store(CreateReservationDTO dto)
    {
        var response = await _reservationService.Create(dto);
        if (response.Success)
        {
            TempData["Success"] = response.Message;
            return RedirectToAction("Index");
        }

        TempData["Error"] = response.Message;
        await ViewBags();
        return View("Create", dto);
    }
    
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var response = await _reservationService.GetById(id);

        if (response.Data.State == StateEnum.Cancelada ||
            response.Data.State == StateEnum.Finalizada)
        {
            TempData["Error"] = "No se puede modificar una reserva cancelada o finalizada";
            return RedirectToAction("Index");
        }

        await ViewBags();
        ViewBag.States = Enum.GetValues<StateEnum>();

        var dto = new UpdateReservationDTO
        {
            Id        = response.Data.Id,
            Date      = response.Data.Date,
            StartTime = response.Data.StartTime,
            EndTime   = response.Data.EndTime,
            State     = response.Data.State,
            UserId    = response.Data.UserId,
            SpaceId   = response.Data.SpaceId
        };

        return View(dto);
    }
    
    [HttpPost]
    public async Task<IActionResult> Update(UpdateReservationDTO dto)
    {
        var response = await _reservationService.Update(dto);
        if (response.Success)
        {
            TempData["Success"] = response.Message;
            return RedirectToAction("Index");
        }

        TempData["Error"] = response.Message;
        await ViewBags();
        ViewBag.States = Enum.GetValues<StateEnum>();
        return View("Edit", dto);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _reservationService.Delete(id);
        TempData[response.Success ? "Success" : "Error"] = response.Message;
        return RedirectToAction("Index");
    }
}

