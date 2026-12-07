using System;
using System.Collections.Generic;
using System.Text;

namespace pipeline_insights.Models
{
    public class PipelineStep
    {
        public int StepOrder { get; set; }
        public string StepName { get; set; }
        public int StepId { get; set; }
        public int PipelineId { get; set; }
    }
}
