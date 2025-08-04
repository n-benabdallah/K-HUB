using Hkn.Domain.Application.CoucheCompta.Entities;

namespace Hkn.Application.CoucheCompta.Models;

public class QuittanceAssurance : Quittance
{
    public float CompagnieHT { get; set; }
    public float CompagnieTTC { get; set; }
    public float HokenCommission { get; set; }
    public float CourtierHonoraires { get; set; }
}