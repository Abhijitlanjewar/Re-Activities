using System;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers;

public class ActivitiesController(AppDbContext context) : BaseApiController
 {

    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivity()
    {
        return await context.Activities.ToListAsync();
    }
//     private readonly AppDbContext context;

//     public ActivitiesController(AppDbContext context)
//     {
//         this.context = context;
//     }
[HttpGet("{id}")]
public async Task<ActionResult<Activity>> GetActivityDetail(string id)
    {
        var activity = await context.Activities.FindAsync(id);
        if (activity == null ) return NotFound();

        return activity;

    }
}
