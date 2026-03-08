using System.ComponentModel.DataAnnotations;

namespace ProbabilityCalculator.Models
{
    public class ProbabilityChecker
    {
        [Range(0, 1, ErrorMessage = "FirstProbability must be between 0 and 1")]
        public decimal FirstProbability { get; set; }

        [Range(0, 1, ErrorMessage = "SecondProbability must be between 0 and 1")]
        public decimal SecondProbability { get; set; }
        [Required(ErrorMessage = "Select Type")]
        public string Type { get; set; }
    }

}
