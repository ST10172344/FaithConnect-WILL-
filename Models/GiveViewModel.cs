using System.ComponentModel.DataAnnotations;

namespace FaithConnect.Web.Models.ViewModels
{
    public class GiveViewModel
    {
        public List<Donation> Donations { get; set; } = new List<Donation>();
        public DonationModel NewDonation { get; set; } = new DonationModel();
    }

    public class DonationModel
    {
        [Required]
        [Range(1, 100000, ErrorMessage = "Amount must be at least $1")]
        public double Amount { get; set; }

        [Required]
        public string Purpose { get; set; } = "Tithe";
    }
}