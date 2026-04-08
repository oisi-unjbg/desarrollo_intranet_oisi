using AKDEMIC.ENTITIES.Models.JobExchange;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Models
{
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }
        public List<ForumPost> ListInteraction { get; private set; }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
         
            this.AddRange(items);
        }
        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize, List<ForumPost> LstInteractionDef)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            ListInteraction = LstInteractionDef;
            this.AddRange(items);

        }

        public bool HasPreviousPage
        {
            get
            {
                return (PageIndex > 1);
            }
        }

        public bool HasNextPage
        {
            get
            {
                return (PageIndex < TotalPages);
            }
        }

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }

        public static PaginatedList<T> Create(IQueryable<T> source, int pageIndex, int pageSize, List<ForumPost> posts)
        {
            var count = posts.Count();
            var items = posts.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            var itemRef = source.ToList();
            return new PaginatedList<T>(itemRef, count, pageIndex, pageSize, posts);
        }
    }
  
}
