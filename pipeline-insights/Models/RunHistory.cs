using System;
using System.Collections.Generic;
using System.Text;

namespace pipeline_insights.Models
{
    public class RunHistory
    {
        public RunHistory()
        {

        }

        public int RunId { get; set; }
        public int PipelineId { get; set; }
        public string Result { get; set; }
        public DateTime Date { get; set; }
        public decimal RunTime { get; set; }
    }
}
