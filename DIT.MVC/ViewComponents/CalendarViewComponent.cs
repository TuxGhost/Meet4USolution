using Microsoft.AspNetCore.Mvc;
using DIT.MVC.Models;
using Microsoft.Identity.Client;
using dit.database.net;
using dit.database.net.Entitities;
using Org.BouncyCastle.Asn1.Cms;
using Npgsql.EntityFrameworkCore.PostgreSQL.Storage.Internal.Mapping;

namespace DIT.MVC.ViewComponents;

public class CalendarViewComponent : ViewComponent
{
    private readonly ILogger<CalendarViewComponent> _logger;
    private readonly IClubService _clubService;
    public CalendarViewComponent(ILogger<CalendarViewComponent> logger, IClubService service)
    {
        _logger = logger;
        _clubService = service;
    }
    public async Task<IViewComponentResult> InvokeAsync(CalendarModel model)
    {
        // You can add any logic here to prepare data for the view component
        var data = await _clubService.GetEventsAsync();
        foreach (var day in model.WeekDays)
        {
            // Example: Fetch content for each day from the database            
            foreach (ModClubEvent item in data.Where(x => x.EventStart.GetValueOrDefault().Date == day.Datum.Date))
            {
                day.Content += item.NameNl; // Assuming 'Content' is a property of the event
                if (day.Datum.Date == DateTime.Today)
                    day.Attributes.Add("today");                
            }
            //day.Content = content;
        }
        return View(model);
    }
}
