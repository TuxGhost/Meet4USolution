using dit.database.net;
using DIT.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace DIT.MVC.Controllers;

public class DitController : Controller
{
    private ILogger<DitController> logger;
    private DitDbContext dbCtx;
    private TablesModel data = new();
    public DitController(ILogger<DitController> logger, DitDbContext context)
    {
        this.logger = logger;
        dbCtx = context;
        data = new();
    }    
    public async Task<IActionResult> Index()
    {
        var result = dbCtx.Model.GetEntityTypes();
        if (data.TableNames == null) data.TableNames = new();
        data.TableNames.Clear();
        foreach(var item in result) 
        {
            data.TableNames?.Add(item.Name);
        }        
        return View(data);
    }
    public  async Task<object?> TableDetail(string tableName)
    {
        //var result = data.TableNames?.Where(s => s == tableName).First();
        var et = dbCtx.Model.GetEntityTypes().Where(s => s.Name == tableName).First();
        if(et != null)
        {
            try
            {
                var method = typeof(DitController).GetMethod(nameof(GetDataAsync), BindingFlags.NonPublic | BindingFlags.Static)!.MakeGenericMethod(et.ClrType);
                //var dbSet = method.Invoke(dbCtx, new object[] { dbCtx })!;
                //var query = (IQueryable)dbSet!;
                //var data = await EntityFrameworkQueryableExtensions.ToListAsync((dynamic)query);
                var task = (Task<List<object>>)method.Invoke(null, new object[] { dbCtx })!;
                var data = await task;
                return data;
            }catch(Exception ex)
            {
                logger.LogError(ex.Message);
            }
            //var json = JsonSerializer.Serialize(data);
            return data;            
        }
        //return BadRequest(); 
        return null;
    }
    private static async Task<List<object>> GetDataAsync<T>(DbContext dbCtx) where T: class
    {
        var data = await dbCtx.Set<T>().ToListAsync();
        return data.Cast<object>().ToList();
    }
}
