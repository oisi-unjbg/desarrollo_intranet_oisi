using AKDEMIC.REPOSITORY.Data;
using System;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class AreaViewModel
    {
        private readonly AkdemicContext _context;
        public Guid AreaId { get; set; }
        public String Description { get; set; }
        public bool State { get; set; }
        //public List<Area> ListArea { get; set; }

        public AreaViewModel()
        {
        }

        public AreaViewModel(AkdemicContext context)
        {
            _context = context;
        }

        //public async Task LoadData()
        //{
        //    ListArea = await _context.Area.Where(x => x.State == "ACT").ToListAsync();
        //}

        //public async Task LoadAllAreas()
        //{
        //    ListArea = await _context.Area.ToListAsync();
        //}

        //public async Task LoadArea(Guid AreaId)
        //{
        //    var Area = await _context.Area.FirstOrDefaultAsync(x => x.AreaId == AreaId);
        //    Description = Area.Description;
        //    AreaId = Area.AreaId;
        //    State = Area.State == ConstantHelpers.STATE_ACTIVE ? true : false;
        //}
    }
}
