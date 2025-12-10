
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogLinq.models
{
    internal class BlogDbContext : DbContext
    {
        public BlogDbContext()
        {

        }
        public BlogDbContext(DbContextOptions options) : base(options)
        {

        }

    }
}
