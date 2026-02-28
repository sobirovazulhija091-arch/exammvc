using System.Net;
using Microsoft.EntityFrameworkCore;
public class PostRepo(ApplicationDbContext dbContext)
{
    private readonly ApplicationDbContext context=dbContext;
    public async Task<Response<string>> Add(PostDto dto)
    {
        var post = new Post
        {
           Title=dto.Title,
           Description=dto.Description  
        };
        await context.Posts.AddAsync(post);
        await context.SaveChangesAsync();
         return  new Response<string>(HttpStatusCode.OK,"Add");
    }
    public async Task<Response<List<Post>>> Get()
    {
        return new Response<List<Post>>(HttpStatusCode.OK,"Ok", await context.Posts.ToListAsync());
    }
    public async Task<Response<Post>> GetById(int id)
    {
         var post = await context.Posts.FindAsync(id);
        if (post == null)
        {
         return  new Response<Post>(HttpStatusCode.NotFound,"Not Found");
            
        }
         return  new Response<Post>(HttpStatusCode.OK,"Ok", post);
    }
    public async Task<Response<string>> Delete(int id)
    {
         var post = await context.Posts.FindAsync(id);
        if (post == null)
        {
         return  new Response<string>(HttpStatusCode.NotFound,"Not Found");        
        }
          context.Remove(post);
          await context.SaveChangesAsync();
         return  new Response<string>(HttpStatusCode.OK,"Deleted Successfully");
    }
     public async Task<Response<string>> Update(int id,PostDto dto)
    {
         var post = await context.Posts.FindAsync(id);
          if (post == null)
        {
         return  new Response<string>(HttpStatusCode.NotFound,"Not Found");        
        }
         post.Title=dto.Title;
         post.Description=dto.Description;
          await context.SaveChangesAsync();
         return  new Response<string>(HttpStatusCode.OK,"Update Successfully");
    }
    
}