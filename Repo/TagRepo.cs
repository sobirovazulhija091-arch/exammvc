using System.Net;
using Microsoft.EntityFrameworkCore;
public class TagRepo(ApplicationDbContext dbContext)
{
    private readonly ApplicationDbContext context=dbContext;
      public async Task<Response<string>> Add(TagDto dto)
    {
        var tag = new Tag
        {
           Name=dto.Name,
        };
        await context.Tags.AddAsync(tag);
        await context.SaveChangesAsync();
         return  new Response<string>(HttpStatusCode.OK,"Add");
    }
     public async Task<Response<List<Tag>>> Get()
    {
        return new Response<List<Tag>>(HttpStatusCode.OK,"Ok", await context.Tags.ToListAsync());
    }
}