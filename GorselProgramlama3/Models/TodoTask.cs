using System;
using System.Collections.Generic;
using System.Text;

namespace GorselProgramlama3.Models;

public class TodoTask
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
    public DateTime? Date { get; set; }
    public TimeSpan? Time { get; set; }

    public bool IsDone { get; set; }
}
