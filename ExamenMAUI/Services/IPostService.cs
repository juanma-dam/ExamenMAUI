using ExamenMAUI.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExamenMAUI.Services
{
    public interface IPostService
    {
        Task<List<Post>> GetPostsAsync();
        Task<bool> DeletePostAsync(int id);
    }
}
