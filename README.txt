TASK 1
Project = pikeAPI

for slabid based filter https://localhost:44356/api/slabs/HSM-2024-00124

 for basic filter  https://localhost:44356/api/slabs?status=Rolled&fromdt=04-07-2026&todt=08-07-2026

for insert slabid   https://localhost:44356/api/slabs/ingest
body  {
    "slabid":"HSM-2024-00124",
    "weight":"224880",
    "Length":"15685",
    "width":"45199",
    "status":"Rolled"
}



TASK 2

concurrent 200 requests and used last write win 
no optimistic lock used 
and updates all or nothing , no partial update


Task 3


update method for task 3

public List<SlabDto> GetTodaysSlabs()
{
    var result=(from r in _context.Slabs
                join l in _context.SlabStatusLog on r.Slabid equals l.SlabId
                where UpdatedAt.Date == DateTime.Today
                group l by new { r.SlabId } into g
                select new slabDto
                {
                    SlabId = g.Key.SlabId,
                    Status = g.Key.Status,
                    LastEvents = g.Count()
                }).ToList();
    return result;
}



1 In your method you loads all data and then filter on date if data is huge it takes too much memory
2 In your method you used n+1 query to find count for each slabid i used join and group by for that


